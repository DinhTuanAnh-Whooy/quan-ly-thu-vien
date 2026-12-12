using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

public partial class ucTheLoai : UserControl
{
    public ucTheLoai()
    {
        InitializeComponent();
        dgvTheLoai.CellClick += dgvTheLoai_CellClick;

        Load += (_, _) => { if (!DesignMode) showData(); };
    }

    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            var dsTheLoai = db.Categories
                .OrderBy(c => c.CategoryCode)
                .Select(c => new
                {
                    c.CategoryCode,
                    c.CategoryName,
                    c.Description,
                    SoDauSach = c.Books.Count()
                })
                .ToList();

            dgvTheLoai.AutoGenerateColumns = false;
            dgvTheLoai.DataSource = dsTheLoai;
            lblTrangThai.Text = $"Tổng {dsTheLoai.Count} bản ghi";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách thể loại:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    // CHỌN THỂ LOẠI TRÊN BẢNG
    private void dgvTheLoai_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        string maTheLoai = dgvTheLoai.Rows[e.RowIndex]
            .Cells["colMaTheLoai"].Value?.ToString() ?? "";

        if (string.IsNullOrWhiteSpace(maTheLoai))
            return;

        try
        {
            using var db = DBConnect.CreateContext();

            var theLoai = db.Categories
                .FirstOrDefault(c => c.CategoryCode == maTheLoai);

            if (theLoai == null)
                return;

            txtMaTheLoai.Text = theLoai.CategoryCode;
            txtTenTheLoai.Text = theLoai.CategoryName;
            txtMoTa.Text = theLoai.Description ?? "";

            lblTrangThai.Text = $"Đang chọn: {theLoai.CategoryName}";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi chọn thể loại: " + ex.Message);
        }
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTenTheLoai.Text))
        {
            MessageBox.Show("Vui lòng nhập tên thể loại!");
            txtTenTheLoai.Focus();
            return;
        }

        try
        {
            using var db = DBConnect.CreateContext();

            string tenTheLoai = txtTenTheLoai.Text.Trim();

            // Kiểm tra tên thể loại đã tồn tại
            bool daTonTai = db.Categories
                .Any(c => c.CategoryName == tenTheLoai);

            if (daTonTai)
            {
                MessageBox.Show("Tên thể loại đã tồn tại!");
                txtTenTheLoai.Focus();
                return;
            }

            // Sử dụng transaction để đảm bảo dữ liệu đồng bộ
            using var transaction = db.Database.BeginTransaction();

            var theLoai = new Models.Category
            {
                CategoryName = tenTheLoai,

                Description = string.IsNullOrWhiteSpace(txtMoTa.Text)
                    ? null
                    : txtMoTa.Text.Trim()
            };

            // Lần 1: Lưu để SQL Server tự cấp CategoryID
            db.Categories.Add(theLoai);
            db.SaveChanges();

            // Lần 2: Tạo CategoryCode theo CategoryID
            theLoai.CategoryCode = "TL" + theLoai.CategoryID.ToString("D2");

            db.SaveChanges();

            transaction.Commit();

            MessageBox.Show(
                $"Thêm thể loại thành công!\n" +
                $"Mã thể loại: {theLoai.CategoryCode}\n" +
                $"ID: {theLoai.CategoryID}",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            showData();
            lblTrangThai.Text = "Thêm thể loại thành công!";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Lỗi khi thêm thể loại:\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtMaTheLoai.Text))
        {
            MessageBox.Show("Vui lòng chọn thể loại cần sửa!");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtTenTheLoai.Text))
        {
            MessageBox.Show("Tên thể loại không được để trống!");
            txtTenTheLoai.Focus();
            return;
        }

        try
        {
            using var db = DBConnect.CreateContext();

            string maTheLoai = txtMaTheLoai.Text.Trim();
            string tenTheLoai = txtTenTheLoai.Text.Trim();

            var theLoai = db.Categories
                .FirstOrDefault(c => c.CategoryCode == maTheLoai);

            if (theLoai == null)
            {
                MessageBox.Show("Không tìm thấy thể loại!");
                return;
            }

            // Kiểm tra tên trùng với thể loại khác
            bool tenBiTrung = db.Categories.Any(c =>
                c.CategoryName == tenTheLoai &&
                c.CategoryID != theLoai.CategoryID);

            if (tenBiTrung)
            {
                MessageBox.Show("Tên thể loại này đã được sử dụng!");
                txtTenTheLoai.Focus();
                return;
            }

            theLoai.CategoryName = tenTheLoai;

            theLoai.Description = string.IsNullOrWhiteSpace(txtMoTa.Text)
                ? null
                : txtMoTa.Text.Trim();

            db.SaveChanges();

            MessageBox.Show(
                "Sửa thể loại thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            showData();
            lblTrangThai.Text = "Sửa thể loại thành công!";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Lỗi khi sửa thể loại:\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtMaTheLoai.Text))
        {
            MessageBox.Show("Vui lòng chọn thể loại cần xóa!");
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa thể loại '{txtTenTheLoai.Text}' không?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        try
        {
            using var db = DBConnect.CreateContext();

            string maTheLoai = txtMaTheLoai.Text.Trim();

            var theLoai = db.Categories
                .FirstOrDefault(c => c.CategoryCode == maTheLoai);

            if (theLoai == null)
            {
                MessageBox.Show("Không tìm thấy thể loại!");
                return;
            }

            // Không cho xóa thể loại đang có sách
            bool coSach = db.Books
                .Any(b => b.CategoryID == theLoai.CategoryID);

            if (coSach)
            {
                MessageBox.Show(
                    "Không thể xóa thể loại đang có sách!\n" +
                    "Vui lòng chuyển hoặc xóa các sách thuộc thể loại này trước.",
                    "Không thể xóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            db.Categories.Remove(theLoai);
            db.SaveChanges();

            MessageBox.Show(
                "Xóa thể loại thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            txtMaTheLoai.Clear();
            txtTenTheLoai.Clear();
            txtMoTa.Clear();
            dgvTheLoai.ClearSelection();

            showData();
            lblTrangThai.Text = "Xóa thể loại thành công!";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Lỗi khi xóa thể loại:\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        txtMaTheLoai.Clear();
        txtTenTheLoai.Clear();
        txtMoTa.Clear();

        dgvTheLoai.ClearSelection();

        lblTrangThai.Text = "Đang chọn: (chưa chọn thể loại)";

        showData();

    }
}
