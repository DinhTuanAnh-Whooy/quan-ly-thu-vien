using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.GUI;

public partial class ucTraSach : UserControl
{
    private const decimal PhiPhatMoiNgay = 2000m;

    private BorrowRecord? _phieuHienTai;
    private List<DongTraSach> _dsDongTra = new List<DongTraSach>();

    private class DongTraSach
    {
        public int BorrowDetailID { get; set; }
        public int BookID { get; set; }
        public bool ChonTra { get; set; }
        public string Title { get; set; } = "";
        public int Quantity { get; set; }
        public int ReturnedQuantity { get; set; }
        public int SoLuongTra { get; set; }
        public int SoNgayTre { get; set; }
    }

    public ucTraSach()
    {
        InitializeComponent();

        dtpNgayTra.Value = DateTime.Today;

        Load += ucTraSach_Load;
        btnTimPhieu.Click += btnTimPhieu_Click;
        txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;
        dgvPhieuChuaTra.SelectionChanged += dgvPhieuChuaTra_SelectionChanged;
        btnTraSach.Click += btnTraSach_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        dtpNgayTra.ValueChanged += dtpNgayTra_ValueChanged;

        dgvSachTra.CurrentCellDirtyStateChanged += dgvSachTra_CurrentCellDirtyStateChanged;
        dgvSachTra.CellValueChanged += dgvSachTra_CellValueChanged;
        dgvSachTra.DataError += dgvSachTra_DataError;
    }

    private void ucTraSach_Load(object? sender, EventArgs e)
    {
        if (!DesignMode)
        {
            showData();
        }
    }

    private void btnTimPhieu_Click(object? sender, EventArgs e)
    {
        showData();
    }

    private void dtpNgayTra_ValueChanged(object? sender, EventArgs e)
    {
        CapNhatSoNgayTreVaTienPhat();
    }

