<%@ Page
    Title="Sign in"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="ReadyAidWebForms.LoginPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card"><h1>Sign in</h1>
        <asp:Literal ID="Message" runat="server" />
        <div class="field"><label for="Email">Email</label>
            <asp:TextBox ID="Email" runat="server" TextMode="Email" />
        </div>
        <div class="field"><label for="Password">Password</label>
            <asp:TextBox ID="Password" runat="server" TextMode="Password" />
        </div>
        <div class="field check">
            <asp:CheckBox ID="Remember" runat="server" Text="Remember me" />
        </div>
        <asp:Button
            ID="LoginButton"
            runat="server"
            Text="Sign in"
            CssClass="btn"
            OnClick="Login_Click" /><p class="muted">New here? <a href="Register.aspx">Create an account</a></p><p class="muted"><a href="AdminLogin.aspx">Administrator sign in</a></p>
    </div>
</asp:Content>
