using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace QuanLyThuVien.DAL;

/// <summary>
/// Quản lý chuỗi kết nối SQL Server (đọc từ appsettings.json) và tạo kết nối / DbContext dùng chung cho toàn dự án.
/// </summary>
public static class DBConnect
{
    private const string DefaultFallback =
        @"Server=.\SQLEXPRESS;Database=QuanLyThuVien;Trusted_Connection=True;TrustServerCertificate=True;";

    private static string? _connectionString;

    /// <summary>
    /// Chuỗi kết nối hiện tại, ưu tiên đọc từ ConnectionStrings:DefaultConnection trong appsettings.json.
    /// </summary>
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

    /// <summary>
    /// Tạo mới một EF Core DbContext để truy vấn LINQ (nên bọc trong using).
    /// </summary>
    public static ThuVienDbContext CreateContext()
    {
        return new ThuVienDbContext(ConnectionString);
    }

    /// <summary>
    /// Tạo mới một SqlConnection (dùng khi cần kiểm tra kết nối hoặc chạy truy vấn thuần).
    /// </summary>
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    /// <summary>
    /// Kiểm tra kết nối tới SQL Server và cơ sở dữ liệu QuanLyThuVien.
    /// </summary>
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
