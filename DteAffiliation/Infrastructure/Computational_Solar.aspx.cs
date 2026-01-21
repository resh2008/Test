using DteAffiliation.Helper;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DteAffiliation.Infrastructure
{
    public partial class Computational_Solar : System.Web.UI.Page
    {
        protected int InstCode => Convert.ToInt32(Session["CollegeCode"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindComputationalGrid(false);
                LoadSolarDetails();

            }
        }

        /* =======================
           COMPUTATIONAL SECTION
           ======================= */
        private void ToggleSolarInputs(bool enabled)
        {
            txtTotalLand.Enabled =
            txtRoofBuildings.Enabled =
            txtLandForSolar.Enabled =
            txtRoofArea.Enabled =
            txtAnnualUnits.Enabled =
            txtAvgRate.Enabled = enabled;
        }
        protected void chkSolar_CheckedChanged(object sender, EventArgs e)
        {
            ToggleSolarInputs(chkSolar.Checked);
        }


        private void LoadSolarDetails()
        {
            DataTable dt = Computation_SolarDao.GetSolarByInst(InstCode);

            // No solar data → default OFF
            if (dt.Rows.Count == 0)
            {
                chkSolar.Checked = false;
                ToggleSolarInputs(false);
                return;
            }

            DataRow r = dt.Rows[0];

            txtTotalLand.Text = r["Total_Land_Sqm"]?.ToString();
            txtRoofBuildings.Text = r["RoofTop_Buildings"]?.ToString();
            txtLandForSolar.Text = r["Land_For_Solar_Sqm"]?.ToString();
            txtRoofArea.Text = r["RoofTop_Area_Sqm"]?.ToString();
            txtAnnualUnits.Text = r["Annual_Consumption_Units"]?.ToString();
            txtAvgRate.Text = r["Avg_Rate_Per_Unit"]?.ToString();

            string renewable = r["Renewable_Type"]?.ToString();

            chkSolar.Checked = (renewable == "Solar");
            ToggleSolarInputs(chkSolar.Checked);
        }






        private int ToInt(string val)
        {
            return int.TryParse(val, out int v) ? v : 0;
        }


       



        private void BindComputationalGrid(bool editable)
        {
            DataTable dt = Computation_SolarDao.GetComputationalByInst(InstCode);

            // If no data exists, create one empty row
            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add(
                    0, InstCode, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, DateTime.Now
                );
            }

            gvComputational.EditIndex = editable ? 0 : -1;
            gvComputational.DataSource = dt;
            gvComputational.DataBind();
        }
        protected void gvComputational_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvComputational.EditIndex = e.NewEditIndex;
            BindComputationalGrid(false);
        }
        protected void gvComputational_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvComputational.EditIndex = -1;
            BindComputationalGrid(false);
        }
        protected void gvComputational_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvComputational.Rows[e.RowIndex];

            SqlParameter[] prm =
            {
        new SqlParameter("@Inst_Code", InstCode),
        new SqlParameter("@Students_PC", ToInt(((TextBox)row.FindControl("txtStudentsPC")).Text)),
        new SqlParameter("@Library_PC", ToInt(((TextBox)row.FindControl("txtLibraryPC")).Text)),
        new SqlParameter("@Admin_PC", ToInt(((TextBox)row.FindControl("txtAdminPC")).Text)),
        new SqlParameter("@Faculty_PC", ToInt(((TextBox)row.FindControl("txtFacultyPC")).Text)),
        new SqlParameter("@LanguageLab_PC", ToInt(((TextBox)row.FindControl("txtLanguageLabPC")).Text)),
        new SqlParameter("@Internet_Bandwidth", ToInt(((TextBox)row.FindControl("txtBandwidth")).Text)),
        new SqlParameter("@Legal_App_Software", ToInt(((TextBox)row.FindControl("txtLegalApp")).Text)),
        new SqlParameter("@Legal_System_Software", ToInt(((TextBox)row.FindControl("txtLegalSystem")).Text)),
        new SqlParameter("@Open_Source_Software", ToInt(((TextBox)row.FindControl("txtOpenSource")).Text)),
        new SqlParameter("@Proprietary_Software", ToInt(((TextBox)row.FindControl("txtProprietary")).Text)),
        new SqlParameter("@Printers_For_Students", ToInt(((TextBox)row.FindControl("txtPrinters")).Text)),
        new SqlParameter("@A1_Color_Printers", ToInt(((TextBox)row.FindControl("txtA1Printers")).Text))
    };

            Computation_SolarDao.SaveComputation(prm);

            gvComputational.EditIndex = -1;
            BindComputationalGrid(false);
        }

        protected void btnAddRow_Click(object sender, EventArgs e)
        {
            BindComputationalGrid(true); // + button
        }

        protected void btnSaveComp_Click(object sender, EventArgs e)
        {
            GridViewRow row = gvComputational.Rows[0];

            SqlParameter[] prm =
            {
                new SqlParameter("@Inst_Code", InstCode),
                new SqlParameter("@Students_PC", GetInt(row,"txtStudentsPC")),
                new SqlParameter("@Library_PC", GetInt(row,"txtLibraryPC")),
                new SqlParameter("@Admin_PC", GetInt(row,"txtAdminPC")),
                new SqlParameter("@Faculty_PC", GetInt(row,"txtFacultyPC")),
                new SqlParameter("@LanguageLab_PC", GetInt(row,"txtLanguageLabPC")),
                new SqlParameter("@Internet_Bandwidth", GetInt(row,"txtBandwidth")),
                new SqlParameter("@Legal_App_Software", GetInt(row,"txtLegalApp")),
                new SqlParameter("@Legal_System_Software", GetInt(row,"txtLegalSystem")),
                new SqlParameter("@Open_Source_Software", GetInt(row,"txtOpenSource")), 
                new SqlParameter("@Proprietary_Software", GetInt(row,"txtProprietary")),
                new SqlParameter("@Printers_For_Students", GetInt(row,"txtPrinters")),
                new SqlParameter("@A1_Color_Printers", GetInt(row,"txtA1Printers"))
            };

            Computation_SolarDao.SaveComputation(prm);

            BindComputationalGrid(false);
        }

        private int GetInt(GridViewRow row, string controlId)
        {
            TextBox txt = row.FindControl(controlId) as TextBox;
            return txt != null && int.TryParse(txt.Text, out int v) ? v : 0;
        }

        /* =======================
           SOLAR SECTION
           ======================= */

        protected void btnSaveSolar_Click(object sender, EventArgs e)
        {
            SqlParameter[] prm =
            {
        new SqlParameter("@Inst_Code", InstCode),
        new SqlParameter("@Total_Land_Sqm", ToDecimal(txtTotalLand.Text)),
        new SqlParameter("@RoofTop_Buildings", ToInt(txtRoofBuildings.Text)),
        new SqlParameter("@Land_For_Solar_Sqm", ToDecimal(txtLandForSolar.Text)),
        new SqlParameter("@RoofTop_Area_Sqm", ToDecimal(txtRoofArea.Text)),
        new SqlParameter("@Annual_Consumption_Units", ToInt(txtAnnualUnits.Text)),
        new SqlParameter("@Avg_Rate_Per_Unit", ToDecimal(txtAvgRate.Text)),
        new SqlParameter("@Renewable_Type", chkSolar.Checked ? "Solar" : "None")
    };

            Computation_SolarDao.SaveSolar(prm);

            ScriptManager.RegisterStartupScript(this, GetType(),
                "msg", "alert('Solar data saved successfully');", true);
        }


        protected void btnValidateSolar_Click(object sender, EventArgs e)
        {
            decimal land = ToDecimal(txtLandForSolar.Text);
            decimal roof = ToDecimal(txtRoofArea.Text);

            if (land <= 0 && roof <= 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
                    "msg", "alert('Solar land or rooftop area must be greater than zero');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
                    "msg", "alert('Solar data validated successfully');", true);
            }
        }

       

        private decimal ToDecimal(string val)
        {
            return decimal.TryParse(val, out decimal v) ? v : 0;
        }
    }
}
