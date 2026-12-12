using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class LessonIndexPage : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTopics();
                int select = Html.Id(Request.QueryString["topicId"]);
                if (select > 0 && TopicSelect.Items.FindByValue(select.ToString()) != null) TopicSelect.SelectedValue = select.ToString();
                Search.Text = Request.QueryString["q"] ?? "";
                LoadLessons();
            }
            GuestNotice.Text = !Security.IsLoggedIn ? "<p class='notice notice-info'>You are previewing selected lessons. <a href='../Account/Register.aspx'>Create a free account</a> to open the full library.</p>" : "";
        }

        void BindTopics()
        {
            TopicSelect.Items.Clear();
            TopicSelect.Items.Add(new System.Web.UI.WebControls.ListItem("All topics", ""));
            var t = Database.Query(
                "SELECT TopicId,Name FROM dbo.Topics ORDER BY Name"
            );
            foreach (DataRow r in t.Rows) TopicSelect.Items.Add(new System.Web.UI.WebControls.ListItem(Convert.ToString(r["Name"]), Convert.ToString(r["TopicId"])));
        }

        protected void Filter_Click(object sender, EventArgs e)
        {
            LoadLessons();
        }

        void LoadLessons()
        {
            string sql = "SELECT l.LessonId,l.Title,l.Summary,l.ImagePath,l.IsPublic,t.Name AS TopicName FROM dbo.Lessons l INNER JOIN dbo.Topics t ON t.TopicId=l.TopicId WHERE (@Member=1 OR l.IsPublic=1) AND (@TopicId=0 OR l.TopicId=@TopicId) AND ( @Search='' OR l.Title LIKE @Pattern OR l.Summary LIKE @Pattern) ORDER BY t.Name,l.Title";
            var dt = Database.Query(
                sql,
                Database.P("@Member", Security.IsLoggedIn ? 1 : 0),
                Database.P("@TopicId", Html.Id(TopicSelect.SelectedValue)),
                Database.P("@Search", Search.Text.Trim()),
                Database.P("@Pattern", "%" + Search.Text.Trim() + "%")
            );
            if (dt.Rows.Count == 0)
            {
                LessonCards.Text = "<p>No lessons match your search.</p>";
                return;
            }
            var b = new StringBuilder("<div class='grid'>");
            foreach (DataRow r in dt.Rows)
            {
                b.Append("<article class='lesson-card'>");
                string img = Html.SqlText(r, "ImagePath");
                if (img.StartsWith("/uploads/lessons/")) b.Append("<img loading='lazy' src='").Append(Html.E(ResolveUrl("~" + img))).Append("' alt='' />");
                b.Append("<div class='lesson-card-body'><p class='tag'>").Append(Html.E(r["TopicName"])).Append("</p><h2><a href='Details.aspx?id=").Append(r["LessonId"]).Append("'>").Append(Html.E(r["Title"])).Append("</a></h2><p>").Append(Html.E(r["Summary"])).Append("</p>");
                if (Security.IsLoggedIn && Convert.ToBoolean(r["IsPublic"])) b.Append("<p class='muted small'>Also visible to guests</p>");
                b.Append("</div></article>");
            }
            LessonCards.Text = b.Append("</div>").ToString();
        }
    }
}
