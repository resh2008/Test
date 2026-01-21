using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace DteAffiliation.Helper
{
    public static class SecurityAuditDao
    {

      
      
            private static string ConnStr =>
                System.Configuration.ConfigurationManager.ConnectionStrings["DBC"].ConnectionString;

            public static void RecordLoginAttempt(char userType, int userId, string loginName, bool success,
                                                  string failureReason, string clientIp, string userAgent,
                                                  Guid? correlationId = null)
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("Security.SP_RecordLoginAttempt", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserType", userType);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@LoginName", (object)loginName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Success", success);
                    cmd.Parameters.AddWithValue("@FailureReason", (object)failureReason ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ClientIp", (object)clientIp ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserAgent", (object)userAgent ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CorrelationId", (object)correlationId ?? DBNull.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // Overload that also returns a correlation/session id you can reuse if you want
            public static void RecordLoginAttempt(char userType, int userId, string loginName, bool success,
                                                  string failureReason, string clientIp, string userAgent,
                                                  out Guid correlationId)
            {
                correlationId = Guid.NewGuid();
                RecordLoginAttempt(userType, userId, loginName, success, failureReason, clientIp, userAgent, correlationId);
            }

            public static bool StartSession(char userType, int userId, string loginName, string clientIp,
                                            string userAgent, out Guid sessionId)
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("Security.SP_StartSession", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserType", userType);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@LoginName", (object)loginName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ClientIp", (object)clientIp ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserAgent", (object)userAgent ?? DBNull.Value);

                    var pSession = cmd.Parameters.Add("@SessionId", SqlDbType.UniqueIdentifier);
                    pSession.Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    sessionId = (pSession.Value == DBNull.Value) ? Guid.Empty : (Guid)pSession.Value;
                    return sessionId != Guid.Empty;
                }
            }

            public static int GetStudentIdByLoginName(string registerNumber)
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 Student_ID FROM [EMD_DB_Final].[dbo].[Tb_StudentLogin] WHERE User_Login_Name = @u", con))
                {
                    cmd.Parameters.AddWithValue("@u", registerNumber);
                    con.Open();
                    object o = cmd.ExecuteScalar();
                    return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }
            }

            public static void TouchSession(Guid sessionId)
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("Security.SP_TouchSession", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SessionId", sessionId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            public static void EndSession(Guid sessionId, string reason)
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("Security.SP_EndSession", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SessionId", sessionId);
                    cmd.Parameters.AddWithValue("@Reason", (object)reason ?? DBNull.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }




