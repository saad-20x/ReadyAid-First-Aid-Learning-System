using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class UsersPage : SecurePage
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
            var dt = Database.Query(
                "SELECT UserId,FullName,Email,Role,CreatedAt FROM dbo.Users ORDER BY CreatedAt DESC"
            );
            var b = new StringBuilder("<table><thead><tr><th>ID</th><th>Name</th><th>Email</th><th>Role</th><th>Joined</th></tr></thead><tbody>");
            foreach (DataRow r in dt.Rows)
            {
                b.Append("<tr>").Append(Html.Cell(r["UserId"])).Append(Html.Cell(r["FullName"])).Append(Html.Cell(r["Email"])).Append(Html.Cell(r["Role"])).Append(Html.Cell(Convert.ToDateTime(r["CreatedAt"]).ToString("dd MMM yyyy"))).Append("</tr>");
            }
            UserTable.Text = b.Append("</tbody></table>").ToString();
        }
    }
}
