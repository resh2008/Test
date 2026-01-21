using DteAffiliation.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

namespace DteAffiliation
{
    /// <summary>
    /// Summary description for EmployeeImageHandler
    /// </summary>
    public class EmployeeImageHandler : IHttpHandler
    {

        private static readonly byte[] EmbeddedPlaceholderPng = Convert.FromBase64String(
             "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGNgYAAAAAMAASsJTYQAAAAASUVORK5CYII=");

        public void ProcessRequest(HttpContext context)
        {
            context.Response.Clear();

            string sEmp = context.Request.QueryString["employeeId"];
            if (!int.TryParse(sEmp, out int employeeId))
            {
                WritePngBytes(context, EmbeddedPlaceholderPng);
                return;
            }

            try
            {
                var dao = new EmployeeDao();
                DataTable dt = dao.GetEmployeeImageApproved(employeeId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    var contentType = row["content_type"]?.ToString() ?? "application/octet-stream";
                    var bytes = row["image_data"] as byte[];
                    if (bytes != null && bytes.Length > 0)
                    {
                        context.Response.ContentType = contentType;
                        context.Response.Cache.SetCacheability(HttpCacheability.Public);
                        context.Response.Cache.SetExpires(DateTime.UtcNow.AddHours(6));
                        context.Response.OutputStream.Write(bytes, 0, bytes.Length);
                        context.Response.Flush();
                        context.ApplicationInstance.CompleteRequest();
                        return;
                    }
                }

                // no DB image -> try physical fallback
                string defaultPath = context.Server.MapPath("~/images/EMPLOYEE.JPG");
                if (!string.IsNullOrEmpty(defaultPath) && File.Exists(defaultPath))
                {
                    context.Response.ContentType = GetContentTypeFromExtension(Path.GetExtension(defaultPath));
                    context.Response.WriteFile(defaultPath);
                    context.Response.Flush();
                    context.ApplicationInstance.CompleteRequest();
                    return;
                }

                // fallback embedded placeholder
                WritePngBytes(context, EmbeddedPlaceholderPng);
            }
            catch
            {
                WritePngBytes(context, EmbeddedPlaceholderPng);
            }
        }

        private void WritePngBytes(HttpContext context, byte[] pngBytes)
        {
            context.Response.ContentType = "image/png";
            context.Response.Cache.SetCacheability(HttpCacheability.Public);
            context.Response.Cache.SetExpires(DateTime.UtcNow.AddHours(6));
            context.Response.OutputStream.Write(pngBytes, 0, pngBytes.Length);
            context.Response.Flush();
            context.ApplicationInstance.CompleteRequest();
        }

        private string GetContentTypeFromExtension(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return "image/jpeg";
            ext = ext.ToLowerInvariant();
            if (ext == ".png") return "image/png";
            if (ext == ".gif") return "image/gif";
            if (ext == ".bmp") return "image/bmp";
            return "image/jpeg"; // default
        }

        public bool IsReusable => false;
    }
}