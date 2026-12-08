using QuanLyThuVien.DAL;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình lập phiếu mượn (Thành viên 3).
/// </summary>
public partial class ucLapPhieuMuon : UserControl
{
    private const int DefaultUserId = 1;

    private readonly List<SachChonItem> _dsSachChon = new();

    private class SachChonItem
    {
        public int BookID { get; set; }
        public string BookCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime DueDate { get; set; }
        public int SoLuongCon { get; set; }
    }

    public ucLapPhieuMuon()
    {
        InitializeComponent();

        dtpNgayMuon.Value = DateTime.Today;
        dtpHanTra.Value = DateTime.Today.AddDays(14);

        Load += (_, _) => { if (!DesignMode) showData(); };
        cboDocGia.SelectedIndexChanged += cboDocGia_SelectedIndexChanged;
        dtpNgayMuon.ValueChanged += dtpNgayMuon_ValueChanged;
        dtpHanTra.ValueChanged += dtpHanTra_ValueChanged;
        btnThemSach.Click += btnThemSach_Click;
        btnLapPhieu.Click += btnLapPhieu_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        dgvSachChon.CellContentClick += dgvSachChon_CellContentClick;
    }

    /// <summary>
    /// Nạp danh sách độc giả và danh sách sách còn trong kho từ SQL Server.
    /// </summary>
    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            var dsDocGia = db.Readers
                .OrderBy(r => r.ReaderCode)
                .Select(r => new
                {
                    r.ReaderID,
                    HienThi = $"{r.ReaderCode} · {r.FullName}"
                })
                .ToList();

            cboDocGia.DataSource = dsDocGia;
            cboDocGia.DisplayMember = "HienThi";
            cboDocGia.ValueMember = "ReaderID";

            var dsSach = db.Books
                .Where(b => b.AvailableQuantity > 0)
                .OrderBy(b => b.BookCode)
                .Select(b => new
                {
                    b.BookID,
                    HienThi = $"{b.BookCode} · {b.Title} (còn {b.AvailableQuantity})"
                })
                .ToList();

            cboSach.DataSource = dsSach;
            cboSach.DisplayMember = "HienThi";
            cboSach.ValueMember = "BookID";

            CapNhatThongTinDocGia();
            CapNhatBangSachChon();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu lập phiếu:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Hiển thị SĐT và tổng số sách độc giả đang chọn hiện đang mượn.
    /// </summary>
    private void CapNhatThongTinDocGia()
    {
        if (cboDocGia.SelectedValue is not int readerId)
        {
            lblGiaTriDienThoai.Text = "—";
            lblGiaTriDangMuon.Text = "0 cuốn";
            return;
        }

        try
        {
            using var db = DBConnect.CreateContext();

            var docGia = db.Readers.FirstOrDefault(r => r.ReaderID == readerId);
            lblGiaTriDienThoai.Text = string.IsNullOrWhiteSpace(docGia?.Phone) ? "—" : docGia.Phone;

            int dangMuon = db.BorrowRecords
                .Where(p => p.ReaderID == readerId && (p.Status == "Đang mượn" || p.Status == "Quá hạn"))
                .SelectMany(p => p.BorrowDetails)
                .Sum(d => (int?)(d.Quantity - d.ReturnedQuantity)) ?? 0;

            lblGiaTriDangMuon.Text = $"{dangMuon} cuốn";
        }
        catch
        {
            lblGiaTriDienThoai.Text = "—";
            lblGiaTriDangMuon.Text = "0 cuốn";
        }
    }

    private void CapNhatBangSachChon()
    {
        dgvSachChon.AutoGenerateColumns = false;
        dgvSachChon.DataSource = null;
        dgvSachChon.DataSource = _dsSachChon.ToList();

        int tongCuon = _dsSachChon.Sum(x => x.Quantity);
        txtSoCuon.Text = tongCuon.ToString();
        lblTrangThai.Text = $"Phiếu mới · {tongCuon} cuốn đã chọn ({_dsSachChon.Count} đầu sách)";
    }

    private void cboDocGia_SelectedIndexChanged(object? sender, EventArgs e)
    {
        CapNhatThongTinDocGia();
    }

    private void dtpNgayMuon_ValueChanged(object? sender, EventArgs e)
    {
        dtpHanTra.Value = dtpNgayMuon.Value.Date.AddDays(14);
    }

    private void dtpHanTra_ValueChanged(object? sender, EventArgs e)
    {
        foreach (var item in _dsSachChon)
            item.DueDate = dtpHanTra.Value.Date;

        CapNhatBangSachChon();
    }

