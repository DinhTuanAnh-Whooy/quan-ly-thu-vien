using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;
using System.Text.RegularExpressions;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình quản lý sách. Thành viên 1 nối thêm nghiệp vụ thêm/sửa/xóa/lọc vào đây.
/// </summary>
public partial class ucSach : UserControl
{
    public ucSach()
    {
        InitializeComponent();
        cboLocTheLoai.SelectedIndex = 0;
        cboLocTinhTrang.SelectedIndex = 0;
        cboSapXep.SelectedIndex = 0;
        dgvSach.CellClick += dgvSach_CellClick;
    }
    private void ucSach_Load(object sender, EventArgs e)
    {
        if (DesignMode) return;

        showData();
    }
    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            var dsTheLoai = db.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            cboLocTheLoai.Items.Clear();
            cboLocTheLoai.Items.Add("Tất cả thể loại");
            foreach (var tl in dsTheLoai)
                cboLocTheLoai.Items.Add(tl.CategoryName);
            cboLocTheLoai.SelectedIndex = 0;

            cboTheLoai.DataSource = dsTheLoai;
            cboTheLoai.DisplayMember = "CategoryName";
            cboTheLoai.ValueMember = "CategoryID";

            var dsSach = db.Books
                .Include(b => b.Category)
                .OrderBy(b => b.BookCode)
                .Select(b => new
                {
                    b.BookCode,
                    b.Title,
                    b.Author,
                    CategoryName = b.Category != null ? b.Category.CategoryName : "",
                    ConTong = $"{b.AvailableQuantity} / {b.Quantity}",
                    TinhTrang = b.AvailableQuantity == 0
                        ? "Hết sách"
                        : (b.AvailableQuantity <= 2 ? "Sắp hết sách" : "Còn sách")
                })
                .ToList();

            dgvSach.AutoGenerateColumns = false;
            dgvSach.DataSource = dsSach;
            lblTrangThai.Text = $"Tổng {dsSach.Count} bản ghi";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách sách:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    
    private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        string maSach = dgvSach.Rows[e.RowIndex]
            .Cells["colMaSach"].Value?.ToString() ?? "";

        if (string.IsNullOrWhiteSpace(maSach)) return;

        using var db = DBConnect.CreateContext();

        var sach = db.Books
            .FirstOrDefault(b => b.BookCode == maSach);

        if (sach == null) return;

        txtMaSach.Text = sach.BookCode;
        txtTenSach.Text = sach.Title;
        txtTacGia.Text = sach.Author;
        txtNhaXuatBan.Text = sach.Publisher ?? "";

        numNamXB.Value = Math.Clamp(
            sach.PublishYear ?? 2024,
            (int)numNamXB.Minimum,
            (int)numNamXB.Maximum);

        numSoLuong.Value = Math.Clamp(
            sach.Quantity,
            (int)numSoLuong.Minimum,
            (int)numSoLuong.Maximum);

        cboTheLoai.SelectedValue = sach.CategoryID;

