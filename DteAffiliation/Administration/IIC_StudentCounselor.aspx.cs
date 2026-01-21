using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using DteAffiliation.Helper;

namespace DteAffiliation.Administration
{
    public partial class IIC_StudentCounselor : System.Web.UI.Page
    {
        int InstCode => Convert.ToInt32(Session["CollegeCode"]);
        int Year => Convert.ToInt32(Session["AcademicYearID"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadAll();
        }

        private void LoadAll()
        {
            gvSC.DataSource = CommitteeDao.Get("STUDENT COUNSELLOR", InstCode, Year);
            gvSC.DataBind();

            gvIIC.DataSource = CommitteeDao.Get("IIC", InstCode, Year);
            gvIIC.DataBind();

            gvICC.DataSource = CommitteeDao.Get("INTERNAL COMMITTEE", InstCode, Year);
            gvICC.DataBind();

            gvSCST.DataSource = CommitteeDao.Get("SC/ST COMMITTEE", InstCode, Year);
            gvSCST.DataBind();
        }

        /* ================= ADD NEW ================= */


        protected void btnAddICC_Click(object sender, EventArgs e)
        {
            AddNewRow(gvICC, "INTERNAL COMMITTEE");
        }

        protected void btnAddSCST_Click(object sender, EventArgs e)
        {
            AddNewRow(gvSCST, "SC/ST COMMITTEE");
        }

        protected void btnAddIIC_Click(object sender, EventArgs e)
        {
            AddNewRow(gvIIC, "IIC");
        }

        private void AddNewRow(GridView gv, string committeeType)
        {
            DataTable dt = CommitteeDao.Get(committeeType, InstCode, Year);

            DataRow newRow = dt.NewRow();
            newRow["CommitteeID"] = 0;
            newRow["CommitteeType"] = committeeType;
            newRow["OrderRefNo"] = "";
            newRow["AppointmentDate"] = DBNull.Value;
            newRow["MemberName"] = "";
            newRow["Profession"] = "";
            newRow["AssociatedWith"] = "";
            newRow["MobileNo"] = "";
            newRow["EmailID"] = "";

            dt.Rows.InsertAt(newRow, 0);

            gv.EditIndex = 0;
            gv.DataSource = dt;
            gv.DataBind();
        }

        /* ================= SAVE ================= */
        protected void btnSaveICC_Click(object sender, EventArgs e)
        {
            SaveGrid(gvICC);
        }

        protected void btnSaveSCST_Click(object sender, EventArgs e)
        {
            SaveGrid(gvSCST);
        }
        private void SaveGrid(GridView gv)
        {
            if (gv.EditIndex < 0) return;

            GridViewRow row = gv.Rows[gv.EditIndex];
            int id = Convert.ToInt32(gv.DataKeys[row.RowIndex].Value);

            DateTime dt;
            object appDate = DBNull.Value;

            TextBox txtDate = row.FindControl("txtDate") as TextBox;
            if (txtDate != null && DateTime.TryParse(txtDate.Text, out dt))
                appDate = dt;

            CommitteeDao.Update(
                id,
                (row.FindControl("txtCommitteeType") as TextBox)?.Text,
                (row.FindControl("txtOrderRef") as TextBox)?.Text,
                appDate,
                (row.FindControl("txtName") as TextBox)?.Text,
                (row.FindControl("txtProf") as TextBox)?.Text,
                (row.FindControl("txtAssoc") as TextBox)?.Text,
                (row.FindControl("txtMobile") as TextBox)?.Text,
                (row.FindControl("txtEmail") as TextBox)?.Text,
                InstCode,
                Year
            );

            gv.EditIndex = -1;
            LoadAll();
        }

        protected void btnSaveSC_Click(object sender, EventArgs e)
        {
            if (gvSC.EditIndex < 0) return;

            GridViewRow row = gvSC.Rows[gvSC.EditIndex];
            int id = Convert.ToInt32(gvSC.DataKeys[row.RowIndex].Value);

            DateTime dt;
            object appDate = DBNull.Value;

            TextBox txtDate = row.FindControl("txtDate") as TextBox;
            if (txtDate != null && DateTime.TryParse(txtDate.Text, out dt))
                appDate = dt;

            CommitteeDao.Update(
                id,
                  (row.FindControl("txtCommitteeType") as TextBox)?.Text,
                (row.FindControl("txtOrderRef") as TextBox)?.Text,
                appDate,
                (row.FindControl("txtName") as TextBox)?.Text,
                (row.FindControl("txtProf") as TextBox)?.Text,
                (row.FindControl("txtAssoc") as TextBox)?.Text,
                (row.FindControl("txtMobile") as TextBox)?.Text,
                (row.FindControl("txtEmail") as TextBox)?.Text,
                InstCode,
                Year
            );

            gvSC.EditIndex = -1;
            LoadAll();
        }

        protected void btnAddSC_Click(object sender, EventArgs e)
        {
            DataTable dt = CommitteeDao.Get("STUDENT COUNSELLOR", InstCode, Year);

            DataRow dr = dt.NewRow();
            dr["CommitteeID"] = 0;
            dr["CommitteeType"] = "STUDENT COUNSELLOR";

            dt.Rows.InsertAt(dr, 0);

            gvSC.EditIndex = 0;
            gvSC.DataSource = dt;
            gvSC.DataBind();
        }


        protected void btnDeleteSC_Click(object sender, EventArgs e)
        {
            bool isAnyDeleted = false;

            foreach (GridViewRow row in gvSC.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                CheckBox chk = row.FindControl("chkDelete") as CheckBox;

                if (chk != null && chk.Checked)
                {
                    int committeeId = Convert.ToInt32(
                        gvSC.DataKeys[row.RowIndex].Value
                    );

                    // 🔒 Prevent deleting unsaved / new rows
                    if (committeeId == 0)
                        continue;

                    CommitteeDao.Delete(committeeId);   // soft delete (IsActive = 0)
                    isAnyDeleted = true;
                }
            }

            if (isAnyDeleted)
            {
                LoadAll();
            }
        }


        protected void btnDeleteICC_Click(object sender, EventArgs e)
        {
            DeleteGrid(gvICC);
        }

        protected void btnDeleteSCST_Click(object sender, EventArgs e)
        {
            DeleteGrid(gvSCST);
        }

        private void DeleteGrid(GridView gv)
        {
            bool deleted = false;

            foreach (GridViewRow row in gv.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                CheckBox chk = row.FindControl("chkDelete") as CheckBox;
                if (chk != null && chk.Checked)
                {
                    int id = Convert.ToInt32(gv.DataKeys[row.RowIndex].Value);
                    if (id == 0) continue;

                    CommitteeDao.Delete(id);
                    deleted = true;
                }
            }

            if (deleted)
                LoadAll();
        }

        protected void btnSaveIIC_Click(object sender, EventArgs e)
        {
            // Ensure a row is in edit mode
            if (gvIIC.EditIndex < 0) return;

            GridViewRow row = gvIIC.Rows[gvIIC.EditIndex];
            int id = Convert.ToInt32(gvIIC.DataKeys[row.RowIndex].Value);

            DateTime dt;
            object appDate = DBNull.Value;

            // Get the date from TextBox if valid
            TextBox txtDate = row.FindControl("txtDate") as TextBox;
            if (txtDate != null && DateTime.TryParse(txtDate.Text, out dt))
                appDate = dt;

            // Call DAO update method
            CommitteeDao.Update(
                id,
                (row.FindControl("txtCommitteeType") as TextBox)?.Text,
                (row.FindControl("txtOrderRef") as TextBox)?.Text,
                appDate,
                (row.FindControl("txtName") as TextBox)?.Text,
                (row.FindControl("txtProf") as TextBox)?.Text,
                (row.FindControl("txtAssoc") as TextBox)?.Text,
                (row.FindControl("txtMobile") as TextBox)?.Text,
                (row.FindControl("txtEmail") as TextBox)?.Text,
                InstCode,
                Year
            );

            // Exit edit mode
            gvIIC.EditIndex = -1;

            // Reload data
            LoadAll();
        }


      
        /* ================= DELETE ================= */

     

        protected void btnDeleteIIC_Click(object sender, EventArgs e)
        {
            
            bool isAnyDeleted = false;

            foreach (GridViewRow row in gvIIC.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                CheckBox chk = row.FindControl("chkDelete") as CheckBox;

                if (chk != null && chk.Checked)
                {
                    int committeeId = Convert.ToInt32(
                        gvIIC.DataKeys[row.RowIndex].Value
                    );

                    // 🔒 Prevent deleting unsaved / new rows
                    if (committeeId == 0)
                        continue;

                    CommitteeDao.Delete(committeeId);   // soft delete
                    isAnyDeleted = true;
                }
            }

            if (isAnyDeleted)
            {
                LoadAll();
            }
        }

        

       

        /* ================= EDIT ================= */

        protected void gv_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView gv = (GridView)sender;
            gv.EditIndex = e.NewEditIndex;
            LoadAll();
        }

        protected void gv_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView gv = (GridView)sender;
            gv.EditIndex = -1;
            LoadAll();
        }
    }
}
