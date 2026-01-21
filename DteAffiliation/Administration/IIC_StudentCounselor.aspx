<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/Site.Master" CodeBehind="IIC_StudentCounselor.aspx.cs" Inherits="DteAffiliation.Administration.IIC_StudentCounselor" %>



<asp:Content ContentPlaceHolderID="MainContent" runat="server">

<h4>Student Counselor Details</h4>

<div class="mb-2 d-flex gap-2">
    <asp:LinkButton ID="btnAddSC" runat="server" CssClass="btn btn-success btn-sm"
        OnClick="btnAddSC_Click">➕</asp:LinkButton>

    <asp:LinkButton ID="btnSaveSC" runat="server" CssClass="btn btn-primary btn-sm"
        OnClick="btnSaveSC_Click">💾</asp:LinkButton>

    <asp:LinkButton ID="btnDeleteSC" runat="server" CssClass="btn btn-danger btn-sm"
        OnClick="btnDeleteSC_Click">🗑️</asp:LinkButton>
</div>

<asp:GridView ID="gvSC" runat="server"
    AutoGenerateColumns="False"
    DataKeyNames="CommitteeID"
    CssClass="table table-bordered table-sm"
    OnRowEditing="gv_RowEditing"
    OnRowCancelingEdit="gv_RowCancelingEdit">

    <Columns>

 
        <asp:TemplateField>
            <ItemTemplate>
                <asp:CheckBox ID="chkDelete" runat="server" />
            </ItemTemplate>
        </asp:TemplateField>

     
        <asp:TemplateField HeaderText="Committee Type">
            <ItemTemplate><%# Eval("CommitteeType") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtCommitteeType" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("CommitteeType") %>' ReadOnly="true" />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Order Ref No">
            <ItemTemplate><%# Eval("OrderRefNo") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtOrderRef" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("OrderRefNo") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Appointment Date">
            <ItemTemplate><%# Eval("AppointmentDate","{0:dd/MM/yyyy}") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtDate" runat="server"
                    TextMode="Date"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("AppointmentDate","{0:yyyy-MM-dd}") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

     
        <asp:TemplateField HeaderText="Member Name">
            <ItemTemplate><%# Eval("MemberName") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtName" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("MemberName") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

  
        <asp:TemplateField HeaderText="Profession">
            <ItemTemplate><%# Eval("Profession") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtProf" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("Profession") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Associated With">
            <ItemTemplate><%# Eval("AssociatedWith") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtAssoc" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("AssociatedWith") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

      
        <asp:TemplateField HeaderText="Mobile">
            <ItemTemplate><%# Eval("MobileNo") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtMobile" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("MobileNo") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

      
        <asp:TemplateField HeaderText="Email">
            <ItemTemplate><%# Eval("EmailID") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEmail" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("EmailID") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>



<hr />
<h4>Institution–Industry Cell Details</h4>

<div class="mb-2 d-flex gap-2">
    <asp:LinkButton ID="btnAddIIC" runat="server" CssClass="btn btn-success btn-sm"
        OnClick="btnAddIIC_Click">➕</asp:LinkButton>

    <asp:LinkButton ID="btnSaveIIC" runat="server" CssClass="btn btn-primary btn-sm"
        OnClick="btnSaveIIC_Click">💾</asp:LinkButton>

    <asp:LinkButton ID="btnDeleteIIC" runat="server" CssClass="btn btn-danger btn-sm"
        OnClick="btnDeleteIIC_Click">🗑️</asp:LinkButton>
</div>

<asp:GridView ID="gvIIC" runat="server"
    AutoGenerateColumns="False"
    DataKeyNames="CommitteeID"
    CssClass="table table-bordered table-sm"
  >

    <Columns>

        <asp:TemplateField>
            <ItemTemplate>
                <asp:CheckBox ID="chkDelete" runat="server" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Committee Type">
            <ItemTemplate><%# Eval("CommitteeType") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtCommitteeType" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("CommitteeType") %>' ReadOnly="true" />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Order Ref No">
            <ItemTemplate><%# Eval("OrderRefNo") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtOrderRef" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("OrderRefNo") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Appointment Date">
            <ItemTemplate><%# Eval("AppointmentDate", "{0:dd/MM/yyyy}") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtDate" runat="server"
                    TextMode="Date"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("AppointmentDate","{0:yyyy-MM-dd}") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Member Name">
            <ItemTemplate><%# Eval("MemberName") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtName" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("MemberName") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Profession">
            <ItemTemplate><%# Eval("Profession") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtProf" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("Profession") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Associated With">
            <ItemTemplate><%# Eval("AssociatedWith") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtAssoc" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("AssociatedWith") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Mobile">
            <ItemTemplate><%# Eval("MobileNo") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtMobile" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("MobileNo") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Email">
            <ItemTemplate><%# Eval("EmailID") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEmail" runat="server"
                    CssClass="form-control form-control-sm"
                    Text='<%# Bind("EmailID") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>
    <h4>Internal Compliants Committee (IC) Details</h4>

