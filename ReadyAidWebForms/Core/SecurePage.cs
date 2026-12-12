using System;
using System.Web;
using System.Web.UI;

namespace ReadyAidWebForms.Core
{
    public class SecurePage : Page
    {
        protected virtual bool RequiresMember
        {
            get
            {
                return false;
            }
        }

        protected virtual bool RequiresAdmin
        {
            get
            {
                return false;
            }
        }

        protected override void OnInit(EventArgs e)
        {
            if ((RequiresMember || RequiresAdmin) && !Security.IsLoggedIn)
            {
                Response.Redirect("~/Account/Login.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true);
                return;
            }
            if (RequiresAdmin && !Security.IsAdmin)
            {
                Response.Redirect("~/Account/AccessDenied.aspx", true);
                return;
            }
            base.OnInit(e);
        }

        protected int Id
        {
            get
            {
                return Html.Id(Request.QueryString["id"]);
            }
        }

        protected void Go(string page)
        {
            Response.Redirect("~/" + page.TrimStart('/'), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void Error(System.Web.UI.WebControls.Literal control, string message)
        {
            control.Text = "<div class='notice notice-error' role='alert'>" + Html.E(message) + "</div>";
        }
    }
}
