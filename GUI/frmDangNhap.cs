namespace QuanLyThuVien.GUI;

/// <summary>
/// Form đăng nhập. Phần kiểm tra tài khoản do Thành viên 2 nối vào.
/// </summary>
public partial class frmDangNhap : Form
{
    public frmDangNhap()
    {
        InitializeComponent();
    }

    private void btnDangNhap_Click(object? sender, EventArgs e)
    {
        // TODO (Thành viên 2): kiểm tra tên đăng nhập / mật khẩu trong CSDL.
        // Hiện chỉ chặn ô trống để chạy thử giao diện.
        if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) || string.IsNullOrWhiteSpace(txtMatKhau.Text))
        {
            lblLoi.Text = "Vui lòng nhập tên đăng nhập và mật khẩu.";
            return;
        }

        DialogResult = DialogResult.OK;
    }

    private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
    {
        txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
    }
}
