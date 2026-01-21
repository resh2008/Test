using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;
using DteAffiliation.Helper;

namespace DteAffiliation.Administration
{
    public partial class LibDetails : System.Web.UI.Page
    {
        private readonly LibBookDao _dao = new LibBookDao();
        protected void Page_Load(object sender, EventArgs e)
        {
            


          

          
                if (!IsPostBack)
                {
                    

                    // populate courses dropdown from available programmes for this college
                  //  BindProgrammes();

                    // if academic year present in session, select it and bind grid
                   
                }
            }

/*

        private void BindProgrammes()
        {
            ddlCrs.Items.Clear();
            ddlCrs.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Programme --", ""));

            if (Session["Inst_Code"] == null)
                return;

            int instCode = Convert.ToInt32(Session["Inst_Code"]);

            LibBookDao dao = new LibBookDao();
            DataTable dt = dao.GetProgrammesByInstitution(instCode);

            ddlCrs.DataSource = dt;
            ddlCrs.DataTextField = "Program_Name";
            ddlCrs.DataValueField = "Program_Code";
            ddlCrs.DataBind();
        }


        */

        protected void ddlCrs_SelectedIndexChanged(object sender, EventArgs e)
        {
           // if (string.IsNullOrEmpty(ddlCrs.SelectedValue)) return;

            string college = Session["CollegeCode"].ToString();
            int academicYearId = Convert.ToInt32(Session["AcademicYearID"]);

            var dt = _dao.GetLibraryBookByProgramme(college, academicYearId);

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                txtgencnt.Text = r["General"].ToString();
                txtwbcnt.Text = r["WB"].ToString();
                txtscstcnt.Text = r["SCST"].ToString();
                txtoth.Text = r["OTH"].ToString();
                txtvolcnt.Text = r["VOL"].ToString();
                txttltcnt.Text = r["TITLE"].ToString();
                txteVolCnt.Text = r["V_COL"].ToString();
                txteTitleCnt.Text = r["E_TITLE"].ToString();
            }
            else
            {
                btnReset_Click(null, null);
            }
        }

        private void BindGrid()
        {
            string college = Session["CollegeCode"].ToString();
            int academicYearId = Convert.ToInt32(Session["AcademicYearID"]);

            var dt = _dao.GetLibraryBooks(college, academicYearId);
            gvData.DataSource = dt;
            gvData.DataBind();
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            string college = Session["CollegeCode"].ToString();
            int academicYearId = Convert.ToInt32(Session["AcademicYearID"]);
            string prog = null;

          

            int TryInt(string s) => int.TryParse(s, out int v) ? v : 0;

            int rows = _dao.SaveLibraryBook(
                college,
                academicYearId,
                prog,
                TryInt(txtgencnt.Text),
                TryInt(txtwbcnt.Text),
                TryInt(txtscstcnt.Text),
                TryInt(txtoth.Text),
                TryInt(txtvolcnt.Text),
                TryInt(txttltcnt.Text),
                TryInt(txteVolCnt.Text),
                TryInt(txteTitleCnt.Text),
                User.Identity?.Name ?? "system"
            );

            if (rows > 0)
            {
                BindGrid();
                ScriptManager.RegisterClientScriptBlock(this, GetType(),
                    "alert", "alert('RECORDS UPDATED SUCCESSFULLY.');", true);
            }
        }


        protected void btnReset_Click(object sender, EventArgs e)
            {
                txtgencnt.Text = txtwbcnt.Text = txtscstcnt.Text = txtoth.Text = txtvolcnt.Text = txttltcnt.Text = txteVolCnt.Text = txteTitleCnt.Text = "";
                //ddlCrs.SelectedValue = "";
            }

            // PDF Export (iTextSharp)
            protected void btnExportPdf_Click(object sender, EventArgs e)
            {
                var dt = _dao.GetLibraryBooks(Session["CollegeCode"]?.ToString(), Convert.ToInt32(Session["AcademicYearID"]));
                if (dt == null || dt.Rows.Count == 0)
                {
                    ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert('No data to export.');", true);
                    return;
                }
                using (var ms = new MemoryStream())
                {
                    Document doc = new Document(PageSize.A4.Rotate(), 10f, 10f, 20f, 20f);
                    PdfWriter.GetInstance(doc, ms);
                    doc.Open();

                    doc.Add(new Paragraph("Programme Wise Library Book Report"));
                    doc.Add(new Paragraph($"College: {Session["CollegeCode"]}    Academic Year: {Convert.ToInt32(Session["AcademicYearID"])}"));
                    doc.Add(new Paragraph(" "));

                    PdfPTable table = new PdfPTable(dt.Columns.Count);
                    table.WidthPercentage = 100;
                    // headers
                    foreach (DataColumn col in dt.Columns)
                        table.AddCell(new PdfPCell(new Phrase(col.ColumnName)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                    // rows
                    foreach (DataRow row in dt.Rows)
                        foreach (var cell in row.ItemArray)
                            table.AddCell(new PdfPCell(new Phrase(cell?.ToString() ?? "")));

                    doc.Add(table);
                    doc.Close();

                    byte[] bytes = ms.ToArray();
                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-disposition", $"attachment;filename=LibBook_{Session["CollegeCode"]}_{Session["currentAcaYear"]}.pdf");
                    Response.OutputStream.Write(bytes, 0, bytes.Length);
                    Response.Flush();
                    Response.End();
                }
            }

            // Excel Export (ClosedXML)
            protected void btnExportExcel_Click(object sender, EventArgs e)
            {
                var dt = _dao.GetLibraryBooks(Session["CollegeCode"]?.ToString(), Convert.ToInt32(Session["AcademicYearID"]));
                if (dt == null || dt.Rows.Count == 0)
                {
                    ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert('No data to export.');", true);
                    return;
                }

                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("LibBooks");
                    ws.Cell(1, 1).InsertData(dt.AsEnumerable());
                    ws.Columns().AdjustToContents();

                    using (var ms = new MemoryStream())
                    {
                        wb.SaveAs(ms);
                        byte[] bytes = ms.ToArray();
                        Response.Clear();
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("Content-disposition", $"attachment;filename=LibBook_{Session["CollegeCode"]}_{Session["currentAcaYear"]}.xlsx");
                        Response.OutputStream.Write(bytes, 0, bytes.Length);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }
    }
