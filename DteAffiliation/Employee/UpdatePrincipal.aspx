<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdatePrincipal.aspx.cs" Inherits="DteAffiliation.Employee.UpdatePrincipal" MasterPageFile="~/Site.Master"  %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="TitleContent" runat="server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <style>
        .profile-img { max-width: 220px; width:100%; height:auto; border-radius:8px; object-fit:cover; }
        .form-label { font-weight:600; }
        .card { border-radius:8px; }
    </style>
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4">
        <div class="row">
            <div class="col-lg-8">
                <asp:Panel ID="pnlMessage" runat="server" CssClass="mb-3"></asp:Panel>
                <asp:ValidationSummary ID="valSummary" runat="server"
    CssClass="alert alert-danger"
    ValidationGroup="VG_Save"
    HeaderText="Please fix the following:" />
                <div class="card p-3 mb-3">
                    <h4>Employee Basic Details</h4>
                    <hr />
                    <asp:HiddenField ID="hfEmployeeId" runat="server" />

                    <div class="row">
                        <div class="col-md-4 mb-2">
                            <label class="form-label">Employee ID</label>
                            <asp:Label ID="lblEmployeeID" runat="server" CssClass="form-control-plaintext" />
                        </div>
                        <div class="col-md-4 mb-2">
                            <label class="form-label">Adhar</label>
                            <asp:Label ID="lblAdhar" runat="server" CssClass="form-control-plaintext" />
                        </div>
                        <div class="col-md-4 mb-2">
                            <label class="form-label">Name</label>
                            <asp:Label ID="lblName" runat="server" CssClass="form-control-plaintext" />
                        </div>

                        <div class="col-md-12 mb-2">
                            <label class="form-label">Address</label>
                            <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" CssClass="form-control" Rows="3"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvAddress" runat="server"
        ControlToValidate="txtAddress"
        ErrorMessage="Address is required."
        CssClass="text-danger small"
        Display="Dynamic"
        ValidationGroup="VG_Save" />
                            <asp:RegularExpressionValidator ID="revAddress" runat="server"
        ControlToValidate="txtAddress"
        ValidationExpression="^(?=.{5,500}$).*"
        ErrorMessage="Address must be at least 5 characters."
        CssClass="text-danger small"
        Display="Dynamic"
        ValidationGroup="VG_Save" />
                        </div>

                        <div class="col-md-4 mb-2">
                            <label class="form-label">Email</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
        ControlToValidate="txtEmail"
        ErrorMessage="Email is required."
        CssClass="text-danger small"
        Display="Dynamic"
        ValidationGroup="VG_Save" />
    <asp:RegularExpressionValidator ID="revEmail" runat="server"
        ControlToValidate="txtEmail"
        ValidationExpression="^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$"
        ErrorMessage="Enter a valid email address."
        CssClass="text-danger small"
        Display="Dynamic"
        ValidationGroup="VG_Save" />
                        </div>

                        <div class="col-md-4 mb-2">
                            <label class="form-label">Phone</label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvPhone" runat="server"
        ControlToValidate="txtPhone"
        ErrorMessage="Phone is required."
        CssClass="text-danger small"
        Display="Dynamic"
        ValidationGroup="VG_Save" />
    <asp:RegularExpressionValidator ID="revPhone" runat="server"
        ControlToValidate="txtPhone"
        ValidationExpression="^[6-9][0-9]{9}$"
        ErrorMessage="Enter a valid 10-digit mobile number starting with 6–9."
        CssClass="text-danger small"
        Display="Dynamic"
        ValidationGroup="VG_Save" />
                        </div>

                        <div class="col-md-4 mb-2">
                            <label class="form-label">DOB</label>
                            <asp:Label ID="lblDOB" runat="server" CssClass="form-control-plaintext" />
                        </div>

                        <div class="col-md-6 mb-2">
                            <label class="form-label">Current Institution</label>
                            <asp:Label ID="lblInstitution" runat="server" CssClass="form-control-plaintext" />
                        </div>

                        <div class="col-md-6 mb-2">
                            <label class="form-label">Program</label>
                            <asp:Label ID="lblProgram" runat="server" CssClass="form-control-plaintext" />
                        </div>

                        <div class="col-md-6 mb-2">
                            <label class="form-label">Designation</label>
                            <asp:Label ID="lblDesignation" runat="server" CssClass="form-control-plaintext" />
                        </div>

                        <div class="col-md-6 mb-2">
                            <label class="form-label">Employment Type (editable)</label>
                            <asp:DropDownList ID="ddlEmploymentType" runat="server" CssClass="form-select"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvEmpType" runat="server"
        ControlToValidate="ddlEmploymentType"
        InitialValue=""
        ErrorMessage="Please select an Employment Type."
        CssClass="text-danger small"
        Display="Dynamic"
        ValidationGroup="VG_Save" />
                        </div>
                        <div class="col-md-6 mb-2">
    <label class="form-label">Qualification (editable)</label>
    <asp:DropDownList ID="ddlQualification" runat="server" CssClass="form-select"></asp:DropDownList>
    <asp:RequiredFieldValidator ID="rfvQualification" runat="server"
        ControlToValidate="ddlQualification"
        InitialValue=""
        ErrorMessage="Please select a Qualification."
        CssClass="text-danger small"
        Display="Dynamic"
        ValidationGroup="VG_Save" />
</div>




                        <div class="col-md-6 mb-2">
                            <label class="form-label">Employee Category</label>
                            <asp:Label ID="lblCategory" runat="server" CssClass="form-control-plaintext" />
                        </div>

                        <div class="col-md-6 mb-2">
                            <label class="form-label">Gender</label>
                            <asp:Label ID="lblGender" runat="server" CssClass="form-control-plaintext" />
                        </div>

                        <div class="col-12 mt-3">
                             <asp:Button ID="btnSave" runat="server" Text="Save Changes"
        CssClass="btn btn-primary" OnClick="btnSave_Click"
        ValidationGroup="VG_Save" />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary ms-2" OnClick="btnCancel_Click" />
                        </div>
                    </div>
                </div>

            </div>

            <!-- Right column: image & upload -->
            <div class="col-lg-4">
                <div class="card p-3 text-center">
                    <asp:Image ID="imgEmployee" runat="server" CssClass="profile-img" ImageUrl="~/images/EMPLOYEE.JPG" AlternateText="Employee" />
                    <hr />
                    <asp:FileUpload ID="fuImage" runat="server" CssClass="form-control mb-2" />
                    <asp:Button ID="btnUploadImage" runat="server" Text="Upload Image" CssClass="btn btn-success" OnClick="btnUploadImage_Click" />
                    <asp:Label ID="lblUploadMsg" runat="server" CssClass="text-danger d-block mt-2" />
                </div>

                <div class="card p-3 mt-3">
                    <h6>Quick Info</h6>
                    <p><strong>Employee ID:</strong> <asp:Label ID="lblEmployeeID2" runat="server" /></p>
                    <p><strong>Name:</strong> <asp:Label ID="lblName2" runat="server" /></p>
                    <p><strong>Phone:</strong> <asp:Label ID="lblPhone2" runat="server" /></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

