namespace QuanLyThuVien.GUI
{
    partial class ucSach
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
            DataGridViewCellStyle kieuConTong = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlCongCu = new Panel();
            btnTim = new ThanhPhan.NutBam();
            cboSapXep = new ComboBox();
            cboLocTinhTrang = new ComboBox();
            cboLocTheLoai = new ComboBox();
            txtTuKhoa = new TextBox();
            pnlPhai = new Panel();
            khungNhap = new ThanhPhan.KhungTrang();
            btnLamMoi = new ThanhPhan.NutBam();
            btnXoa = new ThanhPhan.NutBam();
            btnSua = new ThanhPhan.NutBam();
            btnThem = new ThanhPhan.NutBam();
            numSoLuong = new NumericUpDown();
            lblSoLuong = new Label();
            numNamXB = new NumericUpDown();
            lblNamXB = new Label();
            cboTheLoai = new ComboBox();
            lblTheLoai = new Label();
            txtNhaXuatBan = new TextBox();
            lblNhaXuatBan = new Label();
            txtTacGia = new TextBox();
            lblTacGia = new Label();
            txtTenSach = new TextBox();
            lblTenSach = new Label();
            txtMaSach = new TextBox();
            lblMaSach = new Label();
            lblTrangThai = new Label();
            dgvSach = new ThanhPhan.BangDuLieu();
            colMaSach = new DataGridViewTextBoxColumn();
            colTenSach = new DataGridViewTextBoxColumn();
            colTacGia = new DataGridViewTextBoxColumn();
            colTheLoai = new DataGridViewTextBoxColumn();
            colConTong = new DataGridViewTextBoxColumn();
            colTinhTrang = new DataGridViewTextBoxColumn();
            pnlCongCu.SuspendLayout();
            pnlPhai.SuspendLayout();
            khungNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNamXB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSach).BeginInit();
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
            lblTieuDe.Text = "Quản lý sách";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCongCu
            // 
            pnlCongCu.Controls.Add(btnTim);
            pnlCongCu.Controls.Add(cboSapXep);
            pnlCongCu.Controls.Add(cboLocTinhTrang);
            pnlCongCu.Controls.Add(cboLocTheLoai);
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
            btnTim.Location = new Point(724, 5);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(80, 34);
            btnTim.TabIndex = 4;
            btnTim.Text = "Tìm";
            // 
            // cboSapXep
            // 
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.FlatStyle = FlatStyle.Flat;
            cboSapXep.Items.AddRange(new object[] { "Tên A → Z", "Tên Z → A", "Năm XB mới nhất", "Còn nhiều nhất" });
            cboSapXep.Location = new Point(558, 8);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(156, 27);
            cboSapXep.TabIndex = 3;
            // 
            // cboLocTinhTrang
            // 
            cboLocTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTinhTrang.FlatStyle = FlatStyle.Flat;
            cboLocTinhTrang.Items.AddRange(new object[] { "Mọi tình trạng", "Còn sách", "Sắp hết sách", "Hết sách" });
            cboLocTinhTrang.Location = new Point(392, 8);
            cboLocTinhTrang.Name = "cboLocTinhTrang";
            cboLocTinhTrang.Size = new Size(156, 27);
            cboLocTinhTrang.TabIndex = 2;
            // 
            // cboLocTheLoai
            // 
            cboLocTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTheLoai.FlatStyle = FlatStyle.Flat;
            cboLocTheLoai.Items.AddRange(new object[] { "Tất cả thể loại" });
            cboLocTheLoai.Location = new Point(226, 8);
            cboLocTheLoai.Name = "cboLocTheLoai";
            cboLocTheLoai.Size = new Size(156, 27);
            cboLocTheLoai.TabIndex = 1;
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.BorderStyle = BorderStyle.FixedSingle;
            txtTuKhoa.Location = new Point(0, 8);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.PlaceholderText = "Tên sách hoặc tác giả";
            txtTuKhoa.Size = new Size(216, 26);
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
            khungNhap.Controls.Add(numSoLuong);
            khungNhap.Controls.Add(lblSoLuong);
            khungNhap.Controls.Add(numNamXB);
            khungNhap.Controls.Add(lblNamXB);
            khungNhap.Controls.Add(cboTheLoai);
            khungNhap.Controls.Add(lblTheLoai);
            khungNhap.Controls.Add(txtNhaXuatBan);
            khungNhap.Controls.Add(lblNhaXuatBan);
            khungNhap.Controls.Add(txtTacGia);
            khungNhap.Controls.Add(lblTacGia);
            khungNhap.Controls.Add(txtTenSach);
            khungNhap.Controls.Add(lblTenSach);
            khungNhap.Controls.Add(txtMaSach);
            khungNhap.Controls.Add(lblMaSach);
            khungNhap.Dock = DockStyle.Top;
            khungNhap.Location = new Point(16, 0);
            khungNhap.Name = "khungNhap";
            khungNhap.Size = new Size(304, 466);
            khungNhap.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Kieu = ThanhPhan.KieuNut.Phu;
            btnLamMoi.Location = new Point(14, 414);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 34);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới";
            // 
            // btnXoa
            // 
            btnXoa.Kieu = ThanhPhan.KieuNut.Xoa;
            btnXoa.Location = new Point(204, 372);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 34);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            // 
            // btnSua
            // 
            btnSua.Kieu = ThanhPhan.KieuNut.Phu;
            btnSua.Location = new Point(109, 372);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(86, 34);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(14, 372);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(86, 34);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            // 
            // numSoLuong
            // 
            numSoLuong.BorderStyle = BorderStyle.FixedSingle;
            numSoLuong.Location = new Point(156, 327);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(134, 26);
            numSoLuong.TabIndex = 13;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 9.75F);
            lblSoLuong.ForeColor = Color.FromArgb(66, 82, 71);
            lblSoLuong.Location = new Point(156, 305);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(63, 17);
            lblSoLuong.TabIndex = 12;
            lblSoLuong.Text = "Số lượng";
            // 
            // numNamXB
            // 
            numNamXB.BorderStyle = BorderStyle.FixedSingle;
            numNamXB.Location = new Point(14, 327);
            numNamXB.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNamXB.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            numNamXB.Name = "numNamXB";
            numNamXB.Size = new Size(132, 26);
            numNamXB.TabIndex = 11;
            numNamXB.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            // 
            // lblNamXB
            // 
            lblNamXB.AutoSize = true;
            lblNamXB.Font = new Font("Segoe UI", 9.75F);
            lblNamXB.ForeColor = Color.FromArgb(66, 82, 71);
            lblNamXB.Location = new Point(14, 305);
            lblNamXB.Name = "lblNamXB";
            lblNamXB.Size = new Size(92, 17);
            lblNamXB.TabIndex = 10;
            lblNamXB.Text = "Năm xuất bản";
            // 
            // cboTheLoai
            // 
            cboTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTheLoai.FlatStyle = FlatStyle.Flat;
            cboTheLoai.Location = new Point(14, 269);
            cboTheLoai.Name = "cboTheLoai";
            cboTheLoai.Size = new Size(276, 27);
            cboTheLoai.TabIndex = 9;
            // 
            // lblTheLoai
            // 
            lblTheLoai.AutoSize = true;
            lblTheLoai.Font = new Font("Segoe UI", 9.75F);
            lblTheLoai.ForeColor = Color.FromArgb(66, 82, 71);
            lblTheLoai.Location = new Point(14, 247);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Size = new Size(57, 17);
            lblTheLoai.TabIndex = 8;
            lblTheLoai.Text = "Thể loại";
            // 
            // txtNhaXuatBan
            // 
            txtNhaXuatBan.BorderStyle = BorderStyle.FixedSingle;
            txtNhaXuatBan.Location = new Point(14, 211);
            txtNhaXuatBan.Name = "txtNhaXuatBan";
            txtNhaXuatBan.Size = new Size(276, 26);
            txtNhaXuatBan.TabIndex = 7;
            // 
            // lblNhaXuatBan
            // 
            lblNhaXuatBan.AutoSize = true;
            lblNhaXuatBan.Font = new Font("Segoe UI", 9.75F);
            lblNhaXuatBan.ForeColor = Color.FromArgb(66, 82, 71);
            lblNhaXuatBan.Location = new Point(14, 189);
            lblNhaXuatBan.Name = "lblNhaXuatBan";
            lblNhaXuatBan.Size = new Size(90, 17);
            lblNhaXuatBan.TabIndex = 6;
            lblNhaXuatBan.Text = "Nhà xuất bản";
            // 
            // txtTacGia
            // 
            txtTacGia.BorderStyle = BorderStyle.FixedSingle;
            txtTacGia.Location = new Point(14, 153);
            txtTacGia.Name = "txtTacGia";
            txtTacGia.Size = new Size(276, 26);
            txtTacGia.TabIndex = 5;
            // 
            // lblTacGia
            // 
            lblTacGia.AutoSize = true;
            lblTacGia.Font = new Font("Segoe UI", 9.75F);
            lblTacGia.ForeColor = Color.FromArgb(66, 82, 71);
            lblTacGia.Location = new Point(14, 131);
            lblTacGia.Name = "lblTacGia";
            lblTacGia.Size = new Size(51, 17);
            lblTacGia.TabIndex = 4;
            lblTacGia.Text = "Tác giả";
            // 
            // txtTenSach
            // 
            txtTenSach.BorderStyle = BorderStyle.FixedSingle;
            txtTenSach.Location = new Point(14, 95);
            txtTenSach.Name = "txtTenSach";
            txtTenSach.Size = new Size(276, 26);
            txtTenSach.TabIndex = 3;
            // 
            // lblTenSach
            // 
            lblTenSach.AutoSize = true;
            lblTenSach.Font = new Font("Segoe UI", 9.75F);
            lblTenSach.ForeColor = Color.FromArgb(66, 82, 71);
            lblTenSach.Location = new Point(14, 73);
            lblTenSach.Name = "lblTenSach";
            lblTenSach.Size = new Size(62, 17);
            lblTenSach.TabIndex = 2;
            lblTenSach.Text = "Tên sách";
            // 
            // txtMaSach
            // 
            txtMaSach.BackColor = Color.WhiteSmoke;
            txtMaSach.BorderStyle = BorderStyle.FixedSingle;
            txtMaSach.Location = new Point(14, 37);
            txtMaSach.Name = "txtMaSach";
            txtMaSach.PlaceholderText = "Tự động";
            txtMaSach.ReadOnly = true;
            txtMaSach.Size = new Size(276, 26);
            txtMaSach.TabIndex = 1;
            // 
            // lblMaSach
            // 
            lblMaSach.AutoSize = true;
            lblMaSach.Font = new Font("Segoe UI", 9.75F);
            lblMaSach.ForeColor = Color.FromArgb(66, 82, 71);
            lblMaSach.Location = new Point(14, 15);
            lblMaSach.Name = "lblMaSach";
            lblMaSach.Size = new Size(59, 17);
            lblMaSach.TabIndex = 0;
            lblMaSach.Text = "Mã sách";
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
            lblTrangThai.Text = "Đang chọn: (chưa chọn sách) · Tổng 0 bản ghi";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvSach
            // 
            dgvSach.Columns.AddRange(new DataGridViewColumn[] { colMaSach, colTenSach, colTacGia, colTheLoai, colConTong, colTinhTrang });
            dgvSach.Dock = DockStyle.Fill;
            dgvSach.Location = new Point(24, 114);
            dgvSach.Name = "dgvSach";
            dgvSach.Size = new Size(596, 574);
            dgvSach.TabIndex = 2;
            // 
            // colMaSach
            // 
            colMaSach.DataPropertyName = "BookCode";
            colMaSach.FillWeight = 52F;
            colMaSach.HeaderText = "Mã";
            colMaSach.Name = "colMaSach";
            colMaSach.ReadOnly = true;
            // 
            // colTenSach
            // 
            colTenSach.DataPropertyName = "Title";
            colTenSach.FillWeight = 165F;
            colTenSach.HeaderText = "Tên sách";
            colTenSach.Name = "colTenSach";
            colTenSach.ReadOnly = true;
            // 
            // colTacGia
            // 
            colTacGia.DataPropertyName = "Author";
            colTacGia.FillWeight = 125F;
            colTacGia.HeaderText = "Tác giả";
            colTacGia.Name = "colTacGia";
            colTacGia.ReadOnly = true;
            // 
            // colTheLoai
            // 
            colTheLoai.DataPropertyName = "CategoryName";
            colTheLoai.FillWeight = 95F;
            colTheLoai.HeaderText = "Thể loại";
            colTheLoai.Name = "colTheLoai";
            colTheLoai.ReadOnly = true;
            // 
            // colConTong
            // 
            colConTong.DataPropertyName = "ConTong";
            kieuConTong.Alignment = DataGridViewContentAlignment.MiddleRight;
            colConTong.DefaultCellStyle = kieuConTong;
            colConTong.FillWeight = 80F;
            colConTong.HeaderText = "Còn / Tổng";
            colConTong.Name = "colConTong";
            colConTong.ReadOnly = true;
            // 
            // colTinhTrang
            // 
            colTinhTrang.DataPropertyName = "TinhTrang";
            colTinhTrang.FillWeight = 95F;
            colTinhTrang.HeaderText = "Tình trạng";
            colTinhTrang.Name = "colTinhTrang";
            colTinhTrang.ReadOnly = true;
            // 
            // ucSach
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            Controls.Add(dgvSach);
            Controls.Add(pnlPhai);
            Controls.Add(lblTrangThai);
            Controls.Add(pnlCongCu);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            Name = "ucSach";
            Padding = new Padding(24, 20, 24, 0);
            Size = new Size(964, 720);
            pnlCongCu.ResumeLayout(false);
            pnlCongCu.PerformLayout();
            pnlPhai.ResumeLayout(false);
            khungNhap.ResumeLayout(false);
            khungNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNamXB).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSach).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlCongCu;
        private TextBox txtTuKhoa;
        private ComboBox cboLocTheLoai;
        private ComboBox cboLocTinhTrang;
        private ComboBox cboSapXep;
        private ThanhPhan.NutBam btnTim;
        private Panel pnlPhai;
        private ThanhPhan.KhungTrang khungNhap;
        private Label lblMaSach;
        private TextBox txtMaSach;
        private Label lblTenSach;
        private TextBox txtTenSach;
        private Label lblTacGia;
        private TextBox txtTacGia;
        private Label lblNhaXuatBan;
        private TextBox txtNhaXuatBan;
        private Label lblTheLoai;
        private ComboBox cboTheLoai;
        private Label lblNamXB;
        private NumericUpDown numNamXB;
        private Label lblSoLuong;
        private NumericUpDown numSoLuong;
        private ThanhPhan.NutBam btnThem;
        private ThanhPhan.NutBam btnSua;
        private ThanhPhan.NutBam btnXoa;
        private ThanhPhan.NutBam btnLamMoi;
        private Label lblTrangThai;
        private ThanhPhan.BangDuLieu dgvSach;
        private DataGridViewTextBoxColumn colMaSach;
        private DataGridViewTextBoxColumn colTenSach;
        private DataGridViewTextBoxColumn colTacGia;
        private DataGridViewTextBoxColumn colTheLoai;
        private DataGridViewTextBoxColumn colConTong;
        private DataGridViewTextBoxColumn colTinhTrang;
    }
}
