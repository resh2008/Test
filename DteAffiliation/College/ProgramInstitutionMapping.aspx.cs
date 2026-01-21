using DteAffiliation.Helper;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace DteAffiliation.College
{
    public partial class ProgramInstitutionMapping : System.Web.UI.Page
    {
        int InstCode => Convert.ToInt32(Session["CollegeCode"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPrograms();
                BindYears();
                BindGrid();

                // Checkbox column = index 0
                gvMappings.Columns[0].Visible = IsNewInstitution();
            }
        }

        // ---------------- NEW vs OLD INSTITUTION ----------------
        bool IsNewInstitution()
        {
            object cnt = SQLHelper.ExecuteScalar(
                @"SELECT COUNT(*) 
                  FROM Tb_Program_Institution 
                  WHERE Inst_Code = @Inst",
                CommandType.Text,
                new SqlParameter("@Inst", InstCode)
            );

            return Convert.ToInt32(cnt) == 0;
        }

        public bool ShowDeleteCheckBox()
        {
            return IsNewInstitution(); // delete only for NEW
        }

        // ---------------- BINDS ----------------
        void BindPrograms()
        {
            ddlProgram.DataSource = SQLHelper.ExecuteDataTableText(
                "SELECT Program_Code, Program_Name FROM Tb_Program ");

            ddlProgram.DataTextField = "Program_Name";
            ddlProgram.DataValueField = "Program_Code";
            ddlProgram.DataBind();

            ddlProgram.Items.Insert(0, new ListItem("-- Select --", ""));
        }

        void BindYears()
        {
            int yr = DateTime.Now.Year;
            for (int i = 0; i < 5; i++)
                ddlAffYear.Items.Add((yr - i).ToString());

            ddlAffYear.Items.Insert(0, "-- Select --");
        }

        void BindGrid()
        {
            gvMappings.DataSource = SQLHelper.ExecuteDataTable(
                @"SELECT Program_Code,
                         Affiliation_Year,
                         Current_Approved_Intake,
                         Is_Aided
                  FROM Tb_Program_Institution
                  WHERE Inst_Code = @Inst
                    AND Is_Active = 1",
                CommandType.Text,
                new SqlParameter("@Inst", InstCode)
            );

            gvMappings.DataBind();
            // Checkbox column = index 0
            gvMappings.Columns[0].Visible = IsNewInstitution();
        }

        // ---------------- SAVE ----------------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlProgram.SelectedValue))
            {
                lblMsg.Text = "Please select a program.";
                lblMsg.CssClass = "text-danger";
                return;
            }

            int status = Convert.ToInt32(
                SQLHelper.ExecuteScalar(
                    "dte.spUpsertProgramInstitution",
                    CommandType.StoredProcedure,   // ✅ REQUIRED
                    new SqlParameter("@Inst", InstCode),
                    new SqlParameter("@Prog", ddlProgram.SelectedValue),
                    new SqlParameter("@Year", Convert.ToInt32(ddlAffYear.SelectedValue)),
                    new SqlParameter("@Intake", Convert.ToInt32(txtIntake.Text)),
                    new SqlParameter("@Aided", chkAided.Checked)
                )
            );

            switch (status)
            {
                case -1:
                    lblMsg.Text = "This program is already active for the institution.";
                    lblMsg.CssClass = "text-warning";
                    break;

                case 1:
                    lblMsg.Text = "Program added successfully.";
                    lblMsg.CssClass = "text-success";
                    BindGrid();
                    break;

                case 2:
                    lblMsg.Text = "Program reactivated and updated successfully.";
                    lblMsg.CssClass = "text-success";
                    BindGrid();
                    break;

                default:
                    lblMsg.Text = "Unexpected error occurred.";
                    lblMsg.CssClass = "text-danger";
                    break;
            }
        }




        // ---------------- DELETE (ONLY NEW) ----------------
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!IsNewInstitution())
            {
                lblMsg.Text = "Delete not allowed for existing institutions.";
                return;
            }

            foreach (GridViewRow row in gvMappings.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkSelect");
                if (chk != null && chk.Checked)
                {
                    string prog = row.Cells[1].Text;

                    SQLHelper.ExecuteNonQuery(
                        @"DELETE FROM Tb_Program_Institution
                          WHERE Inst_Code=@Inst AND Program_Code=@Prog",
                        new SqlParameter("@Inst", InstCode),
                        new SqlParameter("@Prog", prog)
                    );
                }
            }

            BindGrid();
        }
    }
}
