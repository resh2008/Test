using DteAffiliation.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DteAffiliation.Employee
{
    public partial class SFR : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                LoadSFRGrid();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSFRGrid();
        }

        protected void gvSFR_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvSFR.EditIndex = e.NewEditIndex;
            LoadSFRGrid();
        }

        protected void gvSFR_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvSFR.EditIndex = -1;
            LoadSFRGrid();
        }

        protected void gvSFR_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string programCode = gvSFR.DataKeys[e.RowIndex].Value.ToString();

            TextBox txtActual = (TextBox)gvSFR.Rows[e.RowIndex]
                .FindControl("txtActualFaculty");

            int actualFaculty = Convert.ToInt32(txtActual.Text);

            EmployeeDao dao = new EmployeeDao();
            dao.SaveActualFacultyOverride(
                Session["CollegeCode"].ToString(),
                programCode,
                actualFaculty,
                Session["UserName"].ToString()
            );

            gvSFR.EditIndex = -1;
            LoadSFRGrid();
        }





        private void LoadSFRGrid()
        {
            if (Session["CollegeCode"] == null)
            {
                // Session expired or unauthorized access
                Response.Redirect("~/Login.aspx");   // or error page
                return;
            }

            EmployeeDao dao = new EmployeeDao();

            DataTable dt = dao.GetProgramFacultySFR(
                Session["CollegeCode"].ToString()
            );

            gvSFR.DataSource = dt;
            gvSFR.DataBind();
        }


    }
}
