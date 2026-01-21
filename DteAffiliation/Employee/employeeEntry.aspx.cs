using ClosedXML.Excel;
using DteAffiliation.Helper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using DteAffiliation.login;





namespace DteAffiliation.Employee
{
    public partial class employeeEntry : System.Web.UI.Page
    {
        private readonly EmployeeDao _dao = new EmployeeDao();


        protected void Page_Load(object sender, EventArgs e)
            {
               

                if (!IsPostBack)
                {
                    
                    int institutionCode = Convert.ToInt32(Session["CollegeCode"]);
                    int institutionTypeId = EmployeeCollegeWiseDao.GetInstitutionTypeByCode(institutionCode);

                    // Enable KGID editing only for government institutions (type 1)
                    txtLoginId.Enabled = (institutionTypeId == 1);
                BindQualifications();

                BindPrograms();
                    BindProgramsForHod(); // bind the duplicate ddl for HOD
                    LoadDesignations();
                    LoadEmploymentTypes();
                    LoadDesignationTypes();
                    LoadServiceModes();

                    pnlEmployeeForm.Visible = true;
                    ClearEmployeeForm();
                    SetInitialButtonState();
                }
            }

            private void BindPrograms()
            {
               // var dao = new EmployeeCollegeWiseDao();
                ddlProgram.DataSource = EmployeeCollegeWiseDao.GetAllPrograms();
                ddlProgram.DataTextField = "Program_Name";
                ddlProgram.DataValueField = "Program_Code";
                ddlProgram.DataBind();
                ddlProgram.Items.Insert(0, new ListItem("-- Select Program --", ""));
            }

        private void BindQualifications()
        {
            var dt = _dao.GetQualifications();   // You must create this in EmployeeDao
            ddlQualification.DataSource = dt;
            ddlQualification.DataTextField = "Qualification_Name";   // column name from DB
            ddlQualification.DataValueField = "Qualification_ID";  // column code
            ddlQualification.DataBind();

            ddlQualification.Items.Insert(0, new ListItem("-- Select Qualification --", ""));
        }


        private void BindProgramsForHod()
            {
                int institutionCode = Convert.ToInt32(Session["CollegeCode"]);
               // EmployeeCollegeWiseDao dao = new EmployeeCollegeWiseDao();

                ddlProgramHod.DataSource = EmployeeCollegeWiseDao.GetProgrammeList(institutionCode);
                ddlProgramHod.DataTextField = "Program_Name";
                ddlProgramHod.DataValueField = "Program_Code";
                ddlProgramHod.DataBind();

                ddlProgramHod.Items.Insert(0, new ListItem("-- Select Program --", ""));
            }


            private void LoadDesignations()
            {
              //  var dao = new EmployeeCollegeWiseDao();
                ddlDesignation.DataSource = EmployeeCollegeWiseDao.GetDesignations();
                ddlDesignation.DataTextField = "Designation_Name";
                ddlDesignation.DataValueField = "Designation_ID";
                ddlDesignation.DataBind();
                ddlDesignation.Items.Insert(0, new ListItem("-- Select Designation --", ""));
            }

            private void LoadEmploymentTypes()
            {
                
                ddlEmploymentType.DataSource = EmployeeCollegeWiseDao.GetEmploymentTypes();
                ddlEmploymentType.DataTextField = "Type_Description";
                ddlEmploymentType.DataValueField = "Employment_Type";
                ddlEmploymentType.DataBind();

                ddlEmploymentType.Items.Insert(0, new ListItem("-- Select --", ""));
            }

            private void LoadServiceModes()
            {
                DataTable dt = SQLHelper.ExecuteDataTableText("SELECT Mode_ID, Mode_Description FROM Tb_Service_Mode");
                ddlServiceMode.DataSource = dt;
                ddlServiceMode.DataTextField = "Mode_Description";
                ddlServiceMode.DataValueField = "Mode_ID";
                ddlServiceMode.DataBind();
                foreach (ListItem li in ddlServiceMode.Items)
                    li.Value = (li.Value ?? "").Trim();
                ddlServiceMode.Items.Insert(0, new ListItem("-- Select Service Mode --", ""));
            }

            private void LoadDesignationTypes()
            {
              //  var dao = new EmployeeCollegeWiseDao();
                ddlCategory.DataSource = EmployeeCollegeWiseDao.GetDesignationTypes();
                ddlCategory.DataTextField = "Type_Description";
                ddlCategory.DataValueField = "Designation_Type";
                ddlCategory.DataBind();
                ddlCategory.Items.Insert(0, new ListItem("-- Select Category --", ""));
            }

            private void SetInitialButtonState()
            {
                btnSave.Enabled = true;
                btnEdit.Visible = false;
                btnUpdate.Visible = false;
                //btnDelete.Visible = false;
                lblMode.Text = "Mode: Add New";
            }

