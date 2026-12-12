using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace QuanLyThuVien.DAL;

public static class DBConnect
{
    private const string DefaultFallback =
        @"Server=.\SQLEXPRESS;Database=QuanLyThuVien;Trusted_Connection=True;TrustServerCertificate=True;";

    private static string? _connectionString;

    public static string ConnectionString
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_connectionString))
                return _connectionString;

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            _connectionString = config.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(_connectionString))
                _connectionString = DefaultFallback;

            return _connectionString;
        }
    }

    public static ThuVienDbContext CreateContext()
    {
        return new ThuVienDbContext(ConnectionString);
    }

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    public static bool TestConnection(out string message)
    {
        try
        {
            using var conn = GetConnection();
            conn.Open();
            message = $"Kết nối thành công tới {conn.DataSource} / {conn.Database}.";
            return true;
        }
        catch (SqlException ex)
        {
            message = $"Không thể kết nối SQL Server (Mã lỗi {ex.Number}): {ex.Message}";
            return false;
        }
        catch (Exception ex)
        {
            message = $"Lỗi kết nối cơ sở dữ liệu: {ex.Message}";
            return false;
        }
    }
}
