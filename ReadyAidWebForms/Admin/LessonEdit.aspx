<%@ Page
    Title="Lesson editor"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="LessonEdit.aspx.cs"
    Inherits="ReadyAidWebForms.LessonEditPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="Lessons.aspx">Manage lessons</a> &gt; Lesson</nav><h1><asp:Literal ID="Heading" runat="server" /></h1>
    <div class="card wide">
        <asp:Literal ID="Message" runat="server" />
        <div class="field"><label for="TopicSelect">Topic</label>
            <asp:DropDownList ID="TopicSelect" runat="server" />
        </div>
        <div class="field"><label for="LessonTitleBox">Title</label>
            <asp:TextBox ID="LessonTitleBox" runat="server" MaxLength="150" />
        </div>
        <div class="field"><label for="Summary">Summary</label>
            <asp:TextBox ID="Summary" runat="server" MaxLength="300" />
        </div>
        <div class="field"><label for="LessonContent">Content</label>
            <asp:TextBox
                ID="LessonContent"
                runat="server"
                TextMode="MultiLine"
                Rows="10"
                MaxLength="8000" /><span class="hint">Write each step on its own line.</span>
        </div>
        <div class="field"><label for="VideoUrl">YouTube video URL (optional)</label>
            <asp:TextBox ID="VideoUrl" runat="server" MaxLength="200" />
        </div>
        <div class="field"><label for="Image">Image (optional)</label>
            <asp:FileUpload ID="Image" runat="server" accept=".jpg,.jpeg,.png,.webp"/>
            <asp:Literal ID="CurrentImage" runat="server" />
        </div>
        <div class="field check">
            <asp:CheckBox ID="RemoveImage" runat="server" Text="Remove existing image" />
        </div>
        <div class="field check">
            <asp:CheckBox ID="IsPublic" runat="server" Text="Visible to guests" />
        </div>
        <div class="field check">
            <asp:CheckBox ID="HasTimer" runat="server" Text="Show CPR timer" />
        </div>
        <div class="form-buttons">
            <asp:Button
                ID="SaveButton"
                runat="server"
                Text="Save lesson"
                CssClass="btn"
                OnClick="Save_Click" />
            <asp:Button
                ID="DeleteButton"
                runat="server"
                Text="Delete lesson"
                CssClass="btn btn-danger"
                OnClick="Delete_Click"
                OnClientClick="return confirm('Delete this lesson?');" /><a class="btn btn-ghost" href="Lessons.aspx">Cancel</a>
        </div>
    </div>
</asp:Content>
