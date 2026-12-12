using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;
using System.Collections.Generic;

namespace ReadyAidWebForms
{
    public partial class QuizTakePage : SecurePage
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
            if (!IsPostBack) RenderQuiz();
        }

        DataTable GetQuestions()
        {
            return Database.Query(
                "SELECT QuestionId,QuestionText FROM dbo.QuizQuestions WHERE QuizId=@I ORDER BY QuestionId",
                Database.P("@I", Id)
            );
        }

        DataTable GetOptions(int questionId)
        {
            return Database.Query(
                "SELECT OptionId,OptionText,IsCorrect FROM dbo.QuizOptions WHERE QuestionId=@I ORDER BY OptionId",
                Database.P("@I", questionId)
            );
        }

        void RenderQuiz()
        {
            var q = Database.Query(
                "SELECT Title FROM dbo.Quizzes WHERE QuizId=@I AND IsPublished=1",
                Database.P("@I", Id)
            );
            if (q.Rows.Count == 0)
            {
                Message.Text = "<div class='notice notice-error'>Quiz not available.</div>";
                SubmitButton.Visible = false;
                return;
            }
            var questions = GetQuestions();
            if (questions.Rows.Count == 0)
            {
                Message.Text = "<div class='notice notice-info'>There are no questions yet.</div>";
                SubmitButton.Visible = false;
                return;
            }
            var b = new StringBuilder("<div class='quiz-header'><h1>" + Html.E(q.Rows[0]["Title"]) + "</h1><p>Total Questions: " + questions.Rows.Count + "</p><p>Select one answer for each question.</p></div>");
            int number = 0;
            foreach (DataRow r in questions.Rows)
            {
                int qid = Convert.ToInt32(r["QuestionId"]);
                b.Append("<div class='question-card'><h2>Question ").Append(++number).Append(": ").Append(Html.E(r["QuestionText"])).Append("</h2>");
                foreach (DataRow option in GetOptions(qid).Rows) b.Append("<label class='quiz-option'><input type='radio' name='answer_").Append(qid).Append("' value='").Append(option["OptionId"]).Append("' required='required' /><span>").Append(Html.E(option["OptionText"])).Append("</span></label>");
                b.Append("</div>");
            }
            QuizForm.Text = b.ToString();
        }

        protected void Submit_Click(object sender, EventArgs e)
        {
            var q = Database.Query(
                "SELECT QuizId FROM dbo.Quizzes WHERE QuizId=@I AND IsPublished=1",
                Database.P("@I", Id)
            );
            if (q.Rows.Count == 0)
            {
                Error(Message, "The quiz is no longer available.");
                SubmitButton.Visible = false;
                return;
            }
            var questions = GetQuestions();
            if (questions.Rows.Count == 0)
            {
                Error(Message, "There are no questions in this quiz.");
                RenderQuiz();
                return;
            }
            var selected = new System.Collections.Generic.List<Tuple<int, int, bool>>();
            int score = 0;
            foreach (DataRow r in questions.Rows)
            {
                int questionId = Convert.ToInt32(r["QuestionId"]), optionId = Html.Id(Request.Form["answer_" + questionId]);
                if (optionId == 0)
                {
                    Error(Message, "Please answer every question.");
                    RenderQuiz();
                    return;
                }
                var op = Database.Query(
                    "SELECT IsCorrect FROM dbo.QuizOptions WHERE QuestionId=@Q AND OptionId=@O",
                    Database.P("@Q", questionId),
                    Database.P("@O", optionId)
                );
                if (op.Rows.Count == 0)
                {
                    Error(Message, "Invalid answer selection. Please try again.");
                    RenderQuiz();
                    return;
                }
                bool correct = Convert.ToBoolean(op.Rows[0]["IsCorrect"]);
                if (correct) score++;
                selected.Add(Tuple.Create(questionId, optionId, correct));
            }
            int attemptId;
            using (var c = Database.Open()) using (var tx = c.BeginTransaction())
            {
                try
                {
                    attemptId = Convert.ToInt32(Database.ExecScalar(
                        c,
                        tx,
                        "INSERT INTO dbo.QuizAttempts(QuizId,UserId,Score,TotalQuestions,AttemptedAt) OUTPUT INSERTED.AttemptId VALUES(@Q,@U,@S,@T,SYSUTCDATETIME())",
                        Database.P("@Q", Id),
                        Database.P("@U", Security.UserId),
                        Database.P("@S", score),
                        Database.P("@T", questions.Rows.Count)
                    ));
                    foreach (var x in selected) Database.Exec(
                        c,
                        tx,
                        "INSERT INTO dbo.QuizAnswers(AttemptId,QuestionId,SelectedOptionId,IsCorrect) VALUES(@A,@Q,@O,@C)",
                        Database.P("@A", attemptId),
                        Database.P("@Q", x.Item1),
                        Database.P("@O", x.Item2),
                        Database.P("@C", x.Item3)
                    );
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            Go("Quiz/Result.aspx?id=" + attemptId);
        }
    }
}
