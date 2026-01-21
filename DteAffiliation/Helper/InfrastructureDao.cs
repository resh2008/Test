using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace DteAffiliation.Helper
{
    public class InfrastructureDao
    {
        public static DataRow GetLandDetailsByInst(int instCode)
        {
            DataTable dt = SQLHelper.ExecuteDataTable(
                "dte.spGetLandDetailsByInst",
                CommandType.StoredProcedure,
                new SqlParameter("@Inst_Code", instCode));

            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }


        //helper functions 
        private static object ToDBNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static object ToNullableInt(string value)
        {
            return int.TryParse(value, out int v) ? v : (object)DBNull.Value;
        }

        private static object ToNullableDecimal(string value)
        {
            return decimal.TryParse(value, out decimal v) ? v : (object)DBNull.Value;
        }

        private static object ToNullableDate(string value)
        {
            return DateTime.TryParse(value, out DateTime d) ? d : (object)DBNull.Value;
        }

        private static object ToNullableBit(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return DBNull.Value;
            return (value == "1" || value.ToLower() == "true") ? 1 : 0;
        }





        public static bool SaveLandDetails(
    int instCode,
    string location, string hilly, string totalArea, string fsi,
    string pieces, string area1, string area2, string area3,
    string registeredWith, string regDate,
    string lucIssuedBy, string lucDate,
    string mortgaged, string mortgagePurpose,
    string builtup, string distance, string earmarked,
    string latDeg, string latMin, string latSec,
    string lonDeg, string lonMin, string lonSec,
    string htLine, string rrrPassing,
    string ownership, string additionalLand,
    string totalAfterMerger, string offCampus,
    string updatedBy)
        {
         int rows=   SQLHelper.ExecuteNonQuery(
                "dte.spUpsertInfrastructureLandDetails",

                new SqlParameter("@Inst_Code", instCode),

                new SqlParameter("@Location", ToDBNull(location)),
                new SqlParameter("@Is_Hilly", ToNullableBit(hilly)),

                new SqlParameter("@Total_Area_Acres", ToNullableDecimal(totalArea)),
                new SqlParameter("@FSI", ToNullableDecimal(fsi)),

                new SqlParameter("@No_Of_Pieces", ToNullableInt(pieces)),
                new SqlParameter("@Piece_Area1", ToNullableDecimal(area1)),
                new SqlParameter("@Piece_Area2", ToNullableDecimal(area2)),
                new SqlParameter("@Piece_Area3", ToNullableDecimal(area3)),

                new SqlParameter("@Registered_With", ToDBNull(registeredWith)),
                new SqlParameter("@Reg_Date", ToNullableDate(regDate)),

                new SqlParameter("@LUC_Issued_By", ToDBNull(lucIssuedBy)),
                new SqlParameter("@LUC_Issued_Date", ToNullableDate(lucDate)),

                new SqlParameter("@Is_Mortgaged", ToNullableBit(mortgaged)),
                new SqlParameter("@Mortgage_Purpose", ToDBNull(mortgagePurpose)),

                new SqlParameter("@Builtup_Area_Sqm", ToNullableDecimal(builtup)),
                new SqlParameter("@Earmarked_Area", ToNullableDecimal(earmarked)),
                new SqlParameter("@Max_Distance_Km", ToNullableDecimal(distance)),

                new SqlParameter("@Lat_Deg", ToNullableInt(latDeg)),
                new SqlParameter("@Lat_Min", ToNullableInt(latMin)),
                new SqlParameter("@Lat_Sec", ToNullableDecimal(latSec)),

                new SqlParameter("@Lon_Deg", ToNullableInt(lonDeg)),
                new SqlParameter("@Lon_Min", ToNullableInt(lonMin)),
                new SqlParameter("@Lon_Sec", ToNullableDecimal(lonSec)),

                new SqlParameter("@HT_Line", ToNullableBit(htLine)),
                new SqlParameter("@RRR_Passing", ToNullableBit(rrrPassing)),

                new SqlParameter("@Ownership", ToDBNull(ownership)),
                new SqlParameter("@Additional_Land", ToNullableBit(additionalLand)),
                new SqlParameter("@Total_Land_After_Merger", ToNullableDecimal(totalAfterMerger)),
                new SqlParameter("@Off_Campus", ToNullableBit(offCampus)),

                new SqlParameter("@Updated_By", updatedBy)
            );
            return rows > 0;
        }


        public static DataTable GetLandRegistrationDetails(int instCode)
        {
            return SQLHelper.ExecuteDataTable(
                "dte.spGetLandRegistrationDetails",
                CommandType.StoredProcedure,
                new SqlParameter("@Inst_Code", instCode));
        }
        // Used for Add (+)
        public static DataTable GetLandRegistration(int instCode)
        {
            return GetLandRegistrationDetails(instCode);
        }

        // INSERT / UPDATE
        public static void UpsertLandRegistration(
            int landRegId,
            int instCode,
            string regNo,
            DateTime regDate,
            decimal area,
            string khasra,
            string plotSurvey,
            string landSituatedAt,
            string registeredName,
            string ownership,
            string landUseCert,
            string userName)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@Land_Reg_ID", landRegId),
                new SqlParameter("@Inst_Code", instCode),
                new SqlParameter("@Land_Reg_Number", regNo),
                new SqlParameter("@Reg_Date", regDate),
                new SqlParameter("@Area_Acres", area),
                new SqlParameter("@Khasra_Number", khasra),
                new SqlParameter("@Plot_Survey_Number", plotSurvey),
                new SqlParameter("@Land_Situated_At", landSituatedAt),
                new SqlParameter("@Registered_In_Name", registeredName),
                new SqlParameter("@Ownership_Type", ownership),
                new SqlParameter("@LandUseCert", landUseCert),
                new SqlParameter("@UserName", userName)
            };

            SQLHelper.ExecuteNonQuery(
                "dte.spUpsertInfrastructureLandRegistration",
                CommandType.StoredProcedure,
                p
            );
        }

        // SOFT DELETE
        public static void DeleteLandRegistration(int landRegId, string userName)
        {
            SQLHelper.ExecuteNonQuery(
                "dte.spDeleteLandRegistration",
               
                new SqlParameter("@Land_Reg_ID", landRegId),
                new SqlParameter("@UserName", userName)
            );
        }
    }
}


