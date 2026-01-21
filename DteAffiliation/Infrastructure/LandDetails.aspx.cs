using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DteAffiliation.Helper;
namespace DteAffiliation.Infrastructure
{
    public partial class LandDetails : System.Web.UI.Page
    {
            protected void Page_Load(object sender, EventArgs e)
            {
                if (!IsPostBack)
                {
                    LoadLandDetails();
                    LoadLandRegistrationGrid();
                }
            }

            private int InstCode =>
                Convert.ToInt32(Session["CollegeCode"]);   // must be set at login

            private void LoadLandDetails()
            {
                DataRow dr = InfrastructureDao.GetLandDetailsByInst(InstCode);
                if (dr == null) return;

                txtLocation.Text = dr["Location"].ToString();
                ddlHilly.SelectedValue = dr["Is_Hilly"].ToString();
                txtTotalArea.Text = dr["Total_Area_Acres"].ToString();
                txtFSI.Text = dr["FSI"].ToString();
                txtPieces.Text = dr["No_Of_Pieces"].ToString();
                txtArea1.Text = dr["Piece_Area1"].ToString();
                txtArea2.Text = dr["Piece_Area2"].ToString();
                txtArea3.Text = dr["Piece_Area3"].ToString();
                txtRegisteredWith.Text = dr["Registered_With"].ToString();
                txtRegDate.Text = Convert.ToDateTime(dr["Reg_Date"]).ToString("yyyy-MM-dd");
                txtIssuedBy.Text = dr["LUC_Issued_By"].ToString();
                txtIssuedDate.Text = Convert.ToDateTime(dr["LUC_Issued_Date"]).ToString("yyyy-MM-dd");
                ddlMortgage.SelectedValue = dr["Is_Mortgaged"].ToString();
                txtMortgagePurpose.Text = dr["Mortgage_Purpose"].ToString();
                txtBuiltUp.Text = dr["Builtup_Area_Sqm"].ToString();
                txtDistance.Text = dr["Max_Distance_Km"].ToString();
                txtEarmarked.Text = dr["Earmarked_Area"].ToString();

                txtLatDeg.Text = dr["Lat_Deg"].ToString();
                txtLatMin.Text = dr["Lat_Min"].ToString();
                txtLatSec.Text = dr["Lat_Sec"].ToString();
                txtLonDeg.Text = dr["Lon_Deg"].ToString();
                txtLonMin.Text = dr["Lon_Min"].ToString();
                txtLonSec.Text = dr["Lon_Sec"].ToString();

                ddlHT.SelectedValue = dr["HT_Line"].ToString();
                ddlRRR.SelectedValue = dr["RRR_Passing"].ToString();
                txtOwnership.Text = dr["Ownership"].ToString();
                ddlAdditionalLand.SelectedValue = dr["Additional_Land"].ToString();
                txtTotalAfterMerger.Text = dr["Total_Land_After_Merger"].ToString();
                ddlOffCampus.SelectedValue = dr["Off_Campus"].ToString();
            }

            protected void btnSave_Click(object sender, EventArgs e)
            {
            bool success=InfrastructureDao.SaveLandDetails(
                    InstCode,
                    txtLocation.Text,
                    ddlHilly.SelectedValue,
                    txtTotalArea.Text,
                    txtFSI.Text,
                    txtPieces.Text,
                    txtArea1.Text,
                    txtArea2.Text,
                    txtArea3.Text,
                    txtRegisteredWith.Text,
                    txtRegDate.Text,
                    txtIssuedBy.Text,
                    txtIssuedDate.Text,
                    ddlMortgage.SelectedValue,
                    txtMortgagePurpose.Text,
                    txtBuiltUp.Text,
                    txtDistance.Text,
                    txtEarmarked.Text,
                    txtLatDeg.Text,
                    txtLatMin.Text,
                    txtLatSec.Text,
                    txtLonDeg.Text,
                    txtLonMin.Text,
                    txtLonSec.Text,
                    ddlHT.SelectedValue,
                    ddlRRR.SelectedValue,
                    txtOwnership.Text,
                    ddlAdditionalLand.SelectedValue,
                    txtTotalAfterMerger.Text,
                    ddlOffCampus.SelectedValue,
                    Session["Username"].ToString()
                );
            if (success)
            {
                lblMessage.Text = "✅ Land details saved successfully";
                lblMessage.CssClass = "alert alert-success";
            }
            else
            {
                lblMessage.Text = "⚠️ No changes were made";
                lblMessage.CssClass = "alert alert-warning";
            }
            LoadLandDetails();
            }

            private void LoadLandRegistrationGrid()
            {
            GridView1.DataSource =
                    InfrastructureDao.GetLandRegistrationDetails(InstCode);
            GridView1.DataBind();
            }

        //add rows
        protected void btnAddRow_Click(object sender, EventArgs e)
        {
            DataTable dt = InfrastructureDao.GetLandRegistration(InstCode);
            

            DataRow dr = dt.NewRow();
            dr["Land_Reg_ID"] = 0; // NEW
            dt.Rows.Add(dr);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        //delete rows
        protected void btnDeleteRow_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in GridView1.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkSelect");

                if (chk != null && chk.Checked)
                {
                    int landRegId = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Value);

                    InfrastructureDao.DeleteLandRegistration(
                        landRegId,
                        Session["Username"].ToString()
                    );
                }
            }

            LoadLandRegistrationGrid();
        }
        //update 
        protected void btnSaveGrid_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in GridView1.Rows)
            {
                int landRegId = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Value);

                InfrastructureDao.UpsertLandRegistration(
                    landRegId,
                   InstCode,
                    ((TextBox)row.FindControl("txtRegNo")).Text,
                    DateTime.Parse(((TextBox)row.FindControl("txtRegDate")).Text),
                    decimal.Parse(((TextBox)row.FindControl("txtArea")).Text),
                    ((TextBox)row.FindControl("txtKhasra")).Text,
                    ((TextBox)row.FindControl("txtPlot")).Text,
                    ((TextBox)row.FindControl("txtLoc")).Text,
                    ((TextBox)row.FindControl("txtRegName")).Text,
                    ((TextBox)row.FindControl("txtOwnership")).Text,
                    ((TextBox)row.FindControl("txtLandUse")).Text,
                    Session["Username"].ToString()
                );
            }

            LoadLandRegistrationGrid();
        }




    }
}
