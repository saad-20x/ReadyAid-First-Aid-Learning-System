<%@ Page
    Title="Lessons"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Index.aspx.cs"
    Inherits="ReadyAidWebForms.LessonIndexPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="../Default.aspx">Home</a> &gt; Lessons</nav><h1>First-aid lessons</h1>
    <asp:Literal ID="GuestNotice" runat="server" />
    <div class="filter" role="search">
        <div class="field"><label for="TopicSelect">Topic</label>
            <asp:DropDownList ID="TopicSelect" runat="server" />
        </div>
        <div class="field"><label for="Search">Search</label>
            <asp:TextBox ID="Search" runat="server" MaxLength="100" />
        </div>
        <asp:Button
            ID="FilterButton"
            runat="server"
            Text="Filter"
            CssClass="btn"
            OnClick="Filter_Click" /> <a class="btn btn-ghost" href="Index.aspx">Clear</a>
    </div>
    <asp:Literal ID="LessonCards" runat="server" />
</asp:Content>
