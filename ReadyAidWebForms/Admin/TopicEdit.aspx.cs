using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class TopicEditPage : SecurePage
    {
        protected override bool RequiresAdmin
        {
            get
            {
                return true;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Heading.Text = Id > 0 ? "Edit Topic" : "Create Topic";
            DeleteButton.Visible = Id > 0;
            if (!IsPostBack && Id > 0)
            {
                var t = Database.Query(
                    "SELECT Name,Description FROM dbo.Topics WHERE TopicId=@I",
                    Database.P("@I", Id)
                );
                if (t.Rows.Count == 0)
                {
                    Go("Admin/Topics.aspx");
                    return;
                }
                Name.Text = Convert.ToString(t.Rows[0]["Name"]);
                Description.Text = Html.SqlText(t.Rows[0], "Description");
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            string n = Name.Text.Trim(), d = Description.Text.Trim();
            if (n.Length < 2 || n.Length > 100 || d.Length > 300)
            {
                Error(Message, "Enter a topic name of 2 to 100 characters and a description up to 300 characters.");
                return;
            }
            if (Convert.ToInt32(Database.Scalar(
                "SELECT COUNT(*) FROM dbo.Topics WHERE Name=@N AND TopicId<>@I",
                Database.P("@N", n),
                Database.P("@I", Id)
            )) > 0)
            {
                Error(Message, "A topic with this name already exists.");
                return;
            }
            if (Id == 0) Database.Execute(
                "INSERT INTO dbo.Topics(Name,Description) VALUES(@N,@D)",
                Database.P("@N", n),
                Database.P("@D", d)
            );
            else Database.Execute(
                "UPDATE dbo.Topics SET Name=@N,Description=@D WHERE TopicId=@I",
                Database.P("@N", n),
                Database.P("@D", d),
                Database.P("@I", Id)
            );
            Go("Admin/Topics.aspx");
        }

        protected void Delete_Click(object sender, EventArgs e)
        {
            if (Id == 0) return;
            if (Convert.ToInt32(Database.Scalar(
                "SELECT COUNT(*) FROM dbo.Lessons WHERE TopicId=@I",
                Database.P("@I", Id)
            )) > 0)
            {
                Error(Message, "Cannot delete a topic that still contains lessons.");
                return;
            }
            Database.Execute(
                "DELETE FROM dbo.Topics WHERE TopicId=@I",
                Database.P("@I", Id)
            );
            Go("Admin/Topics.aspx");
        }
    }
}
