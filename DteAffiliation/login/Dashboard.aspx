<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" MasterPageFile="~/Site.Master" Inherits ="DteAffiliation.login.Dashboard" %>


<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Affiliation Dashboard
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- DASHBOARD HEADER -->
    <div class="dashboard-header py-4">
        <div class="container">
            <div class="row align-items-center">
                
                <div class="col-md-8">
                    <h1 class="display-5 fw-bold mb-2">College Affiliation Dashboard</h1>
                    <p class="lead mb-0 opacity-75">
                        Comprehensive overview of institutional metrics and performance indicators
                    </p>
                </div>

                <div class="col-md-4 text-md-end mt-3 mt-md-0">
                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-select shadow-sm" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlYear_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>

            </div>
        </div>
    </div>

    <div class="container mt-4">

        <!-- DASHBOARD CARDS -->
        <div class="row g-4">

            <!-- Total Colleges -->
            <div class="col-md-4">
                <div class="card text-white bg-primary shadow">
                    <div class="card-body">
                        <h5 class="card-title">Total Colleges</h5>
                        <asp:Label ID="lblTotalColleges" runat="server" CssClass="display-6 fw-bold"></asp:Label>
                    </div>
                </div>
            </div>

            <!-- Total Students -->
            <div class="col-md-4">
                <div class="card text-white bg-success shadow">
                    <div class="card-body">
                        <h5 class="card-title">Total Students</h5>
                        <asp:Label ID="lblTotalStudents" runat="server" CssClass="display-6 fw-bold"></asp:Label>
                    </div>
                </div>
            </div>

            <!-- Total Faculty -->
            <div class="col-md-4">
                <div class="card text-white bg-warning shadow">
                    <div class="card-body">
                        <h5 class="card-title">Student–Faculty Ratio</h5>
                        <asp:Label ID="lblStudentFacultyRatio" runat="server" CssClass="display-6 fw-bold"></asp:Label>
                    </div>
                </div>
            </div>

        </div>

        <!-- CHART AREA -->
        <div class="row mt-5">
            <div class="col-md-12">
                <div class="card shadow-lg">
                    <div class="card-header bg-dark text-white">
                        <h5 class="mb-0">Student–Faculty Ratio Analysis</h5>
                    </div>
                    <div class="card-body">
                        <canvas id="ratioChart"></canvas>
                    </div>
                </div>
            </div>
        </div>

        <!-- GRID VIEW SECTION -->
        <div class="row mt-5">
            <div class="col-md-12">
                <div class="card shadow">
                    <div class="card-header bg-info text-white">
                        <h5 class="mb-0">Institution Details</h5>
                    </div>
                    <div class="card-body">

                        <asp:GridView ID="gvInstitutions" runat="server" CssClass="table table-striped table-bordered"
                            AutoGenerateColumns="false">

                            <Columns>

                                <asp:BoundField DataField="InstitutionCode" HeaderText="Code" />
                                <asp:BoundField DataField="InstitutionName" HeaderText="Institution Name" />
                                <asp:BoundField DataField="TotalStudents" HeaderText="Students" />
                                <asp:BoundField DataField="TotalFaculty" HeaderText="Faculty" />
                                <asp:BoundField DataField="Ratio" HeaderText="Ratio" />

                            </Columns>

                        </asp:GridView>

                    </div>
                </div>
            </div>
        </div>

    </div>

</asp:Content>
