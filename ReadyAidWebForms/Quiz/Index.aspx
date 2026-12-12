<%@ Page
    Title="Available Quizzes"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Index.aspx.cs"
    Inherits="ReadyAidWebForms.QuizIndexPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="../Default.aspx">Home</a> &gt; Quizzes</nav><h1>Available Quizzes</h1><p class="lead">Test your first aid knowledge by completing the available quizzes.</p>
    <asp:Literal ID="QuizCards" runat="server" />
</asp:Content>