    /// <summary>
    /// Thêm sách đang chọn vào danh sách tạm của phiếu (có kiểm tra tồn kho).
    /// </summary>
    private void btnThemSach_Click(object? sender, EventArgs e)
    {
        if (cboSach.SelectedValue is not int bookId)
        {
            MessageBox.Show("Vui lòng chọn sách cần mượn.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int soLuongThem = (int)numSoLuongMuon.Value;
        if (soLuongThem <= 0)
        {
            MessageBox.Show("Số lượng mượn phải lớn hơn 0.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = DBConnect.CreateContext();
            var sach = db.Books.FirstOrDefault(b => b.BookID == bookId);
            if (sach == null)
            {
                MessageBox.Show("Không tìm thấy sách trong cơ sở dữ liệu.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var daCo = _dsSachChon.FirstOrDefault(x => x.BookID == bookId);
            int tongSauKhiThem = (daCo?.Quantity ?? 0) + soLuongThem;

            if (tongSauKhiThem > sach.AvailableQuantity)
            {
                MessageBox.Show(
                    $"Sách \"{sach.Title}\" chỉ còn {sach.AvailableQuantity} cuốn trong kho.",
                    "Không đủ số lượng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (daCo != null)
            {
                daCo.Quantity = tongSauKhiThem;
                daCo.DueDate = dtpHanTra.Value.Date;
            }
            else
            {
                _dsSachChon.Add(new SachChonItem
                {
                    BookID = sach.BookID,
                    BookCode = sach.BookCode,
                    Title = sach.Title,
                    Quantity = soLuongThem,
                    DueDate = dtpHanTra.Value.Date,
                    SoLuongCon = sach.AvailableQuantity
                });
            }

            numSoLuongMuon.Value = 1;
            CapNhatBangSachChon();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi thêm sách vào phiếu:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvSachChon_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colBoChon.Index)
            return;

        string? bookCode = dgvSachChon.Rows[e.RowIndex].Cells[colMaSach.Name].Value?.ToString();
        if (!string.IsNullOrEmpty(bookCode))
        {
            _dsSachChon.RemoveAll(x => x.BookCode == bookCode);
            CapNhatBangSachChon();
        }
    }

    /// <summary>
    /// Tự sinh mã phiếu tiếp theo dạng PM018, PM019... không trùng lặp.
    /// </summary>
    private static string TaoMaPhieuMoi(ThuVienDbContext db)
    {
        int soLonNhat = 0;
        var dsMa = db.BorrowRecords.Select(p => p.BorrowCode).ToList();

        foreach (var ma in dsMa)
        {
            if (ma.StartsWith("PM", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(ma.Substring(2), out int so) &&
                so > soLonNhat)
            {
                soLonNhat = so;
            }
        }

        return $"PM{soLonNhat + 1:D3}";
    }

    /// <summary>
    /// Lưu phiếu mượn, chi tiết phiếu mượn và trừ số lượng sách còn lại trong kho.
    /// </summary>
    private void btnLapPhieu_Click(object? sender, EventArgs e)
    {
        if (cboDocGia.SelectedValue is not int readerId)
        {
            MessageBox.Show("Vui lòng chọn độc giả.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_dsSachChon.Count == 0)
        {
            MessageBox.Show("Vui lòng thêm ít nhất 1 sách vào phiếu mượn.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (dtpHanTra.Value.Date < dtpNgayMuon.Value.Date)
        {
            MessageBox.Show("Hạn trả phải lớn hơn hoặc bằng ngày mượn.", "Dữ liệu không hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = DBConnect.CreateContext();

            // Kiểm tra trạng thái thẻ và hạn thẻ của độc giả
            var docGia = db.Readers.FirstOrDefault(r => r.ReaderID == readerId);
            if (docGia == null)
            {
                MessageBox.Show("Không tìm thấy độc giả.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (docGia.ReaderStatus != "Đang hoạt động")
            {
                MessageBox.Show($"Thẻ của độc giả \"{docGia.FullName}\" đang bị {docGia.ReaderStatus}, không thể mượn sách.",
                    "Không thể lập phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (docGia.CardExpiryDate.HasValue && docGia.CardExpiryDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show($"Thẻ của độc giả \"{docGia.FullName}\" đã hết hạn ngày {docGia.CardExpiryDate:dd/MM/yyyy}.",
                    "Thẻ hết hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Xác nhận lập phiếu mượn gồm {_dsSachChon.Sum(x => x.Quantity)} cuốn cho độc giả {docGia.FullName}?",
                "Xác nhận lập phiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            using var tran = db.Database.BeginTransaction();

            foreach (var item in _dsSachChon)
            {
                var sach = db.Books.FirstOrDefault(b => b.BookID == item.BookID);
                if (sach == null || sach.AvailableQuantity < item.Quantity)
                {
                    MessageBox.Show(
                        $"Sách \"{item.Title}\" không còn đủ số lượng trong kho.",
                        "Không thể lập phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string maPhieuMoi = TaoMaPhieuMoi(db);
            var phieu = new BorrowRecord
            {
                BorrowCode = maPhieuMoi,
                ReaderID = readerId,
                UserID = DefaultUserId,
                BorrowDate = dtpNgayMuon.Value.Date,
                DueDate = dtpHanTra.Value.Date,
                Status = "Đang mượn"
            };
            db.BorrowRecords.Add(phieu);
            db.SaveChanges();

            foreach (var item in _dsSachChon)
            {
                db.BorrowDetails.Add(new BorrowDetail
                {
                    BorrowID = phieu.BorrowID,
                    BookID = item.BookID,
                    Quantity = item.Quantity,
                    ReturnedQuantity = 0,
                    ReturnDate = null
                });

                var sach = db.Books.First(b => b.BookID == item.BookID);
                sach.AvailableQuantity -= item.Quantity;
            }

            db.SaveChanges();
            tran.Commit();

            MessageBox.Show($"Lập phiếu mượn {phieu.BorrowCode} thành công!", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            _dsSachChon.Clear();
            showData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể lập phiếu mượn:\n{ex.Message}", "Lỗi cơ sở dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        _dsSachChon.Clear();
        dtpNgayMuon.Value = DateTime.Today;
        dtpHanTra.Value = DateTime.Today.AddDays(14);
        numSoLuongMuon.Value = 1;
        showData();
    }
}
