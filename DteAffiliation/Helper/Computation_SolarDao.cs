using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DteAffiliation.Helper
{
    public class Computation_SolarDao
    {
        public static void SaveComputation( SqlParameter[] prm)
        {
            SQLHelper.ExecuteNonQuery("dte.spUpsertComputationalFacilities", prm);
        }

        public static void SaveSolar( SqlParameter[] prm)
        {
            SQLHelper.ExecuteNonQuery("dte.spUpsertSolarEnergy", prm);
        }


        public static DataTable GetComputationalByInst(int instCode)
        {
            SqlParameter[] prm =
            {
        new SqlParameter("@Inst_Code", instCode)
    };

            return SQLHelper.ExecuteDataTable(
                "SELECT * FROM dte.Tb_ComputationalFacilities WHERE Inst_Code=@Inst_Code",
                prm,
                CommandType.Text
            );
        }

        public static DataTable GetSolarByInst(int instCode)
        {
            SqlParameter[] prm =
            {
        new SqlParameter("@Inst_Code", instCode)
    };

            return SQLHelper.ExecuteDataTable(
                "SELECT * FROM dte.Tb_SolarEnergyDetails WHERE Inst_Code=@Inst_Code",
                prm,
                CommandType.Text
            );
        }


    }
}