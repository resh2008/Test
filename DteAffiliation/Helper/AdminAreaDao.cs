using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace DteAffiliation.Helper
{
    public class AdminAreaDao
    {
        /* =========================================================
            GET – Active Administrative Areas (with Deficiency)
            ========================================================= */
        public static DataTable GetAdministrativeAreas(int instCode)
        {
            return SQLHelper.ExecuteDataTable(
                @"SELECT 
                A.AdminArea_ID,
                A.Room_Id_Name,
                A.RoomType_Rid,
                RT.RoomName,
                A.Area_Sqm,
                A.Expected_Area_Sqm,
                A.Deficiency,
                A.Building_Name,
                A.Building_Number,
                A.Flooring_Status,
                A.Wall_Paint_Status,
                A.Electrical_Status,
                A.Furniture_Status
              FROM dte.AdministrativeArea A
              INNER JOIN dte.RoomType RT ON RT.Rid = A.RoomType_Rid
              WHERE A.Inst_Code = @Inst_Code
                AND A.Is_Active = 1
              ORDER BY A.AdminArea_ID",CommandType.Text,
                new SqlParameter("@Inst_Code", instCode)
            );
        }

        /* =========================================================
           GET – Room Types (Master)
           ========================================================= */
        public static DataTable GetRoomTypes()
        {
            return SQLHelper.ExecuteDataTable(
                @"SELECT 
            Rid,
            RoomName,
            Expected_Area_Sqm
          FROM dte.RoomType
          WHERE Is_Active = 1
          ORDER BY RoomName",
                CommandType.Text
            );  
        }


        /* =========================================================
           INSERT / UPDATE – Administrative Area
           ========================================================= */
        public static void SaveAdministrativeArea(
    int adminAreaId,
    int instCode,
    string roomIdName,
    int roomTypeRid,
    decimal areaSqm,
    string buildingName,
    string buildingNumber,
    string flooringStatus,
    string wallPaintStatus,
    string electricalStatus,
    string furnitureStatus)
        {
            SQLHelper.ExecuteNonQuery(
                "dte.spUpsertAdministrativeArea",
                

                new SqlParameter("@AdminArea_ID", adminAreaId == 0 ? (object)DBNull.Value : adminAreaId),
                new SqlParameter("@Inst_Code", instCode),
                new SqlParameter("@Room_Id_Name", roomIdName),
                new SqlParameter("@RoomType_Rid", roomTypeRid),
                new SqlParameter("@Area_Sqm", areaSqm == 0 ? (object)DBNull.Value : areaSqm),
                new SqlParameter("@Building_Name", buildingName),
                new SqlParameter("@Building_Number",
                    string.IsNullOrWhiteSpace(buildingNumber) ? (object)DBNull.Value : buildingNumber),
                new SqlParameter("@Flooring_Status", flooringStatus),
                new SqlParameter("@Wall_Paint_Status", wallPaintStatus),
                new SqlParameter("@Electrical_Status", electricalStatus),
                new SqlParameter("@Furniture_Status", furnitureStatus)
            );
        }

        /* =========================================================
           SOFT DELETE – Administrative Area
           ========================================================= */
        public static void SoftDeleteAdministrativeArea(int adminAreaId, int instCode)
        {
            SQLHelper.ExecuteNonQuery(
                "dte.spSoftDeleteAdministrativeArea",
               
                new SqlParameter("@AdminArea_ID", adminAreaId),
                new SqlParameter("@Inst_Code", instCode)
            );
        }

        /* =========================================================
           GET – Summary View (For Annexure / Reports)
           ========================================================= */
        public static DataTable GetAdministrativeAreaSummary(int instCode)
        {
            return SQLHelper.ExecuteDataTable(
                @"SELECT 
                ROW_NUMBER() OVER (ORDER BY A.AdminArea_ID) AS SrNo,
                RT.RoomName AS Particulars,
                A.Area_Sqm AS Actual_Area_Sqm,
                A.Expected_Area_Sqm,
                A.Deficiency
              FROM dte.AdministrativeArea A
              INNER JOIN dte.RoomType RT ON RT.Rid = A.RoomType_Rid
              WHERE A.Inst_Code = @Inst_Code
                AND A.Is_Active = 1",CommandType.Text,
                new SqlParameter("@Inst_Code", instCode)
            );
        }

        //Amenities area
        public static DataTable GetAmenitiesAreas(int instCode)
        {
            return SQLHelper.ExecuteDataTable(
                "dte.spGetAmenitiesAreas",
                CommandType.StoredProcedure,
                new SqlParameter("@Inst_Code", instCode)
            );
        }


        public static void SaveAmenitiesArea(
    int id,
    int instCode,
    string roomIdName,
    int roomTypeId,
    decimal area,
    string buildingName,
    string buildingNumber,
    string flooring,
    string wall,
    string electrical,
    string furniture,
    string ac)
        {
            SQLHelper.ExecuteNonQuery(
                "dte.spSaveAmenitiesArea",
                new SqlParameter("@AmenitiesArea_ID", id),
                new SqlParameter("@Inst_Code", instCode),
                new SqlParameter("@Room_Id_Name", roomIdName),
                new SqlParameter("@RoomType_Rid", roomTypeId),
                new SqlParameter("@Area_Sqm", area),
                new SqlParameter("@Building_Name", buildingName),
                new SqlParameter("@Building_Number", buildingNumber),
                new SqlParameter("@Flooring_Status", flooring),
                new SqlParameter("@Wall_Paint_Status", wall),
                new SqlParameter("@Electrical_Status", electrical),
                new SqlParameter("@Furniture_Status", furniture),
                new SqlParameter("@AirConditioning_Status", ac)
            );
        }

        public static void SoftDeleteAmenitiesArea(int id, int instCode)
        {
            SQLHelper.ExecuteNonQuery(
                "dte.spSoftDeleteAmenitiesArea",
                new SqlParameter("@AmenitiesArea_ID", id),
                new SqlParameter("@Inst_Code", instCode)
            );
        }


    }
}