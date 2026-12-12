<%@ Page
    Title="Administrator sign in"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AdminLogin.aspx.cs"
    Inherits="ReadyAidWebForms.AdminLoginPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card"><h1>Administrator sign in</h1><p class="muted">This page is for ReadyAid administrators only.</p>
        <asp:Literal ID="Message" runat="server" />
        <div class="field"><label for="Email">Email</label>
            <asp:TextBox ID="Email" runat="server" TextMode="Email" />
        </div>
        <div class="field"><label for="Password">Password</label>
            <asp:TextBox ID="Password" runat="server" TextMode="Password" />
        </div>
        <asp:Button
            ID="LoginButton"
            runat="server"
            Text="Sign in as administrator"
            CssClass="btn"
            OnClick="Login_Click" />
    </div>
</asp:Content>
