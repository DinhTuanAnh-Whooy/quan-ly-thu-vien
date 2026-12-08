namespace QuanLyThuVien.GUI
{
    partial class ucDocGia
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle kieuDangMuon = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlCongCu = new Panel();
            btnTim = new ThanhPhan.NutBam();
            cboLocGioiTinh = new ComboBox();
            txtTuKhoa = new TextBox();
            pnlPhai = new Panel();
            khungNhap = new ThanhPhan.KhungTrang();
            btnLamMoi = new ThanhPhan.NutBam();
            btnXoa = new ThanhPhan.NutBam();
            btnSua = new ThanhPhan.NutBam();
            btnThem = new ThanhPhan.NutBam();
            txtDiaChi = new TextBox();
            lblDiaChi = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtDienThoai = new TextBox();
            lblDienThoai = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblNgaySinh = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            cboGioiTinh = new ComboBox();
            lblGioiTinh = new Label();
            txtMaDocGia = new TextBox();
            lblMaDocGia = new Label();
            lblTrangThai = new Label();
            dgvDocGia = new ThanhPhan.BangDuLieu();
            colMaDocGia = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colGioiTinh = new DataGridViewTextBoxColumn();
            colDienThoai = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colDangMuon = new DataGridViewTextBoxColumn();
            pnlCongCu.SuspendLayout();
            pnlPhai.SuspendLayout();
            khungNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDocGia).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTieuDe.Location = new Point(24, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(916, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Quản lý độc giả";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCongCu
            // 
            pnlCongCu.Controls.Add(btnTim);
            pnlCongCu.Controls.Add(cboLocGioiTinh);
            pnlCongCu.Controls.Add(txtTuKhoa);
            pnlCongCu.Dock = DockStyle.Top;
            pnlCongCu.Location = new Point(24, 66);
            pnlCongCu.Name = "pnlCongCu";
            pnlCongCu.Size = new Size(916, 48);
            pnlCongCu.TabIndex = 1;
            // 
            // btnTim
            // 
            btnTim.Kieu = ThanhPhan.KieuNut.Phu;
            btnTim.Location = new Point(424, 5);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(80, 34);
            btnTim.TabIndex = 2;
            btnTim.Text = "Tìm";
            // 
            // cboLocGioiTinh
            // 
            cboLocGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocGioiTinh.FlatStyle = FlatStyle.Flat;
            cboLocGioiTinh.Items.AddRange(new object[] { "Mọi trạng thái", "Đang hoạt động", "Tạm khóa" });
            cboLocGioiTinh.Location = new Point(268, 8);
            cboLocGioiTinh.Name = "cboLocGioiTinh";
            cboLocGioiTinh.Size = new Size(146, 27);
            cboLocGioiTinh.TabIndex = 1;
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.BorderStyle = BorderStyle.FixedSingle;
            txtTuKhoa.Location = new Point(0, 8);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.PlaceholderText = "Họ tên, mã thẻ hoặc SĐT";
            txtTuKhoa.Size = new Size(258, 26);
            txtTuKhoa.TabIndex = 0;
            // 
            // pnlPhai
            // 
            pnlPhai.Controls.Add(khungNhap);
            pnlPhai.Dock = DockStyle.Right;
            pnlPhai.Location = new Point(620, 114);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Padding = new Padding(16, 0, 0, 0);
            pnlPhai.Size = new Size(320, 574);
            pnlPhai.TabIndex = 3;
            // 
            // khungNhap
            // 
            khungNhap.Controls.Add(btnLamMoi);
            khungNhap.Controls.Add(btnXoa);
            khungNhap.Controls.Add(btnSua);
            khungNhap.Controls.Add(btnThem);
            khungNhap.Controls.Add(txtDiaChi);
            khungNhap.Controls.Add(lblDiaChi);
            khungNhap.Controls.Add(txtEmail);
            khungNhap.Controls.Add(lblEmail);
            khungNhap.Controls.Add(txtDienThoai);
            khungNhap.Controls.Add(lblDienThoai);
            khungNhap.Controls.Add(dtpNgaySinh);
            khungNhap.Controls.Add(lblNgaySinh);
            khungNhap.Controls.Add(txtHoTen);
            khungNhap.Controls.Add(lblHoTen);
            khungNhap.Controls.Add(cboGioiTinh);
            khungNhap.Controls.Add(lblGioiTinh);
            khungNhap.Controls.Add(txtMaDocGia);
            khungNhap.Controls.Add(lblMaDocGia);
            khungNhap.Dock = DockStyle.Top;
            khungNhap.Location = new Point(16, 0);
            khungNhap.Name = "khungNhap";
            khungNhap.Size = new Size(304, 412);
            khungNhap.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Kieu = ThanhPhan.KieuNut.Phu;
            btnLamMoi.Location = new Point(14, 360);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 34);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới";
            // 
            // btnXoa
            // 
            btnXoa.Kieu = ThanhPhan.KieuNut.Xoa;
            btnXoa.Location = new Point(204, 318);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 34);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            // 
            // btnSua
            // 
            btnSua.Kieu = ThanhPhan.KieuNut.Phu;
            btnSua.Location = new Point(109, 318);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(86, 34);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(14, 318);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(86, 34);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            // 
            // txtDiaChi
            // 
            txtDiaChi.BorderStyle = BorderStyle.FixedSingle;
            txtDiaChi.Location = new Point(14, 273);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(276, 26);
            txtDiaChi.TabIndex = 13;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Font = new Font("Segoe UI", 9.75F);
            lblDiaChi.ForeColor = Color.FromArgb(66, 82, 71);
            lblDiaChi.Location = new Point(14, 251);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(49, 17);
            lblDiaChi.TabIndex = 12;
            lblDiaChi.Text = "Địa chỉ";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(14, 213);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(276, 26);
            txtEmail.TabIndex = 11;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.75F);
            lblEmail.ForeColor = Color.FromArgb(66, 82, 71);
            lblEmail.Location = new Point(14, 191);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(40, 17);
            lblEmail.TabIndex = 10;
            lblEmail.Text = "Email";
            // 
            // txtDienThoai
            // 
            txtDienThoai.BorderStyle = BorderStyle.FixedSingle;
            txtDienThoai.Location = new Point(156, 153);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(134, 26);
            txtDienThoai.TabIndex = 9;
            // 
            // lblDienThoai
            // 
            lblDienThoai.AutoSize = true;
            lblDienThoai.Font = new Font("Segoe UI", 9.75F);
            lblDienThoai.ForeColor = Color.FromArgb(66, 82, 71);
            lblDienThoai.Location = new Point(156, 131);
            lblDienThoai.Name = "lblDienThoai";
            lblDienThoai.Size = new Size(71, 17);
            lblDienThoai.TabIndex = 8;
            lblDienThoai.Text = "Điện thoại";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(14, 153);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(132, 26);
            dtpNgaySinh.TabIndex = 7;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9.75F);
            lblNgaySinh.ForeColor = Color.FromArgb(66, 82, 71);
            lblNgaySinh.Location = new Point(14, 131);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(70, 17);
            lblNgaySinh.TabIndex = 6;
            lblNgaySinh.Text = "Ngày sinh";
            // 
            // txtHoTen
            // 
            txtHoTen.BorderStyle = BorderStyle.FixedSingle;
            txtHoTen.Location = new Point(14, 95);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(276, 26);
            txtHoTen.TabIndex = 5;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9.75F);
            lblHoTen.ForeColor = Color.FromArgb(66, 82, 71);
            lblHoTen.Location = new Point(14, 73);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(49, 17);
            lblHoTen.TabIndex = 4;
            lblHoTen.Text = "Họ tên";
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.FlatStyle = FlatStyle.Flat;
            cboGioiTinh.Items.AddRange(new object[] { "Đang hoạt động", "Tạm khóa" });
            cboGioiTinh.Location = new Point(176, 37);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(114, 27);
            cboGioiTinh.TabIndex = 3;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 9.75F);
            lblGioiTinh.ForeColor = Color.FromArgb(66, 82, 71);
            lblGioiTinh.Location = new Point(176, 15);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(60, 17);
            lblGioiTinh.TabIndex = 2;
            lblGioiTinh.Text = "Trạng thái";
            // 
            // txtMaDocGia
            // 
            txtMaDocGia.BorderStyle = BorderStyle.FixedSingle;
            txtMaDocGia.Location = new Point(14, 37);
            txtMaDocGia.Name = "txtMaDocGia";
            txtMaDocGia.PlaceholderText = "VD: DG001";
            txtMaDocGia.Size = new Size(152, 26);
            txtMaDocGia.TabIndex = 1;
            // 
            // lblMaDocGia
            // 
            lblMaDocGia.AutoSize = true;
            lblMaDocGia.Font = new Font("Segoe UI", 9.75F);
            lblMaDocGia.ForeColor = Color.FromArgb(66, 82, 71);
            lblMaDocGia.Location = new Point(14, 15);
            lblMaDocGia.Name = "lblMaDocGia";
            lblMaDocGia.Size = new Size(82, 17);
            lblMaDocGia.TabIndex = 0;
            lblMaDocGia.Text = "Mã thẻ ĐG";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Dock = DockStyle.Bottom;
            lblTrangThai.Font = new Font("Segoe UI", 9.75F);
            lblTrangThai.ForeColor = Color.FromArgb(66, 82, 71);
            lblTrangThai.Location = new Point(24, 688);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(916, 32);
            lblTrangThai.TabIndex = 4;
            lblTrangThai.Text = "Đang chọn: (chưa chọn độc giả) · Tổng 0 bản ghi";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvDocGia
            // 
            dgvDocGia.Columns.AddRange(new DataGridViewColumn[] { colMaDocGia, colHoTen, colGioiTinh, colDienThoai, colEmail, colDangMuon });
            dgvDocGia.Dock = DockStyle.Fill;
            dgvDocGia.Location = new Point(24, 114);
            dgvDocGia.Name = "dgvDocGia";
            dgvDocGia.Size = new Size(596, 574);
            dgvDocGia.TabIndex = 2;
            // 
            // colMaDocGia
            // 
            colMaDocGia.DataPropertyName = "ReaderCode";
            colMaDocGia.FillWeight = 72F;
            colMaDocGia.HeaderText = "Mã thẻ";
            colMaDocGia.Name = "colMaDocGia";
            colMaDocGia.ReadOnly = true;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "FullName";
            colHoTen.FillWeight = 150F;
            colHoTen.HeaderText = "Họ tên";
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colGioiTinh
            // 
            colGioiTinh.DataPropertyName = "ReaderStatus";
            colGioiTinh.FillWeight = 105F;
            colGioiTinh.HeaderText = "Trạng thái";
            colGioiTinh.Name = "colGioiTinh";
            colGioiTinh.ReadOnly = true;
            // 
            // colDienThoai
            // 
            colDienThoai.DataPropertyName = "Phone";
            colDienThoai.FillWeight = 100F;
            colDienThoai.HeaderText = "Điện thoại";
            colDienThoai.Name = "colDienThoai";
            colDienThoai.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "CardExpiryDate";
            colEmail.DefaultCellStyle.Format = "dd/MM/yyyy";
            colEmail.FillWeight = 95F;
            colEmail.HeaderText = "Hạn thẻ";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colDangMuon
            // 
            colDangMuon.DataPropertyName = "DangMuon";
            kieuDangMuon.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDangMuon.DefaultCellStyle = kieuDangMuon;
            colDangMuon.FillWeight = 78F;
            colDangMuon.HeaderText = "Đang mượn";
            colDangMuon.Name = "colDangMuon";
            colDangMuon.ReadOnly = true;
            // 
            // ucDocGia
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            Controls.Add(dgvDocGia);
            Controls.Add(pnlPhai);
            Controls.Add(lblTrangThai);
            Controls.Add(pnlCongCu);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            Name = "ucDocGia";
            Padding = new Padding(24, 20, 24, 0);
            Size = new Size(964, 720);
            pnlCongCu.ResumeLayout(false);
            pnlCongCu.PerformLayout();
            pnlPhai.ResumeLayout(false);
            khungNhap.ResumeLayout(false);
            khungNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDocGia).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlCongCu;
        private TextBox txtTuKhoa;
        private ComboBox cboLocGioiTinh;
        private ThanhPhan.NutBam btnTim;
        private Panel pnlPhai;
        private ThanhPhan.KhungTrang khungNhap;
        private Label lblMaDocGia;
        private TextBox txtMaDocGia;
        private Label lblGioiTinh;
        private ComboBox cboGioiTinh;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblDienThoai;
        private TextBox txtDienThoai;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblDiaChi;
        private TextBox txtDiaChi;
        private ThanhPhan.NutBam btnThem;
        private ThanhPhan.NutBam btnSua;
        private ThanhPhan.NutBam btnXoa;
        private ThanhPhan.NutBam btnLamMoi;
        private Label lblTrangThai;
        private ThanhPhan.BangDuLieu dgvDocGia;
        private DataGridViewTextBoxColumn colMaDocGia;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colGioiTinh;
        private DataGridViewTextBoxColumn colDienThoai;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colDangMuon;
    }
}
