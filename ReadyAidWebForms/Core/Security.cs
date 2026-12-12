using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;

namespace ReadyAidWebForms.Core
{
    public static class Security
    {
        public static bool IsLoggedIn
        {
            get
            {
                return HttpContext.Current.User.Identity.IsAuthenticated;
            }
        }

        public static string Email
        {
            get
            {
                return IsLoggedIn ? HttpContext.Current.User.Identity.Name : "";
            }
        }

        public static DataRow User
        {
            get
            {
                if (!IsLoggedIn) return null;
                var t = Database.Query(
                    "SELECT TOP 1 UserId,FullName,Email,Role FROM dbo.Users WHERE Email=@Email",
                    Database.P("@Email", Email)
                );
                return t.Rows.Count > 0 ? t.Rows[0] : null;
            }
        }

        public static int UserId
        {
            get
            {
                var u = User;
                return u == null ? 0 : Convert.ToInt32(u["UserId"]);
            }
        }

        public static bool IsAdmin
        {
            get
            {
                var u = User;
                return u != null && Convert.ToString(u["Role"]) == "Admin";
            }
        }

        public static string Name
        {
            get
            {
                var u = User;
                return u == null ? "" : Convert.ToString(u["FullName"]);
            }
        }

        public static string Hash(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var pbk = new Rfc2898DeriveBytes(password, salt, 120000, HashAlgorithmName.SHA256)) return "PBKDF2$120000$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(pbk.GetBytes(32));
        }

        static uint UInt(byte[] b, int i)
        {
            return((uint) b[i] << 24) |((uint) b[i + 1] << 16) |((uint) b[i + 2] << 8) | b[i + 3];
        }

        static bool Equal(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int v = 0;
            for (int i = 0; i < a.Length; i++) v |= a[i] ^ b[i];
            return v == 0;
        }

        public static bool Verify(string stored, string password)
        {
            try
            {
                if (stored.StartsWith("PBKDF2$"))
                {
                    var p = stored.Split('$');
                    int it = int.Parse(p[1]);
                    byte[] salt = Convert.FromBase64String(p[2]), key = Convert.FromBase64String(p[3]);
                    using (var d = new Rfc2898DeriveBytes(password, salt, it, HashAlgorithmName.SHA256)) return Equal(key, d.GetBytes(key.Length));
                }
                byte[] b = Convert.FromBase64String(stored);
                if (b.Length == 49 && b[0] == 0)
                {
                    byte[] s = new byte[16], key = new byte[32];
                    Buffer.BlockCopy(b, 1, s, 0, 16);
                    Buffer.BlockCopy(b, 17, key, 0, 32);
                    using (var d = new Rfc2898DeriveBytes(password, s, 1000, HashAlgorithmName.SHA1)) return Equal(key, d.GetBytes(32));
                }
                if (b.Length >= 13 && b[0] == 1)
                {
                    uint prf = UInt(b, 1), it = UInt(b, 5), sl = UInt(b, 9);
                    if (it < 1 || it > 10000000 || sl < 16 || sl > b.Length - 13) return false;
                    byte[] salt = new byte[sl], key = new byte[b.Length - 13 - sl];
                    Buffer.BlockCopy(b, 13, salt, 0,(int) sl);
                    Buffer.BlockCopy(b, 13 +(int) sl, key, 0, key.Length);
                    HashAlgorithmName h = prf == 2 ? HashAlgorithmName.SHA512 : prf == 1 ? HashAlgorithmName.SHA256 : HashAlgorithmName.SHA1;
                    using (var d = new Rfc2898DeriveBytes(password, salt,(int) it, h)) return Equal(key, d.GetBytes(key.Length));
                }
            }
            catch
            {
            }
            return false;
        }

        public static void SignIn(string email, bool remember)
        {
            FormsAuthentication.SetAuthCookie(email, remember);
        }
    }
}
