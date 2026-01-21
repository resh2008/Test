using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;


namespace DteAffiliation.Helper
{
    public class CommitteeDao
    {


      
            public static DataTable Get(string type, int inst, int year)
            {
                return SQLHelper.ExecuteDataTable(
                    "dte.spGetCommitteeDetails",
                    CommandType.StoredProcedure,
                    new SqlParameter("@CommitteeType", type),
                    new SqlParameter("@InstCode", inst),
                    new SqlParameter("@AcademicYearID", year)
                );
            }

            public static void Insert(
                string type, string orderRef, object date,
                string name, string profession, string associated,
                string mobile, string email,
                int inst, int year)
            {
                SQLHelper.ExecuteNonQuery(
                    "dte.spInsertCommitteeDetails",
                    new SqlParameter("@CommitteeType", type),
                    new SqlParameter("@OrderRefNo", orderRef),
                    new SqlParameter("@AppointmentDate", date),
                    new SqlParameter("@MemberName", name),
                    new SqlParameter("@Profession", profession),
                    new SqlParameter("@AssociatedWith", associated),
                    new SqlParameter("@MobileNo", mobile),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@InstCode", inst),
                    new SqlParameter("@AcademicYearID", year)
                );
            }
        public static void Update(
      int committeeId,
      string committeeType,
      string orderRef,
      object appointmentDate,
      string memberName,
      string profession,
      string associatedWith,
      string mobile,
      string email,
      int instCode,
      int year)
        {
            SQLHelper.ExecuteNonQuery(
                "dte.spSaveCommitteeDetails",
                new SqlParameter("@CommitteeID", committeeId),
                new SqlParameter("@CommitteeType", committeeType),
                new SqlParameter("@OrderRefNo", orderRef),
                new SqlParameter("@AppointmentDate", appointmentDate ?? DBNull.Value),
                new SqlParameter("@MemberName", memberName),
                new SqlParameter("@Profession", (object)profession ?? DBNull.Value),
                new SqlParameter("@AssociatedWith", (object)associatedWith ?? DBNull.Value),
                new SqlParameter("@MobileNo", (object)mobile ?? DBNull.Value),
                new SqlParameter("@EmailID", (object)email ?? DBNull.Value),
                new SqlParameter("@Inst_Code", instCode),
                new SqlParameter("@AcademicYear_ID", year)
            );
        }

        public static void Delete(int id)
            {
                SQLHelper.ExecuteNonQuery(
                    "dte.spDeleteAntiRaggingCommittee",
                    new SqlParameter("@CommitteeID", id)
                );
            }
        }
    }


