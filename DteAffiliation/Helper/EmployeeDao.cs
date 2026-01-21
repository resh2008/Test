using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace DteAffiliation.Helper
{
    public class EmployeeDao
    {
        private readonly string _connStr;

        public EmployeeDao()
        {
            _connStr = ConfigurationManager.ConnectionStrings["DBC"].ConnectionString;
        }

        // Use the main SP (joined) to get employee and joined names
        public DataTable GetEmployeeById(int employeeId)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand("dbo.sp_GetEmployeeById_WithJoins", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(
                    new SqlParameter("@Employee_ID", SqlDbType.Int)
                    {
                        Value = employeeId
                    });

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public bool UpsertEmployeeImage(int employeeId, string fsId, byte[] imageData, string fileName, string contentType, int sizeBytes, string uploadedBy, int approved = 1)
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("dbo.sp_UpsertEmployeeImage", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@employee_id", employeeId);
                cmd.Parameters.AddWithValue("@FSId", (object)fsId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@image_data", (object)imageData ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@file_name", (object)fileName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@content_type", (object)contentType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@size_bytes", (object)sizeBytes);
                cmd.Parameters.AddWithValue("@uploaded_by", (object)uploadedBy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@approved", approved);
                cmd.Parameters.AddWithValue("@uploaded_at", DateTime.UtcNow);

                var p = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(p);

                con.Open();
                cmd.ExecuteNonQuery();
                int result = p.Value == DBNull.Value ? 0 : Convert.ToInt32(p.Value);
                return result == 1;
            }
        }

        public DataTable GetQualifications()
        {
            return SQLHelper.ExecuteDataTable("dte.spGetQualifications");
        }




        public DataTable GetEmployeeImageApproved(int employeeId)
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("dbo.sp_GetEmployeeImage_ByEmployeeId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@employee_id", employeeId);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        // Update only allowed fields
        public bool UpdateEmployeeBasic(int employeeId, string address, string email, string phone, string employmentType,string qualification)
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("dbo.sp_UpdateEmployeeBasic", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Employee_ID", employeeId);
                cmd.Parameters.AddWithValue("@Address", (object)address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", (object)phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Employment_Type", string.IsNullOrEmpty(employmentType) ? (object)DBNull.Value : employmentType);
                cmd.Parameters.AddWithValue("@Qualification_ID",
    string.IsNullOrEmpty(qualification) ? (object)DBNull.Value : qualification);


                var p = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(p);

                con.Open();
                cmd.ExecuteNonQuery();
                int result = p.Value == DBNull.Value ? 0 : Convert.ToInt32(p.Value);
                return result == 1;
            }
        }

        // Employment types list: fetch directly (no SP) from Tb_Employee_Type
        public DataTable GetEmployeeTypes()
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("SELECT Employment_Type, Type_Description FROM dbo.Tb_Employee_Type ORDER BY Type_Description", con))
            {
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        //SFR.aspx.cs LoadSFRGrid

        public DataTable GetProgramFacultySFR(string instCode)
        {
            return SQLHelper.ExecuteDataTable(
                "dte.spGetProgramFacultyGrid",
                CommandType.StoredProcedure,
                new SqlParameter("@InstCode", instCode)
            );
        }

        public void SaveActualFacultyOverride(
    string instCode,
    string programCode,
    int actualFaculty,
    string updatedBy)
        {
            
             SQLHelper.ExecuteNonQuery(
    "dte.spSaveProgramFacultyOverride",
  

                new SqlParameter("@Inst", instCode),
                new SqlParameter("@Prog", programCode),
                new SqlParameter("@AF", actualFaculty),
                new SqlParameter("@By", updatedBy)
            );
        }



    }
}
