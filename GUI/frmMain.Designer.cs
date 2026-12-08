namespace QuanLyThuVien.GUI
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            btnThongKe = new ThanhPhan.NutMenu();
            btnTimKiem = new ThanhPhan.NutMenu();
            btnDanhSachPhieu = new ThanhPhan.NutMenu();
            btnTraSach = new ThanhPhan.NutMenu();
            btnLapPhieu = new ThanhPhan.NutMenu();
            btnDocGia = new ThanhPhan.NutMenu();
            btnTheLoai = new ThanhPhan.NutMenu();
            btnSach = new ThanhPhan.NutMenu();
            lblThuVien = new Label();
            btnDangXuat = new ThanhPhan.NutMenu();
            pnlNoiDung = new Panel();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(30, 77, 43);
            pnlMenu.Controls.Add(btnThongKe);
            pnlMenu.Controls.Add(btnTimKiem);
            pnlMenu.Controls.Add(btnDanhSachPhieu);
            pnlMenu.Controls.Add(btnTraSach);
            pnlMenu.Controls.Add(btnLapPhieu);
            pnlMenu.Controls.Add(btnDocGia);
            pnlMenu.Controls.Add(btnTheLoai);
            pnlMenu.Controls.Add(btnSach);
            pnlMenu.Controls.Add(lblThuVien);
            pnlMenu.Controls.Add(btnDangXuat);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Padding = new Padding(0, 18, 0, 18);
            pnlMenu.Size = new Size(196, 680);
            pnlMenu.TabIndex = 0;
            // 
            // btnThongKe
            // 
            btnThongKe.Dock = DockStyle.Top;
            btnThongKe.Location = new Point(0, 346);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(196, 40);
            btnThongKe.TabIndex = 8;
            btnThongKe.Text = "Thống kê";
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Dock = DockStyle.Top;
            btnTimKiem.Location = new Point(0, 306);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(196, 40);
            btnTimKiem.TabIndex = 7;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnDanhSachPhieu
            // 
            btnDanhSachPhieu.Dock = DockStyle.Top;
            btnDanhSachPhieu.Location = new Point(0, 266);
            btnDanhSachPhieu.Name = "btnDanhSachPhieu";
            btnDanhSachPhieu.Size = new Size(196, 40);
            btnDanhSachPhieu.TabIndex = 6;
            btnDanhSachPhieu.Text = "Danh sách phiếu";
            btnDanhSachPhieu.Click += btnDanhSachPhieu_Click;
            // 
            // btnTraSach
            // 
            btnTraSach.Dock = DockStyle.Top;
            btnTraSach.Location = new Point(0, 226);
            btnTraSach.Name = "btnTraSach";
            btnTraSach.Size = new Size(196, 40);
            btnTraSach.TabIndex = 5;
            btnTraSach.Text = "Trả sách";
            btnTraSach.Click += btnTraSach_Click;
            // 
            // btnLapPhieu
            // 
            btnLapPhieu.Dock = DockStyle.Top;
            btnLapPhieu.Location = new Point(0, 186);
            btnLapPhieu.Name = "btnLapPhieu";
            btnLapPhieu.Size = new Size(196, 40);
            btnLapPhieu.TabIndex = 4;
            btnLapPhieu.Text = "Lập phiếu mượn";
            btnLapPhieu.Click += btnLapPhieu_Click;
            // 
            // btnDocGia
            // 
            btnDocGia.Dock = DockStyle.Top;
            btnDocGia.Location = new Point(0, 146);
            btnDocGia.Name = "btnDocGia";
            btnDocGia.Size = new Size(196, 40);
            btnDocGia.TabIndex = 3;
            btnDocGia.Text = "Độc giả";
            btnDocGia.Click += btnDocGia_Click;
            // 
            // btnTheLoai
            // 
            btnTheLoai.Dock = DockStyle.Top;
            btnTheLoai.Location = new Point(0, 106);
            btnTheLoai.Name = "btnTheLoai";
            btnTheLoai.Size = new Size(196, 40);
            btnTheLoai.TabIndex = 2;
            btnTheLoai.Text = "Thể loại";
            btnTheLoai.Click += btnTheLoai_Click;
            // 
            // btnSach
            // 
            btnSach.Dock = DockStyle.Top;
            btnSach.Location = new Point(0, 66);
            btnSach.Name = "btnSach";
            btnSach.Size = new Size(196, 40);
            btnSach.TabIndex = 1;
            btnSach.Text = "Sách";
            btnSach.Click += btnSach_Click;
            // 
            // lblThuVien
            // 
            lblThuVien.Dock = DockStyle.Top;
            lblThuVien.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
            lblThuVien.ForeColor = Color.White;
            lblThuVien.Location = new Point(0, 18);
            lblThuVien.Name = "lblThuVien";
            lblThuVien.Padding = new Padding(14, 0, 0, 0);
            lblThuVien.Size = new Size(196, 48);
            lblThuVien.TabIndex = 0;
            lblThuVien.Text = "Thư viện";
            lblThuVien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.Location = new Point(0, 622);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(196, 40);
            btnDangXuat.TabIndex = 9;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // pnlNoiDung
            // 
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Location = new Point(196, 0);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.Size = new Size(904, 680);
            pnlNoiDung.TabIndex = 1;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            ClientSize = new Size(1160, 720);
            Controls.Add(pnlNoiDung);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            MinimumSize = new Size(1060, 680);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thư viện";
            pnlMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblThuVien;
        private ThanhPhan.NutMenu btnSach;
        private ThanhPhan.NutMenu btnTheLoai;
        private ThanhPhan.NutMenu btnDocGia;
        private ThanhPhan.NutMenu btnLapPhieu;
        private ThanhPhan.NutMenu btnTraSach;
        private ThanhPhan.NutMenu btnDanhSachPhieu;
        private ThanhPhan.NutMenu btnTimKiem;
        private ThanhPhan.NutMenu btnThongKe;
        private ThanhPhan.NutMenu btnDangXuat;
        private Panel pnlNoiDung;
    }
}
