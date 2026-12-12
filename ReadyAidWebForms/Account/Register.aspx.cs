using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;
using System.Data.SqlClient;

namespace ReadyAidWebForms
{
    public partial class RegisterPage : SecurePage
    {
        protected void Register_Click(object sender, EventArgs e)
        {
            string name = FullName.Text.Trim(), email = Email.Text.Trim().ToLowerInvariant(), password = Password.Text;
            if (name.Length < 2 || name.Length > 100)
            {
                Error(Message, "Enter your full name.");
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || email.Length > 150)
            {
                Error(Message, "Enter a valid email address.");
                return;
            }
            if (password.Length < 8 || !System.Text.RegularExpressions.Regex.IsMatch(password, "[A-Za-z]")
                || !System.Text.RegularExpressions.Regex.IsMatch(password, "[0-9]"))
            {
                Error(Message, "Use at least 8 characters with a letter and a number.");
                return;
            }
            if (password != Confirm.Text)
            {
                Error(Message, "The passwords don't match.");
                return;
            }
            if (Convert.ToInt32(Database.Scalar(
                "SELECT COUNT(*) FROM dbo.Users WHERE Email=@E",
                Database.P("@E", email)
            )) > 0)
            {
                Error(Message, "An account with this email already exists. Try signing in.");
                return;
            }
            try
            {
                Database.Execute(
                    "INSERT INTO dbo.Users(FullName,Email,PasswordHash,Role,CreatedAt) VALUES(@N,@E,@P,'Member',SYSUTCDATETIME())",
                    Database.P("@N", name),
                    Database.P("@E", email),
                    Database.P("@P", Security.Hash(password))
                );
                Go("Account/Login.aspx?created=1");
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627) Error(Message, "An account with this email already exists.");
                else throw;
            }
        }
    }
}
