using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DteAffiliation.Helper;
namespace DteAffiliation.Employee
{
    public partial class UpdatePrincipal : System.Web.UI.Page
    {
        
            private readonly EmployeeDao _dao = new EmployeeDao();


            protected void Page_Load(object sender, EventArgs e)
            {
                if (!IsPostBack)
                {
                    string sEmp = Session["EmployeeId"]?.ToString();
                    if (!int.TryParse(sEmp, out int empId))
                    {
                        pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-warning'>Employee not in session or invalid.</div>"));
                        btnSave.Enabled = false;
                        btnUploadImage.Enabled = false;
                        return;
                    }

                    hfEmployeeId.Value = empId.ToString();
                    BindEmploymentTypes();
                BindQualifications();
                LoadEmployee(empId);

                }
            }

            private void LoadEmployee(int employeeId)
            {
                var dt = _dao.GetEmployeeById(employeeId);
                if (dt == null || dt.Rows.Count == 0)
                {
                    pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-danger'>Employee not found.</div>"));
                    return;
                }

                DataRow r = dt.Rows[0];

                lblEmployeeID.Text = r["Employee_ID"]?.ToString();
                lblEmployeeID2.Text = r["Employee_ID"]?.ToString();
                lblAdhar.Text = r["Adhar"]?.ToString();
                lblName.Text = r["Name"]?.ToString();
                lblName2.Text = r["Name"]?.ToString();

                txtAddress.Text = r["Address"]?.ToString();
                txtEmail.Text = r["Email"]?.ToString();
                txtPhone.Text = r["Phone"]?.ToString();

                lblDOB.Text = (r["DateOfBirth"] != DBNull.Value) ? Convert.ToDateTime(r["DateOfBirth"]).ToString("dd-MMM-yyyy") : "";
                lblGender.Text = r["Gender"]?.ToString();

                // joined names (from main SP)
                lblInstitution.Text = r["Inst_Name"]?.ToString();
                lblProgram.Text = r["Program_Name"]?.ToString();
                lblDesignation.Text = r["Designation_Name"]?.ToString();

                string etCode = Convert.ToString(r["Employment_Type"] ?? "")
                           .Trim()
                           .ToUpperInvariant();

                // select if present
                var li = ddlEmploymentType.Items.FindByValue(etCode);
                if (li != null) ddlEmploymentType.SelectedValue = etCode;

            // Qualification
            string qCode = Convert.ToString(r["Qualification_ID"] ?? "").Trim();
            var liq = ddlQualification.Items.FindByValue(qCode);
            if (liq != null) ddlQualification.SelectedValue = qCode;


            string cat = r["Employee_Category"]?.ToString();
                lblCategory.Text = string.Equals(cat, "T", StringComparison.OrdinalIgnoreCase) ? "Teaching" : "Administration";

                lblPhone2.Text = txtPhone.Text;
           

            imgEmployee.ImageUrl = ResolveUrl($"~/Handlers/EmployeeImageHandler.ashx?employeeId={employeeId}&v={DateTime.UtcNow.Ticks}");
            }

            private void BindEmploymentTypes()
            {
                var dt = _dao.GetEmployeeTypes(); // inline SELECT, no SP
                ddlEmploymentType.DataSource = dt;
                ddlEmploymentType.DataTextField = "Type_Description";
                ddlEmploymentType.DataValueField = "Employment_Type";
                ddlEmploymentType.DataBind();
                foreach (System.Web.UI.WebControls.ListItem li in ddlEmploymentType.Items)
                    li.Value = (li.Value ?? "").Trim().ToUpperInvariant();

                // ddlEmploymentType.Items.Insert(0, new ListItem("-- Select --", ""));
                ddlEmploymentType.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select --", ""));
            }
        private void BindQualifications()
        {
            var dt = _dao.GetQualifications();   // You must create this in EmployeeDao
            ddlQualification.DataSource = dt;
            ddlQualification.DataTextField = "Qualification_Name";   // column name from DB
            ddlQualification.DataValueField = "Qualification_ID";  // column code
            ddlQualification.DataBind();

            ddlQualification.Items.Insert(0, new ListItem("-- Select Qualification --", ""));
        }

