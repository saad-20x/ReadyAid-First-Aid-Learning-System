<%@ Page
    Title="Manage lessons"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Lessons.aspx.cs"
    Inherits="ReadyAidWebForms.LessonsAdminPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="../Default.aspx">Home</a> &gt; Manage lessons</nav><h1>Manage lessons</h1><p class="lead">Create, update and remove first-aid lessons.</p><p><a class="btn" href="LessonEdit.aspx">Add new lesson</a></p>
    <asp:Literal ID="LessonTable" runat="server" />
</asp:Content>
