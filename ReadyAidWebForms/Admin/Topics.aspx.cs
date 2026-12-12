using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class TopicsPage : SecurePage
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
                "SELECT t.TopicId,t.Name,t.Description,(SELECT COUNT(*) FROM dbo.Lessons l WHERE l.TopicId=t.TopicId) AS LessonCount FROM dbo.Topics t ORDER BY t.Name"
            );
            var b = new StringBuilder("<div class='table-wrap'><table><thead><tr><th>Topic name</th><th>Description</th><th>Lessons</th><th>Actions</th></tr></thead><tbody>");
            foreach (DataRow r in t.Rows) b.Append("<tr>").Append(Html.Cell(r["Name"])).Append(Html.Cell(r["Description"])).Append(Html.Cell(r["LessonCount"])).Append("<td><a class='btn btn-small' href='TopicEdit.aspx?id=").Append(r["TopicId"]).Append("'>Edit / Delete</a></td></tr>");
            TopicList.Text = b.Append("</tbody></table></div>").ToString();
        }
    }
}
