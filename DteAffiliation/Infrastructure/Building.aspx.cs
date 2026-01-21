using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using DteAffiliation.Helper;


namespace DteAffiliation.Infrastructure
{
    public partial class Building : System.Web.UI.Page
    {




        protected int BuildingID
        {
            get { return ViewState["BuildingID"] == null ? 0 : (int)ViewState["BuildingID"]; }
            set { ViewState["BuildingID"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBuildingDetails();
            }
        }

        #region BUILDING MASTER

        private void LoadBuildingDetails()
        {
            int instCode = Convert.ToInt32(Session["Inst_Code"]);

            DataTable dt = BuildingDao.GetBuildingDetails(instCode);

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];

                BuildingID = Convert.ToInt32(r["Building_ID"]);

                txtStatus.Text = r["Building_Status"].ToString();
                txtBuiltupReady.Text = r["Total_Builtup_Ready"].ToString();
                txtAmenities.Text = r["Total_Carpet_Amenities"].ToString();
                txtInstructional.Text = r["Total_Carpet_Instructional"].ToString();
                txtAdministrative.Text = r["Total_Carpet_Administrative"].ToString();
                txtCirculation.Text = r["Access_Circulation_Area"].ToString();
                txtPlanned.Text = r["Total_Builtup_Planned"].ToString();
                ddlLease.SelectedValue = r["Is_Private_Lease"].ToString();
                ddlNBC.SelectedValue = r["NBC_Norms"].ToString();
                txtActivities.Text = r["Other_Activities"].ToString();

                LoadMoreInfoGrid();
            }
        }

        protected void btnSaveBuilding_Click(object sender, EventArgs e)
        {
            BuildingBean b = new BuildingBean
            {
                InstCode = Convert.ToInt32(Session["Inst_Code"]),
                Status = txtStatus.Text.Trim(),
                BuiltupReady = Convert.ToDecimal(txtBuiltupReady.Text),
                Amenities = Convert.ToDecimal(txtAmenities.Text),
                Instructional = Convert.ToDecimal(txtInstructional.Text),
                Administrative = Convert.ToDecimal(txtAdministrative.Text),
                Circulation = Convert.ToDecimal(txtCirculation.Text),
                Planned = Convert.ToDecimal(txtPlanned.Text),
                PrivateLease = ddlLease.SelectedValue,
                NBC = ddlNBC.SelectedValue,
                Activities = txtActivities.Text.Trim()
            };

            BuildingDao.SaveBuildingDetails(b);
            LoadBuildingDetails();
        }

        #endregion

        #region MORE INFO GRID
        private static decimal ToDecimal(string value)
        {
            return decimal.TryParse(value, out var d) ? d : 0;
        }

        private static DateTime? ToDate(string value)
        {
            return DateTime.TryParse(value, out var d) ? d : (DateTime?)null;
        }

        private void LoadMoreInfoGrid()
        {
            gvMoreInfo.DataSource = BuildingDao.GetBuildingMoreInfo(BuildingID);
            gvMoreInfo.DataBind();
        }

        protected void btnAddRow_Click(object sender, EventArgs e)
        {
            DataTable dt = BuildingDao.GetBuildingMoreInfo(BuildingID);
            dt.Rows.Add(dt.NewRow());

            gvMoreInfo.EditIndex = dt.Rows.Count - 1;
            gvMoreInfo.DataSource = dt;
            gvMoreInfo.DataBind();
        }

        protected void gvMoreInfo_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvMoreInfo.EditIndex = e.NewEditIndex;
            LoadMoreInfoGrid();
        }

        protected void gvMoreInfo_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvMoreInfo.EditIndex = -1;
            LoadMoreInfoGrid();
        }

        
            protected void gvMoreInfo_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvMoreInfo.Rows[e.RowIndex];

            object key = gvMoreInfo.DataKeys[e.RowIndex].Value;

            int? infoId = (key == null || key == DBNull.Value)
                            ? (int?)null
                            : Convert.ToInt32(key);

            DateTime? approvalDate =
                ToDate(((TextBox)row.FindControl("txtDate")).Text);

            SqlParameter[] p =
            {
        new SqlParameter("@Info_ID",
    infoId == null ? (object)DBNull.Value : infoId),
        new SqlParameter("@Building_ID", BuildingID),

        new SqlParameter("@Carpet_Amenities",
            ToDecimal(((TextBox)row.FindControl("txtCarpet")).Text)),

        new SqlParameter("@Area_Approved",
            ToDecimal(((TextBox)row.FindControl("txtApproved")).Text)),

        new SqlParameter("@Area_Constructed",
            ToDecimal(((TextBox)row.FindControl("txtConstructed")).Text)),

        new SqlParameter("@Activities_Conducted",
            ((TextBox)row.FindControl("txtActivities")).Text ?? ""),

        new SqlParameter("@Non_AICTE_Courses",
            ((TextBox)row.FindControl("txtNonAICTE")).Text ?? ""),

        new SqlParameter("@Plan_Approving_Authority",
            ((TextBox)row.FindControl("txtAuthority")).Text ?? ""),

       new SqlParameter("@Plan_Approval_Date",
    approvalDate == null ? (object)DBNull.Value : approvalDate)
    };

            BuildingDao.SaveBuildingMoreInfo(p);

            gvMoreInfo.EditIndex = -1;
            LoadMoreInfoGrid();
        }

        protected void gvMoreInfo_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int infoId = Convert.ToInt32(gvMoreInfo.DataKeys[e.RowIndex].Value);
            BuildingDao.SoftDeleteMoreInfo(infoId);
            LoadMoreInfoGrid();
        }

        #endregion
    }
}