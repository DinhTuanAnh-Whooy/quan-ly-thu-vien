using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình trả sách và tính phí phạt (Thành viên 3).
/// </summary>
public partial class ucTraSach : UserControl
{
    public ucTraSach()
    {
        InitializeComponent();
        Load += (_, _) => { if (!DesignMode) showData(); };
    }

    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            // Tạm thời hiển thị phiếu đang mượn / quá hạn đầu tiên từ SQL để kiểm tra dữ liệu
            var phieu = db.BorrowRecords
                .Include(p => p.Reader)
                .Include(p => p.BorrowDetails)
                    .ThenInclude(d => d.Book)
                .Where(p => p.Status == "Đang mượn" || p.Status == "Quá hạn")
                .OrderBy(p => p.BorrowID)
                .FirstOrDefault();

            if (phieu == null)
            {
                dgvSachTra.DataSource = null;
                lblThongTinPhieu.Text = "Không có phiếu nào đang mượn";
                lblTrangThai.Text = "Đã chọn 0 / 0 cuốn";
                return;
            }

            txtMaPhieu.Text = phieu.BorrowID.ToString();
            lblThongTinPhieu.Text =
                $"{phieu.Reader?.FullName} · Phiếu #{phieu.BorrowID} · Hạn trả {phieu.DueDate:dd/MM/yyyy}";

            int soNgayTre = Math.Max(0, (DateTime.Today - phieu.DueDate.Date).Days);

            var dsChiTiet = phieu.BorrowDetails
                .Select(d => new
                {
                    ChonTra = false,
                    Title = d.Book != null ? d.Book.Title : "",
                    d.Quantity,
                    d.ReturnedQuantity,
                    SoLuongTra = d.Quantity - d.ReturnedQuantity,
                    SoNgayTre = soNgayTre
                })
                .ToList();

            dgvSachTra.AutoGenerateColumns = false;
            dgvSachTra.DataSource = dsChiTiet;
            lblTrangThai.Text = $"Phiếu #{phieu.BorrowID} · {dsChiTiet.Count} đầu sách";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu trả sách:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
