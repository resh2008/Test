using DteAffiliation.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DteAffiliation.Administration
{
    public partial class AntiRaggingCommittee : System.Web.UI.Page
    {
       
      protected void Page_Load(object sender, EventArgs e)
        {
            /*
            if (Session["AcademicYearID"] == null)
            {
                Response.Redirect("~/login/login.aspx"); // or AcademicYear selection page
                return;
            }*/

            if (!IsPostBack)
            {


                LoadGrid();
            }
        }

        private void LoadGrid()
        {
            int academicYearId = Convert.ToInt32(Session["AcademicYearID"]);

            DataTable dt = SQLHelper.ExecuteDataTable(
                "dte.spGetAntiRaggingCommittee",
                CommandType.StoredProcedure,
                new SqlParameter("@AcademicYearID", academicYearId)
            );

            ViewState["CommitteeDT"] = dt;   // ✅ store

            gvCommittee.DataSource = dt;
            gvCommittee.DataBind();
        }


        /*
        private void LoadGrid()
        {
            int academicYearId = Convert.ToInt32(Session["AcademicYearID"]);

            DataTable dt = SQLHelper.ExecuteDataTable(
                "dte.spGetAntiRaggingCommittee",
                CommandType.StoredProcedure,
                new SqlParameter("@AcademicYearID", academicYearId)
            );

            if (dt.Rows.Count == 0)
            {
                // create empty row so grid renders
                dt.Rows.Add(dt.NewRow());
                gvCommittee.DataSource = dt;
                gvCommittee.DataBind();
                gvCommittee.Rows[0].Visible = false;
                return;
            }

            gvCommittee.DataSource = dt;
            gvCommittee.DataBind();
        }*/



       


        protected void btnSaveAntiRagging_Click(object sender, EventArgs e)
        {
            int instCode = Convert.ToInt32(Session["CollegeCode"]);
            int academicYearId = Convert.ToInt32(Session["AcademicYearID"]);

            try
            {
                SQLHelper.ExecuteNonQuery(
                    "dte.spSaveAntiRaggingDetails",
                    new SqlParameter("@Inst_Code", instCode),
                    new SqlParameter("@AcademicYearID", academicYearId),

                    new SqlParameter("@AffParentsAll", ddlAffidavitParentsAll.SelectedValue),
                    new SqlParameter("@AffHostelStudents", ddlAffidavitHostelStudents.SelectedValue),
                    new SqlParameter("@AffHostelParents", ddlAffidavitHostelParents.SelectedValue),
                    new SqlParameter("@AntiRaggingSquad", ddlSquad.SelectedValue),
                    new SqlParameter("@AntiRaggingCommittee", ddlCommittee.SelectedValue),
                    new SqlParameter("@Counselors", ddlCounselors.SelectedValue),
                    new SqlParameter("@AffAllStudents", ddlAffidavitAllStudents.SelectedValue)
                );

                lblMsg.Text = "✅ Anti-Ragging details saved successfully.";
                lblMsg.CssClass = "alert alert-success d-block";
            }
            catch (Exception)
            {
                lblMsg.Text = "❌ Error while saving Anti-Ragging details.";
                lblMsg.CssClass = "alert alert-danger d-block";
            }

        }


        /*
                protected void btnAddNew_Click(object sender, EventArgs e)
                {
                    DataTable dt = new DataTable();

                    dt.Columns.AddRange(new[]
                    {
                new DataColumn("CommitteeID", typeof(int)),
                new DataColumn("CommitteeType"),
                new DataColumn("OrderRefNo"),
                new DataColumn("AppointmentDate", typeof(DateTime)),
                new DataColumn("MemberName"),
                new DataColumn("Profession"),
                new DataColumn("MobileNo")
            });

                    dt.Rows.Add(0, "Anti-Ragging Committee", "", DBNull.Value, "", "", "");

                    gvCommittee.EditIndex = 0;
                    gvCommittee.DataSource = dt;
                    gvCommittee.DataBind();
                }
        */
        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            DataTable dt;

            if (ViewState["CommitteeDT"] != null)
            {
                dt = (DataTable)ViewState["CommitteeDT"];
            }
            else
            {
                dt = new DataTable();
                dt.Columns.AddRange(new[]
                {
            new DataColumn("CommitteeID", typeof(int)),
            new DataColumn("CommitteeType"),
            new DataColumn("OrderRefNo"),
            new DataColumn("AppointmentDate", typeof(DateTime)),
            new DataColumn("MemberName"),
            new DataColumn("Profession"),
            new DataColumn("MobileNo")
        });
            }

            // 🔹 create NEW row
            DataRow newRow = dt.NewRow();
            newRow["CommitteeID"] = 0;
            newRow["CommitteeType"] = "Anti-Ragging Committee";
            newRow["OrderRefNo"] = "";
            newRow["AppointmentDate"] = DBNull.Value;
            newRow["MemberName"] = "";
            newRow["Profession"] = "";
            newRow["MobileNo"] = "";

            // 🔥 INSERT AT TOP
            dt.Rows.InsertAt(newRow, 0);

            ViewState["CommitteeDT"] = dt;

            gvCommittee.EditIndex = 0;   // open edit for new row
            gvCommittee.DataSource = dt;
            gvCommittee.DataBind();
        }



        protected void btnSave_Click(object sender, EventArgs e)
        {
            // 🔒 Guard condition
            if (gvCommittee.EditIndex < 0)
                return;

            GridViewRow row = gvCommittee.Rows[gvCommittee.EditIndex];

            TextBox txtCommitteeType = row.FindControl("txtCommitteeType") as TextBox;
            TextBox txtOrderRef = row.FindControl("txtOrderRef") as TextBox;
            TextBox txtDate = row.FindControl("txtDate") as TextBox;
            TextBox txtName = row.FindControl("txtName") as TextBox;
            TextBox txtProfession = row.FindControl("txtProfession") as TextBox;
            TextBox txtMobile = row.FindControl("txtMobile") as TextBox;

            // 🔒 Safety check
            if (txtCommitteeType == null)
                return;

            DateTime? appointmentDate = null;
            if (DateTime.TryParse(txtDate.Text, out DateTime dt))
                appointmentDate = dt;

            SQLHelper.ExecuteNonQuery(
                "dte.spInsertAntiRaggingCommittee",
                new SqlParameter("@CommitteeType", txtCommitteeType.Text),
                new SqlParameter("@OrderRefNo", txtOrderRef.Text),
                new SqlParameter("@AppointmentDate", (object)appointmentDate ?? DBNull.Value),
                new SqlParameter("@MemberName", txtName.Text),
                new SqlParameter("@Profession", txtProfession.Text),
                new SqlParameter("@MobileNo", txtMobile.Text),
                new SqlParameter("@AcademicYearID", Session["AcademicYearID"])
            );

            gvCommittee.EditIndex = -1;
            LoadGrid();
        }



        protected void btnDelete_Click(object sender, EventArgs e)
        {
            bool isAnyDeleted = false;

            foreach (GridViewRow row in gvCommittee.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                CheckBox chk = (CheckBox)row.FindControl("chkDelete");

                if (chk != null && chk.Checked)
                {
                    int committeeId = Convert.ToInt32(
                        gvCommittee.DataKeys[row.RowIndex].Value
                    );

                    // 🔒 Prevent deleting unsaved new row
                    if (committeeId == 0)
                        continue;

                    SQLHelper.ExecuteNonQuery(
                        "dte.spDeleteAntiRaggingCommittee",
                        new SqlParameter("@CommitteeID", committeeId)
                    );

                    isAnyDeleted = true;
                }
            }

            if (isAnyDeleted)
            {
                LoadGrid();
            }
        }




        /* -------------------- ADD NEW (Footer + button) -------------------- */

        protected void gvCommittee_RowCommand(object sender, GridViewCommandEventArgs e)
        {


            if (e.CommandName == "AddNew")
            {
                GridViewRow footer = gvCommittee.FooterRow;
                if (footer == null) return;

                string committeeType =
                    ((TextBox)footer.FindControl("txtCommitteeTypeFooter")).Text.Trim();

                string orderRef =
                    ((TextBox)footer.FindControl("txtOrderRefFooter")).Text.Trim();

                string dateText =
                    ((TextBox)footer.FindControl("txtDateFooter")).Text.Trim();

                string memberName =
                    ((TextBox)footer.FindControl("txtNameFooter")).Text.Trim();

                string profession =
                    ((TextBox)footer.FindControl("txtProfessionFooter")).Text.Trim();

                string mobile =
                    ((TextBox)footer.FindControl("txtMobileFooter")).Text.Trim();

                DateTime? appointmentDate = null;
                if (DateTime.TryParse(dateText, out DateTime dt))
                    appointmentDate = dt;
                int academicYearId = Convert.ToInt32(Session["AcademicYearID"]);
                SQLHelper.ExecuteNonQuery(
    "dte.spInsertAntiRaggingCommittee",
    new SqlParameter("@CommitteeType", committeeType),
    new SqlParameter("@OrderRefNo", orderRef),
    new SqlParameter("@AppointmentDate", (object)appointmentDate ?? DBNull.Value),
    new SqlParameter("@MemberName", memberName),
    new SqlParameter("@Profession", profession),
    new SqlParameter("@MobileNo", mobile),
    new SqlParameter("@AcademicYearID", academicYearId)
);


                LoadGrid();
            }
        }

        /* -------------------- EDIT -------------------- */

        protected void gvCommittee_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvCommittee.EditIndex = e.NewEditIndex;
            LoadGrid();
        }

        protected void gvCommittee_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCommittee.EditIndex = -1;
            LoadGrid();
        }

        /* -------------------- UPDATE -------------------- */

        protected void gvCommittee_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int committeeId = Convert.ToInt32(gvCommittee.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvCommittee.Rows[e.RowIndex];

            string committeeType =
                ((TextBox)row.FindControl("txtCommitteeType")).Text.Trim();

            string orderRef =
                ((TextBox)row.FindControl("txtOrderRef")).Text.Trim();

            string dateText =
                ((TextBox)row.FindControl("txtDate")).Text.Trim();

            string memberName =
                ((TextBox)row.FindControl("txtName")).Text.Trim();

            string profession =
                ((TextBox)row.FindControl("txtProfession")).Text.Trim();

            string mobile =
                ((TextBox)row.FindControl("txtMobile")).Text.Trim();

            DateTime? appointmentDate = null;
            if (DateTime.TryParse(dateText, out DateTime dt))
                appointmentDate = dt;

            SQLHelper.ExecuteNonQuery(
    "dte.spUpdateAntiRaggingCommittee",
    new SqlParameter("@CommitteeID", committeeId),
    new SqlParameter("@CommitteeType", committeeType),
    new SqlParameter("@OrderRefNo", orderRef),
    new SqlParameter("@AppointmentDate", (object)appointmentDate ?? DBNull.Value),
    new SqlParameter("@MemberName", memberName),
    new SqlParameter("@Profession", profession),
    new SqlParameter("@MobileNo", mobile)
);




            gvCommittee.EditIndex = -1;
            LoadGrid();
        }
    }
}