using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình tra cứu danh sách phiếu mượn và chi tiết phiếu (Thành viên 3).
/// </summary>
public partial class ucDanhSachPhieu : UserControl
{
    public ucDanhSachPhieu()
    {
        InitializeComponent();
        cboTrangThai.SelectedIndex = 0;
        dgvPhieuMuon.SelectionChanged += (_, _) => HienChiTietPhieuDangChon();
        Load += (_, _) => { if (!DesignMode) showData(); };
    }

    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            var dsPhieu = db.BorrowRecords
                .Include(p => p.Reader)
                .Include(p => p.User)
                .OrderByDescending(p => p.BorrowID)
                .Select(p => new
                {
                    p.BorrowID,
                    ReaderName = p.Reader != null ? p.Reader.FullName : "",
                    StaffName = p.User != null ? p.User.FullName : "",
                    p.BorrowDate,
                    p.DueDate,
                    p.Status
                })
                .ToList();

            dgvPhieuMuon.AutoGenerateColumns = false;
            dgvPhieuMuon.DataSource = dsPhieu;
            lblTrangThai.Text = $"Tổng {dsPhieu.Count} phiếu";

            HienChiTietPhieuDangChon();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách phiếu:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HienChiTietPhieuDangChon()
    {
        if (dgvPhieuMuon.CurrentRow?.Cells[colMaPhieu.Name].Value is not int borrowId)
        {
            dgvChiTiet.DataSource = null;
            lblChiTiet.Text = "Chi tiết phiếu";
            return;
        }

        try
        {
            using var db = DBConnect.CreateContext();

            decimal tongPhatPhieu = db.Fines
                .Where(f => f.BorrowID == borrowId)
                .Sum(f => (decimal?)f.Amount) ?? 0m;

            var dsChiTiet = db.BorrowDetails
                .Include(d => d.Book)
                .Where(d => d.BorrowID == borrowId)
                .Select(d => new
                {
                    Title = d.Book != null ? d.Book.Title : "",
                    d.Quantity,
                    d.ReturnedQuantity,
                    ConLai = d.Quantity - d.ReturnedQuantity,
                    PhiPhat = tongPhatPhieu
                })
                .ToList();

            lblChiTiet.Text = $"Chi tiết phiếu #{borrowId}";
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.DataSource = dsChiTiet;
        }
        catch
        {
            // Bỏ qua lỗi phụ khi đang chuyển dòng
        }
    }
}
