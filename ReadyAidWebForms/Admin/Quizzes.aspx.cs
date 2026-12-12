using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class QuizzesAdminPage : SecurePage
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
                @"SELECT q.QuizId,q.Title,q.IsPublished,l.Title LessonTitle,(SELECT COUNT(*) FROM dbo.QuizQuestions x WHERE x.QuizId=q.QuizId) QuestionCount,(SELECT COUNT(*) FROM dbo.QuizAttempts a WHERE a.QuizId=q.QuizId) AttemptCount FROM dbo.Quizzes q LEFT JOIN dbo.Lessons l ON l.LessonId=q.LessonId ORDER BY q.Title"
            );
            if (t.Rows.Count == 0)
            {
                QuizTable.Text = "<div class='notice notice-info'>No quizzes have been created yet.</div>";
                return;
            }
            var b = new StringBuilder("<div class='table-wrap'><table><thead><tr><th>Quiz Title</th><th>Related Lesson</th><th>Questions</th><th>Attempts</th><th>Status</th><th>Actions</th></tr></thead><tbody>");
            foreach (DataRow r in t.Rows)
            {
                b.Append("<tr>").Append(Html.Cell(r["Title"])).Append(Html.Cell(r["LessonTitle"] == DBNull.Value ? "General" : r["LessonTitle"])).Append(Html.Cell(r["QuestionCount"])).Append(Html.Cell(r["AttemptCount"])).Append(Html.Cell(Convert.ToBoolean(r["IsPublished"]) ? "Published" : "Draft")).Append("<td class='action-cell'><a href='Questions.aspx?id=").Append(r["QuizId"]).Append("'>Questions</a> <a href='QuizEdit.aspx?id=").Append(r["QuizId"]).Append("'>Edit / Delete</a></td></tr>");
            }
            QuizTable.Text = b.Append("</tbody></table></div>").ToString();
        }
    }
}
