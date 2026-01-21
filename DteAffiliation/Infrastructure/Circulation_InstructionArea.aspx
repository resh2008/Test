<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Circulation_InstructionArea.aspx.cs" Inherits="DteAffiliation.Infrastructure.Circulation_InstructionArea" %>

 
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<style>
    .toolbar {
        background: #f5f5ff;
        padding: 8px;
        border-radius: 4px;
        margin-bottom: 10px;
    }
    .grid th {
        background: #7c6ce0;
        color: white;
    }
</style>

<!-- ===================================================== -->
<!-- COMMON / CIRCULATION AREA -->
<!-- ===================================================== -->

<h3>Common / Circulation Area</h3>

<asp:Panel ID="pnlCirculationActions" runat="server" CssClass="toolbar">
    <asp:Button ID="btnCirAdd" runat="server" Text="➕ Add" OnClick="btnAddCirculation_Click" />
    <asp:Button ID="btnCirRefresh" runat="server" Text="🔄 Refresh" OnClick="btnRefresh_Click" />
    <asp:Button ID="btnCirSave" runat="server" Text="💾 Save" OnClick="btnSave_Click" />
    <asp:Button ID="btnCirDelete" runat="server" Text="🗑 Delete" OnClick="btnCirDelete_Click" />
</asp:Panel>

<asp:GridView ID="gvCirculationArea"
    runat="server"
    CssClass="grid table table-bordered table-sm"
    AutoGenerateColumns="False"
    DataKeyNames="Circulation_ID"
    ShowHeaderWhenEmpty="true"
    OnRowDataBound="gvCirculationArea_RowDataBound"
    EmptyDataText="No Common / Circulation Area details available">

    <Columns>

        <asp:TemplateField>
            <ItemTemplate>
                <asp:CheckBox ID="chkSelect" runat="server" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Area Type">
            <ItemTemplate>
                <asp:DropDownList ID="ddlAreaType" runat="server" CssClass="form-control">
                    <asp:ListItem>Corridor</asp:ListItem>
                    <asp:ListItem>Staircase</asp:ListItem>
                    <asp:ListItem>Other Common Area</asp:ListItem>
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Average Carpet Area (Sqm)">
            <ItemTemplate>
                <asp:TextBox ID="txtArea" runat="server"
                    CssClass="form-control text-end"
                    Text='<%# Eval("Average_Carpet_Area") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Building Name">
            <ItemTemplate>
                <asp:TextBox ID="txtBuilding" runat="server"
                    CssClass="form-control"
                    Text='<%# Eval("Building_Name") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Building Number">
            <ItemTemplate>
                <asp:TextBox ID="txtBuildingNo" runat="server"
                    CssClass="form-control"
                    Text='<%# Eval("Building_Number") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Flooring">
            <ItemTemplate>
                <asp:DropDownList ID="ddlFloor" runat="server" CssClass="form-control">
                    <asp:ListItem>Ready</asp:ListItem>
                    <asp:ListItem>Not Ready</asp:ListItem>
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Wall & Painting">
            <ItemTemplate>
                <asp:DropDownList ID="ddlWall" runat="server" CssClass="form-control">
                    <asp:ListItem>Ready</asp:ListItem>
                    <asp:ListItem>Not Ready</asp:ListItem>
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Electrification & Lighting">
            <ItemTemplate>
                <asp:DropDownList ID="ddlElec" runat="server" CssClass="form-control">
                    <asp:ListItem>Ready</asp:ListItem>
                    <asp:ListItem>Not Ready</asp:ListItem>
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>

<!-- ===================================================== -->
<!-- INSTRUCTIONAL AREA -->
<!-- ===================================================== -->

<h3 class="mt-4">Instructional Area</h3>

<asp:Panel ID="pnlInstructionalActions" runat="server" CssClass="toolbar">
    <asp:Button ID="btnInsAdd" runat="server" Text="➕ Add" OnClick="btnInsAdd_Click" />
    <asp:Button ID="btnInsRefresh" runat="server" Text="🔄 Refresh" OnClick="btnInsRefresh_Click" />
    <asp:Button ID="btnInsSave" runat="server" Text="💾 Save" OnClick="btnInsSave_Click" />
    <asp:Button ID="btnInsDelete" runat="server" Text="🗑 Delete" OnClick="btnInsDelete_Click" />
</asp:Panel>

<asp:GridView ID="gvInstructionalArea"
    runat="server"
    CssClass="grid table table-bordered table-sm"
    AutoGenerateColumns="False"
    DataKeyNames="Instructional_ID"
    ShowHeaderWhenEmpty="true"
    OnRowDataBound="gvInstructionalArea_RowDataBound"

    EmptyDataText="No Instructional Area details available">

    <Columns>

        <asp:TemplateField>
            <ItemTemplate>
                <asp:CheckBox ID="chkselect2" runat="server" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Room Id / Name">
            <ItemTemplate>
                <asp:TextBox ID="txtRoomId" runat="server"
                    CssClass="form-control"
                    Text='<%# Eval("Room_Id") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Room Type">
            <ItemTemplate>
                <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control" />
                    
               
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Area (Sqm)">
            <ItemTemplate>
                <asp:TextBox ID="txtArea" runat="server"
                    CssClass="form-control text-end"
                    Text='<%# Eval("Area_Sqm") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Building Name">
            <ItemTemplate>
                <asp:TextBox ID="txtBuildingName" runat="server"
                    CssClass="form-control"
                    Text='<%# Eval("Building_Name") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Building Number">
            <ItemTemplate>
                <asp:TextBox ID="txtBuildingNo" runat="server"
                    CssClass="form-control"
                    Text='<%# Eval("Building_Number") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Flooring">
            <ItemTemplate>
                <asp:DropDownList ID="ddlFlooring" runat="server" CssClass="form-control">
                    <asp:ListItem>Ready</asp:ListItem>
                    <asp:ListItem>Not Ready</asp:ListItem>
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Wall & Painting">
            <ItemTemplate>
                <asp:DropDownList ID="ddlPainting" runat="server" CssClass="form-control">
                    <asp:ListItem>Ready</asp:ListItem>
                    <asp:ListItem>Not Ready</asp:ListItem>
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Electrification">
            <ItemTemplate>
                <asp:DropDownList ID="ddlElectrification" runat="server" CssClass="form-control">
                    <asp:ListItem>Ready</asp:ListItem>
                    <asp:ListItem>Not Ready</asp:ListItem>
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>

</asp:Content>
