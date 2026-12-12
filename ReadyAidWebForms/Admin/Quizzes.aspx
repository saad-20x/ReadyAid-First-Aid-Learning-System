<%@ Page
    Title="Manage Quizzes"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Quizzes.aspx.cs"
    Inherits="ReadyAidWebForms.QuizzesAdminPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="../Default.aspx">Home</a> &gt; Manage Quizzes</nav><h1>Manage Quizzes</h1><p class="lead">Create, edit and manage first aid quizzes.</p><p><a class="btn" href="QuizEdit.aspx">Add New Quiz</a> <a class="btn btn-ghost" href="Results.aspx">View Member Results</a></p>
    <asp:Literal ID="QuizTable" runat="server" />
</asp:Content>
