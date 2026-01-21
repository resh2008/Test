<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InstitutionDetails.aspx.cs" Inherits="DteAffiliation.College.InstitutionDetails" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

<div class="card mb-4">
    <div class="card-header bg-light fw-bold">
        Institution Details : Basic Details
    </div>

   <div class="card-body">
    <div class="row mb-3">
        <div class="col-md-3 text-center">
            <asp:Image ID="imgProfile" runat="server" CssClass="img-thumbnail mb-2"
                Width="150px" Height="150px" />
            <asp:FileUpload ID="fuProfile" runat="server" />
            <small class="text-danger d-block mt-2">
                If profile picture is not updated, please logout & login again
            </small>
        </div>

        <div class="col-md-9">
            <div class="row mb-3">
                <div class="col-md-6">
                    <label>Current Application Number<span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtAppNo" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label>Permanent Institute ID</label>
                    <asp:TextBox ID="txtPermId" runat="server" CssClass="form-control" />
                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-6">
                    <label>Academic Year<span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtAcademicYear" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label>Institute Current Status</label>
                    <asp:TextBox ID="txtStatus" runat="server" CssClass="form-control" />
                </div>
            </div>

            <div class="text-end">
                <asp:Button ID="btnSaveBasic" runat="server"
                    Text="Save & Submit"
                    CssClass="btn btn-primary"
                    OnClick="btnSaveBasic_Click" />
            </div>
        </div>
    </div>
</div></div>


           

<!-- MORE INFORMATION -->

<div class="card">
    <div class="card-header bg-light fw-bold">
        Institution Details : More Information
    </div>

    <div class="card-body">

        <div class="row mb-3">
            <div class="col-md-6">
                <label>Name of Institution<span class="text-danger">*</span></label>
                <asp:TextBox ID="txtInstName" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-6">
                <label>District<span class="text-danger">*</span></label>
                <asp:TextBox ID="txtDistrict" runat="server" CssClass="form-control" />
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-6">
                <label>Address of Institution<span class="text-danger">*</span></label>
                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control"
                    TextMode="MultiLine" Rows="3" />
            </div>

            <div class="col-md-3">
                <label>State / UT<span class="text-danger">*</span></label>
                <asp:TextBox ID="txtState" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label>PIN Code<span class="text-danger">*</span></label>
                <asp:TextBox ID="txtPin" runat="server" CssClass="form-control" />
            </div>
        </div>

        

    </div>
    <div class="row mb-3">
            <div class="col-md-4">
                <label>AICTE Region</label>
                <asp:TextBox ID="txtAICTERegion" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-4">
                <label>Institution Type</label>
                <asp:DropDownList ID="ddlInstitutionType" runat="server" CssClass="form-control">
                    <asp:ListItem Value="">-- Select --</asp:ListItem>
                    <asp:ListItem Value="Government">Government</asp:ListItem>
                    <asp:ListItem Value="Private">Private</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="col-md-4">
                <label>% Grant from Government</label>
                <asp:TextBox ID="txtGrantPercent" runat="server" CssClass="form-control" />
            </div>
        </div>

        <!-- YEARS -->
        <div class="row mb-3">
            <div class="col-md-6">
                <label>Year of Establishment</label>
                <asp:TextBox ID="txtYearEstablishment" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-6">
                <label>Year of First Approval</label>
                <asp:TextBox ID="txtYearApproval" runat="server" CssClass="form-control" />
            </div>
        </div>

        <!-- AISHE -->
        <div class="row mb-3">
            <div class="col-md-3">
                <label>AISHE Prefix</label>
                <asp:TextBox ID="txtAISHEPrefix" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label>AISHE Numeric Code</label>
                <asp:TextBox ID="txtAISHENumber" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-6">
                <label>AISHE Code</label>
                <asp:TextBox ID="txtAISHECode" runat="server" CssClass="form-control" />
            </div>
        </div>

        <!-- OTHER DETAILS -->
        <div class="mb-3">
            <label>Mandatory Disclosure Link</label>
            <asp:TextBox ID="txtDisclosureLink" runat="server" CssClass="form-control" />
        </div>

        <!-- YES / NO FLAGS -->
        <div class="row mb-3">
            <div class="col-md-3">
                <label>Self Financed Course</label><br />
                <asp:RadioButtonList ID="rblSelfFinanced" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                    <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                </asp:RadioButtonList>
            </div>

            <div class="col-md-3">
                <label>PwD Only</label><br />
                <asp:RadioButtonList ID="rblPwdOnly" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                    <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                </asp:RadioButtonList>
            </div>

            <div class="col-md-3">
                <label>Women Institution</label><br />
                <asp:RadioButtonList ID="rblWomen" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                    <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                </asp:RadioButtonList>
            </div>

            <div class="col-md-3">
                <label>NAAC Accredited</label><br />
                <asp:RadioButtonList ID="rblNAAC" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                    <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                </asp:RadioButtonList>
            </div>
        </div>

        <!-- NAAC DETAILS -->
        <div class="row mb-3">
            <div class="col-md-6">
                <label>NAAC CGPA</label>
                <asp:TextBox ID="txtNAACCGPA" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-6">
                <label>NAAC Letter Grade</label>
                <asp:TextBox ID="txtNAACGrade" runat="server" CssClass="form-control" />
            </div>
        </div>

        <!-- MINORITY -->
        <div class="row mb-3">
            <div class="col-md-6">
                <label>Minority Institution</label><br />
                <asp:RadioButtonList ID="rblMinority" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                    <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                </asp:RadioButtonList>
            </div>

            <div class="col-md-6">
                <label>Minority Type</label>
                <asp:TextBox ID="txtMinorityType" runat="server" CssClass="form-control" />
            </div>
        </div>

       
                    <div class="text-end">
    <asp:Button ID="btnSave" runat="server" Text="Save & Submit"
        CssClass="btn btn-primary"
        OnClick="btnSave_Click" />
</div>

    </div>




</asp:Content>
