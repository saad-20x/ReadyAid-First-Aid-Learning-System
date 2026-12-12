using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class LessonsAdminPage : SecurePage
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
                "SELECT l.LessonId,l.Title,l.IsPublic,l.DateAdded,t.Name TopicName FROM dbo.Lessons l INNER JOIN dbo.Topics t ON l.TopicId=t.TopicId ORDER BY t.Name,l.Title"
            );
            var b = new StringBuilder("<div class='table-wrap'><table><thead><tr><th>Title</th><th>Topic</th><th>Visibility</th><th>Added</th><th>Actions</th></tr></thead><tbody>");
            foreach (DataRow r in t.Rows) b.Append("<tr>").Append(Html.Cell(r["Title"])).Append(Html.Cell(r["TopicName"])).Append(Html.Cell(Convert.ToBoolean(r["IsPublic"]) ? "Public" : "Members only")).Append(Html.Cell(Convert.ToDateTime(r["DateAdded"]).ToString("dd MMM yyyy"))).Append("<td><a class='btn btn-small' href='LessonEdit.aspx?id=").Append(r["LessonId"]).Append("'>Edit / Delete</a></td></tr>");
            LessonTable.Text = b.Append("</tbody></table></div>").ToString();
        }
    }
}