            private void ClearEmployeeForm()
            {
                txtAdhar.Text = txtName.Text = txtAddress.Text =
                txtEmail.Text = txtPhone.Text = txtLoginId.Text = "";
                txtDOB.Text = string.Empty;
                if (ddlGender.Items.Count > 0) ddlGender.SelectedIndex = 0;

                ddlProgram.SelectedIndex = ddlProgramHod.SelectedIndex =
                ddlDesignation.SelectedIndex = ddlEmploymentType.SelectedIndex = ddlCategory.SelectedIndex = 0;
                ddlServiceMode.SelectedIndex = 0;
                ddlHOD.SelectedIndex = 0;
                txtFromDate.Text = "";
                // hide hod panel (server-side)
                hodProgramDiv.Style["display"] = "none";
                btnConfirmHod.Visible = false;
                HODForcePending = false;
                SetFieldsEnabled(true);
            }

            private void SetFieldsEnabled(bool enabled)
            {
                txtName.Enabled = txtAddress.Enabled = txtEmail.Enabled =
                txtPhone.Enabled = ddlProgram.Enabled = ddlDesignation.Enabled =
                ddlEmploymentType.Enabled = ddlCategory.Enabled =
                ddlServiceMode.Enabled = ddlHOD.Enabled = ddlProgramHod.Enabled =
                ddlGender.Enabled = txtFromDate.Enabled = txtDOB.Enabled = enabled;
                //txtFromDate.ReadOnly = !enabled;
                // LoginId can only be edited for government institutions
                if (txtLoginId.Enabled == true)
                    txtLoginId.Enabled = enabled;
            }

            #region Validation Helpers

            private bool IsValidEmail(string email)
            {
                if (string.IsNullOrWhiteSpace(email)) return false;
                try
                {
                    // simple server-side check
                    var addr = new System.Net.Mail.MailAddress(email);
                    return addr.Address == email;
                }
                catch
                {
                    return false;
                }
            }

            private bool IsValidPhone(string phone)
            {
                if (string.IsNullOrWhiteSpace(phone)) return false;
                // Only digits and length 10
                return System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{10}$");
            }

            private bool TryParseFromDate(out DateTime fromDate)
            {
                fromDate = DateTime.MinValue;
                var s = (txtFromDate.Text ?? "").Trim();
                return DateTime.TryParseExact(
                    s,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out fromDate
                );
            }


            private bool RunCommonValidations(out string validationMessage)
            {
                validationMessage = "";

                if (string.IsNullOrWhiteSpace(txtName.Text))
                    validationMessage = "Name is required.";
                else if (string.IsNullOrWhiteSpace(txtDOB.Text) || !DateTime.TryParse(txtDOB.Text, out DateTime d) || d > DateTime.Today)
                    validationMessage = "Valid Date of Birth is required (cannot be future).";
                else if (string.IsNullOrWhiteSpace(ddlGender.SelectedValue))
                    validationMessage = "Gender is required.";
                else if (string.IsNullOrWhiteSpace(txtAddress.Text))
                    validationMessage = "Address is required.";
                else if (string.IsNullOrWhiteSpace(txtEmail.Text) || !IsValidEmail(txtEmail.Text))
                    validationMessage = "Valid Email is required.";
                else if (string.IsNullOrWhiteSpace(txtPhone.Text) || !IsValidPhone(txtPhone.Text))
                    validationMessage = "Valid Phone (10 digits) is required.";
                else if (string.IsNullOrWhiteSpace(txtFromDate.Text) || !TryParseFromDate(out _))
                    validationMessage = "Valid From Date is required.";
                else if (string.IsNullOrWhiteSpace(ddlServiceMode.SelectedValue))
                    validationMessage = "Select Service Mode.";
                else if (string.IsNullOrWhiteSpace(ddlProgram.SelectedValue))
                    validationMessage = "Select Program.";
                else if (string.IsNullOrWhiteSpace(ddlDesignation.SelectedValue))
                    validationMessage = "Select Designation.";
                else if (string.IsNullOrWhiteSpace(ddlEmploymentType.SelectedValue))
                    validationMessage = "Select Employment Type.";
                else if (string.IsNullOrWhiteSpace(ddlCategory.SelectedValue))
                    validationMessage = "Select Employee Category.";
                else if (string.IsNullOrWhiteSpace(ddlHOD.SelectedValue))
                    validationMessage = "Select HOD Yes/No.";
                else if (ddlHOD.SelectedValue == "Yes" && string.IsNullOrWhiteSpace(ddlProgramHod.SelectedValue))
                    validationMessage = "Select Program for HOD.";

                return string.IsNullOrWhiteSpace(validationMessage);
            }


            #endregion

