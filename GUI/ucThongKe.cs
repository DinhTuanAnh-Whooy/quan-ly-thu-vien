using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình thống kê. pnlBieuDo để trống cho phần vẽ biểu đồ sau.
/// </summary>
public partial class ucThongKe : UserControl
{
    public ucThongKe()
    {
        InitializeComponent();
        cboLoaiThongKe.SelectedIndex = 0;
        Load += (_, _) => { if (!DesignMode) showData(); };
    }

    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            var topSach = db.BorrowDetails
                .Include(d => d.Book)
                .GroupBy(d => d.Book != null ? d.Book.Title : "(Không rõ)")
                .Select(g => new
                {
                    Ten = g.Key,
                    GiaTri = g.Sum(d => d.Quantity)
                })
                .OrderByDescending(x => x.GiaTri)
                .ToList()
                .Select((x, idx) => new
                {
                    Hang = idx + 1,
                    x.Ten,
                    x.GiaTri
                })
                .ToList();

            dgvThongKe.AutoGenerateColumns = false;
            dgvThongKe.DataSource = topSach;

            int tongLuot = topSach.Sum(x => x.GiaTri);
            decimal tongPhatDaThu = db.Fines
                .Where(f => f.IsPaid)
                .Sum(f => (decimal?)f.Amount) ?? 0m;

            lblTrangThai.Text = $"Tổng {tongLuot} lượt mượn · Phí phạt đã thu {tongPhatDaThu:#,##0} đ";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu thống kê:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
