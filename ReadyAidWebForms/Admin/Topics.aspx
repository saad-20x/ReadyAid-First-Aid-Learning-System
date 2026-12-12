<%@ Page
    Title="Manage topics"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Topics.aspx.cs"
    Inherits="ReadyAidWebForms.TopicsPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="../Default.aspx">Home</a> &gt; Topics</nav><h1>Manage topics</h1><p class="lead">Create and manage first aid topics.</p><p><a class="btn" href="TopicEdit.aspx">Add new topic</a></p>
    <asp:Literal ID="TopicList" runat="server" />
</asp:Content>
