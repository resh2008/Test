using DteAffiliation.Dao;
using DteAffiliation.Helper;
using System;
using System.Data;
using System.Web.UI;

namespace DteAffiliation.Administration
{
    public partial class OtherDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Mandatory session validation
            if (Session["CollegeCode"] == null || Session["AcademicYearID"] == null)
            {
                Response.Redirect("~/login/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadData();
            }
        }

        private void LoadData()
        {
            string instCode = Session["CollegeCode"].ToString();
            int academicYear = Convert.ToInt32(Session["AcademicYearID"]);

            /* ================= OTHER DETAILS ================= */
            DataTable od = OtherDetailsDao.GetOtherDetails(instCode, academicYear);

            if (od.Rows.Count > 0)
            {
                DataRow r = od.Rows[0];

                ddlFacultyUploaded.SelectedValue = r["ListOfFacultyUploaded"].ToString(); // 1 / 0
                ddlPaidScale.SelectedValue = r["FacultyPaidAsPerScale"].ToString();
                ddlPermanentSite.SelectedValue = r["OperatingFromPermanentSite"].ToString();
                ddlPolicies.SelectedValue = r["PoliciesUploaded"].ToString();
                ddlIntakeDisplayed.SelectedValue = r["IntakeDisplayed"].ToString();

                lblOtherDeficiency.Text =
                    Convert.ToBoolean(r["Deficiency"]) ? "Yes" : "No";
            }

            /* ================= ANTI RAGGING ================= */
            DataTable ar = OtherDetailsDao.GetAntiRaggingDetails(instCode, academicYear);

            if (ar.Rows.Count > 0)
            {
                DataRow r = ar.Rows[0];

                ddlCommittee.SelectedValue = r["AntiRaggingCommittee"].ToString();
                ddlSquad.SelectedValue = r["AntiRaggingSquad"].ToString();
                ddlStudents.SelectedValue = r["UndertakingFromStudents"].ToString();
                ddlCounselors.SelectedValue = r["CounselorsAppointed"].ToString();
                ddlParents.SelectedValue = r["UndertakingFromParents"].ToString();
                ddlHostelStudents.SelectedValue = r["HostelStudentsUndertaking"].ToString();
                ddlHostelParents.SelectedValue = r["HostelParentsUndertaking"].ToString();

                lblAntiDeficiency.Text =Convert.ToBoolean(r["Deficiency"]) ? "Yes" : "No";
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string instCode = Session["CollegeCode"].ToString();
            int academicYear = Convert.ToInt32(Session["AcademicYearID"]);

            /* ===== SAVE OTHER DETAILS (DEFICIENCY AUTO IN SP) ===== */
            OtherDetailsDao.SaveOtherDetails(
                instCode,
                academicYear,
                Convert.ToInt32(ddlFacultyUploaded.SelectedValue),
                Convert.ToInt32(ddlPaidScale.SelectedValue),
                Convert.ToInt32(ddlPermanentSite.SelectedValue),
                Convert.ToInt32(ddlPolicies.SelectedValue),
                Convert.ToInt32(ddlIntakeDisplayed.SelectedValue)
            );

            /* ===== SAVE ANTI RAGGING (DEFICIENCY AUTO IN SP) ===== */
            OtherDetailsDao.SaveAntiRaggingDetails(
                instCode,
                academicYear,
                Convert.ToInt32(ddlCommittee.SelectedValue),
                Convert.ToInt32(ddlSquad.SelectedValue),
                Convert.ToInt32(ddlStudents.SelectedValue),
                Convert.ToInt32(ddlCounselors.SelectedValue),
                Convert.ToInt32(ddlParents.SelectedValue),
                Convert.ToInt32(ddlHostelStudents.SelectedValue),
                Convert.ToInt32(ddlHostelParents.SelectedValue)
            );

            ScriptManager.RegisterStartupScript(
                this, GetType(), "msg",
                "alert('Saved Successfully');", true
            );

            // Reload to reflect computed deficiency
            LoadData();
        }
    }
}
