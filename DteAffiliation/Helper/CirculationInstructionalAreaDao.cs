using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DteAffiliation.Helper
{
    
        public class CirculationInstructionalAreaDao
        {
            #region ========= CIRCULATION AREA =========

            public static DataTable GetCirculationAreas(int instCode)
            {
                SqlParameter[] prm =
                {
                new SqlParameter("@Inst_Code", instCode)
            };

                return SQLHelper.ExecuteDataTable(
                    "dte.spGetCirculationAreas",
                    CommandType.StoredProcedure,
                    prm
                );
            }

        public static void SaveCirculationArea(
            int circulationId,
int instCode,
string areaType,
decimal? avgCarpetArea,
string flooring,
string painting,
string electrification,
string buildingName,
string buildingNumber)
        {
            SqlParameter[] prm =
            {
        new SqlParameter("@Circulation_ID",circulationId),
        new SqlParameter("@Inst_Code", instCode),
        new SqlParameter("@Area_Type", areaType),
        new SqlParameter("@Average_Carpet_Area",
            avgCarpetArea.HasValue ? (object)avgCarpetArea.Value : DBNull.Value),
        new SqlParameter("@Flooring", flooring),
        new SqlParameter("@Painting", painting),
        new SqlParameter("@Electrification", electrification),
        new SqlParameter("@Building_Name", buildingName),
        new SqlParameter("@Building_Number", buildingNumber)
    };

            SQLHelper.ExecuteNonQuery(
                "dte.spUpsertCirculationArea",
                CommandType.StoredProcedure,
                prm
            );
        }


        public static void DeleteCirculationArea(int circulationId)
            {
                SqlParameter[] prm =
                {
                new SqlParameter("@Circulation_ID", circulationId)
            };

                SQLHelper.ExecuteNonQuery(
                    "dte.spSoftDeleteCirculationArea",
                    CommandType.StoredProcedure,
                    prm
                );
            }

            #endregion

            #region ========= INSTRUCTIONAL AREA =========




            public static DataTable GetInstructionalAreas(int instCode)
            {
                SqlParameter[] prm =
                {
                new SqlParameter("@Inst_Code", instCode)
            };

                return SQLHelper.ExecuteDataTable(
                    "dte.spGetInstructionalArea",
                    CommandType.StoredProcedure,
                    prm
                );
            }






        public static DataTable GetRoomTypes()
        {
            return SQLHelper.ExecuteDataTable(
                "SELECT Rid, Room_Type FROM dte.Tb_InstructionalArea_Norms ORDER BY Rid",
                CommandType.Text
            );
        }

        public static void SaveInstructionalArea(
      int instructionalId,
      int instCode,
      string roomTypeRid,
      string roomId,
      decimal areaSqm,
      string buildingName,
      string buildingNumber,
      string flooring,
      string painting,
      string electrification)
        {
            SqlParameter[] prm =
            {
        new SqlParameter("@Instructional_ID", instructionalId), // ✅ FIX
        new SqlParameter("@Inst_Code", instCode),
        new SqlParameter("@RoomType_Rid", roomTypeRid),
        new SqlParameter("@Room_Id", roomId),
        new SqlParameter("@Area_Sqm", areaSqm),
        new SqlParameter("@Building_Name", buildingName),
        new SqlParameter("@Building_Number", buildingNumber),
        new SqlParameter("@Flooring_Status", flooring),
        new SqlParameter("@Painting_Status", painting),
        new SqlParameter("@Electrification_Status", electrification)
    };

            SQLHelper.ExecuteNonQuery(
                "dte.spUpsertInstructionalArea",
                CommandType.StoredProcedure,
                prm
            );
        }


        public static void DeleteInstructionalArea(int instructionalId)
            {
                SqlParameter[] prm =
                {
                new SqlParameter("@Instructional_ID", instructionalId)
            };

                SQLHelper.ExecuteNonQuery(
                    "dte.spSoftDeleteInstructionalArea",
                    CommandType.StoredProcedure,
                    prm
                );
            }

            #endregion
        }
    }
