using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình quản lý độc giả (bảng Readers). Thành viên 2 nối thêm nghiệp vụ vào đây.
/// </summary>
public partial class ucDocGia : UserControl
{
    public ucDocGia()
    {
        InitializeComponent();
        cboLocGioiTinh.SelectedIndex = 0;
        cboGioiTinh.SelectedIndex = 0;
        Load += (_, _) => { if (!DesignMode) showData(); };
    }

    public void showData()
    {
        try
        {
            using var db = DBConnect.CreateContext();

            var dsDocGia = db.Readers
                .OrderBy(r => r.ReaderCode)
                .Select(r => new
                {
                    r.ReaderCode,
                    r.FullName,
                    r.ReaderStatus,
                    r.Phone,
                    r.CardExpiryDate,
                    DangMuon = r.BorrowRecords
                        .Where(p => p.Status == "Đang mượn" || p.Status == "Quá hạn")
                        .SelectMany(p => p.BorrowDetails)
                        .Sum(d => (int?)(d.Quantity - d.ReturnedQuantity)) ?? 0
                })
                .ToList();

            dgvDocGia.AutoGenerateColumns = false;
            dgvDocGia.DataSource = dsDocGia;
            lblTrangThai.Text = $"Tổng {dsDocGia.Count} bản ghi";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách độc giả:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
