<%@ Page
    Title="Registered users"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Users.aspx.cs"
    Inherits="ReadyAidWebForms.UsersPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="../Default.aspx">Home</a> &gt; Users</nav><h1>Registered users</h1><p class="lead">Account information for registered members and administrators.</p>
    <div class="table-wrap">
        <asp:Literal ID="UserTable" runat="server" />
    </div>
</asp:Content>
