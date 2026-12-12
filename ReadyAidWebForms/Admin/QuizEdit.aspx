<%@ Page
    Title="Quiz editor"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="QuizEdit.aspx.cs"
    Inherits="ReadyAidWebForms.QuizEditPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="Quizzes.aspx">Manage Quizzes</a> &gt; Quiz</nav><h1><asp:Literal ID="Heading" runat="server" /></h1><p class="lead">Enter the quiz information below.</p>
    <div class="card wide">
        <asp:Literal ID="Message" runat="server" />
        <div class="field"><label for="QuizTitleBox">Quiz Title</label>
            <asp:TextBox ID="QuizTitleBox" runat="server" MaxLength="150" />
        </div>
         <div class="card wide">
     <asp:Literal ID="Literal1" runat="server" />
     <div class="field"><label for="QuizTitleBox">Quiz Code</label>
         <asp:TextBox ID="TextBox1" runat="server" MaxLength="150" />
     </div>
        <div class="field"><label for="Description">Description</label>
            <asp:TextBox ID="Description" runat="server" TextMode="MultiLine" Rows="4" MaxLength="500" />
        </div>
        <div class="field"><label for="LessonSelect">Related Lesson</label>
            <asp:DropDownList ID="LessonSelect" runat="server" />
        </div>
        <div class="field check">
            <asp:CheckBox ID="Published" runat="server" Text="Publish Quiz" />
        </div>
<p class="hint">Published quizzes are visible to registered members. A quiz must contain complete questions and exactly four options with one correct answer.</p>
        <div class="form-buttons">
            <asp:Button
                ID="SaveButton"
                runat="server"
                Text="Save Changes"
                CssClass="btn"
                OnClick="Save_Click" />
            <asp:HyperLink
                ID="QuestionsLink"
                runat="server"
                Text="Manage Questions"
                CssClass="btn btn-ghost" />
            <asp:Button
                ID="DeleteButton"
                runat="server"
                Text="Delete Quiz"
                CssClass="btn btn-danger"
                OnClick="Delete_Click"
                OnClientClick="return confirm('Delete this quiz and all its questions?');" /><a class="btn btn-ghost" href="Quizzes.aspx">Cancel</a>
        </div>
    </div>
</asp:Content>
