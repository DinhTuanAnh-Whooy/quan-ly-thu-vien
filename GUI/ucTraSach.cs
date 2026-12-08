using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình trả sách và tính phí phạt (Thành viên 3).
/// Trên: danh sách các phiếu chưa trả (có tìm kiếm). Dưới: chi tiết sách cần trả của phiếu đang chọn.
/// </summary>
public partial class ucTraSach : UserControl
{
    private const decimal PhiPhatMoiNgay = 2000m;

    private BorrowRecord? _phieuHienTai;
    private List<DongTraSach> _dsDongTra = new();

    private class DongTraSach
    {
        public int BorrowDetailID { get; set; }
        public int BookID { get; set; }
        public bool ChonTra { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int ReturnedQuantity { get; set; }
        public int SoLuongTra { get; set; }
        public int SoNgayTre { get; set; }
    }

    public ucTraSach()
    {
        InitializeComponent();

        dtpNgayTra.Value = DateTime.Today;

        Load += (_, _) => { if (!DesignMode) showData(); };
        btnTimPhieu.Click += (_, _) => showData();
        txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;
        dgvPhieuChuaTra.SelectionChanged += dgvPhieuChuaTra_SelectionChanged;
        btnTraSach.Click += btnTraSach_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        dtpNgayTra.ValueChanged += (_, _) => CapNhatSoNgayTreVaTienPhat();

        // Để khi tích checkbox "Trả" là tính lại tiền phạt ngay lập tức
        dgvSachTra.CurrentCellDirtyStateChanged += dgvSachTra_CurrentCellDirtyStateChanged;
        dgvSachTra.CellValueChanged += (_, _) => TinhTongVaTienPhat();
        dgvSachTra.DataError += dgvSachTra_DataError;
    }

    /// <summary>
    /// Nạp danh sách các phiếu chưa trả (Đang mượn / Quá hạn), có lọc theo từ khóa tìm kiếm.
    /// </summary>
    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            // 1. Tự cập nhật phiếu "Đang mượn" đã quá hạn sang "Quá hạn"
            var phieuQuaHan = db.BorrowRecords
                .Where(p => p.Status == "Đang mượn" && p.DueDate < DateTime.Today)
                .ToList();

            if (phieuQuaHan.Count > 0)
            {
                foreach (var p in phieuQuaHan)
                    p.Status = "Quá hạn";

                db.SaveChanges();
            }

            // 2. Lấy danh sách phiếu chưa trả và lọc theo từ khóa (mã phiếu / tên / mã thẻ)
            string tuKhoa = txtTuKhoa.Text.Trim().ToLower();

            var query = db.BorrowRecords
                .Include(p => p.Reader)
                .Where(p => p.Status == "Đang mượn" || p.Status == "Quá hạn")
                .AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                bool laSo = int.TryParse(tuKhoa, out int maPhieu);
                query = query.Where(p =>
                    (laSo && p.BorrowID == maPhieu) ||
                    (p.Reader != null && p.Reader.FullName.ToLower().Contains(tuKhoa)) ||
                    (p.Reader != null && p.Reader.ReaderCode.ToLower().Contains(tuKhoa)));
            }

            var dsPhieu = query
                .OrderBy(p => p.DueDate)
                .Select(p => new
                {
                    p.BorrowID,
                    ReaderName = p.Reader != null ? p.Reader.FullName : "",
                    p.BorrowDate,
                    p.DueDate,
                    p.Status
                })
                .ToList();

            dgvPhieuChuaTra.AutoGenerateColumns = false;
            dgvPhieuChuaTra.DataSource = dsPhieu;
            lblPhieuChuaTra.Text = $"Danh sách phiếu chưa trả ({dsPhieu.Count})";

            if (dsPhieu.Count == 0)
            {
                XoaHienThiChiTiet("Không có phiếu nào phù hợp.");
                return;
            }

