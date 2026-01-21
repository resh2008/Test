<%@ Page Language="C#"
    AutoEventWireup="true"
    CodeBehind="SFR.aspx.cs"
    Inherits="DteAffiliation.Employee.SFR"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .page-title {
            font-size: 22px;
            font-weight: 600;
            color: #3b3bbf;
            border-bottom: 1px solid #c7c7ff;
            padding-bottom: 6px;
            margin-bottom: 15px;
        }
        .grid-header {
            background-color: #a9a1ff;
            color: #000;
            font-weight: 600;
        }
        .shortage {
            color: red;
            font-weight: bold;
        }
        .adequate {
            color: green;
            font-weight: bold;
        }
    </style>

    <!-- TITLE -->
    <div class="page-title">Course-Faculty</div>

    <!-- ACTION BAR -->
    <div class="mb-3">
        <asp:Button ID="btnRefresh" runat="server"
            Text="Refresh"
            CssClass="btn btn-primary"
            OnClick="btnRefresh_Click" />
    </div>

    <!-- GRID -->
    <asp:GridView ID="gvSFR" runat="server"
        AutoGenerateColumns="False"
        CssClass="table table-bordered table-striped"
        HeaderStyle-CssClass="grid-header"
        DataKeyNames="Program_Code"
        OnRowEditing="gvSFR_RowEditing"
        OnRowCancelingEdit="gvSFR_RowCancelingEdit"
        OnRowUpdating="gvSFR_RowUpdating">

        <Columns>

            <asp:BoundField DataField="Program_Code" HeaderText="Course Code"  ReadOnly="true"/>
            <asp:BoundField DataField="Program_Name" HeaderText="Name of the Course"  ReadOnly="true"/>
            <asp:BoundField DataField="IntakeApplied" HeaderText="Intake Applied"  ReadOnly="true"/>
            <asp:BoundField DataField="RequiredFaculty" HeaderText="Number of Required Faculty"  ReadOnly="true" />

            <asp:TemplateField HeaderText="Number of Faculty">
                <ItemTemplate>
                    <%# Eval("ActualFaculty") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtActualFaculty"
                        runat="server"
                        Text='<%# Bind("ActualFaculty") %>'
                        CssClass="form-control"
                        Width="80px" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Deficiency">
                <ItemTemplate>
                    <asp:Label ID="lblDef" runat="server"
                        Text='<%# Eval("Deficiency") %>'
                        CssClass='<%# Convert.ToInt32(Eval("Deficiency")) > 0 ? "shortage" : "adequate" %>' />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:CommandField ShowEditButton="true" />

        </Columns>
    </asp:GridView>

</asp:Content>
