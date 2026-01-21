<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="TERChargesReciept.aspx.cs" Inherits="DteAffiliation.College.TERChargesReciept" %>


<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<div class="card shadow p-4 mt-5 mx-auto" style="max-width:800px;">

    <h4 class="text-center text-primary mb-3">
        TER Receipt Upload
    </h4>

    <asp:Label ID="lblMsg" runat="server"></asp:Label>

    <div class="row mb-3">
        <div class="col-md-4">
            <label>No. of Programs</label>
            <asp:TextBox ID="txtPrograms" runat="server"
                CssClass="form-control"
                AutoPostBack="true"
                OnTextChanged="txtPrograms_TextChanged" />
        </div>

        <div class="col-md-4">
            <label>Calculated TER Amount</label>
            <asp:TextBox ID="txtCalculatedAmount" runat="server"
                CssClass="form-control"
                ReadOnly="true" />
        </div>

        <div class="col-md-4">
            <label>Amount Paid</label>
            <asp:TextBox ID="txtAmountPaid" runat="server"
                CssClass="form-control" />
        </div>
    </div>

    <div class="mb-3">
        <label>Upload Receipt (PDF / JPG)</label>
        <asp:FileUpload ID="fuReceipt" runat="server"
            CssClass="form-control" />
    </div>

    <div class="text-center">
        <asp:Button ID="btnUpload" runat="server"
            Text="Upload Receipt"
            CssClass="btn btn-primary"
            OnClick="btnUpload_Click" />
    </div>

</div>

</asp:Content>
