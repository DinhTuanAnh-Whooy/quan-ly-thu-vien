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

            // 2. Truy vấn LINQ lọc theo mã phiếu (PM...), tên độc giả, mã thẻ và trạng thái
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
                query = query.Where(p =>
                    p.BorrowCode.ToLower().Contains(tuKhoa) ||
                    (p.Reader != null && p.Reader.FullName.ToLower().Contains(tuKhoa)) ||
                    (p.Reader != null && p.Reader.ReaderCode.ToLower().Contains(tuKhoa)));
            }

            var dsPhieu = query
                .OrderByDescending(p => p.BorrowID)
                .Select(p => new
                {
                    p.BorrowCode,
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
    /// Hiển thị danh sách sách chi tiết, ngày trả và tiền phạt của từng đầu sách trong phiếu đang chọn.
    /// </summary>
    private void HienChiTietPhieuDangChon()
    {
        string? borrowCode = dgvPhieuMuon.CurrentRow?.Cells[colMaPhieu.Name].Value?.ToString();
        if (string.IsNullOrEmpty(borrowCode))
        {
            dgvChiTiet.DataSource = null;
            lblChiTiet.Text = "Chi tiết phiếu";
            return;
        }

        try
        {
            using var db = DBConnect.CreateContext();

            var dsChiTiet = db.BorrowDetails
                .Include(d => d.BorrowRecord)
                .Include(d => d.Book)
                .Include(d => d.Fines)
                .Where(d => d.BorrowRecord != null && d.BorrowRecord.BorrowCode == borrowCode)
                .Select(d => new
                {
                    Title = d.Book != null ? d.Book.Title : "",
                    d.Quantity,
                    d.ReturnedQuantity,
                    d.ReturnDate,
                    PhiPhat = d.Fines.Sum(f => (decimal?)f.Amount) ?? 0m
                })
                .ToList();

            decimal tongPhat = dsChiTiet.Sum(x => x.PhiPhat);
            lblChiTiet.Text = tongPhat > 0
                ? $"Chi tiết phiếu {borrowCode} · Tổng phạt: {tongPhat:#,##0} đ"
                : $"Chi tiết phiếu {borrowCode}";

            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.DataSource = dsChiTiet;
        }
        catch
        {
            // Bỏ qua lỗi phụ khi người dùng đang chuyển dòng nhanh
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
