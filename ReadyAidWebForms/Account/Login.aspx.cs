using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class LoginPage : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.QueryString["created"] == "1") Message.Text = "<p class='notice notice-ok'>Your account is ready. Sign in to start learning.</p>";
        }

        protected void Login_Click(object sender, EventArgs e)
        {
            string email = Email.Text.Trim().ToLowerInvariant();
            var t = Database.Query(
                "SELECT TOP 1 UserId,Email,Role,PasswordHash FROM dbo.Users WHERE Email=@E",
                Database.P("@E", email)
            );
            if (t.Rows.Count == 0 || !Security.Verify(Convert.ToString(t.Rows[0]["PasswordHash"]), Password.Text))
            {
                Error(Message, "The email or password is incorrect.");
                return;
            }
            Security.SignIn(email, Remember.Checked);
            string next = Request.QueryString["returnUrl"];
            if (!string.IsNullOrWhiteSpace(next) && next.StartsWith("/") && !next.StartsWith("//") && !next.Contains("\\"))
            {
                Response.Redirect(next, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            Go(Convert.ToString(t.Rows[0]["Role"]) == "Admin" ? "Admin/Users.aspx" : "Default.aspx");
        }
    }
}
