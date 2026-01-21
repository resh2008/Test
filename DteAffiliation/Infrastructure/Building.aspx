<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Building.aspx.cs" Inherits="DteAffiliation.Infrastructure.Building" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<div class="container-fluid">

    <!-- ================= BUILDING DETAILS ================= -->
    <div class="card mb-4">
        <div class="card-header fw-bold">
            Building Details
        </div>

        <div class="card-body row g-3">

            <div class="col-md-3">
                <label>Building Status</label>
                <asp:TextBox ID="txtStatus" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label>Total Built-up Area (sqm) – Ready</label>
                <asp:TextBox ID="txtBuiltupReady" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label>Total Carpet Area – Amenities</label>
                <asp:TextBox ID="txtAmenities" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label>Total Carpet Area – Instructional</label>
                <asp:TextBox ID="txtInstructional" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label>Total Carpet Area – Administrative</label>
                <asp:TextBox ID="txtAdministrative" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label>Access & Circulation Area (sqm)</label>
                <asp:TextBox ID="txtCirculation" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label>Total Built-up Area (sqm) – Planned</label>
                <asp:TextBox ID="txtPlanned" runat="server" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label>Private Lease Building?</label>
                <asp:DropDownList ID="ddlLease" runat="server" CssClass="form-control">
                    <asp:ListItem Text="Yes" Value="Y" />
                    <asp:ListItem Text="No" Value="N" />
                </asp:DropDownList>
            </div>

            <div class="col-md-3">
                <label>NBC Norms Maintained?</label>
                <asp:DropDownList ID="ddlNBC" runat="server" CssClass="form-control">
                    <asp:ListItem Text="Yes" Value="Y" />
                    <asp:ListItem Text="No" Value="N" />
                </asp:DropDownList>
            </div>

            <div class="col-md-9">
                <label>Activities in the building other than AICTE courses</label>
                <asp:TextBox ID="txtActivities" runat="server"
                    CssClass="form-control"
                    TextMode="MultiLine" Rows="2" />
            </div>

            <div class="col-md-12 text-end">
                <asp:Button ID="btnSaveBuilding" runat="server"
                    Text="Save Building Details"
                    CssClass="btn btn-primary"
                    OnClick="btnSaveBuilding_Click" />
            </div>

        </div>
    </div>

    <!-- ================= MORE INFORMATION ================= -->
    <div class="card">
        <div class="card-header fw-bold d-flex justify-content-between">
            <span>Building Details : More Information</span>
            <asp:Button ID="btnAddRow" runat="server"
                Text="➕ Add"
                CssClass="btn btn-success btn-sm"
                OnClick="btnAddRow_Click" />
        </div>

        <div class="card-body">
            <asp:GridView ID="gvMoreInfo" runat="server"
                CssClass="table table-bordered table-striped"
                AutoGenerateColumns="false"
                DataKeyNames="Info_ID"

                OnRowEditing="gvMoreInfo_RowEditing"
                OnRowUpdating="gvMoreInfo_RowUpdating"
                OnRowCancelingEdit="gvMoreInfo_RowCancelingEdit"
                OnRowDeleting="gvMoreInfo_RowDeleting">

                <Columns>

                    <asp:TemplateField HeaderText="Carpet Area (Amenities)">
                        <ItemTemplate><%# Eval("Carpet_Amenities") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtCarpet" runat="server"
                                Text='<%# Bind("Carpet_Amenities") %>'
                                CssClass="form-control" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Area Approved">
                        <ItemTemplate><%# Eval("Area_Approved") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtApproved" runat="server"
                                Text='<%# Bind("Area_Approved") %>'
                                CssClass="form-control" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Area Constructed">
                        <ItemTemplate><%# Eval("Area_Constructed") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtConstructed" runat="server"
                                Text='<%# Bind("Area_Constructed") %>'
                                CssClass="form-control" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Activities Conducted">
                        <ItemTemplate><%# Eval("Activities_Conducted") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtActivities" runat="server"
                                Text='<%# Bind("Activities_Conducted") %>'
                                CssClass="form-control" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Non-AICTE Courses">
                        <ItemTemplate><%# Eval("Non_AICTE_Courses") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtNonAICTE" runat="server"
                                Text='<%# Bind("Non_AICTE_Courses") %>'
                                CssClass="form-control" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Approving Authority">
                        <ItemTemplate><%# Eval("Plan_Approving_Authority") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtAuthority" runat="server"
                                Text='<%# Bind("Plan_Approving_Authority") %>'
                                CssClass="form-control" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Approval Date">
                        <ItemTemplate>
                            <%# Eval("Plan_Approval_Date", "{0:dd/MM/yyyy}") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtDate" runat="server"
                                Text='<%# Bind("Plan_Approval_Date", "{0:yyyy-MM-dd}") %>'
                                TextMode="Date"
                                CssClass="form-control" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:CommandField ShowEditButton="true" />
                    <asp:CommandField ShowDeleteButton="true" />

                </Columns>
            </asp:GridView>
        </div>
    </div>

</div>

</asp:Content>
