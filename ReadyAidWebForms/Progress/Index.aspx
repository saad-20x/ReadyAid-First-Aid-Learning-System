<%@ Page
    Title="My Progress"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Index.aspx.cs"
    Inherits="ReadyAidWebForms.ProgressPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Literal ID="ProgressContent" runat="server" />
</asp:Content>
