using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Data;

namespace DteAffiliation.Helper
{
    public class LabAreaDao
    {


        public DataTable GetLabAreas(string collegeCode)
        {
            SqlParameter[] p = {
            new SqlParameter("@CollegeCode", collegeCode)
        };
            return SQLHelper.ExecuteDataTable("spGetLabAreas", p);
        }



        public int InsertLabArea(string dept, string room, decimal area, string remarks, string college, string createdBy)
        {
            SqlParameter[] p = {
        new SqlParameter("@DepartmentName", dept ?? (object)DBNull.Value),
        new SqlParameter("@RoomName", room ?? (object)DBNull.Value),
        new SqlParameter("@Area", area),
        new SqlParameter("@Remarks", remarks ?? (object)DBNull.Value),
        new SqlParameter("@CollegeCode", college ?? (object)DBNull.Value),
        new SqlParameter("@CreatedBy", createdBy ?? (object)DBNull.Value)
    };

            return SQLHelper.ExecuteNonQuery("spInsertLabArea", p);
        }

        public int DeleteLabArea(int id)
        {
            SqlParameter[] p = {
                new SqlParameter("@LabAreaID", id)
        };
            return SQLHelper.ExecuteNonQuery("spDeleteLabArea", p);
        }
    }

}
