using System;
using System.Web.Security;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PageTitle.Text = Page.Title + " | ReadyAid";
            bool loggedIn = Security.IsLoggedIn;
            MemberNav.Visible = loggedIn;
            GuestNav.Visible = !loggedIn;
            AdminNav.Visible = loggedIn && Security.IsAdmin;
            string msg = Context.Items["Notice"] as string;
            if (!string.IsNullOrWhiteSpace(msg)) Notice.Text = "<p class='notice notice-ok'>" + Html.E(msg) + "</p>";
        }

        protected void SignOut_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Response.Redirect("~/Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
