<%@ Page
    Title="Topic editor"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="TopicEdit.aspx.cs"
    Inherits="ReadyAidWebForms.TopicEditPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <nav class="breadcrumb"><a href="Topics.aspx">Manage topics</a> &gt; Topic</nav><h1><asp:Literal ID="Heading" runat="server" /></h1>
    <div class="card wide">
        <asp:Literal ID="Message" runat="server" />
        <div class="field"><label for="Name">Topic name</label>
            <asp:TextBox ID="Name" runat="server" MaxLength="100" />
        </div>
        <div class="field"><label for="Description">Description</label>
            <asp:TextBox ID="Description" runat="server" MaxLength="300" TextMode="MultiLine" Rows="3" />
        </div>
        <div class="form-buttons">
            <asp:Button
                ID="SaveButton"
                runat="server"
                Text="Save topic"
                CssClass="btn"
                OnClick="Save_Click" />
            <asp:Button
                ID="DeleteButton"
                runat="server"
                Text="Delete topic"
                CssClass="btn btn-danger"
                OnClientClick="return confirm('Delete this topic?');"
                OnClick="Delete_Click" /><a class="btn btn-ghost" href="Topics.aspx">Cancel</a>
        </div>
    </div>
</asp:Content>
