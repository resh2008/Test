<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AreaRequirements.aspx.cs" Inherits="DteAffiliation.affiliation.AreaRequirements" %>


<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Required: Script Manager -->
 

    <div class="container mt-4">

        <div class="card shadow">
            <div class="card-header bg-primary text-white fw-bold">
                Area Requirements (Lab / Rooms)
            </div>

            <div class="card-body">

                <!-- ADD NEW AREA -->
                <div class="row g-3">

                    <div class="col-md-4">
                        <label class="form-label">Department</label>
                        <asp:TextBox ID="txtDept" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="col-md-4">
                        <label class="form-label">Room Name</label>
                        <asp:TextBox ID="txtRoom" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="col-md-2">
                        <label class="form-label">Area (Sq M)</label>
                        <asp:TextBox ID="txtArea" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="col-md-2">
                        <label class="form-label">Status</label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                            <asp:ListItem Value="CC">COMPLETED</asp:ListItem>
                            <asp:ListItem Value="CI">INCOMPLETE</asp:ListItem>
                            <asp:ListItem Value="UC">UNDER CONSTRUCTION</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-12 text-end mt-3">
                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-success"
                            Text="Add Area"
                            OnClick="btnSave_Click" />
                    </div>

                </div>

                <hr />

                <!-- GRID -->
                <asp:GridView ID="gvLab" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-bordered table-striped mt-3"
                    OnRowCommand="gvLab_RowCommand">

                    <Columns>

                        <asp:BoundField DataField="Department" HeaderText="Department" />
                        <asp:BoundField DataField="RoomName" HeaderText="Room Name" />
                        <asp:BoundField DataField="Area" HeaderText="Area (SqM)" />
                        <asp:BoundField DataField="BuildStatus" HeaderText="Status" />

                        <!-- Delete -->
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDelete" runat="server"
                                    Text="Delete" CssClass="btn btn-danger btn-sm"
                                    CommandName="del"
                                    CommandArgument='<%# Eval("LabAreaID") %>'>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>

            </div>
        </div>

    </div>

</asp:Content>
