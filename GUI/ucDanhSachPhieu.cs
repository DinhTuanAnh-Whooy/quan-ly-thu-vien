using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

public partial class ucDanhSachPhieu : UserControl
{
    public ucDanhSachPhieu()
    {
        InitializeComponent();
        cboTrangThai.SelectedIndex = 0;

        Load += ucDanhSachPhieu_Load;
        btnTim.Click += btnTim_Click;
        cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
        txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;
        dgvPhieuMuon.SelectionChanged += dgvPhieuMuon_SelectionChanged;
    }

    private void ucDanhSachPhieu_Load(object? sender, EventArgs e)
    {
        if (!DesignMode)
        {
            showData();
        }
    }

    private void btnTim_Click(object? sender, EventArgs e)
    {
        showData();
    }

    private void cboTrangThai_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (IsHandleCreated)
        {
            showData();
        }
    }

    private void dgvPhieuMuon_SelectionChanged(object? sender, EventArgs e)
    {
        HienChiTietPhieuDangChon();
    }

    /// <summary>
    /// Tự động cập nhật phiếu quá hạn, sau đó lọc và hiển thị danh sách phiếu bằng LINQ.
    /// </summary>
    public void showData()
    {
        try
        {
            using (var db = DBConnect.CreateContext())
            {
                // 1. Tự động chuyển phiếu "Đang mượn" đã quá DueDate sang "Quá hạn"
                var phieuQuaHan = db.BorrowRecords
                    .Where(p => p.Status == "Đang mượn" && p.DueDate < DateTime.Today)
                    .ToList();

                if (phieuQuaHan.Count > 0)
                {
                    foreach (var p in phieuQuaHan)
                    {
                        p.Status = "Quá hạn";
                    }
                    db.SaveChanges();
                }

                // 2. Lọc theo từ khóa và trạng thái bằng LINQ
                string tuKhoa = txtTuKhoa.Text.Trim().ToLower();
                string trangThai = "Mọi trạng thái";
                if (cboTrangThai.SelectedItem != null)
                {
                    trangThai = cboTrangThai.SelectedItem.ToString()!;
                }

                var query = db.BorrowRecords
                    .Include(p => p.Reader)
                    .Include(p => p.User)
                    .AsQueryable();

                if (trangThai != "Mọi trạng thái")
                {
                    query = query.Where(p => p.Status == trangThai);
                }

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
            }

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
        if (dgvPhieuMuon.CurrentRow == null)
        {
            dgvChiTiet.DataSource = null;
            lblChiTiet.Text = "Chi tiết phiếu";
            return;
        }

        var giaTri = dgvPhieuMuon.CurrentRow.Cells[colMaPhieu.Name].Value;
        if (giaTri == null)
        {
            dgvChiTiet.DataSource = null;
            lblChiTiet.Text = "Chi tiết phiếu";
            return;
        }

        string borrowCode = giaTri.ToString()!;

        try
        {
            using (var db = DBConnect.CreateContext())
            {
                var dsChiTiet = db.BorrowDetails
                    .Include(d => d.BorrowRecord)
                    .Include(d => d.Book)
                    .Include(d => d.Fines)
                    .Where(d => d.BorrowRecord != null && d.BorrowRecord.BorrowCode == borrowCode)
                    .ToList()
                    .Select(d => new
                    {
                        Title = d.Book != null ? d.Book.Title : "",
                        d.Quantity,
                        d.ReturnedQuantity,
                        d.ReturnDate,
                        PhiPhat = d.Fines.Sum(f => f.Amount)
                    })
                    .ToList();

                decimal tongPhat = dsChiTiet.Sum(x => x.PhiPhat);
                if (tongPhat > 0)
                {
                    lblChiTiet.Text = $"Chi tiết phiếu {borrowCode} · Tổng phạt: {tongPhat:#,##0} đ";
                }
                else
                {
                    lblChiTiet.Text = $"Chi tiết phiếu {borrowCode}";
                }

                dgvChiTiet.AutoGenerateColumns = false;
                dgvChiTiet.DataSource = dsChiTiet;
            }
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
