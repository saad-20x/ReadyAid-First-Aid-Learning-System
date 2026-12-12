using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;
using System.Collections.Generic;

namespace ReadyAidWebForms
{
    public partial class ProgressPage : SecurePage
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
                "SELECT a.AttemptId,a.QuizId,q.Title,a.Score,a.TotalQuestions,a.AttemptedAt FROM dbo.QuizAttempts a INNER JOIN dbo.Quizzes q ON q.QuizId=a.QuizId WHERE a.UserId=@U ORDER BY a.AttemptedAt DESC,a.AttemptId DESC",
                Database.P("@U", Security.UserId)
            );
            double sum = 0, best = 0;
            var unique = new System.Collections.Generic.HashSet<int>();
            foreach (DataRow r in t.Rows)
            {
                double p = Convert.ToInt32(r["TotalQuestions"]) > 0 ? 100.0 * Convert.ToInt32(r["Score"]) / Convert.ToInt32(r["TotalQuestions"]) : 0;
                sum += p;
                best = Math.Max(best, p);
                unique.Add(Convert.ToInt32(r["QuizId"]));
            }
            double avg = t.Rows.Count > 0 ? sum / t.Rows.Count : 0;
            var b = new StringBuilder("<div class='progress-container'><nav class='breadcrumb'><a href='../Default.aspx'>Home</a> &gt; My Progress</nav><div class='progress-header'><h1>My Progress</h1><p>Track your quiz attempts and see how your first aid knowledge is improving.</p></div><div class='progress-stats'>");
            foreach (var pair in new[]
            {
                new[]
                {
                    t.Rows.Count.ToString(), "Total Attempts"
                }, new[]
                {
                    unique.Count.ToString(), "Quizzes Tried"
                }, new[]
                {
                    avg.ToString("0") + "%", "Average Score"
                }, new[]
                {
                    best.ToString("0") + "%", "Best Score"
                }
            }) b.Append("<div class='stat-card'><div class='stat-number'>").Append(pair[0]).Append("</div><div class='stat-label'>").Append(pair[1]).Append("</div></div>");
            b.Append("</div><section class='history-section'><h2>Quiz History</h2>");
            if (t.Rows.Count == 0) b.Append("<div class='empty-progress'><p>You haven't completed any quizzes yet.</p><a class='btn' href='../Quiz/Index.aspx'>Browse Quizzes</a></div>");
            else
            {
                b.Append("<div class='table-wrapper'><table class='progress-table'><thead><tr><th>Quiz</th><th>Score</th><th>Percentage</th><th>Status</th><th>Date (UTC)</th><th>Result</th></tr></thead><tbody>");
                foreach (DataRow r in t.Rows)
                {
                    int total = Convert.ToInt32(r["TotalQuestions"]), score = Convert.ToInt32(r["Score"]);
                    double pct = total > 0 ? 100.0 * score / total : 0;
                    b.Append("<tr><td>").Append(Html.E(r["Title"])).Append("</td><td>").Append(score).Append("/").Append(total).Append("</td><td>").Append(pct.ToString("0.0")).Append("%</td><td><span class='").Append(pct >= 60 ? "status-pass'>Passed" : "status-fail'>Needs Improvement").Append("</span></td><td>").Append(Convert.ToDateTime(r["AttemptedAt"]).ToString("dd MMM yyyy, hh:mm tt")).Append("</td><td><a class='result-link' href='../Quiz/Result.aspx?id=").Append(r["AttemptId"]).Append("'>View Result</a></td></tr>");
                }
                b.Append("</tbody></table></div>");
            }
            b.Append("<div class='progress-actions'><a class='btn' href='../Quiz/Index.aspx'>Take Another Quiz</a></div></section></div>");
            ProgressContent.Text = b.ToString();
        }
    }
}
