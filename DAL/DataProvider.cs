using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class DataProvider
    {
        // Chuỗi kết nối mặc định (tự động ghi đè từ GUI/appsettings.json khi khởi chạy):
        // - Mặc định: Server=.
        // - SQL Express: Server=.\SQLEXPRESS
        // - LocalDB: Server=(localdb)\mssqllocaldb
        public static string ConnectionString { get; set; } =
            @"Server=.;Database=QLCuaHangSuaVinamilk;Trusted_Connection=True;TrustServerCertificate=True;";

        public static void LoadConnectionString(string? baseDirectory = null)
        {
            string dir = baseDirectory ?? AppContext.BaseDirectory;
            string configPath = Path.Combine(dir, "appsettings.json");
            if (!File.Exists(configPath)) return;

            using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var csSection) &&
                csSection.TryGetProperty("DefaultConnection", out var defaultConn))
            {
                string? connStr = defaultConn.GetString();
                if (!string.IsNullOrWhiteSpace(connStr))
                    ConnectionString = connStr;
            }
        }

        public static void EnsureDatabaseCreated(string? baseDirectory = null)
        {
            var builder = new SqlConnectionStringBuilder(ConnectionString);
            string targetDb = string.IsNullOrWhiteSpace(builder.InitialCatalog)
                ? "QLCuaHangSuaVinamilk"
                : builder.InitialCatalog;

            var masterBuilder = new SqlConnectionStringBuilder(ConnectionString)
            {
                InitialCatalog = "master"
            };

            using var masterConn = new SqlConnection(masterBuilder.ConnectionString);
            masterConn.Open();

            using (var checkCmd = new SqlCommand("SELECT DB_ID(@dbName)", masterConn))
            {
                checkCmd.Parameters.AddWithValue("@dbName", targetDb);
                object? dbId = checkCmd.ExecuteScalar();
                if (dbId != null && dbId != DBNull.Value)
                    return;
            }

            string dir = baseDirectory ?? AppContext.BaseDirectory;
            string sqlPath = Path.Combine(dir, "Database", "QLCuaHangSuaVinamilk.sql");
            if (!File.Exists(sqlPath))
                throw new FileNotFoundException($"Không tìm thấy tệp khởi tạo CSDL: {sqlPath}");

            string script = File.ReadAllText(sqlPath);
            string[] batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            foreach (string batch in batches)
            {
                string trimmed = batch.Trim();
                if (string.IsNullOrWhiteSpace(trimmed)) continue;

                using var cmd = new SqlCommand(trimmed, masterConn);
                cmd.CommandTimeout = 120;
                cmd.ExecuteNonQuery();
            }
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public int ExecuteNonQuery(string query, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public object? ExecuteScalar(string query, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
