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

        Load += (_, _) => { if (!DesignMode) showData(); };
        btnTim.Click += (_, _) => showData();
        cboTrangThai.SelectedIndexChanged += (_, _) => { if (IsHandleCreated) showData(); };
        txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;
        dgvPhieuMuon.SelectionChanged += (_, _) => HienChiTietPhieuDangChon();
    }

    /// <summary>
    /// Tự động cập nhật các phiếu quá hạn, sau đó lọc và hiển thị danh sách phiếu bằng LINQ.
    /// </summary>
    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            // 1. Tự động chuyển trạng thái các phiếu "Đang mượn" đã quá DueDate sang "Quá hạn"
            var phieuQuaHan = db.BorrowRecords
                .Where(p => p.Status == "Đang mượn" && p.DueDate < DateTime.Today)
                .ToList();

            if (phieuQuaHan.Count > 0)
            {
                foreach (var p in phieuQuaHan)
                    p.Status = "Quá hạn";

                db.SaveChanges();
            }

            // 2. Truy vấn LINQ kết hợp lọc theo từ khóa và trạng thái
            string tuKhoa = txtTuKhoa.Text.Trim().ToLower();
            string trangThai = cboTrangThai.SelectedItem?.ToString() ?? "Mọi trạng thái";

            var query = db.BorrowRecords
                .Include(p => p.Reader)
                .Include(p => p.User)
                .AsQueryable();

            if (trangThai != "Mọi trạng thái")
                query = query.Where(p => p.Status == trangThai);

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                bool laSo = int.TryParse(tuKhoa, out int maPhieu);
                query = query.Where(p =>
                    (laSo && p.BorrowID == maPhieu) ||
                    (p.Reader != null && p.Reader.FullName.ToLower().Contains(tuKhoa)) ||
                    (p.Reader != null && p.Reader.ReaderCode.ToLower().Contains(tuKhoa)));
            }

            var dsPhieu = query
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

    /// <summary>
    /// Hiển thị danh sách sách chi tiết và tổng tiền phạt của phiếu đang chọn.
    /// </summary>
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

            lblChiTiet.Text = tongPhatPhieu > 0
                ? $"Chi tiết phiếu #{borrowId} · Tổng phạt: {tongPhatPhieu:#,##0} đ"
                : $"Chi tiết phiếu #{borrowId}";

            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.DataSource = dsChiTiet;
        }
        catch
        {
            // Bỏ qua lỗi phụ khi người dùng đang đổi dòng nhanh
        }
    }

    private void txtTuKhoa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            showData();
        }
    }
}
