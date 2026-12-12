<%@ Page
    Title="Access denied"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AccessDenied.aspx.cs"
    Inherits="ReadyAidWebForms.AccessDeniedPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card wide"><h1>Access denied</h1><p>You do not have permission to open this page.</p><p><a class="btn btn-ghost" href="../Default.aspx">Back to homepage</a></p>
    </div>
</asp:Content>
