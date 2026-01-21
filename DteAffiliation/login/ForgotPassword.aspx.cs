using DteAffiliation.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DteAffiliation.login
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

       
            if (!IsPostBack)
            {
                if (Session["FirstLoginUser"] != null && Session["FirstLoginType"] != null)
                {
                    hdnUserType.Value = Session["FirstLoginType"].ToString();
                    txtUsername.Text = Session["FirstLoginUser"].ToString();
                    txtUsername.ReadOnly = true;
                }

                else if (!string.IsNullOrEmpty(Request.QueryString["usertype"]))
                {
                    // ✅ fallback to querystring if session is empty
                    hdnUserType.Value = Request.QueryString["usertype"];
                    // Allow manual entry if session is missing
                    txtUsername.ReadOnly = false;
                }
                else


                {

                    hdnUserType.Value = ""; // Will be filled later from dropdown or entered
                    txtUsername.ReadOnly = false;
                }
            }

            // Preserve password fields across postbacks
            txtNewPassword.Attributes["value"] = txtNewPassword.Text;
            txtConfirmPassword.Attributes["value"] = txtConfirmPassword.Text;
        }

        protected void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            ValidatePassword(txtNewPassword.Text.Trim());
        }

        private bool ValidatePassword(string password)
        {
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,}$";

            if (string.IsNullOrWhiteSpace(password))
            {
                lblPasswordValidation.Text = "Password cannot be empty.";
                lblPasswordValidation.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(password, pattern))
            {
                lblPasswordValidation.Text = "Password must be at least 8 characters long, include uppercase, lowercase, number, and special character.";
                lblPasswordValidation.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            else
            {
                lblPasswordValidation.Text = "Strong password ✔";
                lblPasswordValidation.ForeColor = System.Drawing.Color.Green;
                return true;
            }
        }


        protected void btnSendOTP_Click(object sender, EventArgs e)
        {
            ResetMessage(); // Clear previous messages

            string username = Session["FirstLoginUser"] != null
                ? Session["FirstLoginUser"].ToString()
                : txtUsername.Text.Trim();

            string usertype = Session["FirstLoginType"]?.ToString() ?? hdnUserType.Value;

            // ✅ If usertype is not available, fetch it using unified view
            if (string.IsNullOrEmpty(usertype))
            {
                DataTable dt = LoginDao.GetUserLoginUnified(username, null); // ip can be null
                if (dt.Rows.Count > 0)
                {
                    usertype = dt.Rows[0]["UserType"].ToString();
                    hdnUserType.Value = usertype; // save for later postbacks
                }
                else
                {
                    ShowMessage("Username not found.", false);
                    pnlOTP.Visible = false;
                    return;
                }
            }

            if (!ForgotPasswordDao.UserExists(usertype, username))
            {
                ShowMessage("Username not found.", false);
                pnlOTP.Visible = false;
                return;
            }

            // ✅ Generate OTP
            Random rnd = new Random();
            string generatedOtp = rnd.Next(100000, 999999).ToString();
            Session["GeneratedOTP"] = generatedOtp;
            string otpOption = rblOtpOption.SelectedValue;

            if (otpOption == "Mobile")
            {
                string mobileNumber = ForgotPasswordDao.GetPhoneNumberByUsername(usertype, username);
                if (string.IsNullOrEmpty(mobileNumber))
                {
                    ShowMessage("No mobile number found for this user.", false);
                    return;
                }

                string message = $"High security One Day Password is {generatedOtp}. From-DTE HEAD";

                try
                {
                    string response = new SMSHttpPostClient().sendSingleSMS(
                        "Mobile_1-DTEKAR",            // username
                        "dtekar@1234",                // password
                        "DTEKAR",                     // sender ID
                        mobileNumber,                 // actual registered number
                        message,                      // SMS content
                        "0b1992d4-b260-4393-8e13-c25253a1d587", // secureKey
                        "1107166235944222609"         // template ID
                    );

                    // Normalize response
                    string resp = (response ?? string.Empty).Trim();

                    // Decide success:
                    // - contains "SUCCESS" (any case)
                    // - or contains standalone "200"
                    // - or contains a MsgID (means SMS accepted)
                    bool success =
                        resp.IndexOf("SUCCESS", StringComparison.OrdinalIgnoreCase) >= 0
                        || System.Text.RegularExpressions.Regex.IsMatch(resp, @"\b200\b")
                        || System.Text.RegularExpressions.Regex.IsMatch(resp, @"MsgID\s*(?:=|:)?\s*[0-9A-Za-z\-]+", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                    if (success)
                    {
                        ShowMessage("OTP sent to your registered mobile number.", true);
                        pnlOTP.Visible = true;
                    }
                    else
                    {
                        ShowMessage("Failed to send OTP SMS. Please try again.", false);
                        pnlOTP.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Error while sending OTP: " + ex.Message, false);
                    pnlOTP.Visible = false;
                }

            }
            else if (otpOption == "Email")
            {
                string email = ForgotPasswordDao.GetEmailByUsername(usertype, username);

                if (string.IsNullOrEmpty(email))
                {
                    ShowMessage("No email found for this user.", false);
                    pnlOTP.Visible = false;
                    return; // ✅ stop further execution
                }

                bool sent = EmailHelper.SendOtpEmail(email, generatedOtp);
                if (sent)
                {
                    ShowMessage("OTP sent to your registered email.", true);
                    pnlOTP.Visible = true;
                }
                else
                {
                    ShowMessage("Failed to send OTP email.", false);
                    pnlOTP.Visible = false;
                }
            }
        }

        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            ResetMessage(); // Clear previous messages

            string username = Session["FirstLoginUser"] != null
                ? Session["FirstLoginUser"].ToString()
                : txtUsername.Text.Trim();

            string userType = Session["FirstLoginType"] != null
                ? Session["FirstLoginType"].ToString()
                : hdnUserType.Value;

            string enteredOtp = txtOTP.Text.Trim();
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (newPassword != confirmPassword)
            {
                ShowMessage("New Password and Confirm Password do not match.", false);
                return;
            }

            if (!ValidatePassword(newPassword))
            {
                return;
            }

            string storedOtp = Session["GeneratedOTP"]?.ToString();
            if (enteredOtp == storedOtp)
            {
                bool updated = false;

                try
                {
                  /*  if (userType == "S")
                    {
                        int studentId = ChangePasswordDao.GetStudentIdByLoginName(username);
                        if (studentId == 0)
                        {
                            ShowMessage("Student not found.", false);
                            return;
                        }

                        // If your with-history methods live in SecurityPasswordDao, use that class name here.
                        updated = ChangePasswordDao.UpdateStudentPasswordWithHistory(
                                      studentId,
                                      username,     // Register_Number
                                      newPassword,
                                      username      // ChangedBy
                                  );
                    }*/
                    if (userType == "E")
                    {
                        if (!int.TryParse(username, out int employeeId))
                        {
                            ShowMessage("Invalid employee id.", false);
                            return;
                        }

                        updated = ChangePasswordDao.UpdateEmployeePasswordWithHistory(
                                      employeeId,
                                      newPassword,
                                      username
                                  );
                    }
                    else if (userType == "I")
                    {
                        ShowMessage("Institution password reset not supported here.", false);
                        return;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    // Thrown by your C# pre-check when the new password matches one of the last N
                    ShowMessage(ex.Message, false);
                    pnlOTP.Visible = true;
                    // updPasswordValidation.Update();
                    return;
                }
                catch (SqlException ex)
                {
                    // Thrown if the SP (Option B) RAISERRORs "New password must be different..."
                    // Show the DB message (or you can map it to a nicer one)
                    ShowMessage(ex.Message, false);
                    pnlOTP.Visible = true;
                    // updPasswordValidation.Update();
                    return;
                }

                if (updated)
                {
                    ForgotPasswordDao.UpdateFirstLoginFlag(username, userType);
                    Session.Remove("FirstLoginUser");
                    Session.Remove("FirstLoginType");
                    Session.Remove("GeneratedOTP");

                    Session["SuccessMessage"] = "✅ Password reset successful. Please log in.";
                    Response.Redirect("~/login/Login.aspx");
                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    ShowMessage("Error updating password.", false);
                }


                if (updated)
                {
                    ForgotPasswordDao.UpdateFirstLoginFlag(username, userType);
                    Session.Remove("FirstLoginUser");
                    Session.Remove("FirstLoginType");
                    Session.Remove("GeneratedOTP");

                    Session["SuccessMessage"] = "✅ Password reset successful. Please log in.";
                    Response.Redirect("~/login/Login.aspx");

                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    ShowMessage("Error updating password.", false);
                }
            }
            else
            {
                ShowMessage("Invalid OTP.", false);
            }
        }

        // 🔧 Utility methods
        private void ResetMessage()
        {
            lblMessage.Text = "";
            lblMessage.Visible = false;
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
            lblMessage.Visible = true;
        }
    }
}