using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DteAffiliation.Helper
{
    public class BuildingBean
    {
        public int InstCode { get; set; }

        public string Status { get; set; }

        public decimal BuiltupReady { get; set; }

        public decimal Amenities { get; set; }

        public decimal Instructional { get; set; }

        public decimal Administrative { get; set; }

        public decimal Circulation { get; set; }

        public decimal Planned { get; set; }

        public string PrivateLease { get; set; }

        public string NBC { get; set; }

        public string Activities { get; set; }
    }

    public class BuildingDao
        {
        public static DataTable GetBuildingDetails(int instCode)
        {
            SqlParameter[] p =
            {
        new SqlParameter("@Inst_Code", instCode)
    };

            return SQLHelper.ExecuteDataTable(
                "spGetBuildingDetails",
                CommandType.StoredProcedure,
                p
            );
        }


        public static void SaveBuildingDetails(BuildingBean b)
            {
                SqlParameter[] p =
                {
                new SqlParameter("@Inst_Code", b.InstCode),
                new SqlParameter("@Building_Status", b.Status),
                new SqlParameter("@Total_Builtup_Ready", b.BuiltupReady),
                new SqlParameter("@Total_Carpet_Amenities", b.Amenities),
                new SqlParameter("@Total_Carpet_Instructional", b.Instructional),
                new SqlParameter("@Total_Carpet_Administrative", b.Administrative),
                new SqlParameter("@Access_Circulation_Area", b.Circulation),
                new SqlParameter("@Total_Builtup_Planned", b.Planned),
                new SqlParameter("@Is_Private_Lease", b.PrivateLease),
                new SqlParameter("@NBC_Norms", b.NBC),
                new SqlParameter("@Other_Activities", b.Activities)
            };

                SQLHelper.ExecuteNonQuery("spSaveBuildingDetails", p);
            }

        public static DataTable GetBuildingMoreInfo(int buildingId)
        {
            SqlParameter[] p =
            {
        new SqlParameter("@Building_ID", buildingId)
    };

            return SQLHelper.ExecuteDataTable(
                "spGetBuildingMoreInfo",
                CommandType.StoredProcedure,
                p
            );
        }


        public static void SaveBuildingMoreInfo(SqlParameter[] p)
            {
                SQLHelper.ExecuteNonQuery("spSaveBuildingMoreInfo", p);
            }

            public static void SoftDeleteMoreInfo(int infoId)
            {
                SQLHelper.ExecuteNonQuery(
                    "spDeleteBuildingMoreInfo",
                    new SqlParameter("@Info_ID", infoId)
                );
            }
        }
    }
