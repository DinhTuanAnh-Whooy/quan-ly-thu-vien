using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình lập phiếu mượn (Thành viên 3).
/// </summary>
public partial class ucLapPhieuMuon : UserControl
{
    public ucLapPhieuMuon()
    {
        InitializeComponent();
        dtpHanTra.Value = dtpNgayMuon.Value.AddDays(14);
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
                    r.ReaderID,
                    HienThi = $"{r.ReaderCode} · {r.FullName}",
                    r.Phone,
                    DangMuon = r.BorrowRecords
                        .Where(p => p.Status == "Đang mượn" || p.Status == "Quá hạn")
                        .SelectMany(p => p.BorrowDetails)
                        .Sum(d => (int?)(d.Quantity - d.ReturnedQuantity)) ?? 0
                })
                .ToList();

            cboDocGia.DataSource = dsDocGia;
            cboDocGia.DisplayMember = "HienThi";
            cboDocGia.ValueMember = "ReaderID";

            if (dsDocGia.Count > 0)
            {
                lblGiaTriDienThoai.Text = string.IsNullOrWhiteSpace(dsDocGia[0].Phone) ? "—" : dsDocGia[0].Phone;
                lblGiaTriDangMuon.Text = $"{dsDocGia[0].DangMuon} cuốn";
            }

            var dsSach = db.Books
                .Where(b => b.AvailableQuantity > 0)
                .OrderBy(b => b.Title)
                .Select(b => new
                {
                    b.BookID,
                    HienThi = $"{b.Title} (còn {b.AvailableQuantity})"
                })
                .ToList();

            cboSach.DataSource = dsSach;
            cboSach.DisplayMember = "HienThi";
            cboSach.ValueMember = "BookID";

            dgvSachChon.AutoGenerateColumns = false;
            lblTrangThai.Text = $"Sẵn sàng · {dsDocGia.Count} độc giả · {dsSach.Count} đầu sách còn kho";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu lập phiếu:\n{ex.Message}", "Lỗi dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
