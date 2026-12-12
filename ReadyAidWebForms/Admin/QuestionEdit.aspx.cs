using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;
using System.Linq;

namespace ReadyAidWebForms
{
    public partial class QuestionEditPage : SecurePage
    {
        protected override bool RequiresAdmin
        {
            get
            {
                return true;
            }
        }

        protected int QuizId
        {
            get
            {
                return Html.Id(Request.QueryString["quizId"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Heading.Text = Id > 0 ? "Edit Question" : "Add New Question";
            SaveButton.Text = Id > 0 ? "Save Question" : "Add Question";
            DeleteButton.Visible = Id > 0;
            if (QuizId == 0 || Convert.ToInt32(Database.Scalar(
                "SELECT COUNT(*) FROM dbo.Quizzes WHERE QuizId=@I",
                Database.P("@I", QuizId)
            )) == 0)
            {
                Go("Admin/Quizzes.aspx");
                return;
            }
            if (Convert.ToInt32(Database.Scalar(
                "SELECT COUNT(*) FROM dbo.QuizAttempts WHERE QuizId=@I",
                Database.P("@I", QuizId)
            )) > 0)
            {
                Go("Admin/Questions.aspx?id=" + QuizId);
                return;
            }
            if (!IsPostBack && Id > 0)
            {
                var t = Database.Query(
                    "SELECT QuestionText FROM dbo.QuizQuestions WHERE QuestionId=@I AND QuizId=@Q",
                    Database.P("@I", Id),
                    Database.P("@Q", QuizId)
                );
                if (t.Rows.Count == 0)
                {
                    Go("Admin/Questions.aspx?id=" + QuizId);
                    return;
                }
                QuestionText.Text = Convert.ToString(t.Rows[0]["QuestionText"]);
                var opts = Database.Query(
                    "SELECT OptionText,IsCorrect FROM dbo.QuizOptions WHERE QuestionId=@I ORDER BY OptionId",
                    Database.P("@I", Id)
                );
                var fields = new[]
                {
                    Option1, Option2, Option3, Option4
                };
                for (int i = 0; i < Math.Min(opts.Rows.Count, 4); i++)
                {
                    fields[i].Text = Convert.ToString(opts.Rows[i]["OptionText"]);
                    if (Convert.ToBoolean(opts.Rows[i]["IsCorrect"])) Correct.SelectedValue = i.ToString();
                }
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            string question = QuestionText.Text.Trim();
            string[] options =
            {
                Option1.Text.Trim(), Option2.Text.Trim(), Option3.Text.Trim(), Option4.Text.Trim()
            };
            int correct;
            if (question.Length < 2 || question.Length > 500 || Array.Exists(options, x => x.Length == 0
                || x.Length > 300) || !int.TryParse(Correct.SelectedValue, out correct) || correct < 0
                || correct > 3)
            {
                Error(Message, "Enter a question, four answer options and select the correct answer.");
                return;
            }
            if (options.Distinct(StringComparer.OrdinalIgnoreCase).Count() != 4)
            {
                Error(Message, "All four answer options must be different.");
                return;
            }
            using (var c = Database.Open()) using (var tx = c.BeginTransaction())
            {
                try
                {
                    int qid = Id;
                    if (qid == 0) qid = Convert.ToInt32(Database.ExecScalar(
                        c,
                        tx,
                        "INSERT INTO dbo.QuizQuestions(QuizId,QuestionText) OUTPUT INSERTED.QuestionId VALUES(@Q,@T)",
                        Database.P("@Q", QuizId),
                        Database.P("@T", question)
                    ));
                    else
                    {
                        Database.Exec(
                            c,
                            tx,
                            "UPDATE dbo.QuizQuestions SET QuestionText=@T WHERE QuestionId=@I AND QuizId=@Q",
                            Database.P("@T", question),
                            Database.P("@I", qid),
                            Database.P("@Q", QuizId)
                        );
                        Database.Exec(
                            c,
                            tx,
                            "DELETE FROM dbo.QuizOptions WHERE QuestionId=@I",
                            Database.P("@I", qid)
                        );
                    }
                    for (int i = 0; i < 4; i++) Database.Exec(
                        c,
                        tx,
                        "INSERT INTO dbo.QuizOptions(QuestionId,OptionText,IsCorrect) VALUES(@Q,@T,@C)",
                        Database.P("@Q", qid),
                        Database.P("@T", options[i]),
                        Database.P("@C", i == correct)
                    );
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            Go("Admin/Questions.aspx?id=" + QuizId);
        }

        protected void Delete_Click(object sender, EventArgs e)
        {
            if (Id == 0) return;
            using (var c = Database.Open()) using (var tx = c.BeginTransaction())
            {
                try
                {
                    if (Convert.ToInt32(Database.ExecScalar(
                        c,
                        tx,
                        "SELECT COUNT(*) FROM dbo.QuizAttempts WHERE QuizId=@I",
                        Database.P("@I", QuizId)
                    )) > 0) throw new InvalidOperationException("Cannot delete questions after members have attempted the quiz.");
                    Database.Exec(
                        c,
                        tx,
                        "DELETE FROM dbo.QuizOptions WHERE QuestionId=@I",
                        Database.P("@I", Id)
                    );
                    Database.Exec(
                        c,
                        tx,
                        "DELETE FROM dbo.QuizQuestions WHERE QuestionId=@I AND QuizId=@Q",
                        Database.P("@I", Id),
                        Database.P("@Q", QuizId)
                    );
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            Go("Admin/Questions.aspx?id=" + QuizId);
        }
    }
}
