using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace DteAffiliation.Helper
{
    public class ChangePasswordDao
    {
       
            private static string ConnStr =>
                System.Configuration.ConfigurationManager.ConnectionStrings["DBC"].ConnectionString;

            // ===== Common hashing helpers (YOUR ALGORITHM) =====

            private static byte[] GenerateSalt(int size = 16)
            {
                var salt = new byte[size];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }
                return salt;
            }

            private static byte[] ComputeHash(string password, byte[] salt)
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] pwdBytes = Encoding.Unicode.GetBytes(password);
                    byte[] combined = new byte[salt.Length + pwdBytes.Length];
                    Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
                    Buffer.BlockCopy(pwdBytes, 0, combined, salt.Length, pwdBytes.Length);
                    return sha256.ComputeHash(combined);
                }
            }

            private static bool FixedTimeEquals(byte[] a, byte[] b)
            {
                if (a == null || b == null || a.Length != b.Length) return false;
                int diff = 0;
                for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
                return diff == 0;
            }

            // Add to your SecurityPasswordDao class
            private static bool IsReused(char userType, int userId, string newPassword, int lastN = 3)
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand(@"
        SELECT TOP (@N) PasswordHash, PasswordSalt
        FROM Security.PasswordHistory
        WHERE UserType = @ut AND UserId = @uid
        ORDER BY ChangedAtUtc DESC;", con))
                {
                    cmd.Parameters.AddWithValue("@N", lastN);
                    cmd.Parameters.AddWithValue("@ut", userType);
                    cmd.Parameters.AddWithValue("@uid", userId);

                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var histHash = (byte[])rdr["PasswordHash"];
                            var histSalt = (byte[])rdr["PasswordSalt"];
                            var test = ComputeHash(newPassword, histSalt);  // your exact algorithm
                            if (test.SequenceEqual(histHash)) return true;  // reuse detected
                        }
                    }
                }
                return false;
            }

            // ===== STUDENT =====
            public static bool UpdateStudentPasswordWithHistory(int studentId, string loginName, string newPassword, string changedBy)
            {
                byte[] newSalt = GenerateSalt(16);
                byte[] newHash = ComputeHash(newPassword, newSalt);
                if (IsReused('S', studentId, newPassword, 3))
                    throw new InvalidOperationException("New password must be different from your recent passwords.");

                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("Security.SP_UpdateStudentPassword_WithHistory", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@LoginName", (object)loginName ?? DBNull.Value);
                    cmd.Parameters.Add("@NewHash", SqlDbType.VarBinary, 64).Value = newHash;
                    cmd.Parameters.Add("@NewSalt", SqlDbType.VarBinary, 32).Value = newSalt;
                    cmd.Parameters.AddWithValue("@ChangedBy", (object)changedBy ?? DBNull.Value);

                    var pRows = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
                    pRows.Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    int rows = (pRows.Value is int i) ? i : 0;
                    return rows > 0;
                }
            }


        // EMPLOYEE: employeeId only (you said Employee_ID == username during login)
        public static bool UpdateEmployeePasswordWithHistory(
int employeeId,
string newPassword,
string changedBy)
        {
            // 🔐 ALWAYS use the same hash creator
            byte[] newSalt, newHash;
            SecurityHelper.CreatePasswordHash(newPassword, out newSalt, out newHash);

            // Optional: reuse prevention
            if (IsReused('E', employeeId, newPassword, 3))
                throw new InvalidOperationException(
                    "New password must be different from your recent passwords.");

            // 🔍 TRACE BEFORE DB
            System.Diagnostics.Debug.WriteLine(
                "RESET HASH = " + BitConverter.ToString(newHash));
            System.Diagnostics.Debug.WriteLine(
                "RESET SALT = " + BitConverter.ToString(newSalt));

            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "Security.SP_UpdateEmployeePassword_WithHistory", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                // ✅ Correct sizes
                cmd.Parameters.Add("@NewHash", SqlDbType.VarBinary, 32).Value = newHash;
                cmd.Parameters.Add("@NewSalt", SqlDbType.VarBinary, 16).Value = newSalt;

                cmd.Parameters.AddWithValue(
                    "@ChangedBy", (object)changedBy ?? DBNull.Value);

                var pRows = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
                pRows.Direction = ParameterDirection.Output;

                con.Open();
                cmd.ExecuteNonQuery();

                int rows = (pRows.Value is int i) ? i : 0;

                // 🔍 TRACE AFTER DB
                System.Diagnostics.Debug.WriteLine(
                    "PASSWORD RESET ROWS = " + rows);

                return rows == 1;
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
            public static bool VerifyOldPasswordStudent(int studentId, string userLoginName, string oldPassword)
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("SP_Get_Student_Login_ForChange", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@UserLoginName", userLoginName ?? (object)DBNull.Value);

                    con.Open();
                    using (var rdr = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (!rdr.Read()) return false;

                        byte[] storedHash = rdr["PasswordHash"] as byte[];
                        byte[] storedSalt = rdr["PasswordSalt"] as byte[];

                        if (storedHash == null || storedSalt == null) return false;

                        byte[] enteredHash = SecurityHelper.ComputeHash(oldPassword, storedSalt) ;
                   
                    return FixedTimeEquals(storedHash, enteredHash);
                    }
                }
            }

            public static bool UpdatePasswordStudent(int studentId, string userLoginName, string newPassword)
            {
                byte[] newSalt = GenerateSalt(16);
                byte[] newHash = ComputeHash(newPassword, newSalt);

                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("SP_Update_Student_Password", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@UserLoginName", (object)userLoginName ?? DBNull.Value);
                    cmd.Parameters.Add("@PasswordHash", SqlDbType.VarBinary, 64).Value = newHash;
                    cmd.Parameters.Add("@PasswordSalt", SqlDbType.VarBinary, 32).Value = newSalt;

                    var pRows = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
                    pRows.Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    int rows = (pRows.Value is int i) ? i : 0;
                    return rows > 0;
                }
            }

            // ===== EMPLOYEE =====

            public static bool VerifyOldPasswordEmployee(int employeeId, string oldPassword)
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("SP_Get_Employee_Login_ForChange", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                    con.Open();
                    using (var rdr = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (!rdr.Read()) return false;

                        byte[] storedHash = rdr["PasswordHash"] as byte[];
                        byte[] storedSalt = rdr["PasswordSalt"] as byte[];

                        if (storedHash == null || storedSalt == null) return false;

                        byte[] enteredHash = ComputeHash(oldPassword, storedSalt);
                        return FixedTimeEquals(storedHash, enteredHash);
                    }
                }
            }

            public static bool UpdatePasswordEmployee(int employeeId, string newPassword)
            {
                byte[] newSalt = GenerateSalt(16);
                byte[] newHash = ComputeHash(newPassword, newSalt);

                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("SP_Update_Employee_Password", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    cmd.Parameters.Add("@PasswordHash", SqlDbType.VarBinary, 64).Value = newHash;
                    cmd.Parameters.Add("@PasswordSalt", SqlDbType.VarBinary, 32).Value = newSalt;

                    var pRows = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
                    pRows.Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    int rows = (pRows.Value is int i) ? i : 0;
                    return rows > 0;
                }
            }
        }
    }
