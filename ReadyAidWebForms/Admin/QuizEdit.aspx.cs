using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class QuizEditPage : SecurePage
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
            Heading.Text = Id > 0 ? "Edit Quiz" : "Create New Quiz";
            SaveButton.Text = Id > 0 ? "Save Changes" : "Create Quiz";
            DeleteButton.Visible = Id > 0;
            QuestionsLink.Visible = Id > 0;
            QuestionsLink.NavigateUrl = "~/Admin/Questions.aspx?id=" + Id;
            if (!IsPostBack)
            {
                LessonSelect.Items.Add(new System.Web.UI.WebControls.ListItem("General Quiz (No Lesson)", ""));
                var lessons = Database.Query(
                    "SELECT LessonId,Title FROM dbo.Lessons ORDER BY Title"
                );
                foreach (DataRow r in lessons.Rows) LessonSelect.Items.Add(new System.Web.UI.WebControls.ListItem(Convert.ToString(r["Title"]), Convert.ToString(r["LessonId"])));
                if (Id > 0)
                {
                    var t = Database.Query(
                        "SELECT Title,Description,LessonId,IsPublished FROM dbo.Quizzes WHERE QuizId=@I",
                        Database.P("@I", Id)
                    );
                    if (t.Rows.Count == 0)
                    {
                        Go("Admin/Quizzes.aspx");
                        return;
                    }
                    var r = t.Rows[0];
                    QuizTitleBox.Text = Convert.ToString(r["Title"]);
                    Description.Text = Html.SqlText(r, "Description");
                    string lesson = Html.SqlText(r, "LessonId");
                    if (LessonSelect.Items.FindByValue(lesson) != null) LessonSelect.SelectedValue = lesson;
                    Published.Checked = Convert.ToBoolean(r["IsPublished"]);
                }
            }
        }

        bool Complete()
        {
            var q = Database.Query(
                @"SELECT q.QuestionId,(SELECT COUNT(*) FROM dbo.QuizOptions o WHERE o.QuestionId=q.QuestionId) OptionsCount,(SELECT COUNT(*) FROM dbo.QuizOptions o WHERE o.QuestionId=q.QuestionId AND o.IsCorrect=1) CorrectCount FROM dbo.QuizQuestions q WHERE q.QuizId=@I",
                Database.P("@I", Id)
            );
            if (q.Rows.Count == 0) return false;
            foreach (DataRow row in q.Rows) if (Convert.ToInt32(row["OptionsCount"]) != 4 || Convert.ToInt32(row["CorrectCount"]) != 1) return false;
            return true;
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            string title = QuizTitleBox.Text.Trim(), desc = Description.Text.Trim();
            int lid = Html.Id(LessonSelect.SelectedValue);
            if (title.Length < 2 || title.Length > 150 || desc.Length > 500)
            {
                Error(Message, "Enter a quiz title between 2 and 150 characters.");
                return;
            }
            if (lid > 0 && Convert.ToInt32(Database.Scalar(
                "SELECT COUNT(*) FROM dbo.Lessons WHERE LessonId=@I",
                Database.P("@I", lid)
            )) == 0)
            {
                Error(Message, "Select an existing lesson.");
                return;
            }
            if (Published.Checked &&(Id == 0 || !Complete()))
            {
                Error(Message, "Add at least one question, with exactly four options and one correct answer, before publishing.");
                return;
            }
            if (Id == 0)
            {
                int newid = Convert.ToInt32(Database.Scalar(
                    "INSERT INTO dbo.Quizzes(Title,Description,LessonId,IsPublished) OUTPUT INSERTED.QuizId VALUES(@T,@D,@L,0)",
                    Database.P("@T", title),
                    Database.P("@D", desc),
                    Database.P("@L", lid == 0 ?(object) DBNull.Value : lid)
                ));
                Go("Admin/Questions.aspx?id=" + newid);
            }
            else
            {
                Database.Execute(
                    "UPDATE dbo.Quizzes SET Title=@T,Description=@D,LessonId=@L,IsPublished=@P WHERE QuizId=@I",
                    Database.P("@T", title),
                    Database.P("@D", desc),
                    Database.P("@L", lid == 0 ?(object) DBNull.Value : lid),
                    Database.P("@P", Published.Checked),
                    Database.P("@I", Id)
                );
                Go("Admin/Quizzes.aspx");
            }
        }

        protected void Delete_Click(object sender, EventArgs e)
        {
            if (Id == 0) return;
            if (Convert.ToInt32(Database.Scalar(
                "SELECT COUNT(*) FROM dbo.QuizAttempts WHERE QuizId=@I",
                Database.P("@I", Id)
            )) > 0)
            {
                Error(Message, "This quiz has saved attempts and cannot be deleted.");
                return;
            }
            using (var c = Database.Open()) using (var tx = c.BeginTransaction())
            {
                try
                {
                    Database.Exec(
                        c,
                        tx,
                        "DELETE FROM dbo.QuizOptions WHERE QuestionId IN (SELECT QuestionId FROM dbo.QuizQuestions WHERE QuizId=@I)",
                        Database.P("@I", Id)
                    );
                    Database.Exec(
                        c,
                        tx,
                        "DELETE FROM dbo.QuizQuestions WHERE QuizId=@I",
                        Database.P("@I", Id)
                    );
                    Database.Exec(
                        c,
                        tx,
                        "DELETE FROM dbo.Quizzes WHERE QuizId=@I",
                        Database.P("@I", Id)
                    );
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            Go("Admin/Quizzes.aspx");
        }
    }
}
