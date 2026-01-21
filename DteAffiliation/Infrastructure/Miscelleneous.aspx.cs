using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DteAffiliation.Infrastructure
{
    public partial class Miscelleneous : System.Web.UI.Page
    {
        private static readonly string ConnStr =
           ConfigurationManager.ConnectionStrings["DBC"].ConnectionString;

        // ✅ Uses AcademicYearID from Session
        private const string Q_SELECT = @"
            SELECT TOP 1 *
            FROM dte.DTE_Misc_Facilities
            WHERE Inst_Code = @Inst
              AND Program_Code = @Prog
              AND AcademicYearID = @AcademicYearID
            ORDER BY Misc_ID DESC;";

        // ✅ Includes AcademicYearID in both UPDATE and INSERT
        private const string Q_UPSERT = @"
            IF EXISTS (
                SELECT 1
                FROM dte.DTE_Misc_Facilities
                WHERE Inst_Code=@Inst
                  AND Program_Code=@Prog
                  AND AcademicYearID=@AcademicYearID
            )
            BEGIN
                UPDATE dte.DTE_Misc_Facilities
                SET Internet_Principal=@Internet_Principal,
                    Internet_Office=@Internet_Office,
                    Photocopier=@Photocopier,
                    CCTV=@CCTV,
                    ELearning=@ELearning,
                    Biometric_Aadhar=@Biometric_Aadhar,
                    AntiRagging=@AntiRagging,
                    WomenProtection=@WomenProtection,

                    PlayGround=@PlayGround,
                    IndoorGames=@IndoorGames,
                    Gymnasium=@Gymnasium,
                    MedicalOfficer=@MedicalOfficer,

                    AluminiAssociation=@AluminiAssociation,
                    PlacementTraining=@PlacementTraining,

                    UpdatedBy=@User,
                    UpdatedOn=GETDATE()
                WHERE Inst_Code=@Inst
                  AND Program_Code=@Prog
                  AND AcademicYearID=@AcademicYearID;
            END
            ELSE
            BEGIN
                INSERT INTO dte.DTE_Misc_Facilities
                (
                    Inst_Code, Program_Code, AcademicYearID,
                    Internet_Principal, Internet_Office, Photocopier, CCTV, ELearning,
                    Biometric_Aadhar, AntiRagging, WomenProtection,
                    PlayGround, IndoorGames, Gymnasium, MedicalOfficer,
                    AluminiAssociation, PlacementTraining,
                    CreatedBy, CreatedOn
                )
                VALUES
                (
                    @Inst, @Prog, @AcademicYearID,
                    @Internet_Principal, @Internet_Office, @Photocopier, @CCTV, @ELearning,
                    @Biometric_Aadhar, @AntiRagging, @WomenProtection,
                    @PlayGround, @IndoorGames, @Gymnasium, @MedicalOfficer,
                    @AluminiAssociation, @PlacementTraining,
                    @User, GETDATE()
                );
            END";

        private string InstCode =>
           Convert.ToString(Session["CollegeCode"] ?? Session["Inst_Code"] ?? Session["InstCode"] ?? "").Trim();

        private string EmpId =>
            Convert.ToString(Session["EmployeeId"] ?? Session["Employee_ID"] ?? Session["EmpId"] ?? "").Trim();

        private string Username =>
            Convert.ToString(Session["Username"] ?? Session["UserName"] ?? "").Trim();
        // If Program_Code is NOT stored in Session, we derive it from Employee login
        private string ProgramCode
        {
            get
            {
                // 1) Try session first (if you store it anywhere)
                string p = Convert.ToString(Session["Program_Code"] ?? Session["ProgramCode"] ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(p)) return p;

                // 2) Else derive from logged-in employee
                return GetProgramCodeForEmployee(EmpId);
            }
        }
        private const string Q_GET_PROGRAM_BY_EMP = @"
                    SELECT TOP 1 LTRIM(RTRIM(CONVERT(NVARCHAR(50), Program_Code))) AS Program_Code
                    FROM dbo.Tb_Employee
                    WHERE LTRIM(RTRIM(CONVERT(NVARCHAR(50), Employee_ID))) = LTRIM(RTRIM(@EmpId));";

        private string GetProgramCodeForEmployee(string empId)
        {
            if (string.IsNullOrWhiteSpace(empId)) return "";

            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(Q_GET_PROGRAM_BY_EMP, con))
            {
                cmd.Parameters.AddWithValue("@EmpId", empId);
                con.Open();
                object val = cmd.ExecuteScalar();
                return Convert.ToString(val ?? "").Trim();
            }
        }


        // ✅ AcademicYearID from Site.Master session
        private int AcademicYearID
        {
            get
            {
                int id;
                return int.TryParse(Convert.ToString(Session["AcademicYearID"] ?? "0"), out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                hdfUsername.Value = Username;
                LoadExisting();
            }
        }

        private bool ValidateContext()
        {
            lblMsg.ForeColor = System.Drawing.Color.Red;

            if (string.IsNullOrWhiteSpace(InstCode))
            {
                lblMsg.Text = "Session missing: CollegeCode not found. Please login again.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(ProgramCode))
            {
                lblMsg.Text = "Program not mapped for this employee. Please check Tb_Employee.Program_Code.";
                return false;
            }

            if (AcademicYearID <= 0)
            {
                lblMsg.Text = "Please select Academic Year from the top dropdown and try again.";
                return false;
            }

            return true;
        }


        private void LoadExisting()
        {
            lblMsg.Text = "";
            if (!ValidateContext()) return;

            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(Q_SELECT, con))
            {
                cmd.Parameters.AddWithValue("@Inst", InstCode);
                cmd.Parameters.AddWithValue("@Prog", ProgramCode);
                cmd.Parameters.AddWithValue("@AcademicYearID", AcademicYearID);

                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        SetRBL(rblInternetPrincipal, dr["Internet_Principal"]);
                        SetRBL(rblInternetOffice, dr["Internet_Office"]);
                        SetRBL(rblPhotocopier, dr["Photocopier"]);
                        SetRBL(rblCCTV, dr["CCTV"]);
                        SetRBL(rblELearning, dr["ELearning"]);
                        SetRBL(rblBiometric, dr["Biometric_Aadhar"]);
                        SetRBL(rblAntiRagging, dr["AntiRagging"]);
                        SetRBL(rblWomenProtection, dr["WomenProtection"]);

                        SetRBL(rblPlayGround, dr["PlayGround"]);
                        SetRBL(rblIndoorGames, dr["IndoorGames"]);
                        SetRBL(rblGymnasium, dr["Gymnasium"]);
                        SetRBL(rblMedicalOfficer, dr["MedicalOfficer"]);

                        SetRBL(rblAlumini, dr["AluminiAssociation"]);
                        SetRBL(rblPlacement, dr["PlacementTraining"]);
                    }
                    // else: keep defaults from markup ("No")
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            if (!ValidateContext()) return;

            try
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand(Q_UPSERT, con))
                {
                    cmd.Parameters.AddWithValue("@Inst", InstCode);
                    cmd.Parameters.AddWithValue("@Prog", ProgramCode);
                    cmd.Parameters.AddWithValue("@AcademicYearID", AcademicYearID);

                    cmd.Parameters.AddWithValue("@Internet_Principal", GetYN(rblInternetPrincipal));
                    cmd.Parameters.AddWithValue("@Internet_Office", GetYN(rblInternetOffice));
                    cmd.Parameters.AddWithValue("@Photocopier", GetYN(rblPhotocopier));
                    cmd.Parameters.AddWithValue("@CCTV", GetYN(rblCCTV));
                    cmd.Parameters.AddWithValue("@ELearning", GetYN(rblELearning));
                    cmd.Parameters.AddWithValue("@Biometric_Aadhar", GetYN(rblBiometric));
                    cmd.Parameters.AddWithValue("@AntiRagging", GetYN(rblAntiRagging));
                    cmd.Parameters.AddWithValue("@WomenProtection", GetYN(rblWomenProtection));

                    cmd.Parameters.AddWithValue("@PlayGround", GetYN(rblPlayGround));
                    cmd.Parameters.AddWithValue("@IndoorGames", GetYN(rblIndoorGames));
                    cmd.Parameters.AddWithValue("@Gymnasium", GetYN(rblGymnasium));
                    cmd.Parameters.AddWithValue("@MedicalOfficer", GetYN(rblMedicalOfficer));

                    cmd.Parameters.AddWithValue("@AluminiAssociation", GetYN(rblAlumini));
                    cmd.Parameters.AddWithValue("@PlacementTraining", GetYN(rblPlacement));

                    cmd.Parameters.AddWithValue("@User", hdfUsername.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMsg.ForeColor = System.Drawing.Color.Green;
                lblMsg.Text = "Saved successfully.";
            }
            catch (Exception ex)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Save failed: " + ex.Message;
            }
        }

        private static string GetYN(RadioButtonList rbl)
        {
            return string.IsNullOrWhiteSpace(rbl.SelectedValue) ? "N" : rbl.SelectedValue;
        }

        private static void SetRBL(RadioButtonList rbl, object dbVal)
        {
            string v = Convert.ToString(dbVal ?? "N");
            if (v != "Y") v = "N";

            rbl.ClearSelection();
            ListItem it = rbl.Items.FindByValue(v);
            if (it != null) it.Selected = true;
        }


    }
}




