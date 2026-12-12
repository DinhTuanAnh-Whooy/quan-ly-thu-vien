using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.GUI;

public partial class ucDocGia : UserControl
{
    private string? _maDangChon;

    private sealed class DocGiaHienThi
    {
        public string ReaderCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string ReaderStatus { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? CardExpiryDate { get; set; }
        public int DangMuon { get; set; }
    }

    public ucDocGia()
    {
        InitializeComponent();
        cboLocGioiTinh.SelectedIndex = 0;
        cboGioiTinh.SelectedIndex = 0;

        btnTim.Click += (_, _) => showData();
        cboLocGioiTinh.SelectedIndexChanged += (_, _) => showData();
        txtTuKhoa.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                showData();
            }
        };

        dgvDocGia.CellClick += DgvDocGia_CellClick;
        btnThem.Click += BtnThem_Click;
        btnSua.Click += BtnSua_Click;
        btnXoa.Click += BtnXoa_Click;
        btnLamMoi.Click += (_, _) => LamMoiForm();

        Load += (_, _) =>
        {
            if (!DesignMode)
            {
                showData();
                LamMoiForm();
            }
        };
    }

    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            string tuKhoa = txtTuKhoa.Text.Trim().ToLower();
            string trangThaiLoc = cboLocGioiTinh.SelectedItem?.ToString() ?? "Mọi trạng thái";

            var query = db.Readers.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(r =>
                    r.ReaderCode.ToLower().Contains(tuKhoa) ||
                    r.FullName.ToLower().Contains(tuKhoa) ||
                    (r.Phone != null && r.Phone.Contains(tuKhoa)));
            }

            if (trangThaiLoc != "Mọi trạng thái")
            {
                query = query.Where(r => r.ReaderStatus == trangThaiLoc);
            }

            var dsDocGia = query
                .OrderBy(r => r.ReaderCode)
                .Select(r => new DocGiaHienThi
                {
                    ReaderCode = r.ReaderCode,
                    FullName = r.FullName,
                    ReaderStatus = r.ReaderStatus,
                    Phone = r.Phone,
                    Email = r.Email,
                    Address = r.Address,
                    DateOfBirth = r.DateOfBirth,
                    CardExpiryDate = r.CardExpiryDate,
                    DangMuon = r.BorrowRecords
                        .Where(p => p.Status == "Đang mượn" || p.Status == "Quá hạn")
                        .SelectMany(p => p.BorrowDetails)
                        .Sum(d => (int?)(d.Quantity - d.ReturnedQuantity)) ?? 0
                })
                .ToList();

            dgvDocGia.AutoGenerateColumns = false;
            dgvDocGia.DataSource = dsDocGia;
            dgvDocGia.ClearSelection();

            _maDangChon = null;
            CapNhatThanhTrangThai(dsDocGia.Count);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách độc giả:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string TaoMaTheTiepTheo()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            var tatCaMa = db.Readers
                .AsNoTracking()
                .Select(r => r.ReaderCode)
                .ToList();

            var cacSoDaDung = new HashSet<int>();
            foreach (var ma in tatCaMa)
            {
                if (ma.StartsWith("DG", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(ma.Substring(2), out int so) &&
                    so > 0)
                {
                    cacSoDaDung.Add(so);
                }
            }

            int soTrong = 1;
            while (cacSoDaDung.Contains(soTrong))
            {
                soTrong++;
            }

            return $"DG{soTrong:D3}";
        }
        catch
        {
            return "DG001";
        }
    }

    private void DgvDocGia_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvDocGia.Rows[e.RowIndex].DataBoundItem is not DocGiaHienThi item) return;

        _maDangChon = item.ReaderCode;
        txtMaDocGia.Text = item.ReaderCode;
        txtMaDocGia.ReadOnly = true;
        txtHoTen.Text = item.FullName;
        cboGioiTinh.SelectedItem = item.ReaderStatus;
        txtDienThoai.Text = item.Phone ?? string.Empty;
        txtEmail.Text = item.Email ?? string.Empty;
        txtDiaChi.Text = item.Address ?? string.Empty;

        if (item.DateOfBirth.HasValue && item.DateOfBirth.Value >= dtpNgaySinh.MinDate)
            dtpNgaySinh.Value = item.DateOfBirth.Value;
        else
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);

        int tong = (dgvDocGia.DataSource as List<DocGiaHienThi>)?.Count ?? 0;
        CapNhatThanhTrangThai(tong);
    }

    private void BtnThem_Click(object? sender, EventArgs e)
    {
        if (!KiemTraDuLieuNhap(laThemMoi: true)) return;

        try
        {
            using var db = DBConnect.CreateContext();

            string maThe = txtMaDocGia.Text.Trim().ToUpper();
            string? sdt = string.IsNullOrWhiteSpace(txtDienThoai.Text) ? null : txtDienThoai.Text.Trim();

            if (db.Readers.Any(r => r.ReaderCode.ToLower() == maThe.ToLower()))
            {
                MessageBox.Show($"Mã thẻ '{maThe}' đã tồn tại trong hệ thống.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaDocGia.Focus();
                return;
            }

            if (sdt != null && db.Readers.Any(r => r.Phone == sdt))
            {
                MessageBox.Show("Số điện thoại này đã được đăng ký cho độc giả khác.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDienThoai.Focus();
                return;
            }

            var docGiaMoi = new Reader
            {
                ReaderCode = maThe,
                FullName = txtHoTen.Text.Trim(),
                ReaderStatus = cboGioiTinh.SelectedItem?.ToString() ?? "Đang hoạt động",
                DateOfBirth = dtpNgaySinh.Value.Date,
                Phone = sdt,
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(txtDiaChi.Text) ? null : txtDiaChi.Text.Trim(),
                CardExpiryDate = DateTime.Today.AddYears(1)
            };

            db.Readers.Add(docGiaMoi);
            db.SaveChanges();

            MessageBox.Show("Thêm độc giả mới thành công (hạn thẻ mặc định 1 năm).", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();
            LamMoiForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi thêm độc giả:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSua_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_maDangChon))
        {
            MessageBox.Show("Vui lòng chọn một độc giả trên danh sách để sửa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!KiemTraDuLieuNhap(laThemMoi: false)) return;

        try
        {
            using var db = DBConnect.CreateContext();

            var docGia = db.Readers.FirstOrDefault(r => r.ReaderCode == _maDangChon);
            if (docGia == null)
            {
                MessageBox.Show("Không tìm thấy độc giả cần cập nhật.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? sdt = string.IsNullOrWhiteSpace(txtDienThoai.Text) ? null : txtDienThoai.Text.Trim();
            if (sdt != null && db.Readers.Any(r => r.Phone == sdt && r.ReaderCode != docGia.ReaderCode))
            {
                MessageBox.Show("Số điện thoại này đã thuộc về độc giả khác.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDienThoai.Focus();
                return;
            }

            docGia.FullName = txtHoTen.Text.Trim();
            docGia.ReaderStatus = cboGioiTinh.SelectedItem?.ToString() ?? "Đang hoạt động";
            docGia.DateOfBirth = dtpNgaySinh.Value.Date;
            docGia.Phone = sdt;
            docGia.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
            docGia.Address = string.IsNullOrWhiteSpace(txtDiaChi.Text) ? null : txtDiaChi.Text.Trim();

            db.SaveChanges();

            MessageBox.Show("Cập nhật thông tin độc giả thành công.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();
            LamMoiForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi cập nhật độc giả:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnXoa_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_maDangChon))
        {
            MessageBox.Show("Vui lòng chọn một độc giả trên danh sách để xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var xacNhan = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa độc giả [{_maDangChon} - {txtHoTen.Text}] không?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (xacNhan != DialogResult.Yes) return;

        try
        {
            using var db = DBConnect.CreateContext();

            var docGia = db.Readers
                .Include(r => r.BorrowRecords)
                .FirstOrDefault(r => r.ReaderCode == _maDangChon);

            if (docGia == null)
            {
                MessageBox.Show("Không tìm thấy độc giả.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (docGia.BorrowRecords.Any(p => p.Status == "Đang mượn" || p.Status == "Quá hạn"))
            {
                MessageBox.Show("Không thể xóa độc giả đang có sách chưa trả.", "Không thể xóa",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (docGia.BorrowRecords.Any())
            {
                MessageBox.Show("Độc giả này đã có lịch sử mượn trả. Hãy chuyển trạng thái sang 'Tạm khóa' thay vì xóa.",
                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.Readers.Remove(docGia);
            db.SaveChanges();

            MessageBox.Show("Đã xóa độc giả khỏi hệ thống.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();
            LamMoiForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi xóa độc giả:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool KiemTraDuLieuNhap(bool laThemMoi)
    {
        if (laThemMoi && string.IsNullOrWhiteSpace(txtMaDocGia.Text))
        {
            MessageBox.Show("Vui lòng nhập mã thẻ độc giả.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMaDocGia.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtHoTen.Text))
        {
            MessageBox.Show("Vui lòng nhập họ tên độc giả.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHoTen.Focus();
            return false;
        }

        string sdt = txtDienThoai.Text.Trim();
        if (!string.IsNullOrEmpty(sdt) && (sdt.Length < 9 || sdt.Length > 11 || !sdt.All(char.IsDigit)))
        {
            MessageBox.Show("Số điện thoại phải là dãy số từ 9 đến 11 chữ số.", "Sai định dạng",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDienThoai.Focus();
            return false;
        }

        string email = txtEmail.Text.Trim();
        if (!string.IsNullOrEmpty(email) && (!email.Contains('@') || !email.Contains('.')))
        {
            MessageBox.Show("Địa chỉ Email không đúng định dạng.", "Sai định dạng",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtEmail.Focus();
            return false;
        }

        return true;
    }

    private void LamMoiForm()
    {
        _maDangChon = null;
        txtMaDocGia.ReadOnly = false;
        txtMaDocGia.Text = TaoMaTheTiepTheo();
        txtHoTen.Clear();
        cboGioiTinh.SelectedIndex = 0;
        dtpNgaySinh.Value = new DateTime(2000, 1, 1);
        txtDienThoai.Clear();
        txtEmail.Clear();
        txtDiaChi.Clear();
        dgvDocGia.ClearSelection();
        txtHoTen.Focus();

        int tong = (dgvDocGia.DataSource as List<DocGiaHienThi>)?.Count ?? 0;
        CapNhatThanhTrangThai(tong);
    }

    private void CapNhatThanhTrangThai(int tongBanGhi)
    {
        string dangChonText = string.IsNullOrEmpty(_maDangChon)
            ? "(chưa chọn độc giả)"
            : $"{_maDangChon} - {txtHoTen.Text}";

        lblTrangThai.Text = $"Đang chọn: {dangChonText} · Tổng {tongBanGhi} bản ghi";
    }
}