            TaiPhieuTheoMa(dsPhieu[0].BorrowID);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu trả sách:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvPhieuChuaTra_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvPhieuChuaTra.CurrentRow?.Cells[colMaPhieu.Name].Value is int maPhieu)
        {
            if (_phieuHienTai?.BorrowID != maPhieu)
                TaiPhieuTheoMa(maPhieu);
        }
    }

    /// <summary>
    /// Nạp danh sách sách chưa trả của phiếu đang chọn lên bảng dưới.
    /// </summary>
    private void TaiPhieuTheoMa(int maPhieu)
    {
        try
        {
            using var db = DBConnect.CreateContext();

            var phieu = db.BorrowRecords
                .Include(p => p.Reader)
                .Include(p => p.BorrowDetails)
                    .ThenInclude(d => d.Book)
                .FirstOrDefault(p => p.BorrowID == maPhieu);

            if (phieu == null)
            {
                XoaHienThiChiTiet($"Không tìm thấy phiếu #{maPhieu}.");
                return;
            }

            _phieuHienTai = phieu;
            lblThongTinPhieu.Text =
                $"Đang chọn: Phiếu #{phieu.BorrowID} · {phieu.Reader?.FullName} · Hạn trả {phieu.DueDate:dd/MM/yyyy}";
            lblSachTrongPhieu.Text = $"Chi tiết sách chưa trả — Phiếu #{phieu.BorrowID}";

            int soNgayTre = Math.Max(0, (dtpNgayTra.Value.Date - phieu.DueDate.Date).Days);

            // Chỉ lấy những đầu sách còn chưa trả hết (Quantity > ReturnedQuantity)
            _dsDongTra = phieu.BorrowDetails
                .Where(d => d.Quantity > d.ReturnedQuantity)
                .Select(d => new DongTraSach
                {
                    BorrowDetailID = d.BorrowDetailID,
                    BookID = d.BookID,
                    ChonTra = true,
                    Title = d.Book != null ? d.Book.Title : "",
                    Quantity = d.Quantity,
                    ReturnedQuantity = d.ReturnedQuantity,
                    SoLuongTra = d.Quantity - d.ReturnedQuantity,
                    SoNgayTre = soNgayTre
                })
                .ToList();

            dgvSachTra.AutoGenerateColumns = false;
            dgvSachTra.DataSource = null;
            dgvSachTra.DataSource = _dsDongTra;
            btnTraSach.Enabled = _dsDongTra.Count > 0;

            TinhTongVaTienPhat();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi tải chi tiết phiếu:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void XoaHienThiChiTiet(string thongBao)
    {
        _phieuHienTai = null;
        _dsDongTra = new List<DongTraSach>();
        dgvSachTra.DataSource = null;
        lblThongTinPhieu.Text = thongBao;
        lblSachTrongPhieu.Text = "Chi tiết sách chưa trả";
        txtSoCuonTra.Text = "0";
        txtTongPhiPhat.Text = "0 đ";
        btnTraSach.Enabled = false;
        lblTrangThai.Text = "Đã chọn 0 / 0 cuốn";
    }

    private void CapNhatSoNgayTreVaTienPhat()
    {
        if (_phieuHienTai == null)
            return;

        int soNgayTre = Math.Max(0, (dtpNgayTra.Value.Date - _phieuHienTai.DueDate.Date).Days);
        foreach (var dong in _dsDongTra)
            dong.SoNgayTre = soNgayTre;

        dgvSachTra.Refresh();
        TinhTongVaTienPhat();
    }

    /// <summary>
    /// Tính tổng số cuốn sẽ trả và tổng tiền phạt (2.000 đ / ngày trễ / cuốn).
    /// </summary>
    private void TinhTongVaTienPhat()
    {
        if (_phieuHienTai == null || _dsDongTra.Count == 0)
        {
            txtSoCuonTra.Text = "0";
            txtTongPhiPhat.Text = "0 đ";
            lblTrangThai.Text = "Đã chọn 0 / 0 cuốn";
            return;
        }

        int tongConNo = _dsDongTra.Sum(d => d.Quantity - d.ReturnedQuantity);
        int tongTra = 0;
        decimal tongPhat = 0m;

        foreach (var dong in _dsDongTra)
        {
            if (!dong.ChonTra)
                continue;

            int toiDa = dong.Quantity - dong.ReturnedQuantity;
            int sl = Math.Clamp(dong.SoLuongTra, 0, toiDa);
            tongTra += sl;
            tongPhat += sl * dong.SoNgayTre * PhiPhatMoiNgay;
        }

        txtSoCuonTra.Text = tongTra.ToString();
        txtTongPhiPhat.Text = $"{tongPhat:#,##0} đ";

        int soNgayTre = Math.Max(0, (dtpNgayTra.Value.Date - _phieuHienTai.DueDate.Date).Days);
        string canhBao = soNgayTre > 0 ? $" · Quá hạn {soNgayTre} ngày" : " · Đúng hạn";
        lblTrangThai.Text = $"Phiếu #{_phieuHienTai.BorrowID} · Đã chọn {tongTra} / {tongConNo} cuốn chưa trả{canhBao}";
    }

    private void txtTuKhoa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            showData();
        }
    }

    private void dgvSachTra_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dgvSachTra.IsCurrentCellDirty)
            dgvSachTra.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void dgvSachTra_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        MessageBox.Show("Số lượng trả phải là một số nguyên hợp lệ.", "Sai định dạng",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        e.ThrowException = false;
    }

    /// <summary>
    /// Xác nhận trả các sách đã chọn: cập nhật ReturnedQuantity, cộng lại AvailableQuantity,
    /// đổi trạng thái phiếu thành "Đã trả" nếu trả hết, và lưu Fines nếu có tiền phạt.
    /// </summary>
    private void btnTraSach_Click(object? sender, EventArgs e)
    {
        if (_phieuHienTai == null)
        {
            MessageBox.Show("Vui lòng chọn một phiếu ở bảng trên.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        dgvSachTra.EndEdit();

        var cacDongDuocChon = _dsDongTra.Where(d => d.ChonTra).ToList();
        if (cacDongDuocChon.Count == 0)
        {
            MessageBox.Show("Vui lòng tích chọn ít nhất 1 đầu sách để trả.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        foreach (var dong in cacDongDuocChon)
        {
            int conNo = dong.Quantity - dong.ReturnedQuantity;
            if (dong.SoLuongTra <= 0 || dong.SoLuongTra > conNo)
            {
                MessageBox.Show(
                    $"Số lượng trả của \"{dong.Title}\" phải từ 1 đến {conNo}.",
                    "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        int tongCuonTra = cacDongDuocChon.Sum(d => d.SoLuongTra);
        int soNgayTre = Math.Max(0, (dtpNgayTra.Value.Date - _phieuHienTai.DueDate.Date).Days);
        decimal tongPhiPhat = tongCuonTra * soNgayTre * PhiPhatMoiNgay;

        string noiDungXacNhan = $"Xác nhận trả {tongCuonTra} cuốn cho phiếu #{_phieuHienTai.BorrowID}?";
        if (tongPhiPhat > 0)
            noiDungXacNhan += $"\nTiền phạt phát sinh: {tongPhiPhat:#,##0} đ ({soNgayTre} ngày trễ).";

        if (MessageBox.Show(noiDungXacNhan, "Xác nhận trả sách",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            using var db = DBConnect.CreateContext();
            using var tran = db.Database.BeginTransaction();

            var phieuDb = db.BorrowRecords
                .Include(p => p.BorrowDetails)
                .FirstOrDefault(p => p.BorrowID == _phieuHienTai.BorrowID);

            if (phieuDb == null)
            {
                MessageBox.Show("Phiếu mượn không còn tồn tại.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 1. Cập nhật ReturnedQuantity và cộng lại AvailableQuantity của sách
            foreach (var dong in cacDongDuocChon)
            {
                var chiTiet = phieuDb.BorrowDetails.First(d => d.BorrowDetailID == dong.BorrowDetailID);
                chiTiet.ReturnedQuantity += dong.SoLuongTra;

                var sach = db.Books.First(b => b.BookID == dong.BookID);
                sach.AvailableQuantity = Math.Min(sach.Quantity, sach.AvailableQuantity + dong.SoLuongTra);
            }

            // 2. Nếu tất cả sách trong phiếu đã trả đủ -> đổi trạng thái thành "Đã trả"
            bool daTraHet = phieuDb.BorrowDetails.All(d => d.ReturnedQuantity >= d.Quantity);
            if (daTraHet)
                phieuDb.Status = "Đã trả";

            // 3. Nếu có tiền phạt -> lưu vào bảng Fines
            if (tongPhiPhat > 0)
            {
                string lyDo = string.IsNullOrWhiteSpace(txtLyDoPhat.Text)
                    ? "Trả sách muộn"
                    : txtLyDoPhat.Text.Trim();

                db.Fines.Add(new Fine
                {
                    BorrowID = phieuDb.BorrowID,
                    Amount = tongPhiPhat,
                    Reason = lyDo,
                    FineDate = dtpNgayTra.Value.Date,
                    IsPaid = chkDaThanhToan.Checked
                });
            }

            db.SaveChanges();
            tran.Commit();

            MessageBox.Show(
                daTraHet
                    ? $"Đã trả xong toàn bộ sách của phiếu #{phieuDb.BorrowID}!"
                    : $"Đã ghi nhận trả {tongCuonTra} cuốn cho phiếu #{phieuDb.BorrowID}.",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (daTraHet)
                showData();
            else
                TaiPhieuTheoMa(phieuDb.BorrowID);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể cập nhật trả sách:\n{ex.Message}", "Lỗi cơ sở dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        txtTuKhoa.Clear();
        dtpNgayTra.Value = DateTime.Today;
        txtLyDoPhat.Text = "Trả sách muộn";
        chkDaThanhToan.Checked = false;
        showData();
    }
}
