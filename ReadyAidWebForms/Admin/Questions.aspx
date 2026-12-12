<%@ Page
    Title="Manage Questions"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Questions.aspx.cs"
    Inherits="ReadyAidWebForms.QuestionsPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="Quizzes.aspx">Manage Quizzes</a> &gt; Questions</nav><h1>Manage Questions</h1>
    <asp:Literal ID="QuestionsHtml" runat="server" />
</asp:Content>
