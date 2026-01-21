using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DteAffiliation.Helper
{
    public class InstitutionDao
    {
        public static DataTable GetBasicDetails(int instCode)
        {
            return SQLHelper.ExecuteDataTable(
                "SELECT * FROM dte.Tb_Institution_BasicDetails WHERE Inst_Code=@Inst",CommandType.Text,
                new SqlParameter("@Inst", instCode)
            );
        }

        public static DataTable GetMoreInfo(int instCode)
        {
            return SQLHelper.ExecuteDataTable(
                "SELECT * FROM dte.Tb_Institution_MoreInfo WHERE Inst_Code=@Inst",CommandType.Text,
                new SqlParameter("@Inst", instCode)
            );
        }

        public static void SaveBasicDetails(params SqlParameter[] prms)
        {
            SQLHelper.ExecuteNonQuery("dte.spUpsertInstitutionBasicDetails", prms);
        }

        public static void SaveMoreInfo(params SqlParameter[] prms)
        {
            SQLHelper.ExecuteNonQuery("dte.spUpsertInstitutionMoreInfo", prms);
        }
    }
}