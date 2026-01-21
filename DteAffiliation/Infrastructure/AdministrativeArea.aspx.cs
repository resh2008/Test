using DteAffiliation.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DteAffiliation.Infrastructure
{
    public partial class AdministrativeArea : System.Web.UI.Page
    {
        int InstCode
        {
            get { return Convert.ToInt32(Session["CollegeCode"]); }
        }
        
protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
                BindAmenitiesGrid();
            }
        }

        void BindGrid()
        {
            gvAdminArea.DataSource =
                AdminAreaDao.GetAdministrativeAreas(InstCode);
            gvAdminArea.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            DataTable dt = AdminAreaDao.GetAdministrativeAreas(InstCode);
            dt.Rows.Add(dt.NewRow());
            gvAdminArea.DataSource = dt;
            gvAdminArea.DataBind();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvAdminArea.Rows)
            {
                // ✅ Safe DataKey read
                int id = 0;
                if (gvAdminArea.DataKeys[row.RowIndex] != null &&
                    gvAdminArea.DataKeys[row.RowIndex].Value != DBNull.Value)
                {
                    id = Convert.ToInt32(gvAdminArea.DataKeys[row.RowIndex].Value);
                }

                // ✅ Safe Area read
                TextBox txtArea = (TextBox)row.FindControl("txtArea");
                decimal areaSqm = string.IsNullOrWhiteSpace(txtArea.Text)
                    ? 0
                    : Convert.ToDecimal(txtArea.Text);

                // ✅ Room Type
                DropDownList ddlRoomType = (DropDownList)row.FindControl("ddlRoomType");
                int roomTypeRid = ddlRoomType.SelectedValue == ""
                    ? 0
                    : Convert.ToInt32(ddlRoomType.SelectedValue);

                AdminAreaDao.SaveAdministrativeArea(
                    id,
                    InstCode,
                    ((TextBox)row.FindControl("txtRoomId")).Text,
                    roomTypeRid,
                    areaSqm,
                    ((TextBox)row.FindControl("txtBuilding")).Text,
                    ((TextBox)row.FindControl("txtBuildingNo")).Text,
                    ((DropDownList)row.FindControl("ddlFloor")).SelectedValue,
                    ((DropDownList)row.FindControl("ddlWall")).SelectedValue,
                    ((DropDownList)row.FindControl("ddlElec")).SelectedValue,
                    ((DropDownList)row.FindControl("ddlFurn")).SelectedValue
                );
            }

            BindGrid();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvAdminArea.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkSelect");
                if (chk.Checked)
                {
                    int id = Convert.ToInt32(gvAdminArea.DataKeys[row.RowIndex].Value);
                    AdminAreaDao.SoftDeleteAdministrativeArea(id, InstCode);
                }
            }
            BindGrid();
        }

        protected void gvAdminArea_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddl = (DropDownList)e.Row.FindControl("ddlRoomType");
                ddl.DataSource = AdminAreaDao.GetRoomTypes();
                ddl.DataTextField = "RoomName";
                ddl.DataValueField = "Rid";
                ddl.DataBind();

                DataRowView drv = (DataRowView)e.Row.DataItem;
                ddl.SelectedValue = drv["RoomType_Rid"].ToString();

                if (drv["Deficiency"].ToString() == "Yes")
                    e.Row.CssClass = "def-yes";
            }
        }
        ///amenities area
        ///
        void BindAmenitiesGrid()
        {
            gvAmenitiesArea.DataSource =
                AdminAreaDao.GetAmenitiesAreas(InstCode);
            gvAmenitiesArea.DataBind();
        }
        protected void btnAmenAdd_Click(object sender, EventArgs e)
        {
            DataTable dt = AdminAreaDao.GetAmenitiesAreas(InstCode);
            dt.Rows.Add(dt.NewRow());
            gvAmenitiesArea.DataSource = dt;
            gvAmenitiesArea.DataBind();
        }

        protected void btnAmenRefresh_Click(object sender, EventArgs e)
        {
            BindAmenitiesGrid();
        }


        protected void btnAmenSave_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvAmenitiesArea.Rows)
            {
                int id = 0;
                if (gvAmenitiesArea.DataKeys[row.RowIndex] != null &&
                    gvAmenitiesArea.DataKeys[row.RowIndex].Value != DBNull.Value)
                {
                    id = Convert.ToInt32(gvAmenitiesArea.DataKeys[row.RowIndex].Value);
                }

                decimal areaSqm = 0;
                TextBox txtArea = (TextBox)row.FindControl("txtArea");
                if (!string.IsNullOrWhiteSpace(txtArea.Text))
                    areaSqm = Convert.ToDecimal(txtArea.Text);

                int roomTypeRid = Convert.ToInt32(
                    ((DropDownList)row.FindControl("ddlRoomType")).SelectedValue
                );

                AdminAreaDao.SaveAmenitiesArea(
                    id,
                    InstCode,
                    ((TextBox)row.FindControl("txtRoomId")).Text,
                    roomTypeRid,
                    areaSqm,
                    ((TextBox)row.FindControl("txtBuilding")).Text,
                    ((TextBox)row.FindControl("txtBuildingNo")).Text,
                    ((DropDownList)row.FindControl("ddlFloor")).SelectedValue,
                    ((DropDownList)row.FindControl("ddlWall")).SelectedValue,
                    ((DropDownList)row.FindControl("ddlElec")).SelectedValue,
                    ((DropDownList)row.FindControl("ddlFurn")).SelectedValue,
                    ((DropDownList)row.FindControl("ddlAC")).SelectedValue
                );
            }

            BindAmenitiesGrid();
        }

        protected void btnAmenDelete_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvAmenitiesArea.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkSelectAmen");
                if (chk.Checked)
                {
                    int id = Convert.ToInt32(
                        gvAmenitiesArea.DataKeys[row.RowIndex].Value
                    );

                    AdminAreaDao.SoftDeleteAmenitiesArea(id, InstCode);
                }
            }

            BindAmenitiesGrid();
        }
        protected void gvAmenitiesArea_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = (DataRowView)e.Row.DataItem;

                // Room Type dropdown
                DropDownList ddlRoomType = (DropDownList)e.Row.FindControl("ddlRoomType");
                ddlRoomType.DataSource = AdminAreaDao.GetRoomTypes();
                ddlRoomType.DataTextField = "RoomName";
                ddlRoomType.DataValueField = "Rid";
                ddlRoomType.DataBind();

                // 🔥 IMPORTANT FIX
                ddlRoomType.SelectedValue = drv["RoomType_Rid"].ToString();

                ((DropDownList)e.Row.FindControl("ddlFloor"))
                    .SelectedValue = drv["Flooring_Status"].ToString();

                ((DropDownList)e.Row.FindControl("ddlWall"))
                    .SelectedValue = drv["Wall_Paint_Status"].ToString();

                ((DropDownList)e.Row.FindControl("ddlElec"))
                    .SelectedValue = drv["Electrical_Status"].ToString();

                ((DropDownList)e.Row.FindControl("ddlFurn"))
                    .SelectedValue = drv["Furniture_Status"].ToString();

                ((DropDownList)e.Row.FindControl("ddlAC"))
                    .SelectedValue = drv["AirConditioning_Status"].ToString();
            }
        }



    }
}