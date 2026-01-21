<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="employeeEntry.aspx.cs" Inherits="DteAffiliation.Employee.employeeEntry" %>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        html, body, form { height: 100%; margin: 0; padding: 0; }
        .full-page-panel { width: 100%; height: 100vh; padding: 20px; background: #f8f9fa; overflow-y: auto; }
        .validator { color: #b00020; font-size: .9em; margin-left: 4px; }
    </style>

    <script type="text/javascript">
        function toggleKGID() {
            // keep compatibility: this is called from onchange on ddlEmploymentType if needed
            // no-op if not required; server also enforces
        }

        function onHodChange() {<a href="file:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx.designer.cs">file:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx.designer.cs</a>
<a href="file:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx.designer.csfile:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx.cs">file:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx.designer.csfile:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx.cs</a>
<a href="file:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx.designer.csfile:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx.csfile:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx">file:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx.designer.csfile:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx.csfile:///d:\affiliation\dteaffiliation\dteaffiliation\employee\employeeEntry.aspx</a>
            var ddl = document.getElementById('<%= ddlHOD.ClientID %>');
            var hodDiv = document.getElementById('<%= hodProgramDiv.ClientID %>');
if (!ddl || !hodDiv) return;
if (ddl.value === 'Yes') {
    hodDiv.style.display = 'block';
} else {
    hodDiv.style.display = 'none';
    // reset client selection to the default (so validator won't complain)
                var sel = document.getElementById('<%= ddlProgramHod.ClientID %>');
                if (sel) sel.selectedIndex = 0;
            }
        }

        window.onload = function () {
            // ensure correct display when page loads (useful after search)
            onHodChange();
        };

    </script>

     <asp:UpdatePanel ID="upEmployeeForm" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

        <!-- Search -->
<asp:Panel ID="pnlSearch" runat="server" CssClass="search-panel mb-3">
    <div class="form-group">
        <label>🔍 Search Employee (Login ID / PAN)</label>
        <asp:TextBox ID="txtSearch" runat="server"
            CssClass="form-control"
            placeholder="Enter Login ID (KGID) or PAN Number"
            MaxLength="20" />
        
    </div>

    <asp:Button ID="btnSearch" runat="server"
        Text="🔍 Search"
        CssClass="btn btn-primary"
        OnClick="btnSearch_Click" />

    <asp:Label ID="lblSearchMessage" runat="server"
        CssClass="text-danger ml-2"></asp:Label>
</asp:Panel>
<hr />

            <!-- Employee Form -->
            <asp:Panel ID="pnlEmployeeForm" runat="server" CssClass="full-page-panel" Visible="true">

                <div class="form-header">
                    <h2>👨‍💼 Employee Details</h2>
                    <asp:Label ID="lblMode" runat="server" CssClass="badge badge-info">Mode: Add New</asp:Label>
                </div>

                 <div class="form-group">
    <label>🆔 Aadhaar Number:</label>
    <asp:TextBox ID="txtAdhar" CssClass="form-control" runat="server"
        MaxLength="12" placeholder="Enter 12-digit Aadhaar"></asp:TextBox>

    <asp:RegularExpressionValidator ID="revAdhar" runat="server"
        ControlToValidate="txtAdhar"
        ValidationExpression="^\d{12}$"
        ErrorMessage="* Aadhaar must be 12 digits"
        CssClass="validator" Display="Dynamic"
        ValidationGroup="vgSave" />
</div>

                <div class="form-group">
    <label>🧾 PAN Number:</label>
    <asp:TextBox ID="txtPAN" CssClass="form-control" runat="server"
        MaxLength="10" placeholder="ABCDE1234F"></asp:TextBox>

    <asp:RegularExpressionValidator ID="revPAN" runat="server"
        ControlToValidate="txtPAN"
        ValidationExpression="^[A-Z]{5}[0-9]{4}[A-Z]{1}$"
        ErrorMessage="* Invalid PAN format"
        CssClass="validator" Display="Dynamic"
        ValidationGroup="vgSave" />
                    <asp:HiddenField ID="hfPanLocked" runat="server" />
</div>


                <div class="form-group"><label>Name:</label>
                    <asp:TextBox ID="txtName" CssClass="form-control" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                        ErrorMessage="* Name required" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave"/>
                </div>
                <!-- NEW: Date of Birth -->
<div class="form-group">
    <label>📅 Date of Birth:</label>
    <asp:TextBox ID="txtDOB" CssClass="form-control" runat="server" TextMode="Date"></asp:TextBox>
    <asp:RequiredFieldValidator ID="rfvDOB" runat="server" ControlToValidate="txtDOB"
        ErrorMessage="* Date of Birth required" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave" />
    <!-- Optional: server-only validation for DOB <= today (client-side skipped) -->
    <asp:CustomValidator ID="cvDOB" runat="server" ControlToValidate="txtDOB"
        ErrorMessage="* DOB cannot be in the future" CssClass="validator" Display="Dynamic"
        OnServerValidate="cvDOB_ServerValidate" ValidationGroup="vgSave" EnableClientScript="false" />
</div>

<!-- NEW: Gender -->
<div class="form-group">
    <label>Gender:</label>
    <asp:DropDownList ID="ddlGender" CssClass="form-control" runat="server">
        <asp:ListItem Value="">-- Select Gender --</asp:ListItem>
        <asp:ListItem Value="Male">Male</asp:ListItem>
        <asp:ListItem Value="Female">Female</asp:ListItem>
        <asp:ListItem Value="Other">Other</asp:ListItem>
    </asp:DropDownList>
    <asp:RequiredFieldValidator ID="rfvGender" runat="server" ControlToValidate="ddlGender"
        InitialValue="" ErrorMessage="* Gender required" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave" />
</div>
                <div class="form-group"><label>Address:</label>
                    <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtAddress"
                        ErrorMessage="* Address required" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave" />
                </div>

                <div class="form-group"><label>Email:</label>
                    <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                        ErrorMessage="* Email required" CssClass="validator" Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                        ErrorMessage="* Invalid Email" ValidationExpression="^[\w\.-]+@[\w\.-]+\.\w{2,}$" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave"/>
                </div>

                <div class="form-group"><label>📅 From Date (Service Start):</label>
                    <asp:TextBox ID="txtFromDate" CssClass="form-control" runat="server" TextMode="Date"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate"
                        ErrorMessage="* From date required" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave" />
                </div>

                <div class="form-group"><label>Service Mode:</label>
                    <asp:DropDownList ID="ddlServiceMode" CssClass="form-control" runat="server"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvServiceMode" runat="server" ControlToValidate="ddlServiceMode"
                        InitialValue="" ErrorMessage="* Select service mode" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave" />
                </div>

                <div class="form-group"><label>📚 Program Code:</label>
                    <asp:DropDownList ID="ddlProgram" CssClass="form-control" runat="server"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvProgram" runat="server" ControlToValidate="ddlProgram"
                        InitialValue="" ErrorMessage="* Select program" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave" />
                </div>

                <div class="form-group"><label>👔 Designation:</label>
                    <asp:DropDownList ID="ddlDesignation" CssClass="form-control" runat="server"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ControlToValidate="ddlDesignation"
                        InitialValue="" ErrorMessage="* Select designation" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave" />
                </div>
                <div class="form-group">
    <label>🎓 Qualification:</label>
    <asp:DropDownList ID="ddlQualification" CssClass="form-control" runat="server">
        <asp:ListItem Value="">-- Select Qualification --</asp:ListItem>
    </asp:DropDownList>

    <asp:RequiredFieldValidator ID="rfvQualification" runat="server"
        ControlToValidate="ddlQualification"
        InitialValue=""
        ErrorMessage="* Select qualification"
        CssClass="validator" Display="Dynamic"
        ValidationGroup="vgSave" />
</div>

                <div class="form-group"><label>💼 Employment Type:</label>
                    <asp:DropDownList ID="ddlEmploymentType" runat="server" CssClass="form-control" onchange="toggleKGID();"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvEmploymentType" runat="server" ControlToValidate="ddlEmploymentType"
                        InitialValue="" ErrorMessage="* Select employment type" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave"/>
                </div>

                <div class="form-group"><label>🏷 Employee Category:</label>
                    <asp:DropDownList ID="ddlCategory" CssClass="form-control" runat="server"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="ddlCategory"
                        InitialValue="" ErrorMessage="* Select category" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave"/>
                </div>

                <div class="form-group"><label>Phone:</label>
                    <asp:TextBox ID="txtPhone" CssClass="form-control" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                        ErrorMessage="* Phone required" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave"/>
                    <!-- Indian phone: 10 digits numeric -->
                    <asp:RegularExpressionValidator ID="revPhone" runat="server" ControlToValidate="txtPhone"
                        ErrorMessage="* Invalid phone (10 digits)" ValidationExpression="^\d{10}$" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave"/>
                </div>

                <div class="form-group"><label>KGID Number (Login ID):</label>
                    <asp:TextBox ID="txtLoginId" CssClass="form-control" runat="server"></asp:TextBox></div>

              <!-- NEW: HOD dropdown -->
<div class="form-group">
    <label>Is HOD?</label>
    <!-- use plain onchange (no duplicate attributes) -->
    <asp:DropDownList ID="ddlHOD" runat="server" CssClass="form-control"
        AutoPostBack="false" onchange="onHodChange();">
        <asp:ListItem Value="">-- Select --</asp:ListItem>
        <asp:ListItem Value="Yes">Yes</asp:ListItem>
        <asp:ListItem Value="No">No</asp:ListItem>
    </asp:DropDownList>
    <asp:RequiredFieldValidator ID="rfvHod" runat="server" ControlToValidate="ddlHOD"
        InitialValue="" ErrorMessage="* Select HOD Yes/No" CssClass="validator" Display="Dynamic" ValidationGroup="vgSave" />
</div>

<!-- HOD Program (hidden by default; shown when HOD == Yes) -->
<div id="hodProgramDiv" runat="server" style="display:none;">
    <div class="form-group">
        <label>📚 Program Code (HOD):</label>
        <asp:DropDownList ID="ddlProgramHod" CssClass="form-control" runat="server"></asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvProgramHod" runat="server" ControlToValidate="ddlProgramHod"
            InitialValue="" ErrorMessage="* Select HOD program" CssClass="validator" Display="Dynamic" EnableClientScript="false" ValidationGroup="vgSave" />
    </div>
</div>
                <asp:Button ID="btnConfirmHod" CssClass="btn btn-danger ml-2" runat="server"
    Text="⚠️ Confirm HOD Reassign" OnClick="btnConfirmHod_Click"
    Visible="false" CausesValidation="false" ToolTip="Confirm reassigning HOD (override existing)" />


                <!-- Action Buttons -->
                <div class="mt-3">
                    <asp:Button ID="btnSave" CssClass="btn btn-primary" runat="server" Text="💾 Save New" ToolTip="Save as new employee" OnClick="btnSave_Click" ValidationGroup="vgSave" />
                    <asp:Button ID="btnEdit" CssClass="btn btn-warning ml-2" runat="server" Text="✏️ Edit" ToolTip="Enable editing for this employee" OnClick="btnEdit_Click" Visible="false" />
                    <asp:Button ID="btnUpdate" CssClass="btn btn-success ml-2" runat="server" Text="✔️ Update" ToolTip="Save changes" OnClick="btnUpdate_Click" ValidationGroup="vgSave" Visible="false" />
                   
                    <asp:Button ID="btnRefresh" CssClass="btn btn-secondary ml-2" runat="server" Text="🔄 Reset" ToolTip="Clear form and reset to Add mode" OnClick="btnRefresh_Click" />
                </div>

                <div class="mt-2"><asp:Label ID="lblMessage" runat="server" CssClass="text-danger"></asp:Label></div>
            </asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>
    
        

</asp:Content>

