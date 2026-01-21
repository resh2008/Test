using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;
using System.Web.Http.ExceptionHandling;

namespace DteAffiliation.Helper
{
    public static class EmployeeCollegeWiseDao
    {
        private static readonly string connStr =
            ConfigurationManager.ConnectionStrings["DBC"].ConnectionString;

        #region ===== MODEL =====
        public class Employee
        {
            public string Aadhar { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }
            public string Email { get; set; }
            public int Current_Institute_ID { get; set; }
            public string Program_Code { get; set; }
            public int Designation_ID { get; set; }
            public string Employment_Type { get; set; }
            public string Employee_Category { get; set; }
            public string Phone { get; set; }
            public int Employee_Login_ID { get; set; }
            public DateTime? DOB { get; set; }
            public string Gender { get; set; }
        }
        #endregion

        #region ===== LOOKUPS =====

        public static DataTable GetDesignations()
        {
            return SQLHelper.ExecuteStoredProcedure("SP_GetDesignations", null);
        }

        public static DataTable GetEmploymentTypes()
        {
            return SQLHelper.ExecuteStoredProcedure("SP_GetEmployeeTypes", null);
        }

        public static DataTable GetAllPrograms()
        {
            return SQLHelper.ExecuteDataTable(
                "SELECT Program_Code,Program_Name FROM Tb_Program",
                CommandType.Text
            );
        }

        public static DataRow GetEmployeeByPanInstitutionWise(byte[] panHash, int institutionId)
        {
            SqlParameter[] prms =
            {
        new SqlParameter("@PAN_Hash", panHash),
        new SqlParameter("@Institution_ID", institutionId)
    };

            DataTable dt = SQLHelper.ExecuteDataTable(
                "dbo.spGetEmployeeByPANInstitutionWise",
                CommandType.StoredProcedure,
                prms
            );

            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static int GetInstitutionTypeByCode(int institutionCode)
        {
            try
            {
                SqlParameter[] prms =
                {
                    new SqlParameter("@InstitutionCode", institutionCode)
                };

                return SQLHelper.ExecuteNonQuery1(
                    "spGetInstitutionTypeByCode",
                    CommandType.StoredProcedure,
                    prms
                );
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex, "DAO.GetInstitutionTypeByCode", "Error");
                throw;
            }
        }

        public static DataTable GetDesignationTypes()
        {
            return SQLHelper.ExecuteStoredProcedure("SP_GetDesignationTypes", null);
        }

        #endregion

        #region ===== INSERT =====

        public static void InsertEmployee(Employee emp, int institutionTypeId)
        {
            try
            {
                string genderDb = NormalizeGender(emp.Gender);

                SqlParameter[] parameters =
                {
                    new SqlParameter("@Aadhar", emp.Aadhar ?? (object)DBNull.Value),
                    new SqlParameter("@Name", emp.Name ?? (object)DBNull.Value),
                    new SqlParameter("@Address", emp.Address ?? (object)DBNull.Value),
                    new SqlParameter("@Email", emp.Email ?? (object)DBNull.Value),
                    new SqlParameter("@Current_Institute_ID", emp.Current_Institute_ID),
                    new SqlParameter("@Program_Code", emp.Program_Code ?? (object)DBNull.Value),
                    new SqlParameter("@Designation_ID", emp.Designation_ID),
                    new SqlParameter("@Employment_Type", emp.Employment_Type ?? (object)DBNull.Value),
                    new SqlParameter("@Employee_Category", emp.Employee_Category ?? (object)DBNull.Value),
                    new SqlParameter("@Phone", emp.Phone ?? (object)DBNull.Value),
                    new SqlParameter("@Employee_Login_ID",
                        emp.Employee_Login_ID == 0 ? (object)DBNull.Value : emp.Employee_Login_ID),
                    new SqlParameter("@Institution_Type_ID", institutionTypeId),
                    new SqlParameter("@DOB", emp.DOB ?? (object)DBNull.Value),
                    new SqlParameter("@Gender", genderDb ?? (object)DBNull.Value)
                };

                SQLHelper.ExecuteNonQuery(
                    "spInsertEmployee",
                    CommandType.StoredProcedure,
                    parameters
                );
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex, "DAO.InsertEmployee", "Error");
                throw;
            }
        }

        #endregion

        #region ===== SELECT =====

