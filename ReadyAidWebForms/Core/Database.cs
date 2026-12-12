using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.Hosting;

namespace ReadyAidWebForms.Core
{
    public static class Database
    {
        static readonly string Connection = ConfigurationManager.ConnectionStrings["ReadyAidDB"].ConnectionString;
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static SqlConnection Open()
        {
            var c = new SqlConnection(Connection);
            c.Open();
            return c;
        }

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (var c = Open()) using (var cmd = new SqlCommand(sql, c)) using (var ad = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parameters);
                var dt = new DataTable();
                ad.Fill(dt);
                return dt;
            }
        }

        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (var c = Open()) using (var cmd = new SqlCommand(sql, c))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var c = Open()) using (var cmd = new SqlCommand(sql, c))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecScalar(SqlConnection c, SqlTransaction t, string sql, params SqlParameter[] parameters)
        {
            using (var cmd = new SqlCommand(sql, c, t))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }

        public static int Exec(SqlConnection c, SqlTransaction t, string sql, params SqlParameter[] parameters)
        {
            using (var cmd = new SqlCommand(sql, c, t))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        static void RunSql(string name)
        {
            string sql = File.ReadAllText(HostingEnvironment.MapPath("~/App_Data/" + name));
            foreach (string batch in System.Text.RegularExpressions.Regex.Split(sql, @"^\s*GO\s*(?:\r?\n|$)", System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(batch)) continue;
                using (var c = Open()) using (var cmd = new SqlCommand(batch, c))
                {
                    cmd.CommandTimeout = 120;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void Initialize()
        {
            var builder = new SqlConnectionStringBuilder(Connection);
            string db = builder.InitialCatalog;
            builder.InitialCatalog = "master";
            using (var c = new SqlConnection(builder.ConnectionString))
            {
                c.Open();
                using (var cmd = new SqlCommand("IF DB_ID(@Name) IS NULL BEGIN DECLARE @Sql NVARCHAR(4000)=N'CREATE DATABASE '+QUOTENAME(@Name); EXEC(@Sql); END", c))
                {
                    cmd.Parameters.AddWithValue("@Name", db);
                    cmd.ExecuteNonQuery();
                }
            }
            RunSql("Schema.sql");
            RunSql("SeedLessons.sql");
            if (Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.Quizzes")) == 0) RunSql("SeedQuizzes.sql");
            // Optional local administrator: never store credentials in source control.
            if (Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.Users WHERE Role='Admin'")) == 0)
            {
                string adminEmail = Environment.GetEnvironmentVariable("READYAID_ADMIN_EMAIL");
                string adminPassword = Environment.GetEnvironmentVariable("READYAID_ADMIN_PASSWORD");
                if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
                {
                    if (adminPassword.Length < 12)
                        throw new InvalidOperationException("The local administrator password must contain at least 12 characters.");
                    Execute("INSERT INTO dbo.Users(FullName,Email,PasswordHash,Role,CreatedAt) VALUES(@N,@E,@P,'Admin',SYSUTCDATETIME())",
                        P("@N", "ReadyAid Admin"), P("@E", adminEmail.Trim().ToLowerInvariant()), P("@P", Security.Hash(adminPassword)));
                }
            }
        }
    }
}
