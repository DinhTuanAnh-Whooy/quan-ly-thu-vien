using QuanLyThuVien.GUI.ThanhPhan;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Cửa sổ chính: menu bên trái (7 mục chức năng), nội dung bên phải.
/// </summary>
public partial class frmMain : Form
{
    public frmMain()
    {
        InitializeComponent();
        HienThi(btnSach, new ucSach());
    }

    /// <summary>
    /// Tô sáng nút menu được chọn và thay màn hình trong vùng nội dung.
    /// </summary>
    private void HienThi(NutMenu nut, UserControl manHinh)
    {
        foreach (var n in pnlMenu.Controls.OfType<NutMenu>())
            n.DangChon = n == nut;

        var manHinhCu = pnlNoiDung.Controls.Cast<Control>().ToList();
        pnlNoiDung.Controls.Clear();
        manHinhCu.ForEach(c => c.Dispose());

        manHinh.Dock = DockStyle.Fill;
        pnlNoiDung.Controls.Add(manHinh);
    }

    private void btnSach_Click(object? sender, EventArgs e) => HienThi(btnSach, new ucSach());
    private void btnTheLoai_Click(object? sender, EventArgs e) => HienThi(btnTheLoai, new ucTheLoai());
    private void btnDocGia_Click(object? sender, EventArgs e) => HienThi(btnDocGia, new ucDocGia());
    private void btnLapPhieu_Click(object? sender, EventArgs e) => HienThi(btnLapPhieu, new ucLapPhieuMuon());
    private void btnTraSach_Click(object? sender, EventArgs e) => HienThi(btnTraSach, new ucTraSach());
    private void btnDanhSachPhieu_Click(object? sender, EventArgs e) => HienThi(btnDanhSachPhieu, new ucDanhSachPhieu());
    private void btnThongKe_Click(object? sender, EventArgs e) => HienThi(btnThongKe, new ucThongKe());
}
