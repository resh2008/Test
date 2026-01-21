<%@ Page Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AntiRaggingCommittee.aspx.cs"
    Inherits="DteAffiliation.Administration.AntiRaggingCommittee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-3">Anti-Ragging</h4>
<hr />

<div class="row g-3">

    <div class="col-md-4">
        <label class="form-label fw-semibold">
            Affidavit obtained from Parents of all the Students
        </label>
        <asp:DropDownList ID="ddlAffidavitParentsAll" runat="server"
            CssClass="form-select">
            <asp:ListItem Text="Yes" Value="Y" />
            <asp:ListItem Text="No" Value="N" />
        </asp:DropDownList>
    </div>

    <div class="col-md-4">
        <label class="form-label fw-semibold">
            Constitution of Anti-Ragging Squad
        </label>
        <asp:DropDownList ID="ddlSquad" runat="server"
            CssClass="form-select">
            <asp:ListItem Text="Yes" Value="Y" />
            <asp:ListItem Text="No" Value="N" />
        </asp:DropDownList>
    </div>

    <div class="col-md-4">
        <label class="form-label fw-semibold">
            Constitution of Anti-Ragging Committee
        </label>
        <asp:DropDownList ID="ddlCommittee" runat="server"
            CssClass="form-select">
            <asp:ListItem Text="Yes" Value="Y" />
            <asp:ListItem Text="No" Value="N" />
        </asp:DropDownList>
    </div>

    <div class="col-md-4">
        <label class="form-label fw-semibold">
            Affidavit obtained from Students staying in Hostel
        </label>
        <asp:DropDownList ID="ddlAffidavitHostelStudents" runat="server"
            CssClass="form-select">
            <asp:ListItem Text="Yes" Value="Y" />
            <asp:ListItem Text="No" Value="N" />
        </asp:DropDownList>
    </div>

    <div class="col-md-4">
        <label class="form-label fw-semibold">
            Appointment of Counselors
        </label>
        <asp:DropDownList ID="ddlCounselors" runat="server"
            CssClass="form-select">
            <asp:ListItem Text="Yes" Value="Y" />
            <asp:ListItem Text="No" Value="N" />
        </asp:DropDownList>
    </div>

    <div class="col-md-4">
        <label class="form-label fw-semibold">
            Affidavit obtained from all Students
        </label>
        <asp:DropDownList ID="ddlAffidavitAllStudents" runat="server"
            CssClass="form-select">
            <asp:ListItem Text="Yes" Value="Y" />
            <asp:ListItem Text="No" Value="N" />
        </asp:DropDownList>
    </div>

    <div class="col-md-6">
        <label class="form-label fw-semibold">
            Affidavit obtained from Parents of Students staying in Hostel
        </label>
        <asp:DropDownList ID="ddlAffidavitHostelParents" runat="server"
            CssClass="form-select">
            <asp:ListItem Text="Yes" Value="Y" />
            <asp:ListItem Text="No" Value="N" />
        </asp:DropDownList>
    </div>

</div>

<div class="mt-3">
    <asp:Button ID="btnSaveAntiRagging" runat="server"
        Text="💾 Save Anti-Ragging Details"
        CssClass="btn btn-primary"
        OnClick="btnSaveAntiRagging_Click" />
</div>
    <div class="mt-3">
    <asp:Label ID="lblMsg" runat="server" EnableViewState="false"></asp:Label>
</div>


    <hr class="mt-4 mb-4" />


    <h4 class="mb-3">Anti-Ragging Committee Details</h4>


    <div class="mb-2 d-flex gap-2">
    <asp:LinkButton ID="btnAddNew" runat="server"
        CssClass="btn btn-success btn-sm"
        OnClick="btnAddNew_Click">
        ➕ Add
    </asp:LinkButton>

    <asp:LinkButton ID="btnSave" runat="server"
        CssClass="btn btn-primary btn-sm"
        OnClick="btnSave_Click">
        💾 Save
    </asp:LinkButton>

    <asp:LinkButton ID="btnDelete" runat="server"
        CssClass="btn btn-danger btn-sm"
        OnClick="btnDelete_Click"
        OnClientClick="return confirm('Delete selected record?');">
        🗑️ Delete
    </asp:LinkButton>
</div>

    <br />

  <asp:GridView ID="gvCommittee" runat="server"
    AutoGenerateColumns="False"
    DataKeyNames="CommitteeID"
    CssClass="table table-bordered table-striped"
    OnRowEditing="gvCommittee_RowEditing"
    OnRowCancelingEdit="gvCommittee_RowCancelingEdit"
    OnRowUpdating="gvCommittee_RowUpdating">

    <Columns>

       
        <asp:TemplateField HeaderText="Select">
            <ItemTemplate>
                <asp:CheckBox ID="chkDelete" runat="server" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Committee Type">
            <ItemTemplate><%# Eval("CommitteeType") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtCommitteeType" runat="server"
                    CssClass="form-control"
                    Text='<%# Bind("CommitteeType") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Order Ref No">
            <ItemTemplate><%# Eval("OrderRefNo") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtOrderRef" runat="server"
                    CssClass="form-control"
                    Text='<%# Bind("OrderRefNo") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Date of Appointment">
            <ItemTemplate>
                <%# Eval("AppointmentDate","{0:dd/MM/yyyy}") %>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtDate" runat="server"
                    CssClass="form-control"
                    Text='<%# Bind("AppointmentDate","{0:yyyy-MM-dd}") %>'
                    TextMode="Date" />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Member Name">
            <ItemTemplate><%# Eval("MemberName") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtName" runat="server"
                    CssClass="form-control"
                    Text='<%# Bind("MemberName") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Profession">
            <ItemTemplate><%# Eval("Profession") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtProfession" runat="server"
                    CssClass="form-control"
                    Text='<%# Bind("Profession") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Mobile No">
            <ItemTemplate><%# Eval("MobileNo") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtMobile" runat="server"
                    CssClass="form-control"
                    Text='<%# Bind("MobileNo") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

     
        <asp:CommandField ShowEditButton="True" />

    </Columns>
</asp:GridView>

</asp:Content>
