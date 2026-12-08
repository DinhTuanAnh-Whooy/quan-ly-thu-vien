using QuanLyThuVien.GUI;

namespace QuanLyThuVien
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Đăng nhập -> cửa sổ chính; bấm Đăng xuất thì quay lại đăng nhập.
            while (true)
            {
                using (var dangNhap = new frmDangNhap())
                {
                    if (dangNhap.ShowDialog() != DialogResult.OK)
                        return;
                }

                using var main = new frmMain();
                Application.Run(main);
                if (!main.DangXuat)
                    return;
            }
        }
    }
}
