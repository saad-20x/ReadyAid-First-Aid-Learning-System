<%@ Page
    Title="Take Quiz"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Take.aspx.cs"
    Inherits="ReadyAidWebForms.QuizTakePage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="quiz-container">
        <nav class="breadcrumb"><a href="../Default.aspx">Home</a> &gt; <a href="Index.aspx">Quizzes</a> &gt; Take Quiz</nav>
        <asp:Literal ID="Message" runat="server" />
        <asp:Literal ID="QuizForm" runat="server" />
        <div class="quiz-footer">
            <asp:Button
                ID="SubmitButton"
                runat="server"
                CssClass="btn"
                Text="Submit Quiz"
                OnClick="Submit_Click" /><a href="Index.aspx" class="btn btn-secondary">Back to Quizzes</a>
        </div>
    </div>
</asp:Content>