        lblTrangThai.Text = $"Đang chọn: {sach.Title}";
    }
    private void btnSua_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtMaSach.Text))
        {
            MessageBox.Show("Vui lòng chọn sách cần sửa!");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtTenSach.Text) ||
            string.IsNullOrWhiteSpace(txtTacGia.Text))
        {
            MessageBox.Show("Tên sách và tác giả không được để trống!");
            return;
        }

        if (cboTheLoai.SelectedValue == null)
        {
            MessageBox.Show("Vui lòng chọn thể loại!");
            return;
        }

        try
        {
            using var db = DBConnect.CreateContext();

            var sach = db.Books.FirstOrDefault(
                b => b.BookCode == txtMaSach.Text);

            if (sach == null)
            {
                MessageBox.Show("Không tìm thấy sách!");
                return;
            }

            int soLuongMoi = (int)numSoLuong.Value;

            int dangMuon = sach.Quantity - sach.AvailableQuantity;

            if (soLuongMoi < dangMuon)
            {
                MessageBox.Show(
                    $"Số lượng mới không được nhỏ hơn số sách đang mượn ({dangMuon})!");
                return;
            }

            sach.Title = txtTenSach.Text.Trim();
            sach.Author = txtTacGia.Text.Trim();

            sach.Publisher = string.IsNullOrWhiteSpace(txtNhaXuatBan.Text)
                ? null : txtNhaXuatBan.Text.Trim();

            sach.PublishYear = (int)numNamXB.Value;
            sach.CategoryID = Convert.ToInt32(cboTheLoai.SelectedValue);

            sach.Quantity = soLuongMoi;
            sach.AvailableQuantity = soLuongMoi - dangMuon;

            db.SaveChanges();

            MessageBox.Show("Sửa thông tin sách thành công!");
            showData();
            lblTrangThai.Text = "Sửa sách thành công.";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi sửa sách: " + ex.Message);
        }
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtMaSach.Text))
        {
            MessageBox.Show("Vui lòng chọn sách cần xóa!");
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa sách '{txtTenSach.Text}' không?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes) return;

        try
        {
            using var db = DBConnect.CreateContext();

            var sach = db.Books
                .Include(b => b.BorrowDetails)
                .FirstOrDefault(b => b.BookCode == txtMaSach.Text);

            if (sach == null)
            {
                MessageBox.Show("Không tìm thấy sách!");
                return;
            }

            if (sach.BorrowDetails.Any())
            {
                MessageBox.Show(
                    "Không thể xóa sách đã có lịch sử mượn!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            db.Books.Remove(sach);
            db.SaveChanges();

            MessageBox.Show("Xóa sách thành công!");
            showData();
            lblTrangThai.Text = "Xóa sách thành công.";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi xóa sách: " + ex.Message);
        }
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        txtMaSach.Clear();
        txtTenSach.Clear();
        txtTacGia.Clear();
        txtNhaXuatBan.Clear();

        cboTheLoai.SelectedIndex = -1;

        numNamXB.Value = 2024;
        numSoLuong.Value = 0;

        dgvSach.ClearSelection();

        lblTrangThai.Text = "Đang chọn: (chưa chọn sách)";

        showData();
    }

    private void btnTim_Click(object sender, EventArgs e)
    {
        try
        {
            using var db = DBConnect.CreateContext();

            string tuKhoa = txtTuKhoa.Text.Trim();

            var query = db.Books
                .Include(b => b.Category)
                .AsQueryable();

            // Tìm theo tên sách hoặc tác giả
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                query = query.Where(b =>
                    b.Title.Contains(tuKhoa) ||
                    b.Author.Contains(tuKhoa));
            }

            // Lọc theo thể loại
            if (cboLocTheLoai.SelectedIndex > 0)
            {
                string theLoai = cboLocTheLoai.SelectedItem.ToString()!;

                query = query.Where(b =>
                    b.Category != null &&
                    b.Category.CategoryName == theLoai);
            }

            // Lọc theo tình trạng
            string tinhTrang = cboLocTinhTrang.SelectedItem?.ToString() ?? "";

            if (tinhTrang == "Còn sách")
                query = query.Where(b => b.AvailableQuantity > 2);

            else if (tinhTrang == "Sắp hết sách")
                query = query.Where(b =>
                    b.AvailableQuantity > 0 &&
                    b.AvailableQuantity <= 2);

            else if (tinhTrang == "Hết sách")
                query = query.Where(b => b.AvailableQuantity == 0);

            // Sắp xếp
            string sapXep = cboSapXep.SelectedItem?.ToString() ?? "";

            query = sapXep switch
            {
                "Tên A → Z" => query.OrderBy(b => b.Title),
                "Tên Z → A" => query.OrderByDescending(b => b.Title),
                "Năm XB mới nhất" => query.OrderByDescending(b => b.PublishYear),
                "Còn nhiều nhất" => query.OrderByDescending(b => b.AvailableQuantity),
                _ => query.OrderBy(b => b.BookCode)
            };

            var ketQua = query.Select(b => new
            {
                b.BookCode,
                b.Title,
                b.Author,
                CategoryName = b.Category != null
                    ? b.Category.CategoryName : "",
                ConTong = $"{b.AvailableQuantity} / {b.Quantity}",
                TinhTrang = b.AvailableQuantity == 0
                    ? "Hết sách"
                    : (b.AvailableQuantity <= 2
                        ? "Sắp hết sách" : "Còn sách")
            }).ToList();

            dgvSach.AutoGenerateColumns = false;
            dgvSach.DataSource = ketQua;

            lblTrangThai.Text = $"Tìm thấy {ketQua.Count} bản ghi";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
        }
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        // Kiểm tra tên sách
        if (string.IsNullOrWhiteSpace(txtTenSach.Text))
        {
            MessageBox.Show("Vui lòng nhập tên sách!");
            txtTenSach.Focus();
            return;
        }

        // Kiểm tra tác giả
        if (string.IsNullOrWhiteSpace(txtTacGia.Text))
        {
            MessageBox.Show("Vui lòng nhập tên tác giả!");
            txtTacGia.Focus();
            return;
        }

        // Kiểm tra thể loại
        if (cboTheLoai.SelectedValue == null)
        {
            MessageBox.Show("Vui lòng chọn thể loại!");
            return;
        }

        try
        {
            using var db = DBConnect.CreateContext();

            // Tạo mã sách tự động
            int soSach = db.Books.Count() + 1;
            string maSach = "S" + soSach.ToString("D3");

            // Kiểm tra mã sách trùng
            while (db.Books.Any(b => b.BookCode == maSach))
            {
                soSach++;
                maSach = "S" + soSach.ToString("D3");
            }

            // Tạo đối tượng sách
            var sach = new Models.Book
            {
                BookCode = maSach,
                Title = txtTenSach.Text.Trim(),
                Author = txtTacGia.Text.Trim(),

                Publisher = string.IsNullOrWhiteSpace(txtNhaXuatBan.Text)
                    ? null
                    : txtNhaXuatBan.Text.Trim(),

                PublishYear = (int)numNamXB.Value,
                CategoryID = Convert.ToInt32(cboTheLoai.SelectedValue),

                Quantity = (int)numSoLuong.Value,
                AvailableQuantity = (int)numSoLuong.Value
            };

            db.Books.Add(sach);
            db.SaveChanges();

            MessageBox.Show(
                "Thêm sách thành công!\nMã sách: " + maSach,
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            showData();
            lblTrangThai.Text = "Thêm sách thành công.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Lỗi khi thêm sách:\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
