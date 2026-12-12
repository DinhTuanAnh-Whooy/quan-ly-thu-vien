using QuanLyThuVien.DAL;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.GUI;

public partial class ucLapPhieuMuon : UserControl
{
    private const int DefaultUserId = 1;

    private List<SachChonItem> _dsSachChon = new List<SachChonItem>();

    private class SachChonItem
    {
        public int BookID { get; set; }
        public string BookCode { get; set; } = "";
        public string Title { get; set; } = "";
        public int Quantity { get; set; }
        public DateTime DueDate { get; set; }
    }

    public ucLapPhieuMuon()
    {
        InitializeComponent();

        dtpNgayMuon.Value = DateTime.Today;
        dtpHanTra.Value = DateTime.Today.AddDays(14);

        Load += ucLapPhieuMuon_Load;
        cboDocGia.SelectedIndexChanged += cboDocGia_SelectedIndexChanged;
        dtpNgayMuon.ValueChanged += dtpNgayMuon_ValueChanged;
        dtpHanTra.ValueChanged += dtpHanTra_ValueChanged;
        btnThemSach.Click += btnThemSach_Click;
        btnLapPhieu.Click += btnLapPhieu_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        dgvSachChon.CellContentClick += dgvSachChon_CellContentClick;
    }

    private void ucLapPhieuMuon_Load(object? sender, EventArgs e)
    {
        if (!DesignMode)
        {
            showData();
        }
    }

