using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class LessonDetailsPage : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var t = Database.Query(
                "SELECT l.*,t.Name AS TopicName FROM dbo.Lessons l INNER JOIN dbo.Topics t ON t.TopicId=l.TopicId WHERE l.LessonId=@I",
                Database.P("@I", Id)
            );
            if (t.Rows.Count == 0)
            {
                LessonHtml.Text = "<div class='notice notice-error'>Lesson not found.</div>";
                return;
            }
            var r = t.Rows[0];
            if (!Security.IsLoggedIn && !Convert.ToBoolean(r["IsPublic"]))
            {
                Go("Account/Login.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl));
                return;
            }
            var b = new StringBuilder("<nav class='breadcrumb'><a href='../Default.aspx'>Home</a> &gt; <a href='Index.aspx'>Lessons</a> &gt; <a href='Index.aspx?topicId=" + r["TopicId"] + "'>" + Html.E(r["TopicName"]) + "</a> &gt; " + Html.E(r["Title"]) + "</nav><article class='lesson'><header><p class='tag'>" + Html.E(r["TopicName"]) + "</p><h1>" + Html.E(r["Title"]) + "</h1><p class='lead'>" + Html.E(r["Summary"]) + "</p><p class='muted small'>Added " + Convert.ToDateTime(r["DateAdded"]).ToLocalTime().ToString("d MMM yyyy") + "</p></header>");
            string img = Html.SqlText(r, "ImagePath");
            if (img.StartsWith("/uploads/lessons/")) b.Append("<figure><img src='").Append(Html.E(ResolveUrl("~" + img))).Append("' alt='Illustration for ").Append(Html.E(r["Title"])).Append("'/><figcaption>").Append(Html.E(r["Title"])).Append("</figcaption></figure>");
            b.Append("<section><h2>Steps</h2><ol class='steps'>");
            foreach (string step in Convert.ToString(r["Content"]).Split(new[]
            {
                '\n'
            }, StringSplitOptions.RemoveEmptyEntries))
            {
                b.Append("<li>").Append(Html.E(step.Trim())).Append("</li>");
            }
            b.Append("</ol></section>");
            if (Convert.ToBoolean(r["HasCprTimer"])) b.Append("<section class='cpr'><h2>CPR rhythm timer</h2><p>Press on the chest each time the circle flashes (110 per minute).</p><div id='cpr-pulse' class='pulse'></div><p>Compressions: <strong id='cpr-count'>0</strong></p><button id='cpr-toggle' class='btn' type='button'>Start timer</button></section><script src='../cpr-timer.js'></script>");
            string video = Html.SqlText(r, "VideoUrl");
            var match = System.Text.RegularExpressions.Regex.Match(video, @"(?:youtube\.com/watch\?v=|youtu\.be/)([\w-]{11})");
            if (match.Success) b.Append("<section><h2>Watch</h2><div class='video'><iframe src='https://www.youtube-nocookie.com/embed/").Append(Html.E(match.Groups[1].Value)).Append("' title='Video' loading='lazy' allowfullscreen></iframe></div></section>");
            b.Append("<p><a class='btn btn-ghost' href='Index.aspx?topicId=").Append(r["TopicId"]).Append("'>&larr; Back to ").Append(Html.E(r["TopicName"])).Append("</a></p></article>");
            LessonHtml.Text = b.ToString();
        }
    }
}
