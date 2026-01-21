using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.IO;

namespace DteAffiliation.Helper
{





    public static class ExceptionLogger
    {
        // Use your logging connection string name here ("LogDb" or reuse "DBC")
        private static readonly string ConnName = "DBC";

        public static void Log(Exception ex, string context = null, string level = "Error")
        {
            try
            {
                HttpContext ctx = HttpContext.Current;
                HttpRequest req = (ctx != null) ? ctx.Request : null;
                HttpResponse res = (ctx != null) ? ctx.Response : null;

                string url = Safe<string>(delegate { return req.Url.ToString(); });
                string method = Safe<string>(delegate { return req.HttpMethod; });
                int? status = Safe<int?>(delegate { return (res != null) ? (int?)res.StatusCode : null; });
                string user = Safe<string>(delegate
                {
                    return (ctx != null && ctx.User != null && ctx.User.Identity != null && ctx.User.Identity.IsAuthenticated)
                        ? ctx.User.Identity.Name
                        : "anon";
                });
                string sess = Safe<string>(delegate { return (ctx != null && ctx.Session != null) ? ctx.Session.SessionID : null; });
                string ip = Safe<string>(delegate
                {
                    string xff = (req != null) ? req.Headers["X-Forwarded-For"] : null;
                    return !string.IsNullOrEmpty(xff) ? xff : (req != null ? req.UserHostAddress : null);
                });
                string ua = Safe<string>(delegate { return (req != null) ? req.UserAgent : null; });
                string corrId = Safe<string>(delegate
                {
                    return (ctx != null && ctx.Items != null && ctx.Items["CorrId"] != null)
                        ? ctx.Items["CorrId"].ToString()
                        : null;
                });
                string machine = Environment.MachineName;
                string appName = AppDomain.CurrentDomain.FriendlyName;

                using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings[ConnName].ConnectionString))
                using (var cmd = new SqlCommand("dbo.LogError", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Level", (object)(level ?? "Error"));
                    cmd.Parameters.AddWithValue("@Context", (object)Trunc(context, 200) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Message", (object)Trunc(ex != null ? ex.Message : null, 4000) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ExceptionType", (object)(ex != null ? ex.GetType().FullName : null) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@StackTrace", (object)(ex != null ? ex.StackTrace : null) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@InnerMessage", (object)Trunc(ex != null && ex.InnerException != null ? ex.InnerException.Message : null, 2000) ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Url", (object)Trunc(url, 1000) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@HttpMethod", (object)method ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@StatusCode", (object)status ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserName", (object)Trunc(user, 200) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SessionId", (object)Trunc(sess, 128) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ClientIp", (object)Trunc(ip, 64) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserAgent", (object)Trunc(ua, 512) ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@CorrelationId", (object)Trunc(corrId, 64) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MachineName", (object)Trunc(machine, 128) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@AppName", (object)Trunc(appName, 128) ?? DBNull.Value);

                    var outId = new SqlParameter("@InsertedId", SqlDbType.Int);
                    outId.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    // var insertedId = (outId.Value == DBNull.Value) ? (int?)null : Convert.ToInt32(outId.Value);
                }
            }
            catch
            {
                // Never throw from the logger. Minimal text-file fallback.
                try
                {
                    string path = null;
                    try
                    {
                        if (HttpContext.Current != null && HttpContext.Current.Server != null)
                        {
                            path = HttpContext.Current.Server.MapPath("~/App_Data/ErrorLog-fallback.txt");
                        }
                    }
                    catch { /* ignore */ }

                    if (string.IsNullOrEmpty(path))
                    {
                        path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ErrorLog-fallback.txt");
                    }

                    string line = string.Format("[{0:u}] {1}{2}",
                        DateTime.UtcNow,
                        Trunc(ex != null ? ex.Message : null, 500),
                        Environment.NewLine);

                    File.AppendAllText(path, line);
                }
                catch
                {
                    // swallow everything
                }
            }
        }

        private static T Safe<T>(Func<T> f)
        {
            try { return f(); } catch { return default(T); }
        }

        private static string Trunc(string s, int len)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return (s.Length <= len) ? s : s.Substring(0, len);
        }
    }
}