<%@ Page
    Title="Question editor"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="QuestionEdit.aspx.cs"
    Inherits="ReadyAidWebForms.QuestionEditPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="Quizzes.aspx">Manage Quizzes</a> &gt; <a href="Questions.aspx?id=<%= QuizId %>">Questions</a> &gt; Question</nav><h1><asp:Literal ID="Heading" runat="server" /></h1><p class="lead">Each question must contain four answer options and exactly one correct option.</p>
    <div class="card wide">
        <asp:Literal ID="Message" runat="server" />
        <div class="field"><label for="QuestionText">Question text</label>
            <asp:TextBox ID="QuestionText" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" />
        </div>
        <div class="field"><label for="Option1">Option A</label>
            <asp:TextBox ID="Option1" runat="server" MaxLength="300" />
        </div>
        <div class="field"><label for="Option2">Option B</label>
            <asp:TextBox ID="Option2" runat="server" MaxLength="300" />
        </div>
        <div class="field"><label for="Option3">Option C</label>
            <asp:TextBox ID="Option3" runat="server" MaxLength="300" />
        </div>
        <div class="field"><label for="Option4">Option D</label>
            <asp:TextBox ID="Option4" runat="server" MaxLength="300" />
        </div>
        <div class="field"><label>Correct answer</label><asp:RadioButtonList
                ID="Correct"
                runat="server"
                RepeatDirection="Horizontal"
                RepeatLayout="Flow"><asp:ListItem Value="0" Text="A"/><asp:ListItem Value="1" Text="B"/><asp:ListItem Value="2" Text="C"/><asp:ListItem Value="3" Text="D"/></asp:RadioButtonList>
        </div>
        <div class="form-buttons">
            <asp:Button
                ID="SaveButton"
                runat="server"
                Text="Save Question"
                CssClass="btn"
                OnClick="Save_Click" />
            <asp:Button
                ID="DeleteButton"
                runat="server"
                Text="Delete Question"
                CssClass="btn btn-danger"
                OnClick="Delete_Click"
                OnClientClick="return confirm('Delete this question and its answers?');" /><a class="btn btn-ghost" href="Questions.aspx?id=<%= QuizId %>">Cancel</a>
        </div>
    </div>
</asp:Content>