    private void dgvSachTra_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        TinhTongVaTienPhat();
    }

    /// <summary>
    /// Nạp danh sách các phiếu chưa trả (Đang mượn / Quá hạn), có lọc theo từ khóa tìm kiếm.
    /// </summary>
    public void showData()
    {
        try
        {
            using (var db = DBConnect.CreateContext())
            {
                // 1. Tự động chuyển phiếu "Đang mượn" đã quá hạn sang "Quá hạn"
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

                // 2. Lấy danh sách phiếu chưa trả và lọc theo từ khóa
                string tuKhoa = txtTuKhoa.Text.Trim().ToLower();

                var query = db.BorrowRecords
                    .Include(p => p.Reader)
                    .Where(p => p.Status == "Đang mượn" || p.Status == "Quá hạn");

                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    query = query.Where(p =>
                        p.BorrowCode.ToLower().Contains(tuKhoa) ||
                        (p.Reader != null && p.Reader.FullName.ToLower().Contains(tuKhoa)) ||
                        (p.Reader != null && p.Reader.ReaderCode.ToLower().Contains(tuKhoa)));
                }

                var dsPhieu = query
                    .OrderBy(p => p.DueDate)
                    .Select(p => new
                    {
                        p.BorrowCode,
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

                TaiPhieuTheoMa(dsPhieu[0].BorrowCode);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu trả sách:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvPhieuChuaTra_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvPhieuChuaTra.CurrentRow == null)
        {
            return;
        }

        var giaTri = dgvPhieuChuaTra.CurrentRow.Cells[colMaPhieu.Name].Value;
        if (giaTri == null)
        {
            return;
        }

        string borrowCode = giaTri.ToString()!;
        if (_phieuHienTai == null || _phieuHienTai.BorrowCode != borrowCode)
        {
            TaiPhieuTheoMa(borrowCode);
        }
    }

    private int TinhSoNgayTre(DateTime hanTra)
    {
        int soNgay = (dtpNgayTra.Value.Date - hanTra.Date).Days;
        if (soNgay < 0)
        {
            return 0;
        }
        return soNgay;
    }

    private void TaiPhieuTheoMa(string borrowCode)
    {
        try
        {
            using (var db = DBConnect.CreateContext())
            {
                var phieu = db.BorrowRecords
                    .Include(p => p.Reader)
                    .Include(p => p.BorrowDetails)
                        .ThenInclude(d => d.Book)
                    .FirstOrDefault(p => p.BorrowCode == borrowCode);

                if (phieu == null)
                {
                    XoaHienThiChiTiet($"Không tìm thấy phiếu {borrowCode}.");
                    return;
                }

                _phieuHienTai = phieu;

                string tenDocGia = "";
                if (phieu.Reader != null)
                {
                    tenDocGia = phieu.Reader.FullName;
                }

                lblThongTinPhieu.Text = $"Đang chọn: {phieu.BorrowCode} · {tenDocGia} · Hạn trả {phieu.DueDate:dd/MM/yyyy}";
                lblSachTrongPhieu.Text = $"Chi tiết sách chưa trả — Phiếu {phieu.BorrowCode}";

                int soNgayTre = TinhSoNgayTre(phieu.DueDate);

                _dsDongTra = new List<DongTraSach>();
                foreach (var d in phieu.BorrowDetails)
                {
                    if (d.Quantity > d.ReturnedQuantity)
                    {
                        string tenSach = "";
                        if (d.Book != null)
                        {
                            tenSach = d.Book.Title;
                        }

                        _dsDongTra.Add(new DongTraSach
                        {
                            BorrowDetailID = d.BorrowDetailID,
                            BookID = d.BookID,
                            ChonTra = true,
                            Title = tenSach,
                            Quantity = d.Quantity,
                            ReturnedQuantity = d.ReturnedQuantity,
                            SoLuongTra = d.Quantity - d.ReturnedQuantity,
                            SoNgayTre = soNgayTre
                        });
                    }
                }

                dgvSachTra.AutoGenerateColumns = false;
                dgvSachTra.DataSource = null;
                dgvSachTra.DataSource = _dsDongTra;
                btnTraSach.Enabled = _dsDongTra.Count > 0;

                TinhTongVaTienPhat();
            }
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
        {
            return;
        }

        int soNgayTre = TinhSoNgayTre(_phieuHienTai.DueDate);
        foreach (var dong in _dsDongTra)
        {
            dong.SoNgayTre = soNgayTre;
        }

        dgvSachTra.Refresh();
        TinhTongVaTienPhat();
    }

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
            {
                continue;
            }

            int toiDa = dong.Quantity - dong.ReturnedQuantity;
            int sl = dong.SoLuongTra;
            if (sl < 0) sl = 0;
            if (sl > toiDa) sl = toiDa;

            tongTra = tongTra + sl;
            tongPhat = tongPhat + (sl * dong.SoNgayTre * PhiPhatMoiNgay);
        }

        txtSoCuonTra.Text = tongTra.ToString();
        txtTongPhiPhat.Text = $"{tongPhat:#,##0} đ";

        int soNgayTre = TinhSoNgayTre(_phieuHienTai.DueDate);
        if (soNgayTre > 0)
        {
            lblTrangThai.Text = $"Phiếu {_phieuHienTai.BorrowCode} · Đã chọn {tongTra} / {tongConNo} cuốn · Quá hạn {soNgayTre} ngày";
        }
        else
        {
            lblTrangThai.Text = $"Phiếu {_phieuHienTai.BorrowCode} · Đã chọn {tongTra} / {tongConNo} cuốn · Đúng hạn";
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

    private void dgvSachTra_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dgvSachTra.IsCurrentCellDirty)
        {
            dgvSachTra.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
    }

    private void dgvSachTra_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        MessageBox.Show("Số lượng trả phải là một số nguyên hợp lệ.", "Sai định dạng",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        e.ThrowException = false;
    }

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
                MessageBox.Show($"Số lượng trả của \"{dong.Title}\" phải từ 1 đến {conNo}.",
                    "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        int tongCuonTra = cacDongDuocChon.Sum(d => d.SoLuongTra);
        int soNgayTre = TinhSoNgayTre(_phieuHienTai.DueDate);
        decimal tongPhiPhat = tongCuonTra * soNgayTre * PhiPhatMoiNgay;

        string noiDungXacNhan = $"Xác nhận trả {tongCuonTra} cuốn cho phiếu {_phieuHienTai.BorrowCode}?";
        if (tongPhiPhat > 0)
        {
            noiDungXacNhan = noiDungXacNhan + $"\nTiền phạt phát sinh: {tongPhiPhat:#,##0} đ ({soNgayTre} ngày trễ).";
        }

        if (MessageBox.Show(noiDungXacNhan, "Xác nhận trả sách",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            bool daTraHet = false;
            string maPhieu = _phieuHienTai.BorrowCode;

            using (var db = DBConnect.CreateContext())
            {
                var phieuDb = db.BorrowRecords
                    .Include(p => p.BorrowDetails)
                    .FirstOrDefault(p => p.BorrowID == _phieuHienTai.BorrowID);

                if (phieuDb == null)
                {
                    MessageBox.Show("Phiếu mượn không còn tồn tại.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string lyDo = txtLyDoPhat.Text.Trim();
                if (string.IsNullOrWhiteSpace(lyDo))
                {
                    lyDo = $"Trả sách muộn {soNgayTre} ngày";
                }

                // 1. Cập nhật số lượng đã trả, ngày trả, cộng lại kho và lưu tiền phạt (nếu có)
                foreach (var dong in cacDongDuocChon)
                {
                    var chiTiet = phieuDb.BorrowDetails.First(d => d.BorrowDetailID == dong.BorrowDetailID);
                    chiTiet.ReturnedQuantity = chiTiet.ReturnedQuantity + dong.SoLuongTra;
                    chiTiet.ReturnDate = dtpNgayTra.Value.Date;

                    var sach = db.Books.First(b => b.BookID == dong.BookID);
                    sach.AvailableQuantity = sach.AvailableQuantity + dong.SoLuongTra;
                    if (sach.AvailableQuantity > sach.Quantity)
                    {
                        sach.AvailableQuantity = sach.Quantity;
                    }

                    decimal phiPhatDong = dong.SoLuongTra * soNgayTre * PhiPhatMoiNgay;
                    if (phiPhatDong > 0)
                    {
                        db.Fines.Add(new Fine
                        {
                            BorrowDetailID = chiTiet.BorrowDetailID,
                            Amount = phiPhatDong,
                            Reason = lyDo,
                            FineDate = dtpNgayTra.Value.Date,
                            IsPaid = chkDaThanhToan.Checked
                        });
                    }
                }

                // 2. Nếu tất cả sách trong phiếu đã trả đủ -> đổi trạng thái thành "Đã trả"
                daTraHet = phieuDb.BorrowDetails.All(d => d.ReturnedQuantity >= d.Quantity);
                if (daTraHet)
                {
                    phieuDb.Status = "Đã trả";
                }

                db.SaveChanges(); // EF Core tự lưu toàn bộ trong 1 giao dịch duy nhất
            }

            if (daTraHet)
            {
                MessageBox.Show($"Đã trả xong toàn bộ sách của phiếu {maPhieu}!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                showData();
            }
            else
            {
                MessageBox.Show($"Đã ghi nhận trả {tongCuonTra} cuốn cho phiếu {maPhieu}.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiPhieuTheoMa(maPhieu);
            }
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
