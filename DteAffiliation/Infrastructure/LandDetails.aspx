<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="LandDetails.aspx.cs" Inherits="DteAffiliation.Infrastructure.LandDetails" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


<div class="container-fluid mt-3">

<!-- ================= LAND DETAILS ================= -->
<div class="card mb-4 shadow-sm">
    <div class="card-header bg-primary text-white">
        <h5 class="mb-0">Land Details</h5>
    </div>

    <div class="card-body">
        <div class="row g-3">

            <div class="col-md-3">
                <label>Location</label>
                <asp:TextBox ID="txtLocation" CssClass="form-control" runat="server" />
            </div>

            <div class="col-md-3">
                <label>Land in Hilly Area</label>
                <asp:DropDownList ID="ddlHilly" CssClass="form-control" runat="server">
                    <asp:ListItem Text="Yes" Value="Y"/>
                    <asp:ListItem Text="No" Value="N"/>
                </asp:DropDownList>
            </div>

            <div class="col-md-3">
                <label>Total Area (Acres)</label>
                <asp:TextBox ID="txtTotalArea" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-3">
                <label>FSI</label>
                <asp:TextBox ID="txtFSI" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-3">
                <label>No. of Pieces</label>
                <asp:TextBox ID="txtPieces" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-3">
                <label>Land Piece Area 1 (Acres)</label>
                <asp:TextBox ID="txtArea1" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-3">
                <label>Land Piece Area 2 (Acres)</label>
                <asp:TextBox ID="txtArea2" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-3">
                <label>Land Piece Area 3 (Acres)</label>
                <asp:TextBox ID="txtArea3" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-4">
                <label>Land Registered With</label>
                <asp:TextBox ID="txtRegisteredWith" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-4">
                <label>Date of Registration</label>
                <asp:TextBox ID="txtRegDate" TextMode="Date" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-4">
                <label>Land Use Certificate Issued By</label>
                <asp:TextBox ID="txtIssuedBy" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-4">
                <label>Land Use Certificate Issued Date</label>
                <asp:TextBox ID="txtIssuedDate" TextMode="Date" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-4">
                <label>Is Land Mortgaged</label>
                <asp:DropDownList ID="ddlMortgage" CssClass="form-control" runat="server">
                    <asp:ListItem Text="Yes" Value="Y"/>
                    <asp:ListItem Text="No" Value="N"/>
                </asp:DropDownList>
            </div>

            <div class="col-md-4">
                <label>Mortgaged Purpose</label>
                <asp:TextBox ID="txtMortgagePurpose" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-4">
                <label>Built-up Area (Sqm)</label>
                <asp:TextBox ID="txtBuiltUp" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-4">
                <label>Max Distance Between Land Pieces (Km)</label>
                <asp:TextBox ID="txtDistance" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-4">
                <label>Area Earmarked for Institution (Acres)</label>
                <asp:TextBox ID="txtEarmarked" CssClass="form-control" runat="server"/>
            </div>

            <!-- Latitude / Longitude -->
            <div class="col-md-2"><label>Lat Deg</label><asp:TextBox ID="txtLatDeg" CssClass="form-control" runat="server"/></div>
            <div class="col-md-2"><label>Lat Min</label><asp:TextBox ID="txtLatMin" CssClass="form-control" runat="server"/></div>
            <div class="col-md-2"><label>Lat Sec</label><asp:TextBox ID="txtLatSec" CssClass="form-control" runat="server"/></div>

            <div class="col-md-2"><label>Lon Deg</label><asp:TextBox ID="txtLonDeg" CssClass="form-control" runat="server"/></div>
            <div class="col-md-2"><label>Lon Min</label><asp:TextBox ID="txtLonMin" CssClass="form-control" runat="server"/></div>
            <div class="col-md-2"><label>Lon Sec</label><asp:TextBox ID="txtLonSec" CssClass="form-control" runat="server"/></div>

            <div class="col-md-6">
                <label>High Tension Line Passing</label>
                <asp:DropDownList ID="ddlHT" CssClass="form-control" runat="server">
                    <asp:ListItem Text="Yes" Value="Y"/>
                    <asp:ListItem Text="No" Value="N"/>
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label>River / Rail / Road Passing</label>
                <asp:DropDownList ID="ddlRRR" CssClass="form-control" runat="server">
                    <asp:ListItem Text="Yes" Value="Y"/>
                    <asp:ListItem Text="No" Value="N"/>
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label>Ownership Details</label>
                <asp:TextBox ID="txtOwnership" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-6">
                <label>Additional Land for Merger / New Program</label>
                <asp:DropDownList ID="ddlAdditionalLand" CssClass="form-control" runat="server">
                    <asp:ListItem Text="Yes" Value="Y"/>
                    <asp:ListItem Text="No" Value="N"/>
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label>Total Land after Merger (Acres)</label>
                <asp:TextBox ID="txtTotalAfterMerger" CssClass="form-control" runat="server"/>
            </div>

            <div class="col-md-6">
                <label>Use Off-Campus after Merger?</label>
                <asp:DropDownList ID="ddlOffCampus" CssClass="form-control" runat="server">
                    <asp:ListItem Text="Yes" Value="Y"/>
                    <asp:ListItem Text="No" Value="N"/>
                </asp:DropDownList>
            </div>

        </div>

        <div class="text-end mt-3">
            <asp:Button ID="btnSave" CssClass="btn btn-success" Text="Save" runat="server" OnClick="btnSave_Click"/>
      <br />

            <asp:Label
    ID="lblMessage"
    runat="server"
    EnableViewState="false"
    CssClass="alert"
    Visible="false">
