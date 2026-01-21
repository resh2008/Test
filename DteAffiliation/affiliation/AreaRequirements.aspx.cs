using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using DteAffiliation.Helper;

namespace DteAffiliation.affiliation
{
    public partial class AreaRequirements : System.Web.UI.Page
    {
      
      
            LabAreaDao dao = new LabAreaDao();

            protected void Page_Load(object sender, EventArgs e)
            {
                if (!IsPostBack)
                    LoadGrid();
            }

            private void LoadGrid()
            {
                if (Session["CollegeCode"] == null)
                {
                    Response.Redirect("~/Login.aspx");
                    return;
                }

                string clg = Session["CollegeCode"].ToString();
                gvLab.DataSource = dao.GetLabAreas(clg);
                gvLab.DataBind();
            }

            protected void btnSave_Click(object sender, EventArgs e)
            {
                if (txtDept.Text.Trim() == "" ||
                    txtRoom.Text.Trim() == "" ||
                    txtArea.Text.Trim() == "")
                {
                    ShowAlert("Please fill all mandatory fields");
                    return;
                }

                string dept = txtDept.Text.Trim();
                string room = txtRoom.Text.Trim();
                decimal area = Convert.ToDecimal(txtArea.Text.Trim());
                string status = ddlStatus.SelectedValue;

                string clg = Session["CollegeCode"].ToString();
                string user = Session["UserName"]?.ToString() ?? "system";

                dao.InsertLabArea(dept, room, area, status, clg, user);

                ShowAlert("Area added successfully!");
                ClearFields();
                LoadGrid();
            }

            private void ClearFields()
            {
                txtDept.Text = "";
                txtRoom.Text = "";
                txtArea.Text = "";
                ddlStatus.SelectedIndex = 0;
            }

            protected void gvLab_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
            {
                if (e.CommandName == "del")
                {
                    int id = Convert.ToInt32(e.CommandArgument);
                    dao.DeleteLabArea(id);
                    ShowAlert("Record deleted.");
                    LoadGrid();
                }
            }

            private void ShowAlert(string msg)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    $"alert('{msg}');", true);
            }
        }
    }