            protected void btnSave_Click(object sender, EventArgs e)
            {
                try
                {
                    if (!RunCommonValidations(out string validationMessage))
                    {
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = "❌ " + validationMessage;
                        return;
                    }

                int? qualificationId = null;
                if (!string.IsNullOrWhiteSpace(ddlQualification.SelectedValue))
                {
                    if (int.TryParse(ddlQualification.SelectedValue, out int qid))
                        qualificationId = qid;
                }

                byte[] panHash = null;
                string panMasked = null;

                if (!string.IsNullOrWhiteSpace(txtPAN.Text))
                {
                    string pan = txtPAN.Text.Trim().ToUpper();

                    panHash = PanSecurityHelper.ComputePanHash(pan);
                    panMasked = PanSecurityHelper.MaskPan(pan);
                }


                int institutionId = Convert.ToInt32(Session["CollegeCode"]);
                    int institutionTypeId = EmployeeCollegeWiseDao.GetInstitutionTypeByCode(institutionId);
                    string employeeLoginIdToPass = (institutionTypeId == 1 && !string.IsNullOrWhiteSpace(txtLoginId.Text))
                        ? txtLoginId.Text.Trim()
                        : null;

                    // normalize gender to single char
                    string genderVal = null;
                    if (!string.IsNullOrWhiteSpace(ddlGender.SelectedValue))
                    {
                        var g = ddlGender.SelectedValue.Trim().ToUpper();
                        if (g == "MALE" || g == "M") genderVal = "M";
                        else if (g == "FEMALE" || g == "F") genderVal = "F";
                        else genderVal = "O";
                    }

                    var prms = new SqlParameter[]
                    {
            new SqlParameter("@Aadhar", txtAdhar.Text.Trim()),
            new SqlParameter("@Name", txtName.Text.Trim()),
            new SqlParameter("@DOB", string.IsNullOrWhiteSpace(txtDOB.Text) ? (object)DBNull.Value : (object)DateTime.Parse(txtDOB.Text)),
            new SqlParameter("@Gender", string.IsNullOrWhiteSpace(genderVal) ? (object)DBNull.Value : (object)genderVal),

            new SqlParameter("@Address", txtAddress.Text.Trim()),
            new SqlParameter("@Email", txtEmail.Text.Trim()),
            new SqlParameter("@Current_Institute_ID", institutionId),
            new SqlParameter("@Program_Code", ddlProgram.SelectedValue),
            new SqlParameter("@Designation_ID", Convert.ToInt32(ddlDesignation.SelectedValue)),
            new SqlParameter("@Employment_Type", ddlEmploymentType.SelectedValue),
            new SqlParameter("@Employee_Category", ddlCategory.SelectedValue),
            new SqlParameter("@Phone", txtPhone.Text.Trim()),
            new SqlParameter("@Employee_Login_ID", string.IsNullOrWhiteSpace(employeeLoginIdToPass) ? (object)DBNull.Value : (object)employeeLoginIdToPass),
            new SqlParameter("@Institution_Type_ID", institutionTypeId),
            new SqlParameter("@Qualification_ID", qualificationId.HasValue ? (object)qualificationId.Value : (object)DBNull.Value),

            new SqlParameter("@PAN_Hash", panHash != null ? (object)panHash : (object)DBNull.Value),
            new SqlParameter("@PAN_Masked", panMasked != null ? (object)panMasked : (object)DBNull.Value),
            // outputs
            new SqlParameter("@Generated_Login_ID", SqlDbType.NVarChar, 20) { Direction = ParameterDirection.Output },
            new SqlParameter("@ReturnCode", SqlDbType.Int) { Direction = ParameterDirection.Output },
            new SqlParameter("@Message", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
                    };

                    SQLHelper.ExecuteStoredProcedure("spInsertEmployee", prms);

                    int rc = (prms[prms.Length - 2].Value == DBNull.Value) ? 0 : Convert.ToInt32(prms[prms.Length - 2].Value);
                    string rcMsg = (prms[prms.Length - 1].Value ?? "").ToString();
                    string finalLoginId = (prms[prms.Length - 3].Value ?? "").ToString();

                    if (rc < 0)
                    {
                        // Duplicate or blocked
                        lblMessage.CssClass = "text-warning";
                        lblMessage.Text = "⚠️ " + (string.IsNullOrWhiteSpace(rcMsg)
                            ? "These details already exist. Please edit the existing record or request a transfer."
                            : rcMsg);
                        return;
                    }

                    // ✅ NEW: insert/update Service History on successful employee insert
                    // Only if both Service Mode and FromDate are provided/valid
                    bool hasFrom = TryParseFromDate(out DateTime fromDateVal);
                    int modeIdVal = 0;
                    int.TryParse(ddlServiceMode.SelectedValue, out modeIdVal);

                    string serviceMsg = null;
                    if (hasFrom && modeIdVal > 0)
                    {
                        try
                        {
                            EmployeeCollegeWiseDao.UpdateEmployeeServiceHistory(finalLoginId, institutionId, fromDateVal, modeIdVal);
                        }
                        catch (Exception ex)
                        {
                        // Replace the following line:
                     ExceptionLogger.Log(ex, "DAO.UpdateEmployeeServiceHistory", "Error");
                            serviceMsg = " (Service history couldn’t be saved: " + ex.Message + ")";
                        // With this corrected line:
                        ExceptionLogger.Log(ex, "DAO.UpdateEmployeeServiceHistory");
                        }
                    }

                    // success so far — keep your existing HOD logic unchanged
                    txtLoginId.Text = finalLoginId;

                    if (ddlHOD.SelectedValue == "Yes" && !string.IsNullOrWhiteSpace(ddlProgramHod.SelectedValue))
                    {
                        if (int.TryParse(finalLoginId, out int empId))
                        {
                            int instCode = institutionId;
                            string programCode = ddlProgramHod.SelectedValue;

                            var hodResult = EmployeeCollegeWiseDao.UpsertHodForProgram(empId, instCode, programCode, force: false);

                            if (hodResult == null)
                            {
                                lblMessage.CssClass = "text-warning";
                                lblMessage.Text = "⚠️ Inserted employee, but failed to assign HOD (no response)." + (serviceMsg ?? "");
                            }
                            else if (hodResult.ReturnCode == 1)
                            {
                                lblMessage.CssClass = "text-success";
                                lblMessage.Text = $"✅ Employee saved{serviceMsg ?? ""} and assigned as HOD for {programCode}. Login ID: {finalLoginId}";
                            }
                            else if (hodResult.ReturnCode == 2)
                            {
                                lblMessage.CssClass = "text-warning";
                                lblMessage.Text = $"⚠️ Employee saved{serviceMsg ?? ""}. But they are already HOD at Inst {hodResult.ExistingInstCode}, Program {hodResult.ExistingProgramCode}. Click Confirm to reassign.";
                                btnConfirmHod.Visible = true;
                                ViewState["PendingHodEmpId"] = empId;
                                ViewState["PendingHodProgramCode"] = programCode;
                            }
                            else if (hodResult.ReturnCode == 3)
                            {
                                lblMessage.CssClass = "text-danger";
                                lblMessage.Text = "❌ Cannot assign HOD: selected program is not offered by this institution." + (serviceMsg ?? "");
                            }
                            else if (hodResult.ReturnCode == 0)
                            {
                                lblMessage.CssClass = "text-danger";
                                lblMessage.Text = "❌ Cannot assign HOD: this employee is the Principal of this institution." + (serviceMsg ?? "");
                            }
                            else
                            {
                                lblMessage.CssClass = "text-danger";
                                lblMessage.Text = "❌ HOD assignment failed: " + (hodResult.ErrorMessage ?? "Unknown error") + (serviceMsg ?? "");
                            }
                        }
                        else
                        {
                            lblMessage.CssClass = "text-warning";
                            lblMessage.Text = "⚠️ Employee saved" + (serviceMsg ?? "") + " but could not parse generated login ID to assign HOD.";
                        }
                    }
                    else
                    {
                        lblMessage.CssClass = "text-success";
                        lblMessage.Text = $"✅ Employee saved successfully{serviceMsg ?? ""}. Login ID: {finalLoginId}";
                    }

                    ClearEmployeeForm();
                }
                catch (Exception ex)
                {
                    lblMessage.CssClass = "text-danger";
                    lblMessage.Text = "❌ Error: " + ex.Message;
                }
            }

            protected void cvDOB_ServerValidate(object source, ServerValidateEventArgs args)
            {
                DateTime dob;
                if (!DateTime.TryParse(args.Value, out dob))
                {
                    args.IsValid = false;
                    return;
                }
                args.IsValid = dob <= DateTime.Today; // DOB cannot be in future
            }
        private bool IsPan(string input)
        {
            return System.Text.RegularExpressions.Regex
                .IsMatch(input, "^[A-Z]{5}[0-9]{4}[A-Z]$");
        }

        protected void btnSearch_Click(object sender, EventArgs e)
            {
                try
                {
                    int institutionId = Convert.ToInt32(Session["CollegeCode"]);
                string input = txtSearch.Text.Trim().ToUpper();

                



                if (string.IsNullOrEmpty(input))
                {
                    lblSearchMessage.Text = "⚠️ Please enter Login ID or PAN.";
                    lblSearchMessage.CssClass = "text-warning";
                    return;
                }

                



                //DataRow row = EmployeeCollegeWiseDao.GetEmployeeByLoginIdInstitutionWise(loginId, institutionId);
                DataRow row = null;

                // 🔍 Decide automatically
                if (IsPan(input))
                {
                    // PAN search (HASHED)
                    byte[] panHash = PanSecurityHelper.ComputePanHash(input);
                    row = EmployeeCollegeWiseDao
                            .GetEmployeeByPanInstitutionWise(panHash, institutionId);
                }
                else
                {
                    // Login ID search
                    row = EmployeeCollegeWiseDao
                            .GetEmployeeByLoginIdInstitutionWise(input, institutionId);
                }


                if (row != null)
                    {
                        pnlEmployeeForm.Visible = true;
                        ViewState["EmployeeLoginId"] = row["Employee_ID"].ToString();
                   

                    // Safe getters (check column exists and not DBNull)
                    string GetString(DataRow r, string col)
                        {
                            return (r.Table.Columns.Contains(col) && r[col] != DBNull.Value) ? r[col].ToString() : string.Empty;
                        }

                        // Fill main fields
                        txtAdhar.Text = GetString(row, "Adhar");
                        txtName.Text = GetString(row, "Name");
                        txtAddress.Text = GetString(row, "Address");
                        txtEmail.Text = GetString(row, "Email");
                        txtPAN.Text = GetString(row, "PAN_Masked");


                    // Program selection (only set if value exists in ddlProgram)
                    string programCode = GetString(row, "Program_Code");
                        if (!string.IsNullOrEmpty(programCode) && ddlProgram.Items.FindByValue(programCode) != null)
                            ddlProgram.SelectedValue = programCode;
                        else
                            ddlProgram.SelectedIndex = 0;

                        // Other selects (safe)
                        string designationId = GetString(row, "Designation_ID");
                        if (!string.IsNullOrEmpty(designationId) && ddlDesignation.Items.FindByValue(designationId) != null)
                            ddlDesignation.SelectedValue = designationId;
                        else if (ddlDesignation.Items.Count > 0)
                            ddlDesignation.SelectedIndex = 0;

                    string qualification = GetString(row, "Qualification_Code");
                    if (!string.IsNullOrEmpty(qualification) && ddlQualification.Items.FindByValue(qualification) != null)
                        ddlQualification.SelectedValue = qualification;
                    else if (ddlQualification.Items.Count > 0)
                        ddlQualification.SelectedIndex = 0;



                    string employmentType = GetString(row, "Employment_Type");
                        if (!string.IsNullOrEmpty(employmentType) && ddlEmploymentType.Items.FindByValue(employmentType) != null)
                            ddlEmploymentType.SelectedValue = employmentType;
                        else if (ddlEmploymentType.Items.Count > 0)
                            ddlEmploymentType.SelectedIndex = 0;

                        string category = GetString(row, "Employee_Category");
                        if (!string.IsNullOrEmpty(category) && ddlCategory.Items.FindByValue(category) != null)
                            ddlCategory.SelectedValue = category;
                        else if (ddlCategory.Items.Count > 0)
                            ddlCategory.SelectedIndex = 0;

                        txtPhone.Text = GetString(row, "Phone");
                        txtLoginId.Text = GetString(row, "Employee_ID");

                        // DOB
                        if (row.Table.Columns.Contains("DateOfBirth") && row["DateOfBirth"] != DBNull.Value)
                            txtDOB.Text = Convert.ToDateTime(row["DateOfBirth"]).ToString("yyyy-MM-dd");
                        else
                            txtDOB.Text = "";

                        // Gender
                        // --- Gender ---
                        string genderCode = "";
                        if (row.Table.Columns.Contains("Gender") && row["Gender"] != DBNull.Value)
                            genderCode = row["Gender"].ToString().Trim().ToUpper();

                        // Convert single-letter codes to display text
                        string genderDisplay = "";
                        switch (genderCode)
                        {
                            case "M":
                                genderDisplay = "Male";
                                break;
                            case "F":
                                genderDisplay = "Female";
                                break;
                            case "O":
                                genderDisplay = "Other";
                                break;
                            default:
                                genderDisplay = genderCode; // fallback for unexpected values
                                break;
                        }

                        // Now set the dropdown — it might store either codes or text, handle both
                        if (!string.IsNullOrEmpty(genderDisplay))
                        {
                            // If dropdown values are "M","F","O" and text is full words, pick the correct one
                            if (ddlGender.Items.FindByValue(genderCode) != null)
                            {
                                ddlGender.SelectedValue = genderCode;
                            }
                            else
                            {
                                // fallback: try by text
                                var item = ddlGender.Items.Cast<ListItem>()
                                    .FirstOrDefault(i => i.Text.Equals(genderDisplay, StringComparison.OrdinalIgnoreCase));
                                if (item != null)
                                    ddlGender.SelectedValue = item.Value;
                                else if (ddlGender.Items.Count > 0)
                                    ddlGender.SelectedIndex = 0;
                            }
                        }
                        else if (ddlGender.Items.Count > 0)
                        {
                            ddlGender.SelectedIndex = 0;
                    }

                  //  loginId = row["Employee_ID"].ToString();
                    // Fetch service history details
                    DataRow serviceRow = EmployeeCollegeWiseDao.GetEmployeeServiceHistory(row["Employee_ID"].ToString(), institutionId);
                        if (serviceRow != null)
                        {
                            if (serviceRow.Table.Columns.Contains("Mode_ID") && serviceRow["Mode_ID"] != DBNull.Value)
                            {
                                var modeVal = Convert.ToString(serviceRow["Mode_ID"]).Trim(); // ✅ normalized
                                var item = ddlServiceMode.Items.FindByValue(modeVal);
                                ddlServiceMode.SelectedIndex = 0;
                                if (item != null) 
                                ddlServiceMode.SelectedValue = item.Value;
                            }
                            else
                            {
                                ddlServiceMode.SelectedIndex = 0;
                            }

                            // From Date
                            if (serviceRow.Table.Columns.Contains("From_Date") && serviceRow["From_Date"] != DBNull.Value)
                            {
                                // Strong cast avoids culture surprises
                                var fromDate = (DateTime)serviceRow["From_Date"];

                                // If you enforce a max=today somewhere, clamp/validate here to avoid the browser blanking it:
                                // var capped = fromDate > DateTime.Today ? DateTime.Today : fromDate;

                                txtFromDate.Text = fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                            }
                            else
                            {
                                txtFromDate.Text = string.Empty;
                            }
                        }
                        else
                        {
                            ddlServiceMode.SelectedIndex = 0;
                            txtFromDate.Text = string.Empty;
                        }

                        // Bind HOD program dropdown for this institution (loads Program_Code / Program_Name)
                        BindProgramsForHod();

                        // Determine HOD status by checking Tb_Program_Institution joined with Tb_Program
                        if (int.TryParse(txtLoginId.Text, out int empId))
                        {
                            DataRow hodRow = EmployeeCollegeWiseDao.GetHodProgramForEmployeeAtInstitution(empId, institutionId);

                            if (hodRow != null)
                            {
                                // Employee is HOD for this institution
                                ddlHOD.SelectedValue = "Yes";
                                hodProgramDiv.Style["display"] = "block";

                                string hodProgramCode = hodRow.Table.Columns.Contains("Program_Code") && hodRow["Program_Code"] != DBNull.Value
                                                        ? hodRow["Program_Code"].ToString() : "";

                                string hodProgramName = hodRow.Table.Columns.Contains("Program_Name") && hodRow["Program_Name"] != DBNull.Value
                                                        ? hodRow["Program_Name"].ToString() : hodProgramCode;

                                if (!string.IsNullOrEmpty(hodProgramCode))
                                {
                                    ListItem found = ddlProgramHod.Items.FindByValue(hodProgramCode);
                                    if (found != null)
                                    {
                                        ddlProgramHod.SelectedValue = hodProgramCode;
                                    }
                                    else
                                    {
                                        // Add temporary display item (so UI shows program name)
                                        ddlProgramHod.Items.Insert(0, new ListItem(hodProgramName + " (not in master)", hodProgramCode));
                                        ddlProgramHod.SelectedValue = hodProgramCode;
                                    }
                                }

                                if (rfvProgramHod != null) rfvProgramHod.Enabled = true;
                            }
                            else
                            {
                                // Not HOD for this institution
                                ddlHOD.SelectedValue = "No";
                                hodProgramDiv.Style["display"] = "none";
                                if (ddlProgramHod.Items.Count > 0) ddlProgramHod.SelectedIndex = 0;
                                if (rfvProgramHod != null) rfvProgramHod.Enabled = false;
                            }
                        }
                        else
                        {
                            // Invalid employee id — hide HOD area
                            ddlHOD.SelectedIndex = 0;
                            hodProgramDiv.Style["display"] = "none";
                            if (rfvProgramHod != null) rfvProgramHod.Enabled = false;
                        }

                        // Final UI state
                        SetFieldsEnabled(false);
                        btnSave.Enabled = false;
                        btnEdit.Visible = true;
                        btnUpdate.Visible = false;
                        // btnDelete.Visible = true;
                        lblMode.Text = "Mode: View";
                        lblSearchMessage.CssClass = "text-info";
                        lblSearchMessage.Text = "Employee found. Click Edit to modify.";
                    }
                    else
                    {
                        lblSearchMessage.CssClass = "text-danger";
                        lblSearchMessage.Text = "❌ Employee not found. You can add a new one.";
                        ClearEmployeeForm();
                        SetInitialButtonState();
                    }
                }
                catch (Exception ex)
                {
                    lblSearchMessage.CssClass = "text-danger";
                    lblSearchMessage.Text = "❌ Error while searching: " + ex.Message;
                }
            }


            protected void btnEdit_Click(object sender, EventArgs e)
            {
                if (ViewState["EmployeeLoginId"] == null) return;

                SetFieldsEnabled(true);
                btnUpdate.Visible = true;
                btnEdit.Visible = false;
                lblMode.Text = "Mode: Edit";
                lblSearchMessage.Text = "🔧 Editing mode enabled. Make changes and click Update.";
            }
            // Add this ViewState-backed property inside the class
            private bool HODForcePending
            {
                get { return ViewState["HODForcePending"] != null && (bool)ViewState["HODForcePending"]; }
                set { ViewState["HODForcePending"] = value; }
            }

            // Update ClearEmployeeForm() so confirm button is hidden and pending state cleared
            private void ClearEmployeeForm1()
            {
                txtAdhar.Text = txtName.Text = txtAddress.Text =
                txtEmail.Text = txtPhone.Text = txtLoginId.Text = "";
                ddlProgram.SelectedIndex = ddlProgramHod.SelectedIndex =
                ddlDesignation.SelectedIndex = ddlEmploymentType.SelectedIndex = ddlCategory.SelectedIndex = 0;
                ddlServiceMode.SelectedIndex = 0;
                ddlHOD.SelectedIndex = 0;
                txtFromDate.Text = "";
                // hide hod panel (server-side) and confirm button

                SetFieldsEnabled(true);
            }



            protected void btnUpdate_Click(object sender, EventArgs e)
            {
                if (ViewState["EmployeeLoginId"] == null) return;

                // Server-side validation (reuse your validation helper)
                if (!RunCommonValidations(out string validationMessage))
                {
                    lblMessage.CssClass = "text-danger";
                    lblMessage.Text = "❌ " + validationMessage;
                    return;
                }

            byte[] panHash = null;
            string panMasked = null;

            if (!string.IsNullOrWhiteSpace(txtPAN.Text))
            {
                string panInput = txtPAN.Text.Trim().ToUpper();

                // Validate PAN format again (server-side)
                if (!Regex.IsMatch(panInput, "^[A-Z]{5}[0-9]{4}[A-Z]{1}$"))
                {
                    lblMessage.CssClass = "text-danger";
                    lblMessage.Text = "❌ Invalid PAN format.";
                    return;
                }

                panHash = PanSecurityHelper.ComputePanHash(panInput);
                panMasked = PanSecurityHelper.MaskPan(panInput);
            }



            int institutionId = Convert.ToInt32(Session["CollegeCode"]);
                string loginId = ViewState["EmployeeLoginId"].ToString();
                string gender = ddlGender.SelectedValue;
            int? qualificationId =
    ddlQualification.SelectedIndex > 0
        ? Convert.ToInt32(ddlQualification.SelectedValue)
        : (int?)null;

            // Update employee base info
            EmployeeCollegeWiseDao.UpdateEmployeeInstitutionWise(
loginId,                                   // employeeLoginId
institutionId,                            // institutionId
txtAdhar.Text.Trim(),                     // aadhar
txtName.Text.Trim(),                      // name
txtAddress.Text.Trim(),                   // address
txtEmail.Text.Trim(),                     // email
ddlProgram.SelectedValue,                 // programCode
Convert.ToInt32(ddlDesignation.SelectedValue), // designationId
ddlEmploymentType.SelectedValue,           // employmentType
ddlCategory.SelectedValue,                 // employeeCategory
txtPhone.Text.Trim(),                     // phone
string.IsNullOrWhiteSpace(txtDOB.Text)
    ? (DateTime?)null
    : DateTime.Parse(txtDOB.Text),         // dob (safe)
gender, qualificationId,
panHash,          
panMasked         


);

            // Update service history
            int modeId = Convert.ToInt32(ddlServiceMode.SelectedValue);
                DateTime fromDate = DateTime.ParseExact(txtFromDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                EmployeeCollegeWiseDao.UpdateEmployeeServiceHistory(loginId, institutionId, fromDate, modeId);

                // HOD logic: check if selected as HOD and chosen program
                bool isHod = ddlHOD.SelectedValue == "Yes";
                string hodProgramCode = ddlProgramHod.SelectedValue;

                // Reset HOD confirm UI
                btnConfirmHod.Visible = false;
                HODForcePending = false;

                if (isHod)
                {
                    // ensure empId is numeric
                    if (!int.TryParse(loginId, out int empId))
                    {
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = "❌ Invalid employee id.";
                        return;
                    }

                    // Call DAO without force first
                    var hodResult = EmployeeCollegeWiseDao.UpsertHodForProgram(empId, institutionId, hodProgramCode, force: false);

                    if (hodResult == null)
                    {
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = "❌ HOD update failed: no response from DAO.";
                        return;
                    }

                    switch (hodResult.ReturnCode)
                    {
                        case 0: // Already principal
                            lblMessage.CssClass = "text-danger";
                            lblMessage.Text = "❌ Cannot assign HOD: this employee is the Principal of this institution. Change the principal first.";
                            break;

                        case 2: // Already HOD elsewhere -> show warning and wait for confirmation
                            lblMessage.CssClass = "text-warning";
                            lblMessage.Text = $"⚠️ This employee is already HOD at Institution {hodResult.ExistingInstCode}, Program {hodResult.ExistingProgramCode}. Click 'Confirm HOD Reassign' to proceed and reassign to this program.";
                            btnConfirmHod.Visible = true;
                            HODForcePending = true;
                            // optionally store pending values
                            ViewState["PendingHodEmployeeId"] = empId;
                            ViewState["PendingHodProgramCode"] = hodProgramCode;
                            break;

                        case 3: // ProgramNotOffered
                            lblMessage.CssClass = "text-danger";
                            lblMessage.Text = "❌ Selected course/program is not present for this institution. Please choose a valid program for this institution.";
                            break;

                        case 1: // Success
                            lblMessage.CssClass = "text-success";
                            lblMessage.Text = $"✅ HOD assignment updated: {hodResult.ActionTaken}";
                            break;

                        default: // -1 or unexpected
                            lblMessage.CssClass = "text-danger";
                            lblMessage.Text = "❌ HOD update error: " + (hodResult.ErrorMessage ?? "Unknown error");
                            break;
                    }
                }
                else
                {
                    // If HOD set to No, you may want to clear any previous HOD assignment (not implemented here)
                    lblMessage.CssClass = "text-success";
                    lblMessage.Text = "✅ Employee updated successfully.";
                }

                // finalize UI
                btnUpdate.Visible = false;
                btnEdit.Visible = true;
                SetFieldsEnabled(false);
            }

            protected void btnConfirmHod_Click(object sender, EventArgs e)
            {
                // Confirm forced HOD reassign
                if (ViewState["EmployeeLoginId"] == null)
                {
                    lblMessage.CssClass = "text-danger";
                    lblMessage.Text = "No employee selected to confirm HOD reassign.";
                    return;
                }

                if (!int.TryParse(ViewState["EmployeeLoginId"].ToString(), out int empId))
                {
                    lblMessage.CssClass = "text-danger";
                    lblMessage.Text = "Invalid Employee ID for confirmation.";
                    return;
                }

                int instCode = Convert.ToInt32(Session["CollegeCode"]);
                string programCode = ddlProgramHod.SelectedValue;

                // Call DAO with force = true
                var hodResult = EmployeeCollegeWiseDao.UpsertHodForProgram(empId, instCode, programCode, force: true);

                if (hodResult == null)
                {
                    lblMessage.CssClass = "text-danger";
                    lblMessage.Text = "❌ HOD confirm failed: no response from DAO.";
                }
                else if (hodResult.ReturnCode == 1)
                {
                    lblMessage.CssClass = "text-success";
                    lblMessage.Text = "✅ HOD assignment updated (forced).";
                }
                else
                {
                    lblMessage.CssClass = "text-danger";
                    lblMessage.Text = "❌ Failed to force HOD assignment: " + (hodResult.ErrorMessage ?? "Unknown error");
                }

                btnConfirmHod.Visible = false;
                HODForcePending = false;
                ViewState.Remove("PendingHodEmployeeId");
                ViewState.Remove("PendingHodProgramCode");
            }


            protected void btnDelete_Click(object sender, EventArgs e)
            {
                if (ViewState["EmployeeLoginId"] == null) return;

                int loginId = Convert.ToInt32(ViewState["EmployeeLoginId"]);

                int institutionId = Convert.ToInt32(Session["CollegeCode"]);
                EmployeeCollegeWiseDao.DeleteEmployeeServiceHistory(loginId, institutionId);
                EmployeeCollegeWiseDao.DeleteEmployeeInstitutionWise(loginId, institutionId);

                lblSearchMessage.CssClass = "text-success";
                lblSearchMessage.Text = "🗑️ Employee deleted successfully!";
                ClearEmployeeForm();
                pnlEmployeeForm.Visible = false;
                SetInitialButtonState();
            }

            protected void btnRefresh_Click(object sender, EventArgs e)
            {
                ClearEmployeeForm();
                pnlEmployeeForm.Visible = true;
                lblMessage.Text = "";
                lblSearchMessage.Text = "";
                SetInitialButtonState();
            }
        }
    }