        protected void btnSave_Click(object sender, EventArgs e)
            {

                Page.Validate("VG_Save");
                if (!Page.IsValid)
                {
                    pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-danger'>Please correct the highlighted fields.</div>"));
                    return;
                }

                if (!int.TryParse(hfEmployeeId.Value, out int empId))
                {
                    pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-danger'>Employee ID missing.</div>"));
                    return;
                }

                string address = (txtAddress.Text ?? "").Trim();
                string email = (txtEmail.Text ?? "").Trim();
                string phone = (txtPhone.Text ?? "").Trim();
                string empType = ddlEmploymentType.SelectedValue ?? "";

            string qualification = ddlQualification.SelectedValue ?? "";
            if (string.IsNullOrEmpty(qualification))
            {
                pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-danger'>Please select Qualification.</div>"));
                return;
            }




            // Server-side backstops (regex)
            if (address.Length < 5)
                {
                    pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-danger'>Address must be at least 5 characters.</div>"));
                    return;
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$"))
                {
                    pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-danger'>Invalid email address.</div>"));
                    return;
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^[6-9][0-9]{9}$"))
                {
                    pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-danger'>Invalid phone number.</div>"));
                    return;
                }
                if (string.IsNullOrEmpty(empType))
                {
                    pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-danger'>Please select an Employment Type.</div>"));
                    return;
                }

                try
                {
                    bool ok = _dao.UpdateEmployeeBasic(empId, address, email, phone, empType, qualification);
                    if (ok)
                    {
                        pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-success'>Saved successfully.</div>"));
                        LoadEmployee(empId);
                    }
                    else
                    {
                        pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-warning'>No changes saved.</div>"));
                    }
                }
                catch (Exception ex)
                {
                    pnlMessage.Controls.Add(new LiteralControl($"<div class='alert alert-danger'>Error: {Server.HtmlEncode(ex.Message)}</div>"));
                }


                try
                {
                    bool ok = _dao.UpdateEmployeeBasic(empId, address, email, phone, empType, qualification);
                    if (ok)
                    {
                        pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-success'>Saved successfully.</div>"));
                        LoadEmployee(empId);
                    }
                    else
                    {
                        pnlMessage.Controls.Add(new LiteralControl("<div class='alert alert-warning'>No changes saved.</div>"));
                    }
                }
                catch (Exception ex)
                {
                    pnlMessage.Controls.Add(new LiteralControl($"<div class='alert alert-danger'>Error: {Server.HtmlEncode(ex.Message)}</div>"));
                }
            }

            protected void btnCancel_Click(object sender, EventArgs e)
            {
                if (int.TryParse(hfEmployeeId.Value, out int empId))
                    LoadEmployee(empId);
            }

            protected void btnUploadImage_Click(object sender, EventArgs e)
            {
                lblUploadMsg.Text = "";
                lblUploadMsg.CssClass = "text-danger";

                if (!int.TryParse(hfEmployeeId.Value, out int empId))
                {
                    lblUploadMsg.Text = "Employee ID missing.";
                    return;
                }

                if (!fuImage.HasFile)
                {
                    lblUploadMsg.Text = "Please choose a file to upload.";
                    return;
                }

                string postedFileName = Path.GetFileName(fuImage.FileName ?? "");
                string ext = (Path.GetExtension(postedFileName) ?? "").ToLowerInvariant();
                var allowedImageExt = new[] { ".jpg", ".jpeg", ".png" };
                bool isImage = allowedImageExt.Contains(ext);

                if (!isImage)
                {
                    lblUploadMsg.Text = "Only image files are allowed (JPG, JPEG, PNG).";
                    return;
                }

                int rawLength = fuImage.PostedFile?.ContentLength ?? 0;
                if (rawLength == 0)
                {
                    lblUploadMsg.Text = "Selected file appears empty.";
                    return;
                }

                const int MaxRawImageBytes = 1 * 1024 * 1024;   // 5 MB
                const int MaxProcessedImageBytes = 60 * 1024;   // 60 KB final target

                if (rawLength > MaxRawImageBytes)
                {
                    lblUploadMsg.Text = $"Image too large ({rawLength / 1024} KB). Max allowed is {MaxRawImageBytes / 1024} KB.";
                    return;
                }

                // Read raw bytes for signature check & processing
                byte[] rawBytes;
                using (var ms0 = new MemoryStream())
                {
                    fuImage.PostedFile.InputStream.Position = 0;
                    fuImage.PostedFile.InputStream.CopyTo(ms0);
                    rawBytes = ms0.ToArray();
                }

                if (rawBytes == null || rawBytes.Length == 0)
                {
                    lblUploadMsg.Text = "Could not read uploaded file.";
                    return;
                }

                // Validate file signature (magic bytes)
                if (!ValidateFileSignature(rawBytes, ext))
                {
                    lblUploadMsg.Text = "File content does not match file extension.";
                    return;
                }

                // Sanitize filename (we'll save as .jpg because we always convert to JPEG)
                string safeFileName = SanitizeFileName(Path.GetFileNameWithoutExtension(postedFileName)) + ".jpg";

                try
                {
                    // Try multiple target dimensions (from larger -> smaller) to increase chance to fit <= 60KB
                    int[] targetDims = new[] { 800, 600, 400, 200 };
                    byte[] bestAttempt = null;
                    int bestAttemptSize = int.MaxValue;
                    int usedDim = 0;

                    foreach (int dim in targetDims)
                    {
                        byte[] processed;
                        using (var input = new MemoryStream(rawBytes))
                        {
                            // This function should preserve colour (not grayscale) as you requested.
                            processed = NormalizeImageToGrayscaleJpeg(input, MaxProcessedImageBytes, dim, dim);
                        }

                        if (processed == null || processed.Length == 0)
                        {
                            // skip this attempt
                            continue;
                        }

                        // track best (smallest) attempt so far
                        if (processed.Length < bestAttemptSize)
                        {
                            bestAttempt = processed;
                            bestAttemptSize = processed.Length;
                            usedDim = dim;
                        }

                        // if this attempt meets size requirement, accept it immediately
                        if (processed.Length <= MaxProcessedImageBytes)
                        {
                            // Upsert image (approved = 1)
                            var imgDao = new EmployeeDao();
                            bool ok = imgDao.UpsertEmployeeImage(
                                employeeId: empId,
                                fsId: null,
                                imageData: processed,
                                fileName: safeFileName,
                                contentType: "image/jpeg",
                                sizeBytes: processed.Length,
                                uploadedBy: empId.ToString(),
                                approved: 1
                            );

                            if (ok)
                            {
                                lblUploadMsg.CssClass = "text-success";
                                lblUploadMsg.Text = $"Image uploaded successfully. Stored size: {processed.Length / 1024} KB (dim {dim}x{dim}).";
                                imgEmployee.ImageUrl = ResolveUrl($"~/Handlers/EmployeeImageHandler.ashx?employeeId={empId}&v={DateTime.UtcNow.Ticks}");
                            }
                            else
                            {
                                lblUploadMsg.Text = "Upload failed (DB).";
                            }
                            return;
                        }

                        // otherwise continue to smaller dim
                    }

                    // If we reach here, no attempt met the <=60KB requirement
                    if (bestAttempt != null)
                    {
                        int bestKb = (bestAttemptSize + 1023) / 1024;
                        lblUploadMsg.Text = $"Unable to compress image to <= {MaxProcessedImageBytes / 1024} KB. Best attempt: {bestKb} KB (dimension tried up to {usedDim}x{usedDim}). Please crop/resize the original image and try again.";
                    }
                    else
                    {
                        lblUploadMsg.Text = "Image processing failed (no valid attempts). Try a different image.";
                    }
                }
                catch (Exception ex)
                {
                    // Do not reveal internal error details to user; show a friendly message
                    lblUploadMsg.Text = "Error during upload: " + Server.HtmlEncode(ex.Message);
                }
            }


            // Validate magic bytes for JPG/PNG/PDF
            private bool ValidateFileSignature(byte[] bytes, string ext)
            {
                if (bytes == null || bytes.Length < 4) return false;

                // JPG (FF D8 FF)
                byte[] jpgSig = new byte[] { 0xFF, 0xD8, 0xFF };
                // PNG (89 50 4E 47)
                byte[] pngSig = new byte[] { 0x89, 0x50, 0x4E, 0x47 };
                // PDF (25 50 44 46 -> %PDF)
                byte[] pdfSig = new byte[] { 0x25, 0x50, 0x44, 0x46 };

                if (ext == ".jpg" || ext == ".jpeg")
                {
                    return bytes.Length >= 3 && bytes[0] == jpgSig[0] && bytes[1] == jpgSig[1] && bytes[2] == jpgSig[2];
                }
                else if (ext == ".png")
                {
                    return bytes.Length >= 4 && bytes[0] == pngSig[0] && bytes[1] == pngSig[1] && bytes[2] == pngSig[2] && bytes[3] == pngSig[3];
                }
                else if (ext == ".pdf")
                {
                    return bytes.Length >= 4 && bytes[0] == pdfSig[0] && bytes[1] == pdfSig[1] && bytes[2] == pdfSig[2] && bytes[3] == pdfSig[3];
                }

                return false;
            }

            // Keep only safe chars, shorten
            private string SanitizeFileName(string fileName)
            {
                if (string.IsNullOrEmpty(fileName)) return "upload";
                // allow letters, numbers, dash, underscore, dot and space; replace others with underscore
                var safe = Regex.Replace(fileName, @"[^\w\-. ]", "_");
                if (safe.Length > 80) safe = safe.Substring(0, 80);
                // remove leading/trailing dots/spaces
                safe = safe.Trim().Trim('.');
                if (string.IsNullOrEmpty(safe)) safe = "upload";
                return safe;
            }

            // Normalize image -> grayscale JPEG and try quality steps until <= maxBytes

            // Replaces the old NormalizeImageToGrayscaleJpeg but keeps color (no grayscale conversion)
            private byte[] NormalizeImageToGrayscaleJpeg(Stream inputStream, int maxBytes = 60 * 1024, int maxWidth = 800, int maxHeight = 800)
            {
                // This function keeps the original image colours, resizes to fit maxWidth/maxHeight
                // and tries decreasing JPEG quality until the output is <= maxBytes.
                using (var src = System.Drawing.Image.FromStream(inputStream))
                {
                    int newW = src.Width;
                    int newH = src.Height;
                    double ratio = Math.Min(1.0, Math.Min((double)maxWidth / src.Width, (double)maxHeight / src.Height));
                    if (ratio < 1.0)
                    {
                        newW = (int)(src.Width * ratio);
                        newH = (int)(src.Height * ratio);
                    }

                    using (var tmp = new System.Drawing.Bitmap(newW, newH, System.Drawing.Imaging.PixelFormat.Format24bppRgb))
                    using (var g = System.Drawing.Graphics.FromImage(tmp))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                        g.Clear(System.Drawing.Color.White); // flatten any alpha to white background
                        g.DrawImage(src, 0, 0, newW, newH);

                        var encoder = System.Drawing.Imaging.ImageCodecInfo.GetImageEncoders()
                                        .First(c => c.FormatID == System.Drawing.Imaging.ImageFormat.Jpeg.Guid);
                        var encParams = new System.Drawing.Imaging.EncoderParameters(1);

                        // Try quality steps from high -> low until <= maxBytes
                        for (int quality = 90; quality >= 30; quality -= 10)
                        {
                            encParams.Param[0] = new System.Drawing.Imaging.EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                            using (var ms = new MemoryStream())
                            {
                                tmp.Save(ms, encoder, encParams);
                                if (ms.Length <= maxBytes) return ms.ToArray();
                            }
                        }

                        // Final fallback at lowest quality
                        encParams.Param[0] = new System.Drawing.Imaging.EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 30);
                        using (var ms2 = new MemoryStream())
                        {
                            tmp.Save(ms2, encoder, encParams);
                            return ms2.ToArray(); // caller will check size and reject if still > maxBytes
                        }
                    }
                }
            }

        }
    }


