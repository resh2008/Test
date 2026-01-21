<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/Site.Master" CodeBehind="ProgramInstitutionMapping.aspx.cs" Inherits="DteAffiliation.College.ProgramInstitutionMapping" %>





<asp:Content ContentPlaceHolderID="MainContent" runat="server">

<style>
    .section-title {
        font-size: 22px;
        color: #3b3be3;
        border-bottom: 2px solid #c7c2ff;
        margin-bottom: 15px;
        padding-bottom: 5px;
    }

    .toolbar-btn {
        background: #c7c2ff;
        border: none;
        color: #000;
        padding: 6px 12px;
        border-radius: 6px;
        margin-right: 5px;
        font-size: 13px;
    }

    .toolbar-btn.primary {
        background: #6f63ff;
        color: #fff;
    }

    .grid-header {
        background: #a89bff;
        color: #000;
        font-weight: bold;
    }

    .grid-row-selected {
        background-color: #f6c39f !important;
    }
</style>

<!-- ================= HEADER ================= -->
<div class="section-title">
    Program – Institution Mapping
</div>

<!-- ================= INPUT PANEL ================= -->
<div style="border:1px solid #c7c2ff; border-radius:6px; padding:12px; margin-bottom:15px;">

    <asp:DropDownList ID="ddlProgram" runat="server"
        CssClass="form-control"
        Width="300px"
        style="display:inline-block; margin-right:10px;" />

    <asp:DropDownList ID="ddlAffYear" runat="server"
        CssClass="form-control"
        Width="150px"
        style="display:inline-block; margin-right:10px;" />

    <asp:TextBox ID="txtIntake" runat="server"
        CssClass="form-control"
        Width="120px"
        Placeholder="Intake"
        style="display:inline-block; margin-right:10px;" />

    <asp:CheckBox ID="chkAided" runat="server" Text=" Aided" />

</div>

<!-- ================= TOOLBAR ================= -->
<div style="margin-bottom:10px;">
    <asp:Button ID="btnSave" runat="server"
        Text="➕ Add Program"
        CssClass="toolbar-btn primary"
        OnClick="btnSave_Click" />

    <asp:Button ID="btnDelete" runat="server"
        Text="🗑 Delete"
        CssClass="toolbar-btn"
        Visible='<%# ShowDeleteCheckBox() %>'
        OnClick="btnDelete_Click" />
</div>

<asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>

<!-- ================= GRID ================= -->
<asp:GridView ID="gvMappings" runat="server"
    AutoGenerateColumns="False"
    CssClass="table"
    GridLines="None">

    <HeaderStyle CssClass="grid-header" />

    <Columns>

      <asp:TemplateField>
    <HeaderTemplate>
        <asp:CheckBox runat="server" />
    </HeaderTemplate>
    <ItemTemplate>
        <asp:CheckBox ID="chkSelect" runat="server" />
    </ItemTemplate>
</asp:TemplateField>


        <asp:BoundField DataField="Program_Code" HeaderText="Program Code" />
        <asp:BoundField DataField="Affiliation_Year" HeaderText="Affiliation Year" />
        <asp:BoundField DataField="Current_Approved_Intake" HeaderText="Approved Intake" />

        <asp:TemplateField HeaderText="Aided">
            <ItemTemplate>
                <%# Convert.ToBoolean(Eval("Is_Aided")) ? "Yes" : "No" %>
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>

</asp:Content>
