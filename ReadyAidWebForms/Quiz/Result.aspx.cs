using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class QuizResultPage : SecurePage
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
                "SELECT a.*,q.Title FROM dbo.QuizAttempts a INNER JOIN dbo.Quizzes q ON q.QuizId=a.QuizId WHERE a.AttemptId=@I AND a.UserId=@U",
                Database.P("@I", Id),
                Database.P("@U", Security.UserId)
            );
            if (t.Rows.Count == 0)
            {
                ResultHtml.Text = "<div class='notice notice-error'>Result not found.</div>";
                return;
            }
            DataRow r = t.Rows[0];
            int total = Convert.ToInt32(r["TotalQuestions"]), score = Convert.ToInt32(r["Score"]);
            double pct = total > 0 ?(double) score / total * 100 : 0;
            string percent = pct.ToString("0", System.Globalization.CultureInfo.InvariantCulture), status = pct >= 60 ? "<div class='result-message result-pass'>Well done! You passed the quiz.</div>" : "<div class='result-message result-fail'>Keep learning! Review the lesson and try again.</div>";
            ResultHtml.Text = "<div class='result-container'><nav class='breadcrumb'><a href='../Default.aspx'>Home</a> &gt; <a href='Index.aspx'>Quizzes</a> &gt; Result</nav><div class='result-card'><h1 class='result-title'>Quiz Completed!</h1><p class='result-quiz'>" + Html.E(r["Title"]) + "</p><div class='score-circle'><div class='score-number'>" + percent + "%</div><div class='score-label'>Your Score</div></div>" + status + "<div class='result-details'><p><strong>Quiz:</strong> " + Html.E(r["Title"]) + "</p><p><strong>Correct Answers:</strong> " + score + "</p><p><strong>Total Questions:</strong> " + total + "</p><p><strong>Percentage:</strong> " + pct.ToString("0.0") + "%</p><p><strong>Completed On (UTC):</strong> " + Convert.ToDateTime(r["AttemptedAt"]).ToString("dd MMM yyyy, hh:mm tt") + "</p></div><div class='result-actions'><a class='btn' href='Take.aspx?id=" + r["QuizId"] + "'>Try Again</a><a class='btn btn-secondary' href='Index.aspx'>Back to Quizzes</a></div></div></div>";
        }
    }
}
