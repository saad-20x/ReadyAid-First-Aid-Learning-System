using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;

namespace ReadyAidWebForms.Core
{
    public static class Html
    {
        public static string E(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.InvariantCulture) ?? "");
        }

        public static string Url(string path)
        {
            return VirtualPathUtility.ToAbsolute("~/" + path.TrimStart('/'));
        }

        public static string A(string path, string label, string cls = "")
        {
            return "<a" +(cls.Length > 0 ? " class='" + E(cls) + "'" : "") + " href='" + E(Url(path)) + "'>" + E(label) + "</a>";
        }

        public static int Id(string value)
        {
            int n;
            return int.TryParse(value, out n) && n > 0 ? n : 0;
        }

        public static string Cell(object x)
        {
            return "<td>" + E(x) + "</td>";
        }

        public static string SqlText(DataRow row, string key)
        {
            return row[key] == DBNull.Value ? "" : Convert.ToString(row[key]);
        }

        public static string Link(string path, string label, string cls)
        {
            return "<a class='" + E(cls) + "' href='" + E(Url(path)) + "'>" + E(label) + "</a>";
        }
    }
}
