using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình quản lý sách. Thành viên 1 nối thêm nghiệp vụ thêm/sửa/xóa/lọc vào đây.
/// </summary>
public partial class ucSach : UserControl
{
    public ucSach()
    {
        InitializeComponent();
        cboLocTheLoai.SelectedIndex = 0;
        cboLocTinhTrang.SelectedIndex = 0;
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
                .ToList();

            cboLocTheLoai.Items.Clear();
            cboLocTheLoai.Items.Add("Tất cả thể loại");
            foreach (var tl in dsTheLoai)
                cboLocTheLoai.Items.Add(tl.CategoryName);
            cboLocTheLoai.SelectedIndex = 0;

            cboTheLoai.DataSource = dsTheLoai;
            cboTheLoai.DisplayMember = "CategoryName";
            cboTheLoai.ValueMember = "CategoryID";

            var dsSach = db.Books
                .Include(b => b.Category)
                .OrderBy(b => b.BookCode)
                .Select(b => new
                {
                    b.BookCode,
                    b.Title,
                    b.Author,
                    CategoryName = b.Category != null ? b.Category.CategoryName : "",
                    ConTong = $"{b.AvailableQuantity} / {b.Quantity}",
                    TinhTrang = b.AvailableQuantity == 0
                        ? "Hết sách"
                        : (b.AvailableQuantity <= 2 ? "Sắp hết sách" : "Còn sách")
                })
                .ToList();

            dgvSach.AutoGenerateColumns = false;
            dgvSach.DataSource = dsSach;
            lblTrangThai.Text = $"Tổng {dsSach.Count} bản ghi";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách sách:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
