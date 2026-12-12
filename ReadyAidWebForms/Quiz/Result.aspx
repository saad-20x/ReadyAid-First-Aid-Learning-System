<%@ Page
    Title="Quiz Result"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Result.aspx.cs"
    Inherits="ReadyAidWebForms.QuizResultPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Literal ID="ResultHtml" runat="server" />
</asp:Content>
