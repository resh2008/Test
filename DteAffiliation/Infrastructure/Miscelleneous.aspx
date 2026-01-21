 +<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Miscelleneous.aspx.cs" Inherits="DteAffiliation.Infrastructure.Miscelleneous" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    <style>
        .page-wrap { padding: 16px 8px; }

        /* Govt/NIC-like header strip */
        .gov-header {
            background: #0b3a75;
            color: #fff;
            border-radius: 8px;
            padding: 12px 14px;
            margin-bottom: 14px;
        }
        .gov-header h4 { margin: 0; font-weight: 700; }
        .gov-header .sub { opacity: .85; font-size: 13px; }

        .card-nic {
            border: 1px solid #d7dde6;
            border-radius: 8px;
        }
        .card-nic .card-header {
            background: #f3f6fb;
            border-bottom: 1px solid #d7dde6;
            font-weight: 700;
        }

        /* Radio button list look */
        .rbl {
            border: 1px solid #cfd7e3;
            padding: 6px 10px;
            border-radius: 6px;
            display: inline-block;
            background: #fff;
        }
        .rbl label { margin-right: 14px; }

        .table td { vertical-align: top; }
        .table td:first-child { width: 60%; }
        .muted { color: #6c757d; }

        /* Loading overlay */
        .loadingDiv {
            position: fixed; top: 0; left: 0;
            width: 100%; height: 100%;
            background: rgba(0,0,0,.25);
            z-index: 9999;
        }
        .loadingText {
            position: absolute; top: 45%; left: 45%;
            background: #fff;
            padding: 10px 16px;
            border-radius: 6px;
            font-weight: 700;
            border: 1px solid #d7dde6;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- IMPORTANT:
         Do NOT add <asp:ScriptManager> here if Site.Master already has one.
         Otherwise you will get "Only one instance of ScriptManager..." error.
    -->

    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <div class="loadingDiv"><span class="loadingText">Loading ...</span></div>
        </ProgressTemplate>
    </asp:UpdateProgress>

    <div class="page-wrap">
        <div class="gov-header shadow-sm">
            <div class="d-flex justify-content-between align-items-center flex-wrap gap-2">
                <div>
                    <h4>Other Required Facilities Data</h4>
                    <div class="sub">Fill and Save facility details</div>
                </div>
                <div class="text-end">
                    <asp:Label ID="lblMsg" runat="server" EnableViewState="false" />
                </div>
            </div>
        </div>

        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>

                <asp:HiddenField ID="hdfUsername" runat="server" />

                <div class="card card-nic shadow-sm">
                    <div class="card-header">
                        Sections
                        <span class="muted fw-normal"> (Click to expand)</span>
                    </div>

                    <div class="card-body">

                        <!-- Bootstrap 5 Accordion -->
                        <div class="accordion" id="accFacilities">

                            <!-- General Requirements -->
                            <div class="accordion-item">
                                <h2 class="accordion-header" id="hGen">
                                    <button class="accordion-button" type="button"
                                        data-bs-toggle="collapse" data-bs-target="#cGen"
                                        aria-expanded="true" aria-controls="cGen">
                                        General Requirements
                                    </button>
                                </h2>
                                <div id="cGen" class="accordion-collapse collapse show"
                                     aria-labelledby="hGen" data-bs-parent="#accFacilities">
                                    <div class="accordion-body p-2 p-md-3">

                                        <table class="table table-bordered mb-0">
                                            <tr>
                                                <td>Internet facility at Principal Chamber</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblInternetPrincipal" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Internet facility at Office</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblInternetOffice" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>High speed photo copier available</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblPhotocopier" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>CCTV class rooms monitoring installed</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblCCTV" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Smart board/OHP/e-learning introduced</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblELearning" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Bio-metric attendance with online Aadhar Linked</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblBiometric" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Anti Ragging Committee constituted</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblAntiRagging" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Women’s Protection Committee constituted</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblWomenProtection" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                        </table>

                                    </div>
                                </div>
                            </div>

                            <!-- Sports and Medical -->
                            <div class="accordion-item">
                                <h2 class="accordion-header" id="hSports">
                                    <button class="accordion-button collapsed" type="button"
                                        data-bs-toggle="collapse" data-bs-target="#cSports"
                                        aria-expanded="false" aria-controls="cSports">
                                        Sports and Medical
                                    </button>
                                </h2>
                                <div id="cSports" class="accordion-collapse collapse"
                                     aria-labelledby="hSports" data-bs-parent="#accFacilities">
                                    <div class="accordion-body p-2 p-md-3">

                                        <table class="table table-bordered mb-0">
                                            <tr>
                                                <td>Play Ground</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblPlayGround" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Indoor Games</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblIndoorGames" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Gymnasium</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblGymnasium" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Medical Officer</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblMedicalOfficer" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                        </table>

                                    </div>
                                </div>
                            </div>

                            <!-- Others -->
                            <div class="accordion-item">
                                <h2 class="accordion-header" id="hOther">
                                    <button class="accordion-button collapsed" type="button"
                                        data-bs-toggle="collapse" data-bs-target="#cOther"
                                        aria-expanded="false" aria-controls="cOther">
                                        Others
                                    </button>
                                </h2>
                                <div id="cOther" class="accordion-collapse collapse"
                                     aria-labelledby="hOther" data-bs-parent="#accFacilities">
                                    <div class="accordion-body p-2 p-md-3">

                                        <table class="table table-bordered mb-0">
                                            <tr>
                                                <td>Alumini Association</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblAlumini" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Placement and Training</td>
                                                <td>
                                                    <asp:RadioButtonList ID="rblPlacement" runat="server"
                                                        RepeatDirection="Horizontal" CssClass="rbl">
                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                        </table>

                                    </div>
                                </div>
                            </div>

                        </div>

                        <!-- Save -->
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                        <div class="mt-3 d-flex justify-content-center">
                            <asp:Button ID="btnSave" runat="server" Text="SAVE"
                                CssClass="btn btn-primary px-5" OnClick="btnSave_Click" />
                        </div>
                              </ContentTemplate>
                        </asp:UpdatePanel>

                    </div>
                </div>

            </ContentTemplate>
             <Triggers>
        <asp:PostBackTrigger ControlID="btnSave" />
    </Triggers>
        </asp:UpdatePanel>

    </div>

</asp:Content>
