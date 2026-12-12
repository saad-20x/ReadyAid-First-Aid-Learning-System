<%@ Page
    Title="Lesson details"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Details.aspx.cs"
    Inherits="ReadyAidWebForms.LessonDetailsPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Literal ID="LessonHtml" runat="server" />
</asp:Content>
