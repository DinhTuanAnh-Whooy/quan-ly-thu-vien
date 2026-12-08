using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình quản lý thể loại. Thành viên 1 nối thêm nghiệp vụ thêm/sửa/xóa vào đây.
/// </summary>
public partial class ucTheLoai : UserControl
{
    public ucTheLoai()
    {
        InitializeComponent();
        Load += (_, _) => { if (!DesignMode) showData(); };
    }

    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            var dsTheLoai = db.Categories
                .OrderBy(c => c.CategoryCode)
                .Select(c => new
                {
                    c.CategoryCode,
                    c.CategoryName,
                    c.Description,
                    SoDauSach = c.Books.Count()
                })
                .ToList();

            dgvTheLoai.AutoGenerateColumns = false;
            dgvTheLoai.DataSource = dsTheLoai;
            lblTrangThai.Text = $"Tổng {dsTheLoai.Count} bản ghi";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách thể loại:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
