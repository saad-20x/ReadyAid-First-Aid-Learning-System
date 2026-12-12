using System;
using System.Web;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            Database.Initialize();
        }
    }
}
