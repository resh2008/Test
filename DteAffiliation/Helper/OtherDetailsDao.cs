using System.Data;
using System.Data.SqlClient;
using DteAffiliation.Helper;

namespace DteAffiliation.Dao
{
    public static class OtherDetailsDao
    {
        /* =====================================================
           OTHER DETAILS
           ===================================================== */

        public static DataTable GetOtherDetails(string instCode, int academicYrId)
        {
            return SQLHelper.ExecuteDataTable(
                "dte.spGet_DTE_OtherDetails",
                CommandType.StoredProcedure,
                new SqlParameter("@Inst_Code", instCode),
                new SqlParameter("@Academic_YrID", academicYrId)
            );
        }

        public static void SaveOtherDetails(
            string instCode,
            int academicYrId,
            int listOfFacultyUploaded,
            int facultyPaidAsPerScale,
            int operatingFromPermanentSite,
            int policiesUploaded,
            int intakeDisplayed)
        {
            SQLHelper.ExecuteNonQuery(
                "dte.spSave_DTE_OtherDetails",
               
                new SqlParameter("@Inst_Code", instCode),
                new SqlParameter("@Academic_YrID", academicYrId),
                new SqlParameter("@ListOfFacultyUploaded", listOfFacultyUploaded),
                new SqlParameter("@FacultyPaidAsPerScale", facultyPaidAsPerScale),
                new SqlParameter("@OperatingFromPermanentSite", operatingFromPermanentSite),
                new SqlParameter("@PoliciesUploaded", policiesUploaded),
                new SqlParameter("@IntakeDisplayed", intakeDisplayed)
            );
        }

        /* =====================================================
           ANTI RAGGING
           ===================================================== */

        public static DataTable GetAntiRaggingDetails(string instCode, int academicYrId)
        {
            return SQLHelper.ExecuteDataTable(
                "dte.spGet_DTE_AntiRaggingDetails",
                CommandType.StoredProcedure,
                new SqlParameter("@Inst_Code", instCode),
                new SqlParameter("@Academic_YrID", academicYrId)
            );
        }

        public static void SaveAntiRaggingDetails(
            string instCode,
            int academicYrId,
            int antiRaggingCommittee,
            int antiRaggingSquad,
            int undertakingFromStudents,
            int counselorsAppointed,
            int undertakingFromParents,
            int hostelStudentsUndertaking,
            int hostelParentsUndertaking)
        {
            SQLHelper.ExecuteNonQuery(
                "dte.spSave_DTE_AntiRaggingDetails",
               
                new SqlParameter("@Inst_Code", instCode),
                new SqlParameter("@Academic_YrID", academicYrId),
                new SqlParameter("@AntiRaggingCommittee", antiRaggingCommittee),
                new SqlParameter("@AntiRaggingSquad", antiRaggingSquad),
                new SqlParameter("@UndertakingFromStudents", undertakingFromStudents),
                new SqlParameter("@CounselorsAppointed", counselorsAppointed),
                new SqlParameter("@UndertakingFromParents", undertakingFromParents),
                new SqlParameter("@HostelStudentsUndertaking", hostelStudentsUndertaking),
                new SqlParameter("@HostelParentsUndertaking", hostelParentsUndertaking)
            );
        }
    }
}
