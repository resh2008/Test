using DteAffiliation.Helper;
using System;
using System.Data;
using System.Data.SqlTypes;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DteAffiliation.Infrastructure
{
    public partial class Circulation_InstructionArea : System.Web.UI.Page
    {
        int InstCode
        {
            get { return Convert.ToInt32(Session["CollegeCode"]); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCirculationGrid();
                BindInstructionalGrid();
            }
        }

        #region ================== BIND ==================

        void BindCirculationGrid()
        {
            gvCirculationArea.DataSource =
                CirculationInstructionalAreaDao.GetCirculationAreas(InstCode);
            gvCirculationArea.DataBind();
        }

        void BindInstructionalGrid()
        {
            gvInstructionalArea.DataSource =
                CirculationInstructionalAreaDao.GetInstructionalAreas(InstCode);
            gvInstructionalArea.DataBind();
        }

        #endregion

        #region ================== ADD ==================

        protected void btnAddCirculation_Click(object sender, EventArgs e)
        {
            DataTable dt =
                CirculationInstructionalAreaDao.GetCirculationAreas(InstCode);
            dt.Rows.Add(dt.NewRow());
            gvCirculationArea.DataSource = dt;
            gvCirculationArea.DataBind();
        }

        protected void btnInsAdd_Click(object sender, EventArgs e)
        {
            DataTable dt =
                CirculationInstructionalAreaDao.GetInstructionalAreas(InstCode);
            dt.Rows.Add(dt.NewRow());
            gvInstructionalArea.DataSource = dt;
            gvInstructionalArea.DataBind();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindCirculationGrid();
           // BindInstructionalGrid();
        }


        protected void btnInsRefresh_Click(object sender, EventArgs e)
        {
          //  BindCirculationGrid();
            BindInstructionalGrid();
        }

        #endregion

        #region ================== SAVE ==================

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveCirculation();
           // SaveInstructional();

            BindCirculationGrid();
         //   BindInstructionalGrid();
        }
        protected void btnInsSave_Click(object sender, EventArgs e)
        {
            //SaveCirculation();
            SaveInstructional();

          //  BindCirculationGrid();
            BindInstructionalGrid();
        }


        protected void gvCirculationArea_RowDataBound(
    object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            DropDownList ddl =
                (DropDownList)e.Row.FindControl("ddlAreaType");

            if (ddl == null)
                return;

            // Set selected value from DB
            DataRowView drv = (DataRowView)e.Row.DataItem;

            if (drv["Area_Type"] != DBNull.Value)
            {
                string selectedValue = drv["Area_Type"].ToString();

                if (ddl.Items.FindByText(selectedValue) != null)
                {
                    ddl.ClearSelection();
                    ddl.Items.FindByText(selectedValue).Selected = true;
                }
            }
        }

        void SaveCirculation()
        {
            foreach (GridViewRow row in gvCirculationArea.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                int id = 0;
                if (gvCirculationArea.DataKeys[row.RowIndex]?.Value != DBNull.Value)
                {
                    id = Convert.ToInt32(gvCirculationArea.DataKeys[row.RowIndex].Value);
                }

                // ===== Area Type =====
                DropDownList ddlAreaType =
                    row.FindControl("ddlAreaType") as DropDownList;

                if (ddlAreaType == null)
                    continue;

                // ===== Avg Carpet Area =====
                decimal? avgArea = null;
                TextBox txtArea =
                    row.FindControl("txtArea") as TextBox;

                if (txtArea != null && !string.IsNullOrWhiteSpace(txtArea.Text))
                    avgArea = Convert.ToDecimal(txtArea.Text);

                // ===== Other fields =====
                TextBox txtBuilding =
                    row.FindControl("txtBuilding") as TextBox;

                TextBox txtBuildingNo =
                    row.FindControl("txtBuildingNo") as TextBox;

                DropDownList ddlFloor =
                    row.FindControl("ddlFloor") as DropDownList;

                DropDownList ddlWall =
                    row.FindControl("ddlWall") as DropDownList;

                DropDownList ddlElec =
                    row.FindControl("ddlElec") as DropDownList;

                CirculationInstructionalAreaDao.SaveCirculationArea(
                    id,
                    InstCode,
                    ddlAreaType.SelectedValue,
                    avgArea,
                    ddlFloor?.SelectedValue,
                    ddlWall?.SelectedValue,
                    ddlElec?.SelectedValue,
                    txtBuilding?.Text,
                    txtBuildingNo?.Text
                );
            }
        }

        void SaveInstructional()
        {
            foreach (GridViewRow row in gvInstructionalArea.Rows)
            {
                int id = 0;
                if (gvInstructionalArea.DataKeys[row.RowIndex] != null &&
                    gvInstructionalArea.DataKeys[row.RowIndex].Value != DBNull.Value)
                {
                    id = Convert.ToInt32(
                        gvInstructionalArea.DataKeys[row.RowIndex].Value);
                }

                decimal area = 0;
                TextBox txtArea = (TextBox)row.FindControl("txtArea");
                if (!string.IsNullOrWhiteSpace(txtArea.Text))
                    area = Convert.ToDecimal(txtArea.Text);
                int rid = Convert.ToInt32(
    ((DropDownList)row.FindControl("ddlRoomType")).SelectedValue
);


                CirculationInstructionalAreaDao.SaveInstructionalArea(
                     id,
                    InstCode,
                    ((DropDownList)row.FindControl("ddlRoomType")).SelectedValue,
                    ((TextBox)row.FindControl("txtRoomId")).Text,
                    area,
                    ((TextBox)row.FindControl("txtBuildingName")).Text,
                    ((TextBox)row.FindControl("txtBuildingNo")).Text,
                    ((DropDownList)row.FindControl("ddlFlooring")).SelectedValue,
                    ((DropDownList)row.FindControl("ddlPainting")).SelectedValue,
                    ((DropDownList)row.FindControl("ddlElectrification")).SelectedValue
                );
            }
        }

        #endregion

        #region ================== DELETE (SOFT) ==================

        protected void btnCirDelete_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvCirculationArea.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkSelect");
                if (!chk.Checked) continue;

                int id = Convert.ToInt32(
                    gvCirculationArea.DataKeys[row.RowIndex].Value);

                CirculationInstructionalAreaDao.DeleteCirculationArea(id);
            }
            BindCirculationGrid();
        }

        protected void btnInsDelete_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvInstructionalArea.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkselect2");
                if (!chk.Checked) continue;

                int id = Convert.ToInt32(
                    gvInstructionalArea.DataKeys[row.RowIndex].Value);

                CirculationInstructionalAreaDao.DeleteInstructionalArea(id);
            }
            BindInstructionalGrid();
        }

        #endregion

        #region ================== ROW DATABOUND ==================

      /*  protected void gvInstructionalArea_RowDataBound(
     object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            DropDownList ddlRoom =
                (DropDownList)e.Row.FindControl("ddlRoomType");

            if (ddlRoom == null) return;

            // Bind dropdown only once per row
            ddlRoom.DataSource =
                CirculationInstructionalAreaDao.GetRoomTypes(); // Tb_InstructionalArea_Norms
            ddlRoom.DataTextField = "Room_Type";
            ddlRoom.DataValueField = "Rid";
            ddlRoom.DataBind();

            // Set selected value from Grid data
            DataRowView drv = (DataRowView)e.Row.DataItem;

            if (drv["Room_Type"] != DBNull.Value)
            {
                string selectedRid = drv["Room_Type"].ToString();

                if (ddlRoom.Items.FindByValue(selectedRid) != null)
                {
                    ddlRoom.SelectedValue = selectedRid;
                }
            }
        }
      */
        protected void gvInstructionalArea_RowDataBound(
    object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            DropDownList ddlRoom =
                (DropDownList)e.Row.FindControl("ddlRoomType");

            if (ddlRoom == null) return;

            ddlRoom.DataSource =
                CirculationInstructionalAreaDao.GetRoomTypes();
            ddlRoom.DataTextField = "Room_Type";
            ddlRoom.DataValueField = "Rid";
            ddlRoom.DataBind();

            DataRowView drv = (DataRowView)e.Row.DataItem;

            if (drv["Rid"] != DBNull.Value)
            {
                ddlRoom.SelectedValue = drv["Rid"].ToString();
            }
        }


        #endregion
    }
}
