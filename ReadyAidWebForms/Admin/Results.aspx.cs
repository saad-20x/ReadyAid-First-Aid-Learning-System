using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class ResultsPage : SecurePage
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
            var t = Database.Query(
                "SELECT TOP 200 a.AttemptId,u.FullName,u.Email,q.Title,a.Score,a.TotalQuestions,a.AttemptedAt FROM dbo.QuizAttempts a INNER JOIN dbo.Users u ON u.UserId=a.UserId INNER JOIN dbo.Quizzes q ON q.QuizId=a.QuizId ORDER BY a.AttemptedAt DESC,a.AttemptId DESC"
            );
            if (t.Rows.Count == 0)
            {
                ResultsTable.Text = "<div class='notice notice-info'>No quiz attempts have been saved yet.</div>";
                return;
            }
            var b = new StringBuilder("<div class='table-wrap'><table><thead><tr><th>Member</th><th>Quiz</th><th>Score</th><th>Percentage</th><th>Status</th><th>Completed (UTC)</th></tr></thead><tbody>");
            foreach (DataRow r in t.Rows)
            {
                int score = Convert.ToInt32(r["Score"]), total = Convert.ToInt32(r["TotalQuestions"]);
                double pct = total > 0 ? score * 100.0 / total : 0;
                b.Append("<tr><td>").Append(Html.E(r["FullName"])).Append("<span class='muted small' style='display:block'>").Append(Html.E(r["Email"])).Append("</span></td>").Append(Html.Cell(r["Title"])).Append(Html.Cell(score + " / " + total)).Append(Html.Cell(pct.ToString("0.0") + "%")).Append(Html.Cell(pct >= 60 ? "Passed" : "Needs Improvement")).Append(Html.Cell(Convert.ToDateTime(r["AttemptedAt"]).ToString("dd MMM yyyy, hh:mm tt"))).Append("</tr>");
            }
            ResultsTable.Text = b.Append("</tbody></table></div>").ToString();
        }
    }
}