        public static DataRow GetEmployeeByLoginIdInstitutionWise(string employeeLoginId, int institutionCode)
        {
            try
            {
                SqlParameter[] prms =
                {
                    new SqlParameter("@Employee_Login_ID", employeeLoginId),
                    new SqlParameter("@InstitutionCode", institutionCode)
                };

                DataTable dt =
                    SQLHelper.ExecuteStoredProcedure(
                        "spGetEmployeeByLoginIdInstitutionWise",
                        prms
                    );

                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex, "DAO.GetEmployeeByLoginIdInstitutionWise", "Error");
                throw;
            }
        }

        public static DataRow GetHodProgramForEmployeeAtInstitution(int employeeId, int instCode)
        {
            try
            {
                string sql = @"
        SELECT TOP 1 pi.*, p.Program_Name
        FROM dbo.Tb_Program_Institution pi
        INNER JOIN dbo.Tb_Program p ON pi.Program_Code = p.Program_Code
        WHERE pi.HoD_ID = @EmpId AND pi.Inst_Code = @InstCode";

                SqlParameter[] prms = new SqlParameter[]
                {
        new SqlParameter("@EmpId", SqlDbType.Int) { Value = employeeId },
        new SqlParameter("@InstCode", SqlDbType.Int) { Value = instCode }
                };

                DataTable dt = SQLHelper.ExecuteDataTable(sql, prms, CommandType.Text);
                if (dt != null && dt.Rows.Count > 0) return dt.Rows[0];
                return null;
            }
            catch (Exception ex)
            {

                ExceptionLogger.Log(ex, "DAO.GetHodProgramForEmployeeAtInstitution", "Error");


                throw;
            }

        }


        #endregion

        #region ===== UPDATE =====

        public class HodUpsertResult
        {
            public int ReturnCode { get; set; } // 1=OK, 2=AlreadyHODElsewhere, 3=ProgramNotOffered, 0=AlreadyPrincipal, -1=Error
            public string ActionTaken { get; set; }
            public int? ExistingInstCode { get; set; }
            public string ExistingProgramCode { get; set; }
            public string ErrorMessage { get; set; }
        }

        public static HodUpsertResult UpsertHodForProgram(int employeeId, int instCode, string programCode, bool force = false)
        {
            var result = new HodUpsertResult();

            try
            {
                // Prepare sql parameters exactly matching your stored procedure
                var parameters = new SqlParameter[]
                {
            new SqlParameter("@EmployeeID", SqlDbType.Int) { Value = employeeId },
            new SqlParameter("@Inst_Code", SqlDbType.Int) { Value = instCode },
            new SqlParameter("@Program_Code", SqlDbType.NVarChar, 50) { Value = (object)programCode ?? DBNull.Value },
            new SqlParameter("@Force", SqlDbType.Bit) { Value = force ? 1 : 0 },

            // Outputs
            new SqlParameter("@ActionTaken", SqlDbType.NVarChar, 50) { Direction = ParameterDirection.Output },
            new SqlParameter("@ExistingInstCode", SqlDbType.Int) { Direction = ParameterDirection.Output },
            new SqlParameter("@ExistingProgramCode", SqlDbType.NVarChar, 50) { Direction = ParameterDirection.Output },

            // Return value
            new SqlParameter("@ReturnVal", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue }
                };

                // Call the stored procedure via your SQLHelper (this executes the SP and fills output params)
                SQLHelper.ExecuteNonQuery("dbo.spUpsertHODForProgram", parameters);

                // Read return value and outputs
                int ret = -1;
                var pReturn = parameters[parameters.Length - 1];
                if (pReturn.Value != DBNull.Value && pReturn.Value != null)
                    ret = Convert.ToInt32(pReturn.Value);

                result.ReturnCode = ret;
                var pAction = parameters.FirstOrDefault(p => p.ParameterName == "@ActionTaken");
                var pExistingInst = parameters.FirstOrDefault(p => p.ParameterName == "@ExistingInstCode");
                var pExistingProg = parameters.FirstOrDefault(p => p.ParameterName == "@ExistingProgramCode");

                result.ActionTaken = (pAction != null && pAction.Value != DBNull.Value) ? pAction.Value.ToString() : null;
                result.ExistingInstCode = (pExistingInst != null && pExistingInst.Value != DBNull.Value) ? (int?)Convert.ToInt32(pExistingInst.Value) : null;
                result.ExistingProgramCode = (pExistingProg != null && pExistingProg.Value != DBNull.Value) ? pExistingProg.Value.ToString() : null;
            }

            catch (Exception ex)
            {
                ExceptionLogger.Log(ex, "DAO.UpsertHodForProgram", "Error");
                result.ReturnCode = -1;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }
        public static DataTable GetProgrammeList(int instituteCode)
        {
            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("SP_Get_Program_List_ByInstitution", con))
                using (var da = new SqlDataAdapter(cmd))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Pass instituteCode as parameter
                    cmd.Parameters.AddWithValue("@Inst_Code", instituteCode);

                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {

                ExceptionLogger.Log(ex, "DAO.GetProgrammeList", "Error");


                throw;
            }
        }

        public static void UpdateEmployeeInstitutionWise(
            string employeeLoginId,
            int institutionId,
            string aadhar,
            string name,
            string address,
            string email,
            string programCode,
            int designationId,
            string employmentType,
            string employeeCategory,
            string phone,
            DateTime? dob,
            string gender,
            int? quid,
            byte[] panHash,         
    string panMasked )        
        {
            try
            {
                SqlParameter[] prms =
                {
                    new SqlParameter("@Employee_Login_ID", employeeLoginId),
                    new SqlParameter("@InstitutionCode", institutionId),
                    new SqlParameter("@Aadhar", aadhar ?? (object)DBNull.Value),
                    new SqlParameter("@Name", name ?? (object)DBNull.Value),
                    new SqlParameter("@Address", address ?? (object)DBNull.Value),
                    new SqlParameter("@Email", email ?? (object)DBNull.Value),
                    new SqlParameter("@Program_Code", programCode ?? (object)DBNull.Value),
                    new SqlParameter("@Designation_ID", designationId),
                    new SqlParameter("@Employment_Type", employmentType ?? (object)DBNull.Value),
                    new SqlParameter("@Employee_Category", employeeCategory ?? (object)DBNull.Value),
                    new SqlParameter("@Phone", phone ?? (object)DBNull.Value),
                    new SqlParameter("@DOB", dob ?? (object)DBNull.Value),
                    new SqlParameter("@Gender", NormalizeGender(gender) ?? (object)DBNull.Value),
                    new SqlParameter("@QUID",(object)quid ?? DBNull.Value ),
                    new SqlParameter("@PAN_Hash", (object)panHash ?? DBNull.Value),
    new SqlParameter("@PAN_Masked", (object)panMasked ?? DBNull.Value)
                };

                SQLHelper.ExecuteNonQuery(
                    "spUpdateEmployeeInstitutionWise",
                    CommandType.StoredProcedure,
                    prms
                );
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex, "DAO.UpdateEmployeeInstitutionWise", "Error");
                throw;
            }
        }

        #endregion

        #region ===== SERVICE HISTORY =====

        public static void UpdateEmployeeServiceHistory(
            string employeeLoginId,
            int institutionId,
            DateTime fromDate,
            int modeId)
        {
            try
            {
                SqlParameter[] prms =
                {
                    new SqlParameter("@Employee_Login_ID", employeeLoginId),
                    new SqlParameter("@InstitutionCode", institutionId),
                    new SqlParameter("@From_Date", fromDate),
                    new SqlParameter("@Mode_ID", modeId)
                };

                SQLHelper.ExecuteNonQuery(
                    "spUpsertEmployeeServiceHistory",
                    CommandType.StoredProcedure,
                    prms
                );
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex, "DAO.UpdateEmployeeServiceHistory", "Error");
                throw;
            }
        }


        public static void DeleteEmployeeInstitutionWise(int employeeLoginId, int institutionId)
        {
            // Delete Service History First
            DeleteEmployeeServiceHistory(employeeLoginId, institutionId);
            try
            {
                SqlParameter[] parameters = {
                new SqlParameter("@Employee_Login_ID", employeeLoginId),
                new SqlParameter("@InstitutionCode", institutionId)
            };

                SQLHelper.ExecuteNonQuery("spDeleteEmployeeInstitutionWise", CommandType.StoredProcedure, parameters);
            }
            catch (Exception ex)
            {

                ExceptionLogger.Log(ex, "DAO.DeleteEmployeeInstitutionWise", "Error");


                throw;
            }

        }
        

        public static void DeleteEmployeeServiceHistory(int employeeLoginId, int institutionId)
        {
            try
            {
                SqlParameter[] prms =
                {
                    new SqlParameter("@Employee_Login_ID", employeeLoginId),
                    new SqlParameter("@InstitutionCode", institutionId)
                };

                SQLHelper.ExecuteNonQuery1(
                    "spDeleteEmployeeServiceHistory",
                    CommandType.StoredProcedure,
                    prms
                );
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex, "DAO.DeleteEmployeeServiceHistory", "Error");
                throw;
            }
        }

        #endregion

        #region ===== HELPERS =====
        public static DataRow GetEmployeeServiceHistory(string employeeLoginId, int institutionId)
        {
            try
            {
                SqlParameter[] prms = {
        new SqlParameter("@Employee_Login_ID", employeeLoginId),
        new SqlParameter("@InstitutionCode", institutionId)
    };

                DataTable dt = SQLHelper.ExecuteStoredProcedure("spGetEmployeeServiceHistory", prms);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
            catch (Exception ex)
            {

                ExceptionLogger.Log(ex, "DAO.GetEmployeeServiceHistory", "Error");


                throw;
            }

        }

    

        private static string NormalizeGender(string gender)
        {
            if (string.IsNullOrWhiteSpace(gender)) return null;

            gender = gender.Trim().ToUpperInvariant();
            if (gender == "M" || gender == "MALE") return "M";
            if (gender == "F" || gender == "FEMALE") return "F";
            return "O";
        }

        #endregion
    }
}