</asp:Label>

        </div>
    </div>
</div>

<!-- ================= LAND REGISTRATION GRID ================= -->
<div class="card shadow-sm">
    <div class="card-header bg-secondary text-white">
        <h5 class="mb-0">Land Details : More Information</h5>
    </div>

    <!-- ACTION TOOLBAR -->
<div class="d-flex justify-content-end mb-2 gap-2">

    <!-- ADD -->
    <asp:LinkButton ID="btnAddRow" runat="server"
        CssClass="btn btn-outline-primary btn-sm"
        ToolTip="Add Land Registration"
        OnClick="btnAddRow_Click">
        <i class="fa fa-plus"></i> Add
    </asp:LinkButton>

    <!-- SAVE -->
    <asp:LinkButton ID="btnSaveGrid" runat="server"
        CssClass="btn btn-outline-success btn-sm"
        ToolTip="Save Changes"
        OnClick="btnSaveGrid_Click">
        <i class="fa fa-save"></i> Save
    </asp:LinkButton>

    <!-- DELETE -->
    <asp:LinkButton ID="btnDeleteRow" runat="server"
        CssClass="btn btn-outline-danger btn-sm"
        ToolTip="Delete Selected"
        OnClick="btnDeleteRow_Click"
        OnClientClick="return confirm('Delete selected record?');">
        <i class="fa fa-trash"></i> Delete
    </asp:LinkButton>

</div>




    <div class="card-body">
       
       

    <asp:GridView ID="GridView1" runat="server"
    CssClass="table table-bordered table-striped"
    AutoGenerateColumns="false"
    DataKeyNames="Land_Reg_ID">
    

    <Columns>

        <asp:TemplateField HeaderText="Reg No">
            <ItemTemplate>
                <asp:TextBox ID="txtRegNo" runat="server"
                    Text='<%# Eval("Land_Reg_Number") %>' CssClass="form-control"/>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Reg Date">
            <ItemTemplate>
                <asp:TextBox ID="txtRegDate" runat="server"
                    Text='<%# Eval("Reg_Date","{0:yyyy-MM-dd}") %>'
                    TextMode="Date" CssClass="form-control"/>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Area (Acres)">
            <ItemTemplate>
                <asp:TextBox ID="txtArea" runat="server"
                    Text='<%# Eval("Area_Acres") %>' CssClass="form-control"/>
            </ItemTemplate>
        </asp:TemplateField>

        
        <asp:TemplateField HeaderText="Khasra Number">
            <ItemTemplate>
                <asp:TextBox ID="txtkhasra" runat="server"
                    Text='<%# Eval("Khasra_Number") %>' CssClass="form-control"/>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Plot / Survey Number">
    <ItemTemplate>
        <asp:TextBox ID="txtPlot" runat="server"
            Text='<%# Eval("Plot_Survey_Number") %>' CssClass="form-control"/>
    </ItemTemplate>
</asp:TemplateField>
                <asp:TemplateField HeaderText="Land Situated At">
    <ItemTemplate>
        <asp:TextBox ID="txtloc" runat="server"
            Text='<%# Eval("Land_Situated_At") %>' CssClass="form-control"/>
    </ItemTemplate>
</asp:TemplateField>


        <asp:TemplateField HeaderText="Ownership">
            <ItemTemplate>
                <asp:TextBox ID="txtOwnership" runat="server"
                    Text='<%# Eval("Ownership_Type") %>' CssClass="form-control"/>
            </ItemTemplate>
        </asp:TemplateField>
          <asp:TemplateField HeaderText="Registered Name">
            <ItemTemplate>
                <asp:TextBox ID="txtRegName" runat="server"
                    Text='<%# Eval("Registered_In_Name") %>' CssClass="form-control"/>
            </ItemTemplate>
        </asp:TemplateField>


         <asp:TemplateField HeaderText="Land Use Certificate Issued">
     <ItemTemplate>
         <asp:TextBox ID="txtlanduse" runat="server"
             Text='<%# Eval("LandUseCert") %>' CssClass="form-control"/>
      </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>
</div>
     










</div>

</div>
</asp:Content>
