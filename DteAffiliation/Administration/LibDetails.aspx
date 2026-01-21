<%@ Page Language="C#" MasterPageFile="/Site.Master" AutoEventWireup="true" CodeBehind="LibDetails.aspx.cs" Inherits="DteAffiliation.Administration.LibDetails" %>



<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
 <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <div class="loadingDiv">Loading ...</div>
        </ProgressTemplate>
    </asp:UpdateProgress>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <asp:HiddenField ID="hdfid" runat="server" />
            <div class="card shadow-sm">
                <div class="card-header bg-primary text-white fw-bold">Library Book Details</div>
                <div class="card-body">
                    <div class="row g-3">

                     


                        <div class="col-md-12">
                            <table class="table table-sm">
                                <tr>
                                    <td>General</td>
                                    <td><asp:TextBox ID="txtgencnt" runat="server" CssClass="form-control"></asp:TextBox></td>
                                    <td>World Bank</td>
                                    <td><asp:TextBox ID="txtwbcnt" runat="server" CssClass="form-control"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>SC/ST Book</td>
                                    <td><asp:TextBox ID="txtscstcnt" runat="server" CssClass="form-control"></asp:TextBox></td>
                                    <td>Others</td>
                                    <td><asp:TextBox ID="txtoth" runat="server" CssClass="form-control"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>No. Of Volumes</td>
                                    <td><asp:TextBox ID="txtvolcnt" runat="server" CssClass="form-control"></asp:TextBox></td>
                                    <td>No. of Titles</td>
                                    <td><asp:TextBox ID="txttltcnt" runat="server" CssClass="form-control"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>No. Of e-Book Volumes</td>
                                    <td><asp:TextBox ID="txteVolCnt" runat="server" CssClass="form-control"></asp:TextBox></td>
                                    <td>No. of e-Book Titles</td>
                                    <td><asp:TextBox ID="txteTitleCnt" runat="server" CssClass="form-control"></asp:TextBox></td>
                                </tr>
                            </table>
                        </div>

                        <div class="col-12 text-center">
                            <asp:Button ID="btnSave" runat="server" Text="SAVE" CssClass="btn btn-primary me-2" OnClick="btnSave_Click" />
                            <asp:Button ID="btnReset" runat="server" Text="RESET" CssClass="btn btn-secondary me-2" OnClick="btnReset_Click" />
                            <asp:Button ID="btnExportPdf" runat="server" Text="Export PDF" CssClass="btn btn-danger me-2" OnClick="btnExportPdf_Click" />
                            <asp:Button ID="btnExportExcel" runat="server" Text="Export Excel" CssClass="btn btn-success" OnClick="btnExportExcel_Click" />
                        </div>

                        <div class="col-12 mt-3">
                            <asp:GridView ID="gvData" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped">
                                <Columns>
                                   
                                    <asp:BoundField DataField="General" HeaderText="General" />
                                    <asp:BoundField DataField="WB" HeaderText="World Bank" />
                                    <asp:BoundField DataField="SCST" HeaderText="SC/ST Book" />
                                    <asp:BoundField DataField="OTH" HeaderText="Others" />
                                    <asp:BoundField DataField="VOL" HeaderText="No. Of Volumes" />
                                    <asp:BoundField DataField="TITLE" HeaderText="No. of Titles" />
                                    <asp:BoundField DataField="V_COL" HeaderText="No. Of e-Book Volumes" />
                                    <asp:BoundField DataField="E_TITLE" HeaderText="No. Of e-Book Titles" />
                                </Columns>
                            </asp:GridView>
                        </div>

                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
