using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class QuestionsPage : SecurePage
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
            var q = Database.Query(
                "SELECT Title FROM dbo.Quizzes WHERE QuizId=@I",
                Database.P("@I", Id)
            );
            if (q.Rows.Count == 0)
            {
                Go("Admin/Quizzes.aspx");
                return;
            }
            bool locked = Convert.ToInt32(Database.Scalar(
                "SELECT COUNT(*) FROM dbo.QuizAttempts WHERE QuizId=@I",
                Database.P("@I", Id)
            )) > 0;
            var b = new StringBuilder("<p class='lead'>" + Html.E(q.Rows[0]["Title"]) + "</p><p>");
            if (!locked) b.Append("<a class='btn' href='QuestionEdit.aspx?quizId=").Append(Id).Append("'>Add New Question</a> ");
            b.Append("<a class='btn btn-ghost' href='QuizEdit.aspx?id=").Append(Id).Append("'>Edit Quiz / Publish</a> <a class='btn btn-ghost' href='Quizzes.aspx'>Back to Quizzes</a></p>");
            if (locked) b.Append("<div class='notice notice-info'>This quiz already has saved attempts. Questions are locked to protect previous results. Create a new quiz if you need different questions.</div>");
            var questions = Database.Query(
                "SELECT QuestionId,QuestionText FROM dbo.QuizQuestions WHERE QuizId=@I ORDER BY QuestionId",
                Database.P("@I", Id)
            );
            if (questions.Rows.Count == 0) b.Append("<div class='notice notice-info'>No questions have been added to this quiz.</div>");
            int n = 0;
            foreach (DataRow r in questions.Rows)
            {
                b.Append("<div class='card wide full' style='margin-bottom:20px'><h2>Question ").Append(++n).Append(": ").Append(Html.E(r["QuestionText"])).Append("</h2><ol type='A'>");
                var opts = Database.Query(
                    "SELECT OptionText,IsCorrect FROM dbo.QuizOptions WHERE QuestionId=@I ORDER BY OptionId",
                    Database.P("@I", r["QuestionId"])
                );
                foreach (DataRow o in opts.Rows) b.Append("<li style='margin-bottom:10px'>").Append(Html.E(o["OptionText"])).Append(Convert.ToBoolean(o["IsCorrect"]) ? " <strong style='color:#17694f'>(Correct Answer)</strong>" : "").Append("</li>");
                b.Append("</ol>");
                if (!locked) b.Append("<p><a class='btn' href='QuestionEdit.aspx?quizId=").Append(Id).Append("&amp;id=").Append(r["QuestionId"]).Append("'>Edit Question</a></p>");
                b.Append("</div>");
            }
            QuestionsHtml.Text = b.ToString();
        }
    }
}
