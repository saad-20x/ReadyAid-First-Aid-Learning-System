using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using ReadyAidWebForms.Core;

namespace ReadyAidWebForms
{
    public partial class LessonEditPage : SecurePage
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
            Heading.Text = Id > 0 ? "Edit Lesson" : "Create Lesson";
            DeleteButton.Visible = Id > 0;
            RemoveImage.Visible = Id > 0;
            if (!IsPostBack)
            {
                var topics = Database.Query(
                    "SELECT TopicId,Name FROM dbo.Topics ORDER BY Name"
                );
                TopicSelect.Items.Add(new System.Web.UI.WebControls.ListItem("Choose a topic", ""));
                foreach (DataRow r in topics.Rows) TopicSelect.Items.Add(new System.Web.UI.WebControls.ListItem(Convert.ToString(r["Name"]), Convert.ToString(r["TopicId"])));
                if (Id > 0)
                {
                    var t = Database.Query(
                        "SELECT * FROM dbo.Lessons WHERE LessonId=@I",
                        Database.P("@I", Id)
                    );
                    if (t.Rows.Count == 0)
                    {
                        Go("Admin/Lessons.aspx");
                        return;
                    }
                    var r = t.Rows[0];
                    TopicSelect.SelectedValue = Convert.ToString(r["TopicId"]);
                    LessonTitleBox.Text = Convert.ToString(r["Title"]);
                    Summary.Text = Html.SqlText(r, "Summary");
                    LessonContent.Text = Convert.ToString(r["Content"]);
                    VideoUrl.Text = Html.SqlText(r, "VideoUrl");
                    IsPublic.Checked = Convert.ToBoolean(r["IsPublic"]);
                    HasTimer.Checked = Convert.ToBoolean(r["HasCprTimer"]);
                    string path = Html.SqlText(r, "ImagePath");
                    if (path.StartsWith("/uploads/lessons/")) CurrentImage.Text = "<img class='thumb' alt='Current lesson image' src='" + Html.E(ResolveUrl("~" + path)) + "'/>";
                }
            }
        }

        string ReadExistingImage()
        {
            if (Id == 0) return "";
            var t = Database.Query(
                "SELECT ImagePath FROM dbo.Lessons WHERE LessonId=@I",
                Database.P("@I", Id)
            );
            return t.Rows.Count == 0 ? "" : Html.SqlText(t.Rows[0], "ImagePath");
        }

        void RemoveStored(string path)
        {
            if (!path.StartsWith("/uploads/lessons/")) return;
            string target = System.IO.Path.GetFileName(path);
            string full = Server.MapPath("~/uploads/lessons/" + target);
            if (System.IO.File.Exists(full)) System.IO.File.Delete(full);
        }

        string UploadImage()
        {
            if (!Image.HasFile) return "";
            string ext = System.IO.Path.GetExtension(Image.FileName).ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".webp") throw new InvalidOperationException("Only JPG, PNG and WebP images are allowed.");
            if (Image.PostedFile.ContentLength > 2 * 1024 * 1024) throw new InvalidOperationException("The image must be 2 MB or smaller.");
            byte[] sig = new byte[12];
            Image.PostedFile.InputStream.Read(sig, 0, 12);
            Image.PostedFile.InputStream.Position = 0;
            bool jpg = sig[0] == 255 && sig[1] == 216 && sig[2] == 255, png = sig[0] == 137 && sig[1] == 80 && sig[2] == 78 && sig[3] == 71, webp = sig[0] == 82 && sig[1] == 73 && sig[2] == 70 && sig[3] == 70 && sig[8] == 87 && sig[9] == 69 && sig[10] == 66 && sig[11] == 80;
            if (!jpg && !png && !webp) throw new InvalidOperationException("The file is not a valid image.");
            string name = Guid.NewGuid().ToString("N") + ext;
            string directory = Server.MapPath("~/uploads/lessons");
            System.IO.Directory.CreateDirectory(directory);
            Image.SaveAs(System.IO.Path.Combine(directory, name));
            return "/uploads/lessons/" + name;
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            int tid = Html.Id(TopicSelect.SelectedValue);
            string title = LessonTitleBox.Text.Trim(), content = LessonContent.Text.Trim(), summary = Summary.Text.Trim(), video = VideoUrl.Text.Trim();
            if (tid == 0 || title.Length < 2 || title.Length > 150 || content.Length < 10 || content.Length > 8000
                || summary.Length > 300 || video.Length > 200)
            {
                Error(Message, "Select a topic, enter a valid lesson title and at least 10 characters of content.");
                return;
            }
            if (video.Length > 0 && !System.Text.RegularExpressions.Regex.IsMatch(video, @"^https?://(www\.)?(youtube\.com/watch\?v=|youtu\.be/)[\w-]{11}"))
            {
                Error(Message, "Enter a valid YouTube video URL.");
                return;
            }
            string image = "", old = ReadExistingImage();
            try
            {
                image = UploadImage();
            }
            catch (InvalidOperationException ex)
            {
                Error(Message, ex.Message);
                return;
            }
            string chosen = image.Length > 0 ? image : RemoveImage.Checked ? "" : old;
            if (Id == 0) Database.Execute(
                "INSERT INTO dbo.Lessons(TopicId,Title,Summary,Content,ImagePath,VideoUrl,IsPublic,HasCprTimer,DateAdded) VALUES(@T,@N,@S,@C,@I,@V,@P,@H,SYSUTCDATETIME())",
                Database.P("@T", tid),
                Database.P("@N", title),
                Database.P("@S", summary),
                Database.P("@C", content),
                Database.P("@I", chosen.Length == 0 ?(object) DBNull.Value : chosen),
                Database.P("@V", video.Length == 0 ?(object) DBNull.Value : video),
                Database.P("@P", IsPublic.Checked),
                Database.P("@H", HasTimer.Checked)
            );
            else Database.Execute(
                "UPDATE dbo.Lessons SET TopicId=@T,Title=@N,Summary=@S,Content=@C,ImagePath=@I,VideoUrl=@V,IsPublic=@P,HasCprTimer=@H WHERE LessonId=@ID",
                Database.P("@T", tid),
                Database.P("@N", title),
                Database.P("@S", summary),
                Database.P("@C", content),
                Database.P("@I", chosen.Length == 0 ?(object) DBNull.Value : chosen),
                Database.P("@V", video.Length == 0 ?(object) DBNull.Value : video),
                Database.P("@P", IsPublic.Checked),
                Database.P("@H", HasTimer.Checked),
                Database.P("@ID", Id)
            );
            if (old.Length > 0 && old != chosen) RemoveStored(old);
            Go("Admin/Lessons.aspx");
        }

        protected void Delete_Click(object sender, EventArgs e)
        {
            if (Id == 0) return;
            if (Convert.ToInt32(Database.Scalar(
                "SELECT COUNT(*) FROM dbo.Quizzes WHERE LessonId=@I",
                Database.P("@I", Id)
            )) > 0)
            {
                Error(Message, "This lesson is linked to a quiz. Unlink the quiz first.");
                return;
            }
            string old = ReadExistingImage();
            Database.Execute(
                "DELETE FROM dbo.Lessons WHERE LessonId=@I",
                Database.P("@I", Id)
            );
            if (old.Length > 0) RemoveStored(old);
            Go("Admin/Lessons.aspx");
        }
    }
}
