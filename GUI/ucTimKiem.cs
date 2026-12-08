using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình tìm kiếm sách nhiều tiêu chí. Thành viên 1 nối thêm bộ lọc LINQ vào đây.
/// </summary>
public partial class ucTimKiem : UserControl
{
    public ucTimKiem()
    {
        InitializeComponent();
        cboTheLoai.SelectedIndex = 0;
        cboSapXep.SelectedIndex = 0;
        Load += (_, _) => { if (!DesignMode) showData(); };
    }

    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            var dsTheLoai = db.Categories
                .OrderBy(c => c.CategoryName)
                .Select(c => c.CategoryName)
                .ToList();

            cboTheLoai.Items.Clear();
            cboTheLoai.Items.Add("Tất cả");
            foreach (var ten in dsTheLoai)
                cboTheLoai.Items.Add(ten);
            cboTheLoai.SelectedIndex = 0;

            var dsSach = db.Books
                .Include(b => b.Category)
                .OrderBy(b => b.Title)
                .Select(b => new
                {
                    b.BookCode,
                    b.Title,
                    b.Author,
                    CategoryName = b.Category != null ? b.Category.CategoryName : "",
                    b.PublishYear,
                    TinhTrang = b.AvailableQuantity == 0
                        ? "Hết sách"
                        : (b.AvailableQuantity <= 2 ? "Sắp hết sách" : "Còn sách")
                })
                .ToList();

            dgvKetQua.AutoGenerateColumns = false;
            dgvKetQua.DataSource = dsSach;
            lblTrangThai.Text = $"Tìm thấy {dsSach.Count} sách";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu tìm kiếm:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
