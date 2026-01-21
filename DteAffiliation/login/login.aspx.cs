using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using DteAffiliation.Helper;   // LoginDao namespace

namespace DteAffiliation.login
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblError.Visible = false;
                lblMessage.Visible = false;
                LoadCaptcha();
            }
        }

        // ================= CAPTCHA =================
        private string GenerateCaptchaText()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            Random rnd = new Random();
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[rnd.Next(s.Length)]).ToArray());
        }

        private void LoadCaptcha()
        {
            string captcha = GenerateCaptchaText().ToUpper();  // FORCE CAPS
            Session["Captcha"] = captcha;
            lblCaptcha.Text = captcha;
            lblCaptchaError.Text = "";
        }


        protected void btnRefreshCaptcha_Click(object sender, EventArgs e)
        {
            LoadCaptcha();
        }

        // ================= HASHING =================
       
        private bool CheckFirstTimeLogin(string userType, string username)
        {
            // This method will:
            // 1. Query the respective table for IsFirstLogin bit
            // 2. If true, store username & userType in session
            // 3. Redirect to ForgotPassword.aspx
            // 4. Return true if redirected (stop normal flow)

            bool isFirstLogin = false;

            if (userType == "S") // Student
            {

                isFirstLogin = LoginDao.CheckFirstLoginStudent("spCheckFirstLogin_Student", username);

            }
            else if (userType == "E") // Employee
            {
                isFirstLogin = LoginDao.CheckFirstLoginEmployee("spCheckFirstLogin_Employee", username);
            }
            else if (userType == "I") // Institution
            {
                isFirstLogin = LoginDao.CheckFirstLoginInstitution("spCheckFirstLogin_Institution", username);
            }

            if (isFirstLogin)
            {
                // Store username & type for ForgotPassword.aspx
                Session["FirstLoginUser"] = username;
                Session["FirstLoginType"] = userType;

                Response.Redirect("~/login/ForgotPassword.aspx");
                return true; // stop further login process
            }

            return false;
        }
        // ================= LOGIN =================
        protected void btnLoginUnified_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            string ip = GetClientIp();
            string ua = Request.UserAgent ?? "";

            // CAPTCHA
            if (Session["Captcha"] == null || txtCaptcha.Text.Trim() != Session["Captcha"].ToString())
            {
                lblCaptchaError.Text = "Invalid CAPTCHA. Please try again.";
                LoadCaptcha();
                return;
            }

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Enter username and password.";
                return;
            }

            try
            {
                DataTable dt = LoginDao.GetUserLoginUnified(username, ip);

                if (dt == null || dt.Rows.Count == 0)
                {
                    lblError.Text = "Invalid Username or Password.";
                    LoadCaptcha();

                    // AUDIT: Unknown user — if you can’t map userId/usertype here, skip or create a lookup by username.
                    // (Recommended: add a DAO method to try map username -> (UserType, Id) quickly and then log a failed attempt.)
                    return;
                }

                DataRow dr = dt.Rows[0];
                string userType = dr["UserType"].ToString();   // "S" | "E" | "I"
                bool isActive = Convert.ToBoolean(dr["Is_Active"]);

                // Resolve IDs for audit now (if possible)
                int resolvedUserId = 0;   // Student_ID or Employee_ID
                string loginName = username;

                // Your dataset here usually also contains IDs — if not, we’ll set them after loading details.
                // For Employee you said Employee_ID == username (numeric) – try parse:
                if (userType == "E")
                {
                    int.TryParse(username, NumberStyles.Integer, CultureInfo.InvariantCulture, out resolvedUserId);
                }
                else if (userType == "S")
                {
                    resolvedUserId = SecurityAuditDao.GetStudentIdByLoginName(username);
                }
                // For Student we’ll set resolvedUserId after we fetch studDetails (below).

                // Account active?
                if (!isActive)
                {
                    lblError.Text = "Your account is not active.";

                    // AUDIT: failed (inactive)
                    if (userType == "E" && resolvedUserId > 0)
                        SecurityAuditDao.RecordLoginAttempt('E', resolvedUserId, loginName, false, "inactive", ip, ua, null);

                    return;
                }

                // Check password
                byte[] storedHash = (byte[])dr["PasswordHash"];
                byte[] storedSalt = (byte[])dr["PasswordSalt"];
                byte[] enteredHash = SecurityHelper.ComputeHash(password, storedSalt);


                // 🔍 DEBUG: print computed login hash
                System.Diagnostics.Debug.WriteLine(
                    "LOGIN HASH = " + BitConverter.ToString(enteredHash)
                );

                // 🔍 DEBUG: print stored DB hash
                System.Diagnostics.Debug.WriteLine(
                    "DB HASH    = " + BitConverter.ToString(storedHash)
                );


                if (!storedHash.SequenceEqual(enteredHash))
                {
                    lblError.Text = "Invalid Username or Password.";
                    if (userType != "S") LoadCaptcha();
                    if (userType == "S" && resolvedUserId > 0)
                    {
                        // audit
                        SecurityAuditDao.RecordLoginAttempt('S', resolvedUserId, loginName, false, "bad_password", ip, Request.UserAgent ?? "", null);

                        // optional lockout increment
                        // Security.AccountLock proc we wrote earlier:
                        // SecurityAuditDao.RegisterLoginFailure('S', resolvedUserId);  // if you wrapped it
                    }
                    // AUDIT: failed (bad_password)
                    if (userType == "E" && resolvedUserId > 0)
                        SecurityAuditDao.RecordLoginAttempt('E', resolvedUserId, loginName, false, "bad_password", ip, ua, null);
                    else if (userType == "S")
                    {
                        // optional: try resolve quick and log
                    }
                    return;
                }

                // First login (OTP reset) check
                bool redirectingToFirstLogin = CheckFirstTimeLogin(userType, username);
                if (redirectingToFirstLogin)
                {
                    // We do NOT record success attempt here yet (considered a valid credential though).
                    // If you want to count as success attempt, you can log here too.
                    Session["FirstLoginUser"] = username;
                    Session["FirstLoginType"] = userType;
                    Response.Redirect("~/login/ForgotPassword.aspx");
                    return;
                }

                // SUCCESS – set session values and branch by userType
                Session["UserType"] = userType;

                if (userType == "I")
                {
                    string institutionCode = LoginDao.GetInstitutionCodeByLoginName(username);
                    if (string.IsNullOrEmpty(institutionCode))
                    {
                        lblError.Text = "Institution not found.";
                        return;
                    }

                    Session["CollegeCode"] = institutionCode;

                    DataTable instDetails = LoginDao.GetInstitutionDetails(institutionCode);
                    if (instDetails != null && instDetails.Rows.Count > 0)
                    {
                        Session["CollegeName"] = instDetails.Rows[0]["Inst_Name"].ToString();
                        Session["username"] = instDetails.Rows[0]["Principal_Name"].ToString();
                        Session["Institute_Type"] = Convert.ToInt32(instDetails.Rows[0]["Institute_Type"]);
                    }
                    else
                    {
                        Session["CollegeName"] = dr["Login_Name"].ToString();
                    }

                    // AUDIT: success attempt (institution) – optional if you track I too
                    Guid sessionId;
                    SecurityAuditDao.RecordLoginAttempt('I', 0, loginName, true, null, ip, ua, out sessionId);
                    // Start session (with userId=0 for institution unless you have an explicit numeric ID)
                    var started = SecurityAuditDao.StartSession('I', 0, loginName, ip, ua, out sessionId);
                    Session["Sec_SessionId"] = sessionId.ToString();

                    Response.Redirect("~/login/Dashboard.aspx");
                }
                else if (userType == "E")
                {
                    string instCode = LoginDao.GetInstitutionCodeByEmployeeLogin(username);
                    if (string.IsNullOrEmpty(instCode))
                    {
                        lblError.Text = "Employee details not found.";
                        return;
                    }

                    Session["CollegeCode"] = instCode;

                    DataTable EmpDetails = LoginDao.GetEmployeeDetails(instCode, username);
                    if (EmpDetails != null && EmpDetails.Rows.Count > 0)
                    {
                        Session["CollegeName"] = EmpDetails.Rows[0]["Inst_Name"].ToString();
                        Session["username"] = EmpDetails.Rows[0]["Name"].ToString();
                        Session["EmployeeId"] = username; // you said it equals Employee_ID
                        Session["EmployeeName"] = EmpDetails.Rows[0]["Name"].ToString();
                        Session["EmployeeEmail"] = EmpDetails.Rows[0]["Email"].ToString();
                        Session["DesignationName"] = EmpDetails.Rows[0]["Designation_Name"].ToString();
                        Session["Designation"] = EmpDetails.Rows[0]["EmployeeRole"].ToString();

                        // Conditional readonly by IP for designation 17/18
                        if (Session["Designation"] != null)
                        {
                            string designationName = Session["Designation"].ToString();
                            if (designationName == "17" || designationName == "18")
                            {
                                string registeredIp = dr["IP"]?.ToString();
                                string currentIp = ip;
                                Session["ReadOnlyMode"] = !string.Equals(currentIp, registeredIp, StringComparison.OrdinalIgnoreCase);
                            }
                        }
                        /*
                        // AUDIT: success + start session
                        Guid sessionId;
                        int empId = 0;
                        int.TryParse(username, out empId); // per your note Employee_ID == username
                        SecurityAuditDao.RecordLoginAttempt('E', empId, loginName, true, null, ip, ua, out sessionId);
                        var started = SecurityAuditDao.StartSession('E', empId, loginName, ip, ua, out sessionId);
                        Session["Sec_SessionId"] = sessionId.ToString();
                        */
                        Response.Redirect("~/login/Dashboard.aspx");
                    }
                    else
                    {
                        Session["CollegeName"] = dr["Login_Name"].ToString();
                        // (Optional) still log success with minimal info
                        Guid sessionId;
                        int empId = 0; int.TryParse(username, out empId);
                        SecurityAuditDao.RecordLoginAttempt('E', empId, loginName, true, null, ip, ua, out sessionId);
                        var started = SecurityAuditDao.StartSession('E', empId, loginName, ip, ua, out sessionId);
                        Session["Sec_SessionId"] = sessionId.ToString();

                        Response.Redirect("~/login/Dashboard.aspx");
                    }
                }
                else if (userType == "S")
                {
                    string instCode = LoginDao.GetInstitutionCodeByStudentEnrollment(username);
                    if (string.IsNullOrEmpty(instCode))
                    {
                        lblError.Text = "STUDENT not found.";
                        return;
                    }

                    Session["CollegeCode"] = instCode;

                    DataTable studDetails = LoginDao.GetStudentDetails(instCode, username);
                    if (studDetails != null && studDetails.Rows.Count > 0)
                    {
                        Session["CollegeName"] = studDetails.Rows[0]["Inst_Name"].ToString();
                        Session["username"] = studDetails.Rows[0]["Name"].ToString();
                        Session["Student_ID"] = studDetails.Rows[0]["Student_ID"].ToString();
                        Session["Register_Number"] = studDetails.Rows[0]["Register_Number"].ToString();
                        Session["Email_ID"] = studDetails.Rows[0]["Email_ID"].ToString();
                        Session["Mobile_Number"] = studDetails.Rows[0]["Mobile_Number"].ToString();
                        Session["Program_Code"] = studDetails.Rows[0]["Program_Code"].ToString();
                        Session["Designation"] = "0";  // Student

                        // AUDIT: success + start session
                        Guid sessionId;
                        int studentId = Convert.ToInt32(studDetails.Rows[0]["Student_ID"]);
                        SecurityAuditDao.RecordLoginAttempt('S', studentId, username, true, null, ip, ua, out sessionId);
                        var started = SecurityAuditDao.StartSession('S', studentId, username, ip, ua, out sessionId);
                        Session["Sec_SessionId"] = sessionId.ToString();

                        Response.Redirect("~/login/Dashboard.aspx");
                    }
                    else
                    {
                        lblError.Text = "STUDENT not found.";
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }


        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }

        private string GetClientIp()
        {
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (!string.IsNullOrEmpty(ip))
                return ip.Split(',')[0];

            return Request.ServerVariables["REMOTE_ADDR"];
        }
    }
}
