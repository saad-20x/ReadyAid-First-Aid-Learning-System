<%@ Page
    Title="Member quiz results"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Results.aspx.cs"
    Inherits="ReadyAidWebForms.ResultsPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="Quizzes.aspx">Manage Quizzes</a> &gt; Results</nav><h1>Member Quiz Results</h1><p class="lead">The 200 most recent quiz attempts.</p>
    <asp:Literal ID="ResultsTable" runat="server" /><p><a class="btn btn-ghost" href="Quizzes.aspx">Back to Manage Quizzes</a></p>
</asp:Content>
