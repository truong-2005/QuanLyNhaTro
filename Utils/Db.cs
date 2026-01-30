using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace PhanMemQuanLyNhaTro.UI.Utils
{
    public static class Db
    {
        private static string? _cs;

        // Gọi 1 lần trong Program.cs
        public static void Init(IConfiguration config)
        {
            // đọc ConnectionStrings:Default trong appsettings.json
            _cs = config.GetConnectionString("Default");

            // nếu không có appsettings.json thì fallback cứng
            if (string.IsNullOrWhiteSpace(_cs))
            {
                _cs =
                    @"Data Source=(localdb)\MSSQLLocalDB;
                      Initial Catalog=QuanLyNhaTroDB;
                      Trusted_Connection=True;
                      TrustServerCertificate=True;";
            }
        }

        public static SqlConnection Open()
        {
            if (string.IsNullOrWhiteSpace(_cs))
                throw new InvalidOperationException("Db.Init(config) chưa được gọi!");

            var cn = new SqlConnection(_cs);
            cn.Open();
            return cn;
        }

        public static SqlParameter P(string name, object? value)
            => new SqlParameter(name, value ?? DBNull.Value);

        public static int ExecuteNonQuery(string sql, params SqlParameter[] ps)
        {
            using var cn = Open();
            using var cmd = new SqlCommand(sql, cn);
            if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, params SqlParameter[] ps)
        {
            using var cn = Open();
            using var cmd = new SqlCommand(sql, cn);
            if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
            var v = cmd.ExecuteScalar();
            return v == DBNull.Value ? null : v;
        }

        public static System.Data.DataTable Query(string sql, params SqlParameter[] ps)
        {
            using var cn = Open();
            using var cmd = new SqlCommand(sql, cn);
            if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);

            using var da = new SqlDataAdapter(cmd);
            var dt = new System.Data.DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
