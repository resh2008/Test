using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace DteAffiliation.Helper
{
    public class DashboardDao
    {


            public static int GetTotalColleges()
            {
                DataTable dt = SQLHelper.ExecuteStoredProcedure("spGetTotalColleges", null);
                return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["TotalColleges"]) : 0;
            }

            public static int GetTotalStudents()
            {
                DataTable dt = SQLHelper.ExecuteStoredProcedure("spGetTotalStudents", null);
                return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["TotalStudents"]) : 0;
            }

            public static DataTable GetStudentFacultyStats()
            {
                return SQLHelper.ExecuteStoredProcedure("spGetStudentFacultyStats", null);
            }

            public static int GetFaculties()
            {
                DataTable dt = SQLHelper.ExecuteStoredProcedure("spGetFacultyStats", null);
                return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["TotalFaculty"]) : 0;
            }
            public static int GetTotalFacultiesCollegeWise(int instcode)
            {
                SqlParameter[] parameters = new SqlParameter[]
              {
        new SqlParameter("@InstCode", instcode)
              };


                DataTable dt = SQLHelper.ExecuteStoredProcedure("spGetTotalFacultiesCollegewise", parameters);
                return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["Totalfaculties"]) : 0;
            }
            public static int GetTotalStudentsCollegeWise(int instcode)
            {
                SqlParameter[] parameters = new SqlParameter[]
              {
        new SqlParameter("@InstCode", instcode)
              };
                DataTable dt = SQLHelper.ExecuteStoredProcedure("spGetTotalStudentsCollegeWise", parameters);
                return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["TotalStudents"]) : 0;
            }
            public static int GetTotalFeesPaidCollegeWise(int instcode)
            {
                SqlParameter[] parameters = new SqlParameter[]
               {
        new SqlParameter("@InstCode", instcode)
               };
                DataTable dt = SQLHelper.ExecuteStoredProcedure("spGetTotalFeesPaidCollegeWise", parameters);
                return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["TotalFeesPaid"]) : 0;
            }
            public static int GetTotalBranchesCollegeWise(int instCode)
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
        new SqlParameter("@InstCode", instCode)
                };

                DataTable dt = SQLHelper.ExecuteStoredProcedure("spGetTotalBranchesCollegeWise", parameters);

                return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["TotalBranches"]) : 0;
            }
            public static DataTable GetMenusByAccessLevel(int accessLevel)
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                new SqlParameter("@AccessLevel", accessLevel)
                };

                return SQLHelper.ExecuteStoredProcedure("usp_GetMenusByAccessLevel", parameters);
            }

            public static int GetExamFeeStatus()
            {
                DataTable dt = SQLHelper.ExecuteStoredProcedure("spGetExamFeeStatus", null);
                return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["TotalFeesPaid"]) : 0;
            }
        }
    }
