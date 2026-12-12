using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class QuizIndexPage : SecurePage
    {
        protected override bool RequiresMember
        {
            get
            {
                return true;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var t = Database.Query(
                "SELECT QuizId,Title,Description FROM dbo.Quizzes WHERE IsPublished=1 ORDER BY Title"
            );
            if (t.Rows.Count == 0)
            {
                QuizCards.Text = "<div class='notice notice-info'>No quizzes are currently available. Please check back later.</div>";
                return;
            }
            var b = new StringBuilder("<div class='grid'>");
            foreach (DataRow r in t.Rows)
            {
                b.Append("<article class='lesson-card'><div class='lesson-card-body'><p class='tag'>First Aid Quiz</p><h2>").Append(Html.E(r["Title"])).Append("</h2><p>").Append(Html.E(r["Description"])).Append("</p><a class='btn' href='Take.aspx?id=").Append(r["QuizId"]).Append("'>Start Quiz</a></div></article>");
            }
            QuizCards.Text = b.Append("</div>").ToString();
        }
    }
}
