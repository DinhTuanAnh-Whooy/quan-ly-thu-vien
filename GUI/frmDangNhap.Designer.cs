namespace QuanLyThuVien.GUI
{
    partial class frmDangNhap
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
            pnlTrai = new Panel();
            lblMoTa = new Label();
            lblTenUngDung = new Label();
            lblDangNhap = new Label();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            chkHienMatKhau = new CheckBox();
            btnDangNhap = new ThanhPhan.NutBam();
            btnThoat = new ThanhPhan.NutBam();
            lblLoi = new Label();
            pnlTrai.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTrai
            // 
            pnlTrai.BackColor = Color.FromArgb(30, 77, 43);
            pnlTrai.Controls.Add(lblMoTa);
            pnlTrai.Controls.Add(lblTenUngDung);
            pnlTrai.Dock = DockStyle.Left;
            pnlTrai.Location = new Point(0, 0);
            pnlTrai.Name = "pnlTrai";
            pnlTrai.Size = new Size(300, 400);
            pnlTrai.TabIndex = 0;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.ForeColor = Color.FromArgb(212, 230, 216);
            lblMoTa.Location = new Point(36, 196);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(170, 17);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Hệ thống quản lý thư viện";
            // 
            // lblTenUngDung
            // 
            lblTenUngDung.AutoSize = true;
            lblTenUngDung.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTenUngDung.ForeColor = Color.White;
            lblTenUngDung.Location = new Point(30, 150);
            lblTenUngDung.Name = "lblTenUngDung";
            lblTenUngDung.Size = new Size(150, 38);
            lblTenUngDung.TabIndex = 0;
            lblTenUngDung.Text = "Thư viện";
            // 
            // lblDangNhap
            // 
            lblDangNhap.AutoSize = true;
            lblDangNhap.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblDangNhap.Location = new Point(340, 56);
            lblDangNhap.Name = "lblDangNhap";
            lblDangNhap.Size = new Size(126, 25);
            lblDangNhap.TabIndex = 1;
            lblDangNhap.Text = "Đăng nhập";
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Font = new Font("Segoe UI", 9.75F);
            lblTenDangNhap.ForeColor = Color.FromArgb(66, 82, 71);
            lblTenDangNhap.Location = new Point(340, 112);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(91, 15);
            lblTenDangNhap.TabIndex = 2;
            lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.BorderStyle = BorderStyle.FixedSingle;
            txtTenDangNhap.Location = new Point(340, 132);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(330, 25);
            txtTenDangNhap.TabIndex = 3;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI", 9.75F);
            lblMatKhau.ForeColor = Color.FromArgb(66, 82, 71);
            lblMatKhau.Location = new Point(340, 172);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(59, 15);
            lblMatKhau.TabIndex = 4;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // txtMatKhau
            // 
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtMatKhau.Location = new Point(340, 192);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(330, 25);
            txtMatKhau.TabIndex = 5;
            txtMatKhau.UseSystemPasswordChar = true;
            // 
            // chkHienMatKhau
            // 
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.Font = new Font("Segoe UI", 9.75F);
            chkHienMatKhau.ForeColor = Color.FromArgb(66, 82, 71);
            chkHienMatKhau.Location = new Point(340, 226);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Size = new Size(106, 19);
            chkHienMatKhau.TabIndex = 6;
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.UseVisualStyleBackColor = true;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Location = new Point(340, 266);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(160, 36);
            btnDangNhap.TabIndex = 7;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // btnThoat
            // 
            btnThoat.DialogResult = DialogResult.Cancel;
            btnThoat.Kieu = ThanhPhan.KieuNut.Phu;
            btnThoat.Location = new Point(510, 266);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(160, 36);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            // 
            // lblLoi
            // 
            lblLoi.AutoSize = true;
            lblLoi.Font = new Font("Segoe UI", 9F);
            lblLoi.ForeColor = Color.FromArgb(163, 32, 26);
            lblLoi.Location = new Point(340, 316);
            lblLoi.Name = "lblLoi";
            lblLoi.Size = new Size(0, 15);
            lblLoi.TabIndex = 9;
            // 
            // frmDangNhap
            // 
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            CancelButton = btnThoat;
            ClientSize = new Size(720, 400);
            Controls.Add(lblLoi);
            Controls.Add(btnThoat);
            Controls.Add(btnDangNhap);
            Controls.Add(chkHienMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(lblMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblTenDangNhap);
            Controls.Add(lblDangNhap);
            Controls.Add(pnlTrai);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Quản lý thư viện";
            pnlTrai.ResumeLayout(false);
            pnlTrai.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTrai;
        private Label lblTenUngDung;
        private Label lblMoTa;
        private Label lblDangNhap;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private CheckBox chkHienMatKhau;
        private ThanhPhan.NutBam btnDangNhap;
        private ThanhPhan.NutBam btnThoat;
        private Label lblLoi;
    }
}
