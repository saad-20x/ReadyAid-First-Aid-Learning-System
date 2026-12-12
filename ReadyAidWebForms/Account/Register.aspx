<%@ Page
    Title="Create account"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Register.aspx.cs"
    Inherits="ReadyAidWebForms.RegisterPage"
%>
<asp:Content ID="PageContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card"><h1>Create your account</h1>
        <asp:Literal ID="Message" runat="server" />
        <div class="field"><label for="FullName">Full name</label>
            <asp:TextBox ID="FullName" runat="server" MaxLength="100" />
        </div>
        <div class="field"><label for="Email">Email</label>
            <asp:TextBox ID="Email" runat="server" TextMode="Email" MaxLength="150" />
        </div>
        <div class="field"><label for="Password">Password</label>
            <asp:TextBox ID="Password" runat="server" TextMode="Password" /><span class="hint">At least 8 characters, with a letter and a number.</span>
        </div>
        <div class="field"><label for="Confirm">Confirm password</label>
            <asp:TextBox ID="Confirm" runat="server" TextMode="Password" />
        </div>
        <asp:Button
            ID="RegisterButton"
            runat="server"
            Text="Create account"
            CssClass="btn"
            OnClick="Register_Click" />
<p class="muted">Already registered? <a href="Login.aspx">Sign in</a></p>
    </div>
</asp:Content>
