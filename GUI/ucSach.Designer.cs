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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlCongCu = new Panel();
            btnTim = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            cboSapXep = new ComboBox();
            cboLocTinhTrang = new ComboBox();
            cboLocTheLoai = new ComboBox();
            txtTuKhoa = new TextBox();
            pnlPhai = new Panel();
            khungNhap = new QuanLyThuVien.GUI.ThanhPhan.KhungTrang();
            btnThem = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            btnLamMoi = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            btnXoa = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            btnSua = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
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
            dgvSach = new QuanLyThuVien.GUI.ThanhPhan.BangDuLieu();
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
            btnTim.BackColor = Color.White;
            btnTim.FlatAppearance.BorderColor = Color.FromArgb(46, 125, 70);
            btnTim.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 245, 238);
            btnTim.FlatStyle = FlatStyle.Flat;
            btnTim.Font = new Font("Segoe UI", 10.25F);
            btnTim.ForeColor = Color.FromArgb(36, 102, 56);
            btnTim.Kieu = ThanhPhan.KieuNut.Phu;
            btnTim.Location = new Point(724, 5);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(80, 34);
            btnTim.TabIndex = 4;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // cboSapXep
            // 
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.FlatStyle = FlatStyle.Flat;
            cboSapXep.Items.AddRange(new object[] { "Tên A → Z", "Tên Z → A", "Năm XB mới nhất", "Còn nhiều nhất" });
            cboSapXep.Location = new Point(558, 8);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(156, 31);
            cboSapXep.TabIndex = 3;
            // 
            // cboLocTinhTrang
            // 
            cboLocTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTinhTrang.FlatStyle = FlatStyle.Flat;
            cboLocTinhTrang.Items.AddRange(new object[] { "Mọi tình trạng", "Còn sách", "Sắp hết sách", "Hết sách" });
            cboLocTinhTrang.Location = new Point(392, 8);
            cboLocTinhTrang.Name = "cboLocTinhTrang";
            cboLocTinhTrang.Size = new Size(156, 31);
            cboLocTinhTrang.TabIndex = 2;
            // 
            // cboLocTheLoai
            // 
            cboLocTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTheLoai.FlatStyle = FlatStyle.Flat;
            cboLocTheLoai.Items.AddRange(new object[] { "Tất cả thể loại" });
            cboLocTheLoai.Location = new Point(226, 8);
            cboLocTheLoai.Name = "cboLocTheLoai";
            cboLocTheLoai.Size = new Size(156, 31);
            cboLocTheLoai.TabIndex = 1;
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.BorderStyle = BorderStyle.FixedSingle;
            txtTuKhoa.Location = new Point(0, 8);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.PlaceholderText = "Tên sách hoặc tác giả";
            txtTuKhoa.Size = new Size(216, 31);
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
            khungNhap.BackColor = Color.White;
            khungNhap.Controls.Add(btnThem);
            khungNhap.Controls.Add(btnLamMoi);
            khungNhap.Controls.Add(btnXoa);
            khungNhap.Controls.Add(btnSua);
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
            khungNhap.Padding = new Padding(14);
            khungNhap.Size = new Size(304, 466);
            khungNhap.TabIndex = 0;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(46, 125, 70);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10.25F);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(14, 372);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(86, 34);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.White;
            btnLamMoi.FlatAppearance.BorderColor = Color.FromArgb(46, 125, 70);
            btnLamMoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 245, 238);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 10.25F);
            btnLamMoi.ForeColor = Color.FromArgb(36, 102, 56);
            btnLamMoi.Kieu = ThanhPhan.KieuNut.Phu;
            btnLamMoi.Location = new Point(14, 414);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 34);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.White;
            btnXoa.FlatAppearance.BorderColor = Color.FromArgb(179, 38, 30);
            btnXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 238, 237);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10.25F);
            btnXoa.ForeColor = Color.FromArgb(163, 32, 26);
            btnXoa.Kieu = ThanhPhan.KieuNut.Xoa;
            btnXoa.Location = new Point(204, 372);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 34);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.White;
            btnSua.FlatAppearance.BorderColor = Color.FromArgb(46, 125, 70);
            btnSua.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 245, 238);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10.25F);
            btnSua.ForeColor = Color.FromArgb(36, 102, 56);
            btnSua.Kieu = ThanhPhan.KieuNut.Phu;
            btnSua.Location = new Point(109, 372);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(86, 34);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // numSoLuong
            // 
            numSoLuong.BorderStyle = BorderStyle.FixedSingle;
            numSoLuong.Location = new Point(156, 327);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(134, 31);
            numSoLuong.TabIndex = 13;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 9.75F);
            lblSoLuong.ForeColor = Color.FromArgb(66, 82, 71);
            lblSoLuong.Location = new Point(156, 305);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(78, 23);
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
            numNamXB.Size = new Size(132, 31);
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
            lblNamXB.Size = new Size(119, 23);
            lblNamXB.TabIndex = 10;
            lblNamXB.Text = "Năm xuất bản";
            // 
            // cboTheLoai
            // 
            cboTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTheLoai.FlatStyle = FlatStyle.Flat;
            cboTheLoai.Location = new Point(14, 269);
            cboTheLoai.Name = "cboTheLoai";
            cboTheLoai.Size = new Size(276, 31);
            cboTheLoai.TabIndex = 9;
            // 
            // lblTheLoai
            // 
            lblTheLoai.AutoSize = true;
            lblTheLoai.Font = new Font("Segoe UI", 9.75F);
            lblTheLoai.ForeColor = Color.FromArgb(66, 82, 71);
            lblTheLoai.Location = new Point(14, 247);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Size = new Size(70, 23);
            lblTheLoai.TabIndex = 8;
            lblTheLoai.Text = "Thể loại";
            // 
            // txtNhaXuatBan
            // 
            txtNhaXuatBan.BorderStyle = BorderStyle.FixedSingle;
            txtNhaXuatBan.Location = new Point(14, 211);
            txtNhaXuatBan.Name = "txtNhaXuatBan";
            txtNhaXuatBan.Size = new Size(276, 31);
            txtNhaXuatBan.TabIndex = 7;
            // 
            // lblNhaXuatBan
            // 
            lblNhaXuatBan.AutoSize = true;
            lblNhaXuatBan.Font = new Font("Segoe UI", 9.75F);
            lblNhaXuatBan.ForeColor = Color.FromArgb(66, 82, 71);
            lblNhaXuatBan.Location = new Point(14, 189);
            lblNhaXuatBan.Name = "lblNhaXuatBan";
            lblNhaXuatBan.Size = new Size(114, 23);
            lblNhaXuatBan.TabIndex = 6;
            lblNhaXuatBan.Text = "Nhà xuất bản";
            // 
            // txtTacGia
            // 
            txtTacGia.BorderStyle = BorderStyle.FixedSingle;
            txtTacGia.Location = new Point(14, 153);
            txtTacGia.Name = "txtTacGia";
            txtTacGia.Size = new Size(276, 31);
            txtTacGia.TabIndex = 5;
            // 
            // lblTacGia
            // 
            lblTacGia.AutoSize = true;
            lblTacGia.Font = new Font("Segoe UI", 9.75F);
            lblTacGia.ForeColor = Color.FromArgb(66, 82, 71);
            lblTacGia.Location = new Point(14, 131);
            lblTacGia.Name = "lblTacGia";
            lblTacGia.Size = new Size(62, 23);
            lblTacGia.TabIndex = 4;
            lblTacGia.Text = "Tác giả";
            // 
            // txtTenSach
            // 
            txtTenSach.BorderStyle = BorderStyle.FixedSingle;
            txtTenSach.Location = new Point(14, 95);
            txtTenSach.Name = "txtTenSach";
            txtTenSach.Size = new Size(276, 31);
            txtTenSach.TabIndex = 3;
            // 
            // lblTenSach
            // 
            lblTenSach.AutoSize = true;
            lblTenSach.Font = new Font("Segoe UI", 9.75F);
            lblTenSach.ForeColor = Color.FromArgb(66, 82, 71);
            lblTenSach.Location = new Point(14, 73);
            lblTenSach.Name = "lblTenSach";
            lblTenSach.Size = new Size(75, 23);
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
            txtMaSach.Size = new Size(276, 31);
            txtMaSach.TabIndex = 1;
            // 
            // lblMaSach
            // 
            lblMaSach.AutoSize = true;
            lblMaSach.Font = new Font("Segoe UI", 9.75F);
            lblMaSach.ForeColor = Color.FromArgb(66, 82, 71);
            lblMaSach.Location = new Point(14, 15);
            lblMaSach.Name = "lblMaSach";
            lblMaSach.Size = new Size(73, 23);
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
            dgvSach.AllowUserToAddRows = false;
            dgvSach.AllowUserToDeleteRows = false;
            dgvSach.AllowUserToResizeRows = false;
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.BackgroundColor = Color.White;
            dgvSach.BorderStyle = BorderStyle.None;
            dgvSach.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSach.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 77, 43);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(30, 77, 43);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSach.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSach.ColumnHeadersHeight = 40;
            dgvSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSach.Columns.AddRange(new DataGridViewColumn[] { colMaSach, colTenSach, colTacGia, colTheLoai, colConTong, colTinhTrang });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.25F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(24, 36, 28);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 238, 225);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(24, 36, 28);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvSach.DefaultCellStyle = dataGridViewCellStyle3;
            dgvSach.Dock = DockStyle.Fill;
            dgvSach.EnableHeadersVisualStyles = false;
            dgvSach.GridColor = Color.FromArgb(226, 231, 227);
            dgvSach.Location = new Point(24, 114);
            dgvSach.MultiSelect = false;
            dgvSach.Name = "dgvSach";
            dgvSach.ReadOnly = true;
            dgvSach.RowHeadersVisible = false;
            dgvSach.RowHeadersWidth = 51;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.Size = new Size(596, 574);
            dgvSach.TabIndex = 2;
            // 
            // colMaSach
            // 
            colMaSach.DataPropertyName = "BookCode";
            colMaSach.FillWeight = 52F;
            colMaSach.HeaderText = "Mã";
            colMaSach.MinimumWidth = 6;
            colMaSach.Name = "colMaSach";
            colMaSach.ReadOnly = true;
            // 
            // colTenSach
            // 
            colTenSach.DataPropertyName = "Title";
            colTenSach.FillWeight = 165F;
            colTenSach.HeaderText = "Tên sách";
            colTenSach.MinimumWidth = 6;
            colTenSach.Name = "colTenSach";
            colTenSach.ReadOnly = true;
            // 
            // colTacGia
            // 
            colTacGia.DataPropertyName = "Author";
            colTacGia.FillWeight = 125F;
            colTacGia.HeaderText = "Tác giả";
            colTacGia.MinimumWidth = 6;
            colTacGia.Name = "colTacGia";
            colTacGia.ReadOnly = true;
            // 
            // colTheLoai
            // 
            colTheLoai.DataPropertyName = "CategoryName";
            colTheLoai.FillWeight = 95F;
            colTheLoai.HeaderText = "Thể loại";
            colTheLoai.MinimumWidth = 6;
            colTheLoai.Name = "colTheLoai";
            colTheLoai.ReadOnly = true;
            // 
            // colConTong
            // 
            colConTong.DataPropertyName = "ConTong";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colConTong.DefaultCellStyle = dataGridViewCellStyle2;
            colConTong.FillWeight = 80F;
            colConTong.HeaderText = "Còn / Tổng";
            colConTong.MinimumWidth = 6;
            colConTong.Name = "colConTong";
            colConTong.ReadOnly = true;
            // 
            // colTinhTrang
            // 
            colTinhTrang.DataPropertyName = "TinhTrang";
            colTinhTrang.FillWeight = 95F;
            colTinhTrang.HeaderText = "Tình trạng";
            colTinhTrang.MinimumWidth = 6;
            colTinhTrang.Name = "colTinhTrang";
            colTinhTrang.ReadOnly = true;
            // 
            // ucSach
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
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
            Load += ucSach_Load;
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
