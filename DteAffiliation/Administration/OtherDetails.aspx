<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="OtherDetails.aspx.cs"
    Inherits="DteAffiliation.Administration.OtherDetails"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h3 class="mb-3 text-primary">Institution Other Details & Anti-Ragging</h3>
    <hr />

    <!-- ================= OTHER DETAILS ================= -->
    <h5 class="text-success mb-3">Other Details</h5>

    <table class="table table-bordered">
        <thead class="table-light">
            <tr>
                <th style="width:5%">#</th>
                <th>Particulars</th>
                <th style="width:20%">Yes / No</th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td>1</td>
                <td>List of Faculty Members Uploaded on Portal</td>
                <td>
                    <asp:DropDownList ID="ddlFacultyUploaded" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>2</td>
                <td>Faculty Paid as per Approved Pay Scale</td>
                <td>
                    <asp:DropDownList ID="ddlPaidScale" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>3</td>
                <td>Institution Operating from Permanent Site</td>
                <td>
                    <asp:DropDownList ID="ddlPermanentSite" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>4</td>
                <td>Fees, Reservation, Admission & Document Retention Policies Uploaded</td>
                <td>
                    <asp:DropDownList ID="ddlPolicies" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>5</td>
                <td>Approved Courses & Intake Displayed at Institution Entrance</td>
                <td>
                    <asp:DropDownList ID="ddlIntakeDisplayed" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
        </tbody>
    </table>

    <div class="alert alert-info">
        <strong>Deficiency :</strong>
        <asp:Label ID="lblOtherDeficiency" runat="server" Font-Bold="true" />
        <span class="text-muted">(Auto calculated)</span>
    </div>

    <hr />



    <!-- ================= ANTI-RAGGING ================= -->
    <h5 class="text-danger mb-3">Anti-Ragging Details</h5>

    <table class="table table-bordered">
        <thead class="table-light">
            <tr>
                <th style="width:5%">#</th>
                <th>Particulars</th>
                <th style="width:20%">Yes / No</th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td>1</td>
                <td>Anti-Ragging Committee Constituted</td>
                <td>
                    <asp:DropDownList ID="ddlCommittee" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>2</td>
                <td>Anti-Ragging Squad Formed</td>
                <td>
                    <asp:DropDownList ID="ddlSquad" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>3</td>
                <td>Undertaking Collected from Students</td>
                <td>
                    <asp:DropDownList ID="ddlStudents" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>4</td>
                <td>Counselors Appointed</td>
                <td>
                    <asp:DropDownList ID="ddlCounselors" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>5</td>
                <td>Undertaking Collected from Parents</td>
                <td>
                    <asp:DropDownList ID="ddlParents" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>6</td>
                <td>Hostel Students Undertaking Collected</td>
                <td>
                    <asp:DropDownList ID="ddlHostelStudents" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>7</td>
                <td>Hostel Parents Undertaking Collected</td>
                <td>
                    <asp:DropDownList ID="ddlHostelParents" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </td>
            </tr>
        </tbody>
    </table>

    <div class="alert alert-info">
        <strong>Deficiency :</strong>
        <asp:Label ID="lblAntiDeficiency" runat="server" Font-Bold="true" />
        <span class="text-muted">(Auto calculated)</span>
    </div>

    <div class="text-center mt-4">
        <asp:Button ID="btnSave" runat="server"
                    Text="Save All Details"
                    CssClass="btn btn-primary btn-lg"
                    OnClick="btnSave_Click" />
    </div>

</asp:Content>