<div class="mb-2 d-flex gap-2">
    <asp:LinkButton ID="btnAddICC" runat="server" CssClass="btn btn-success btn-sm"
        OnClick="btnAddICC_Click">➕</asp:LinkButton>
    <asp:LinkButton ID="btnSaveICC" runat="server" CssClass="btn btn-primary btn-sm"
        OnClick="btnSaveICC_Click">💾</asp:LinkButton>
    <asp:LinkButton ID="btnDeleteICC" runat="server" CssClass="btn btn-danger btn-sm"
        OnClick="btnDeleteICC_Click">🗑️</asp:LinkButton>
</div>

<asp:GridView ID="gvICC" runat="server"
    AutoGenerateColumns="False"
    DataKeyNames="CommitteeID"
    CssClass="table table-bordered table-sm"
    OnRowEditing="gv_RowEditing"
    OnRowCancelingEdit="gv_RowCancelingEdit">

    <Columns>
    

    <asp:TemplateField>
        <ItemTemplate>
            <asp:CheckBox ID="chkDelete" runat="server" />
        </ItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Committee Type">
        <ItemTemplate><%# Eval("CommitteeType") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtCommitteeType" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("CommitteeType") %>' ReadOnly="true" />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Order Ref No">
        <ItemTemplate><%# Eval("OrderRefNo") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtOrderRef" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("OrderRefNo") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Appointment Date">
        <ItemTemplate><%# Eval("AppointmentDate", "{0:dd/MM/yyyy}") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtDate" runat="server"
                TextMode="Date"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("AppointmentDate","{0:yyyy-MM-dd}") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Member Name">
        <ItemTemplate><%# Eval("MemberName") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtName" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("MemberName") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Profession">
        <ItemTemplate><%# Eval("Profession") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtProf" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("Profession") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Associated With">
        <ItemTemplate><%# Eval("AssociatedWith") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtAssoc" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("AssociatedWith") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Mobile">
        <ItemTemplate><%# Eval("MobileNo") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtMobile" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("MobileNo") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Email">
        <ItemTemplate><%# Eval("EmailID") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtEmail" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("EmailID") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

</Columns>
    
</asp:GridView>

<hr />

<!-- ================= SC / ST COMMITTEE ================= -->
<h4>SC / ST Committee Details</h4>

<div class="mb-2 d-flex gap-2">
    <asp:LinkButton ID="btnAddSCST" runat="server" CssClass="btn btn-success btn-sm"
        OnClick="btnAddSCST_Click">➕</asp:LinkButton>
    <asp:LinkButton ID="btnSaveSCST" runat="server" CssClass="btn btn-primary btn-sm"
        OnClick="btnSaveSCST_Click">💾</asp:LinkButton>
    <asp:LinkButton ID="btnDeleteSCST" runat="server" CssClass="btn btn-danger btn-sm"
        OnClick="btnDeleteSCST_Click">🗑️</asp:LinkButton>
</div>

<asp:GridView ID="gvSCST" runat="server"
    AutoGenerateColumns="False"
    DataKeyNames="CommitteeID"
    CssClass="table table-bordered table-sm"
    OnRowEditing="gv_RowEditing"
    OnRowCancelingEdit="gv_RowCancelingEdit">

    <Columns>

    <asp:TemplateField>
        <ItemTemplate>
            <asp:CheckBox ID="chkDelete" runat="server" />
        </ItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Committee Type">
        <ItemTemplate><%# Eval("CommitteeType") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtCommitteeType" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("CommitteeType") %>' ReadOnly="true" />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Order Ref No">
        <ItemTemplate><%# Eval("OrderRefNo") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtOrderRef" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("OrderRefNo") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Appointment Date">
        <ItemTemplate><%# Eval("AppointmentDate", "{0:dd/MM/yyyy}") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtDate" runat="server"
                TextMode="Date"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("AppointmentDate","{0:yyyy-MM-dd}") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Member Name">
        <ItemTemplate><%# Eval("MemberName") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtName" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("MemberName") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Profession">
        <ItemTemplate><%# Eval("Profession") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtProf" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("Profession") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Associated With">
        <ItemTemplate><%# Eval("AssociatedWith") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtAssoc" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("AssociatedWith") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Mobile">
        <ItemTemplate><%# Eval("MobileNo") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtMobile" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("MobileNo") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Email">
        <ItemTemplate><%# Eval("EmailID") %></ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtEmail" runat="server"
                CssClass="form-control form-control-sm"
                Text='<%# Bind("EmailID") %>' />
        </EditItemTemplate>
    </asp:TemplateField>

</Columns>
    
</asp:GridView>

<hr />


</asp:Content>
