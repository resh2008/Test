using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Data;

namespace DteAffiliation.Helper
{
   
        public class LibBookDao
        {
            // Assumes SQLHelper.ExecuteDataTableStoredProcedure and ExecuteNonQueryStoredProcedure exist in your project
            public DataTable GetLibraryBooks(string collegeCode, int academicYear)
            {
                var prms = new SqlParameter[]
                {
                new SqlParameter("@CollegeCode", collegeCode),
                new SqlParameter("@AcademicYear", academicYear)
                };
                return SQLHelper.ExecuteStoredProcedure("dte.sp_GetLibraryBookDetails", prms);
            }
        public DataTable GetProgrammesByInstitution(int instCode)
        {
            return SQLHelper.ExecuteDataTable(
                "spGetProgrammesByInstitution",
                CommandType.StoredProcedure,
                new SqlParameter("@Inst_Code", instCode)
            );
        }

        public DataTable GetLibraryBookByProgramme(string collegeCode, int academicYear)
            {
                var prms = new SqlParameter[]
                {
                new SqlParameter("@CollegeCode", collegeCode),
                new SqlParameter("@AcademicYear", academicYear),
              
                };
                return SQLHelper.ExecuteStoredProcedure("dbo.sp_GetLibraryBookByProgramme", prms);
            }



        public int SaveLibraryBook(
string collegeCode,
int academicYear,
string programmeCode,
int? general,
int? worldBank,
int? scst,
int? others,
int? volumes,
int? titles,
int? eVolumes,
int? eTitles,
string userName)
        {
            var pRows = new SqlParameter("@RowsAffected", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] prms =
            {
        new SqlParameter("@CollegeCode", collegeCode),
        new SqlParameter("@AcademicYear", academicYear),
        new SqlParameter("@ProgrammeCode", (object)programmeCode ?? DBNull.Value),

        new SqlParameter("@General", (object)general ?? DBNull.Value),
        new SqlParameter("@WorldBank", (object)worldBank ?? DBNull.Value),
        new SqlParameter("@SCST", (object)scst ?? DBNull.Value),
        new SqlParameter("@Others", (object)others ?? DBNull.Value),
        new SqlParameter("@Volumes", (object)volumes ?? DBNull.Value),
        new SqlParameter("@Titles", (object)titles ?? DBNull.Value),
        new SqlParameter("@EBookVolumes", (object)eVolumes ?? DBNull.Value),
        new SqlParameter("@EBookTitles", (object)eTitles ?? DBNull.Value),
        new SqlParameter("@UserName", (object)userName ?? DBNull.Value),

        // ✅ THIS WAS MISSING
        pRows
    };

            SQLHelper.ExecuteNonQuery("dte.sp_SaveLibraryBookDetails", prms);

            return Convert.ToInt32(pRows.Value);
        }

    }
}
