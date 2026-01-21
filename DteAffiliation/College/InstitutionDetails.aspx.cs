using DteAffiliation.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DteAffiliation.College
{
    public partial class InstitutionDetails : System.Web.UI.Page
    {
        
protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int instCode = Convert.ToInt32(Session["CollegeCode"]);
                LoadBasicDetails(instCode);
              
            }
        }

        private void LoadBasicDetails(int instCode)
        {
            DataTable dtBasic = InstitutionDao.GetBasicDetails(instCode);
            if (dtBasic.Rows.Count > 0)
            {
                DataRow dr = dtBasic.Rows[0];
                txtAppNo.Text = dr["Current_Application_Number"].ToString();
                txtPermId.Text = dr["Permanent_Institute_Id"].ToString();
                txtAcademicYear.Text = dr["Academic_Year"].ToString();
                txtStatus.Text = dr["Institute_Current_Status"].ToString();
                // 🔒 Lock if already submitted
              /*  if (Convert.ToBoolean(dr["Is_BasicDetails_Locked"]))
                {
                    LockBasicDetails();
                }
              */
            }


            DataTable dtMore = InstitutionDao.GetMoreInfo(instCode);
            if (dtMore.Rows.Count > 0)
            {
                DataRow r = dtMore.Rows[0];

                // Basic Info
                txtInstName.Text = GetString(r["Institution_Name"]);
                txtAddress.Text = GetString(r["Institution_Address"]);
                
                txtDistrict.Text = GetString(r["District"]);
                txtState.Text = GetString(r["State_UT"]);
                txtPin.Text = GetString(r["Pin_Code"]);
                txtPin.Text = GetString(r["Pin_Code"]);

                // Institution Details
                txtAICTERegion.Text = GetString(r["AICTE_Region"]);
                ddlInstitutionType.SelectedValue = GetString(r["Institution_Type"]);
                txtGrantPercent.Text = GetString(r["Percentage_Grant_Govt"]);

                // Years
                txtYearEstablishment.Text = GetString(r["Year_Establishment"]);
                txtYearApproval.Text = GetString(r["Year_First_Approval"]);

                // AISHE
                txtAISHEPrefix.Text = GetString(r["AISHE_Prefix"]);
                txtAISHENumber.Text = GetString(r["AISHE_Numeric_Code"]);
                txtAISHECode.Text = GetString(r["AISHE_Code"]);

                // Links
                txtDisclosureLink.Text = GetString(r["Mandatory_Disclosure_Link"]);

                // Flags (Yes / No)
                rblSelfFinanced.SelectedValue = GetString(r["Any_Self_Financed_Course"]) == "" ? "N" : GetString(r["Any_Self_Financed_Course"]);
                rblPwdOnly.SelectedValue = GetString(r["Is_PwD_Only"]) == "" ? "N" : GetString(r["Is_PwD_Only"]);
                rblWomen.SelectedValue = GetString(r["Is_Women_Institution"]) == "" ? "N" : GetString(r["Is_Women_Institution"]);
                rblNAAC.SelectedValue = GetString(r["Is_NAAC_Accredited"]) == "" ? "N" : GetString(r["Is_NAAC_Accredited"]);

                // NAAC
                txtNAACCGPA.Text = GetString(r["NAAC_CGPA"]);
                txtNAACGrade.Text = GetString(r["NAAC_Letter_Grade"]);

                // Minority
                rblMinority.SelectedValue = GetString(r["Is_Minority"]) == "" ? "N" : GetString(r["Is_Minority"]);
                txtMinorityType.Text = GetString(r["Minority_Type"]);

                // 🔒 Lock everything after load
                LockControls();
                LockControls();
            }
            // 🔒 LOCK fields if data exists
            
        }
        private string GetString(object value)
        {
            return value == DBNull.Value ? string.Empty : value.ToString();
        }
        

        private void LockBasicDetails()
        {
            txtAppNo.ReadOnly = true;
            txtPermId.ReadOnly = true;
            txtAcademicYear.ReadOnly = true;
            txtStatus.ReadOnly = true;
        }

        protected void btnSaveBasic_Click(object sender, EventArgs e)
        {
            int instCode = Convert.ToInt32(Session["CollegeCode"]); // ✅ FIXED

            InstitutionDao.SaveBasicDetails(
                new SqlParameter("@Inst_Code", instCode),
                new SqlParameter("@Current_Application_Number", txtAppNo.Text.Trim()),
                new SqlParameter("@Permanent_Institute_Id", txtPermId.Text.Trim()),
                new SqlParameter("@Academic_Year", txtAcademicYear.Text.Trim()),
                new SqlParameter("@Institute_Current_Status", txtStatus.Text.Trim()),
                new SqlParameter("@Is_BasicDetails_Locked", 1)   // 🔒 lock flag
            );

            // 🔒 Lock fields after save
            LockBasicDetails();

            btnSaveBasic.Enabled = false;
            btnSaveBasic.CssClass += " disabled";

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "alert",
                "alert('Basic details saved successfully and locked.');",
                true
            );
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            int instCode = Convert.ToInt32(Session["CollegeCode"]); // ✅ FIXED

            InstitutionDao.SaveMoreInfo(
                new SqlParameter("@Inst_Code", instCode),
                new SqlParameter("@Institution_Name", txtInstName.Text.Trim()),
                new SqlParameter("@Institution_Address", txtAddress.Text.Trim()),
                new SqlParameter("@Town_City", DBNull.Value),
                new SqlParameter("@District", txtDistrict.Text.Trim()),
                new SqlParameter("@State_UT", txtState.Text.Trim()),
                new SqlParameter("@Pin_Code", DBNull.Value),
                new SqlParameter("@AICTE_Region", DBNull.Value),
                new SqlParameter("@Institution_Type", DBNull.Value),
                new SqlParameter("@Percentage_Grant_Govt", DBNull.Value),
                new SqlParameter("@Year_Establishment", DBNull.Value),
                new SqlParameter("@Year_First_Approval", DBNull.Value),
                new SqlParameter("@AISHE_Prefix", DBNull.Value),
                new SqlParameter("@AISHE_Numeric_Code", DBNull.Value),
                new SqlParameter("@AISHE_Code", DBNull.Value),
                new SqlParameter("@Mandatory_Disclosure_Link", DBNull.Value),
                new SqlParameter("@Any_Self_Financed_Course", "N"),
                new SqlParameter("@Is_PwD_Only", "N"),
                new SqlParameter("@Is_Land_Shared", "N"),
                new SqlParameter("@Is_Women_Institution", "N"),
                new SqlParameter("@Is_NAAC_Accredited", "N"),
                new SqlParameter("@NAAC_CGPA", DBNull.Value),
                new SqlParameter("@NAAC_Letter_Grade", DBNull.Value),
                new SqlParameter("@Is_Minority", "N"),
                new SqlParameter("@Minority_Type", DBNull.Value)
            );

            // 🔒 Lock after save
            LockControls();

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "alert",
                "alert('Institution details saved successfully and locked.');",
                true
            );
        }

        // 🔒 LOCK METHOD
        private void LockControls()
        {
            foreach (Control c in this.Controls)
            {
                LockRecursive(c);
            }

            btnSave.Enabled = false;
            btnSave.CssClass += " disabled";
            btnSave.ToolTip = "Details already submitted and locked";

        }

        private void LockRecursive(Control ctrl)
        {
            if (ctrl is TextBox txt)
                txt.ReadOnly = true;

            else if (ctrl is DropDownList ddl)
                ddl.Enabled = false;

            else if (ctrl is RadioButtonList rbl)
                rbl.Enabled = false;

            foreach (Control child in ctrl.Controls)
                LockRecursive(child);
        }

    }
}