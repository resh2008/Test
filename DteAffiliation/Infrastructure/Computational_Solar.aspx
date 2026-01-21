<%@ Page Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Computational_Solar.aspx.cs"
    Inherits="DteAffiliation.Infrastructure.Computational_Solar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<style>
.panel-card{background:#fff;border-radius:12px;box-shadow:0 4px 12px rgba(0,0,0,.08)}
.panel-header{background:#ece7ff;padding:12px 16px;border-radius:12px 12px 0 0}
.panel-header h5{color:#4b3fbf;font-weight:600}
.icon-btn{background:#e6ddff;border:none;border-radius:6px;padding:6px 10px}
</style>

<!-- ================= COMPUTATIONAL FACILITIES ================= -->
<div class="panel-card mb-4">

    <div class="panel-header d-flex justify-content-between align-items-center">
        <h5>Computational Facilities</h5>
        <div>
            <asp:LinkButton ID="btnAdd" runat="server"
                CssClass="icon-btn" OnClick="btnAddRow_Click">➕</asp:LinkButton>
            <asp:LinkButton ID="btnSaveComp" runat="server"
                CssClass="icon-btn" OnClick="btnSaveComp_Click">💾 Save</asp:LinkButton>
        </div>
    </div>

    <div class="p-3">
         <asp:GridView ID="gvComputational" runat="server"
        AutoGenerateColumns="false"
        CssClass="table table-bordered table-sm"
        DataKeyNames="Comp_ID">
      

        <Columns>

           
            <asp:TemplateField HeaderText="Students PCs">
                <ItemTemplate><%# Eval("Students_PC") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtStudentsPC" runat="server"
                        Text='<%# Bind("Students_PC") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

           
            <asp:TemplateField HeaderText="Library PCs">
                <ItemTemplate><%# Eval("Library_PC") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtLibraryPC" runat="server"
                        Text='<%# Bind("Library_PC") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

         
            <asp:TemplateField HeaderText="Admin PCs">
                <ItemTemplate><%# Eval("Admin_PC") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtAdminPC" runat="server"
                        Text='<%# Bind("Admin_PC") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

         
            <asp:TemplateField HeaderText="Faculty PCs">
                <ItemTemplate><%# Eval("Faculty_PC") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtFacultyPC" runat="server"
                        Text='<%# Bind("Faculty_PC") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

          
            <asp:TemplateField HeaderText="Language Lab PCs">
                <ItemTemplate><%# Eval("LanguageLab_PC") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtLanguageLabPC" runat="server"
                        Text='<%# Bind("LanguageLab_PC") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

           
            <asp:TemplateField HeaderText="Internet Bandwidth (Mbps)">
                <ItemTemplate><%# Eval("Internet_Bandwidth") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtBandwidth" runat="server"
                        Text='<%# Bind("Internet_Bandwidth") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

          
            <asp:TemplateField HeaderText="Legal Application Software">
                <ItemTemplate><%# Eval("Legal_App_Software") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtLegalApp" runat="server"
                        Text='<%# Bind("Legal_App_Software") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

           
            <asp:TemplateField HeaderText="Legal System Software">
                <ItemTemplate><%# Eval("Legal_System_Software") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtLegalSystem" runat="server"
                        Text='<%# Bind("Legal_System_Software") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

           
            <asp:TemplateField HeaderText="Open Source Software">
                <ItemTemplate><%# Eval("Open_Source_Software") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtOpenSource" runat="server"
                        Text='<%# Bind("Open_Source_Software") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

          
            <asp:TemplateField HeaderText="Proprietary Software">
                <ItemTemplate><%# Eval("Proprietary_Software") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtProprietary" runat="server"
                        Text='<%# Bind("Proprietary_Software") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

           
            <asp:TemplateField HeaderText="Printers for Students">
                <ItemTemplate><%# Eval("Printers_For_Students") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtPrinters" runat="server"
                        Text='<%# Bind("Printers_For_Students") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

           
            <asp:TemplateField HeaderText="A1 Size Color Printers">
                <ItemTemplate><%# Eval("A1_Color_Printers") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtA1Printers" runat="server"
                        Text='<%# Bind("A1_Color_Printers") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>

           
            

        </Columns>
    </asp:GridView>
  <div class="form-check form-switch">
    <asp:CheckBox ID="chkSolar" runat="server"
        CssClass="form-check-input"
        AutoPostBack="true"
        OnCheckedChanged="chkSolar_CheckedChanged" />
    <label class="form-check-label">Solar Available</label>
</div>



    </div>
</div>

<!-- ================= SOLAR ENERGY DETAILS ================= -->
<div class="panel-card">

    <div class="panel-header d-flex justify-content-between align-items-center">
        <h5>Solar Energy Details</h5>
        <div>
            <asp:LinkButton ID="btnSaveSolar" runat="server"
                CssClass="icon-btn"
                OnClick="btnSaveSolar_Click">💾 Save</asp:LinkButton>

            <asp:LinkButton ID="btnValidateSolar" runat="server"
                CssClass="icon-btn"
                OnClick="btnValidateSolar_Click">✔ Validate</asp:LinkButton>
        </div>
    </div>

    <div class="p-3 row g-3">
        <div class="col-md-4">
            <asp:TextBox ID="txtTotalLand" runat="server"
                CssClass="form-control" Placeholder="Total land (sqm)" />
        </div>

        <div class="col-md-4">
            <asp:TextBox ID="txtRoofBuildings" runat="server"
                CssClass="form-control" Placeholder="No. of rooftop buildings" />
        </div>

        <div class="col-md-4">
            <asp:TextBox ID="txtLandForSolar" runat="server"
                CssClass="form-control" Placeholder="Land for solar (sqm)" />
        </div>

        <div class="col-md-4">
            <asp:TextBox ID="txtRoofArea" runat="server"
                CssClass="form-control" Placeholder="Rooftop area (sqm)" />
        </div>

        <div class="col-md-4">
            <asp:TextBox ID="txtAnnualUnits" runat="server"
                CssClass="form-control" Placeholder="Annual consumption units" />
        </div>

        <div class="col-md-4">
            <asp:TextBox ID="txtAvgRate" runat="server"
                CssClass="form-control" Placeholder="Avg rate per unit" />
        </div>

    </div>
</div>

</asp:Content>