    /// <summary>
    /// Nạp danh sách độc giả và sách còn trong kho từ SQL Server.
    /// </summary>
    public void showData()
    {
        try
        {
            using (var db = DBConnect.CreateContext())
            {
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
            }

            CapNhatThongTinDocGia();
            CapNhatBangSachChon();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu lập phiếu:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CapNhatThongTinDocGia()
    {
        if (cboDocGia.SelectedValue == null)
        {
            lblGiaTriDienThoai.Text = "—";
            lblGiaTriDangMuon.Text = "0 cuốn";
            return;
        }

        if (!int.TryParse(cboDocGia.SelectedValue.ToString(), out int readerId))
        {
            return;
        }

        try
        {
            using (var db = DBConnect.CreateContext())
            {
                var docGia = db.Readers.FirstOrDefault(r => r.ReaderID == readerId);
                if (docGia != null && !string.IsNullOrWhiteSpace(docGia.Phone))
                {
                    lblGiaTriDienThoai.Text = docGia.Phone;
                }
                else
                {
                    lblGiaTriDienThoai.Text = "—";
                }

                // Lấy các chi tiết sách chưa trả của độc giả để cộng tổng
                var chiTietDangMuon = db.BorrowDetails
                    .Where(d => d.BorrowRecord != null
                             && d.BorrowRecord.ReaderID == readerId
                             && (d.BorrowRecord.Status == "Đang mượn" || d.BorrowRecord.Status == "Quá hạn"))
                    .ToList();

                int dangMuon = chiTietDangMuon.Sum(d => d.Quantity - d.ReturnedQuantity);
                lblGiaTriDangMuon.Text = $"{dangMuon} cuốn";
            }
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
        {
            item.DueDate = dtpHanTra.Value.Date;
        }

        CapNhatBangSachChon();
    }

    private void btnThemSach_Click(object? sender, EventArgs e)
    {
        if (cboSach.SelectedValue == null || !int.TryParse(cboSach.SelectedValue.ToString(), out int bookId))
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
            using (var db = DBConnect.CreateContext())
            {
                var sach = db.Books.FirstOrDefault(b => b.BookID == bookId);
                if (sach == null)
                {
                    MessageBox.Show("Không tìm thấy sách trong cơ sở dữ liệu.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Nếu sách đã có trong giỏ tạm thì cộng dồn số lượng
                var daCo = _dsSachChon.FirstOrDefault(x => x.BookID == bookId);
                int soLuongCu = 0;
                if (daCo != null)
                {
                    soLuongCu = daCo.Quantity;
                }

                int tongSauKhiThem = soLuongCu + soLuongThem;
                if (tongSauKhiThem > sach.AvailableQuantity)
                {
                    MessageBox.Show($"Sách \"{sach.Title}\" chỉ còn {sach.AvailableQuantity} cuốn trong kho.",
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
                        DueDate = dtpHanTra.Value.Date
                    });
                }

                numSoLuongMuon.Value = 1;
                CapNhatBangSachChon();
            }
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
        {
            return;
        }

        var giaTri = dgvSachChon.Rows[e.RowIndex].Cells[colMaSach.Name].Value;
        if (giaTri == null)
        {
            return;
        }

        string bookCode = giaTri.ToString()!;
        _dsSachChon.RemoveAll(x => x.BookCode == bookCode);
        CapNhatBangSachChon();
    }

    /// <summary>
    /// Tự sinh mã phiếu tiếp theo dạng PM018, PM019... dựa trên mã lớn nhất hiện có.
    /// </summary>
    private string TaoMaPhieuMoi(ThuVienDbContext db)
    {
        int soMoi = db.BorrowRecords.Count() + 1;
        if (db.BorrowRecords.Any())
        {
            int maxId = db.BorrowRecords.Max(p => p.BorrowID);
            if (maxId + 1 > soMoi)
            {
                soMoi = maxId + 1;
            }
        }

        string ma = "PM" + soMoi.ToString("000");
        while (db.BorrowRecords.Any(p => p.BorrowCode == ma))
        {
            soMoi++;
            ma = "PM" + soMoi.ToString("000");
        }

        return ma;
    }

    private void btnLapPhieu_Click(object? sender, EventArgs e)
    {
        if (cboDocGia.SelectedValue == null || !int.TryParse(cboDocGia.SelectedValue.ToString(), out int readerId))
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
            using (var db = DBConnect.CreateContext())
            {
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

                if (docGia.CardExpiryDate != null && docGia.CardExpiryDate.Value.Date < DateTime.Today)
                {
                    MessageBox.Show($"Thẻ của độc giả \"{docGia.FullName}\" đã hết hạn ngày {docGia.CardExpiryDate:dd/MM/yyyy}.",
                        "Thẻ hết hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int tongCuon = _dsSachChon.Sum(x => x.Quantity);
                var xacNhan = MessageBox.Show(
                    $"Xác nhận lập phiếu mượn gồm {tongCuon} cuốn cho độc giả {docGia.FullName}?",
                    "Xác nhận lập phiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes)
                {
                    return;
                }

                // Kiểm tra tồn kho thực tế của từng sách
                foreach (var item in _dsSachChon)
                {
                    var sach = db.Books.FirstOrDefault(b => b.BookID == item.BookID);
                    if (sach == null || sach.AvailableQuantity < item.Quantity)
                    {
                        MessageBox.Show($"Sách \"{item.Title}\" không còn đủ số lượng trong kho.",
                            "Không thể lập phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Tạo phiếu mượn và gắn luôn danh sách chi tiết vào phieu.BorrowDetails
                var phieu = new BorrowRecord
                {
                    BorrowCode = TaoMaPhieuMoi(db),
                    ReaderID = readerId,
                    UserID = DefaultUserId,
                    BorrowDate = dtpNgayMuon.Value.Date,
                    DueDate = dtpHanTra.Value.Date,
                    Status = "Đang mượn"
                };

                foreach (var item in _dsSachChon)
                {
                    phieu.BorrowDetails.Add(new BorrowDetail
                    {
                        BookID = item.BookID,
                        Quantity = item.Quantity,
                        ReturnedQuantity = 0,
                        ReturnDate = null
                    });

                    var sach = db.Books.First(b => b.BookID == item.BookID);
                    sach.AvailableQuantity = sach.AvailableQuantity - item.Quantity;
                }

                db.BorrowRecords.Add(phieu);
                db.SaveChanges(); // EF Core tự gom toàn bộ vào 1 giao dịch duy nhất

                MessageBox.Show($"Lập phiếu mượn {phieu.BorrowCode} thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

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
