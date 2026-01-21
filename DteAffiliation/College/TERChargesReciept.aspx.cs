using DteAffiliation.Helper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DteAffiliation.College
{
    public partial class TERChargesReciept : System.Web.UI.Page 
    {
       
            protected void txtPrograms_TextChanged(object sender, EventArgs e)
            {
                int programs;
                if (int.TryParse(txtPrograms.Text, out programs))
                {
                    txtCalculatedAmount.Text =
                        (programs * 5500).ToString("0.00"); // Govt rule
                }
            }

            protected void btnUpload_Click(object sender, EventArgs e)
            {
                lblMsg.Text = "";
                lblMsg.CssClass = "";

                if (!fuReceipt.HasFile)
                {
                    ShowError("Please upload receipt file.");
                    return;
                }

                string ext = Path.GetExtension(fuReceipt.FileName).ToLower();
                if (ext != ".pdf" && ext != ".jpg" && ext != ".jpeg")
                {
                    ShowError("Only PDF or JPG allowed.");
                    return;
                }

                int fileSize = fuReceipt.PostedFile.ContentLength;

                // Allow any size up to 5 MB
                if (fileSize > 5 * 1024 * 1024)
                {
                    ShowError("File size must not exceed 5 MB.");
                    return;
                }


                decimal calculated = Convert.ToDecimal(txtCalculatedAmount.Text);
                decimal paid = Convert.ToDecimal(txtAmountPaid.Text);

                if (calculated != paid)
                {
                    ShowError("Amount Paid must match TER amount.");
                    return;
                }

                byte[] fileBytes;
                using (BinaryReader br = new BinaryReader(fuReceipt.PostedFile.InputStream))
                {
                    fileBytes = br.ReadBytes(fuReceipt.PostedFile.ContentLength);
                }

                SaveTERUpload(
                    Convert.ToInt32(Session["InstCode"]),
                    "2025-26",
                    Convert.ToInt32(txtPrograms.Text),
                    calculated,
                    paid,
                    fileBytes,
                    fuReceipt.FileName,
                    fuReceipt.PostedFile.ContentType
                );

                lblMsg.Text = "✅ TER receipt uploaded successfully.";
                lblMsg.CssClass = "text-success fw-bold";
            }

            private void ShowError(string msg)
            {
                lblMsg.Text = "❌ " + msg;
                lblMsg.CssClass = "text-danger fw-bold";
            }

            private void SaveTERUpload(
                int instCode, string year, int programs,
                decimal calc, decimal paid,
                byte[] fileBytes, string fileName, string contentType)
            {
                SqlParameter[] p =
                {
                new SqlParameter("@InstCode", instCode),
                new SqlParameter("@Academic_Year", year),
                new SqlParameter("@NoOfPrograms", programs),
                new SqlParameter("@CalculatedTERAmount", calc),
                new SqlParameter("@AmountPaid", paid),
                new SqlParameter("@ReceiptFile", fileBytes),
                new SqlParameter("@ReceiptFileName", fileName),
                new SqlParameter("@ReceiptContentType", contentType)
            };

                SQLHelper.ExecuteNonQuery("dte.spInsertTERUpload_Binary", p);
            }
        }
    }
