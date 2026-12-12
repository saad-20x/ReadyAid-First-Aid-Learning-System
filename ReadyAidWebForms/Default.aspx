<%@ Page
    Title="Learn first aid"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Default.aspx.cs"
    Inherits="ReadyAidWebForms.HomePage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero"><h1>Know what to do before it happens.</h1><p class="lead">Short lessons and quizzes that teach the first-aid basics in plain language, so you can help when someone needs it.</p>
        <asp:Literal ID="HomeActions" runat="server" />
    </section>
    <section><h2>What you can learn</h2>
        <ul class="topics">
            <li>Bleeding and cuts</li>
            <li>Minor burns</li>
            <li>Fractures</li>
            <li>Sudden loss of consciousness</li>
            <li>Choking</li>
            <li>CPR</li>
        </ul><p><a href="Lessons/Index.aspx">Browse first-aid lessons</a></p>
    </section>
</asp:Content>
