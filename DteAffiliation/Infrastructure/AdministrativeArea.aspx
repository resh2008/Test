


<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="~/Site.Master"
    CodeBehind="AdministrativeArea.aspx.cs"
    Inherits="DteAffiliation.Infrastructure.AdministrativeArea" %>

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
        .def-yes {
            background-color: #ffd6d6;
        }
    </style>

    <h3>Administrative Area</h3>

  
    <asp:Panel ID="pnlActions" runat="server" CssClass="toolbar">
        <asp:Button ID="btnAdd" runat="server" Text="➕ Add"
            OnClick="btnAdd_Click" />

        <asp:Button ID="btnRefresh" runat="server" Text="🔄 Refresh"
            OnClick="btnRefresh_Click" />

        <asp:Button ID="btnSave" runat="server" Text="💾 Save"
            OnClick="btnSave_Click" />

        <asp:Button ID="btnDelete" runat="server" Text="🗑 Delete"
            OnClick="btnDelete_Click" />
    </asp:Panel>

  
    <asp:GridView ID="gvAdminArea" runat="server"
        CssClass="grid table table-bordered table-sm"
        AutoGenerateColumns="false"
        DataKeyNames="AdminArea_ID"
        ShowHeaderWhenEmpty="true"
        OnRowDataBound="gvAdminArea_RowDataBound">

        <Columns>

           
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:CheckBox ID="chkSelect" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Room Id / Name">
                <ItemTemplate>
                    <asp:TextBox ID="txtRoomId" runat="server"
                        CssClass="form-control"
                        Text='<%# Eval("Room_Id_Name") %>' />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Room Type">
                <ItemTemplate>
                    <asp:DropDownList ID="ddlRoomType" runat="server"
                        CssClass="form-control" />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Area (Sqm)">
                <ItemTemplate>
                    <asp:TextBox ID="txtArea" runat="server"
                        CssClass="form-control"
                        Text='<%# Eval("Area_Sqm") %>' />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Building Name">
                <ItemTemplate>
                    <asp:TextBox ID="txtBuilding" runat="server"
                        CssClass="form-control"
                        Text='<%# Eval("Building_Name") %>' />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Building No">
                <ItemTemplate>
                    <asp:TextBox ID="txtBuildingNo" runat="server"
                        CssClass="form-control"
                        Text='<%# Eval("Building_Number") %>' />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Flooring">
                <ItemTemplate>
                    <asp:DropDownList ID="ddlFloor" runat="server"
                        CssClass="form-control">
                        <asp:ListItem>Ready</asp:ListItem>
                        <asp:ListItem>Not Ready</asp:ListItem>
                    </asp:DropDownList>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Wall & Painting">
                <ItemTemplate>
                    <asp:DropDownList ID="ddlWall" runat="server"
                        CssClass="form-control">
                        <asp:ListItem>Ready</asp:ListItem>
                        <asp:ListItem>Not Ready</asp:ListItem>
                    </asp:DropDownList>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Electrical">
                <ItemTemplate>
                    <asp:DropDownList ID="ddlElec" runat="server"
                        CssClass="form-control">
                        <asp:ListItem>Ready</asp:ListItem>
                        <asp:ListItem>Not Ready</asp:ListItem>
                    </asp:DropDownList>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Furniture">
                <ItemTemplate>
                    <asp:DropDownList ID="ddlFurn" runat="server"
                        CssClass="form-control">
                        <asp:ListItem>Ready</asp:ListItem>
                        <asp:ListItem>Not Ready</asp:ListItem>
                    </asp:DropDownList>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:BoundField DataField="Deficiency" HeaderText="Deficiency" />

        </Columns>
    </asp:GridView>
    
    <h3>Amenities Area</h3>

  
    <asp:Panel ID="AmenPanel" runat="server" CssClass="toolbar">
        <asp:Button ID="Button1" runat="server" Text="➕ Add"
            OnClick="btnAmenAdd_Click" />

        <asp:Button ID="Button2" runat="server" Text="🔄 Refresh"
            OnClick="btnAmenRefresh_Click" />

        <asp:Button ID="Button3" runat="server" Text="💾 Save"
            OnClick="btnAmenSave_Click" />

        <asp:Button ID="Button4" runat="server" Text="🗑 Delete"
            OnClick="btnAmenDelete_Click" />
    </asp:Panel>




    <asp:GridView ID="gvAmenitiesArea"
    runat="server"
   CssClass="grid table table-bordered table-sm"
    AutoGenerateColumns="False"
    DataKeyNames="AmenitiesArea_ID"
   ShowHeaderWhenEmpty="true"



    EmptyDataText="No Amenities Area details available"
    
    GridLines="None"



    OnRowDataBound="gvAmenitiesArea_RowDataBound">

    <Columns>

       
        



          
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:CheckBox ID="chkSelectAmen" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>


      
        <asp:TemplateField HeaderText="Room Id / Name">
            <ItemTemplate>
                <asp:TextBox ID="txtRoomId" runat="server"
                    CssClass="form-control"
                    Text='<%# Eval("Room_Id_Name") %>' />
            </ItemTemplate>
        </asp:TemplateField>

      
        <asp:TemplateField HeaderText="Room Type">
            <ItemTemplate>
                <asp:DropDownList ID="ddlRoomType" runat="server"
                    CssClass="form-control" />
            </ItemTemplate>
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Area in sqm">
            <ItemTemplate>
                <asp:TextBox ID="txtArea" runat="server"
                    CssClass="form-control text-end"
                    Text='<%# Eval("Area_Sqm") %>' />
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

     
        <asp:TemplateField HeaderText="Readiness of Flooring">
            <ItemTemplate>
                <asp:DropDownList ID="ddlFloor" runat="server"
                    CssClass="form-control">
                    <asp:ListItem Text="Ready" Value="Ready" />
                    <asp:ListItem Text="Not Ready" Value="Not Ready" />
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

      
        <asp:TemplateField HeaderText="Readiness of Wall & Painting">
            <ItemTemplate>
                <asp:DropDownList ID="ddlWall" runat="server"
                    CssClass="form-control">
                    <asp:ListItem Text="Ready" Value="Ready" />
                    <asp:ListItem Text="Not Ready" Value="Not Ready" />
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

        
        <asp:TemplateField HeaderText="Readiness of Electrification & Lighting">
            <ItemTemplate>
                <asp:DropDownList ID="ddlElec" runat="server"
                    CssClass="form-control">
                    <asp:ListItem Text="Ready" Value="Ready" />
                    <asp:ListItem Text="Not Ready" Value="Not Ready" />
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

        
        <asp:TemplateField HeaderText="Readiness of Furniture/Fixtures">
            <ItemTemplate>
                <asp:DropDownList ID="ddlFurn" runat="server"
                    CssClass="form-control">
                    <asp:ListItem Text="Ready" Value="Ready" />
                    <asp:ListItem Text="Not Ready" Value="Not Ready" />
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

     
        <asp:TemplateField HeaderText="Air Conditioning">
            <ItemTemplate>
                <asp:DropDownList ID="ddlAC" runat="server"
                    CssClass="form-control">
                    <asp:ListItem Text="Available" Value="Available" />
                    <asp:ListItem Text="Not Available" Value="Not Available" />
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>







</asp:Content>
