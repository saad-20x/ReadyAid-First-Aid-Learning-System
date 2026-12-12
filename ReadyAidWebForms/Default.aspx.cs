using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class HomePage : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            HomeActions.Text = Security.IsLoggedIn ? "<p><a class='btn' href='Lessons/Index.aspx'>Continue learning</a></p>" : "<p><a class='btn' href='Account/Register.aspx'>Create a free account</a> <a class='btn btn-ghost' href='Account/Login.aspx'>Sign in</a></p>";
        }
    }
}
