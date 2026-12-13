namespace QuanLyThuVien.GUI
{
    partial class ucLapPhieuMuon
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlPhai = new Panel();
            khungThongTinPhieu = new QuanLyThuVien.GUI.ThanhPhan.KhungTrang();
            btnLamMoi = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            btnLapPhieu = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            txtSoCuon = new TextBox();
            lblSoCuon = new Label();
            dtpHanTra = new DateTimePicker();
            lblHanTra = new Label();
            dtpNgayMuon = new DateTimePicker();
            lblNgayMuon = new Label();
            lblTrangThai = new Label();
            pnlTrai = new Panel();
            dgvSachChon = new QuanLyThuVien.GUI.ThanhPhan.BangDuLieu();
            colMaSach = new DataGridViewTextBoxColumn();
            colTenSach = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colHanTra = new DataGridViewTextBoxColumn();
            colBoChon = new DataGridViewButtonColumn();
            pnlKhungSach = new Panel();
            khungSach = new QuanLyThuVien.GUI.ThanhPhan.KhungTrang();
            btnThemSach = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            numSoLuongMuon = new NumericUpDown();
            lblSoLuongMuon = new Label();
            pnlVienSach = new Panel();
            cboSach = new ComboBox();
            lblSach = new Label();
            pnlKhungDocGia = new Panel();
            khungDocGia = new QuanLyThuVien.GUI.ThanhPhan.KhungTrang();
            lblGiaTriDangMuon = new Label();
            lblDangMuon = new Label();
            lblGiaTriDienThoai = new Label();
            lblDienThoai = new Label();
            pnlVienDocGia = new Panel();
            cboDocGia = new ComboBox();
            lblDocGia = new Label();
            pnlPhai.SuspendLayout();
            khungThongTinPhieu.SuspendLayout();
            pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSachChon).BeginInit();
            pnlKhungSach.SuspendLayout();
            khungSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuongMuon).BeginInit();
            pnlVienSach.SuspendLayout();
            pnlKhungDocGia.SuspendLayout();
            khungDocGia.SuspendLayout();
            pnlVienDocGia.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTieuDe.Location = new Point(24, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(987, 48);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Lập phiếu mượn";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPhai
            // 
            pnlPhai.Controls.Add(khungThongTinPhieu);
            pnlPhai.Dock = DockStyle.Right;
            pnlPhai.Location = new Point(691, 68);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Padding = new Padding(16, 0, 0, 0);
            pnlPhai.Size = new Size(320, 620);
            pnlPhai.TabIndex = 2;
            // 
            // khungThongTinPhieu
            // 
            khungThongTinPhieu.BackColor = Color.White;
            khungThongTinPhieu.Controls.Add(btnLamMoi);
            khungThongTinPhieu.Controls.Add(btnLapPhieu);
            khungThongTinPhieu.Controls.Add(txtSoCuon);
            khungThongTinPhieu.Controls.Add(lblSoCuon);
            khungThongTinPhieu.Controls.Add(dtpHanTra);
            khungThongTinPhieu.Controls.Add(lblHanTra);
            khungThongTinPhieu.Controls.Add(dtpNgayMuon);
            khungThongTinPhieu.Controls.Add(lblNgayMuon);
            khungThongTinPhieu.Dock = DockStyle.Top;
            khungThongTinPhieu.Location = new Point(16, 0);
            khungThongTinPhieu.Name = "khungThongTinPhieu";
            khungThongTinPhieu.Padding = new Padding(14);
            khungThongTinPhieu.Size = new Size(304, 252);
            khungThongTinPhieu.TabIndex = 0;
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
            btnLamMoi.Location = new Point(140, 198);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 36);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnLapPhieu
            // 
            btnLapPhieu.BackColor = Color.FromArgb(46, 125, 70);
            btnLapPhieu.FlatStyle = FlatStyle.Flat;
            btnLapPhieu.Font = new Font("Segoe UI", 10.25F);
            btnLapPhieu.ForeColor = Color.White;
            btnLapPhieu.Location = new Point(14, 198);
            btnLapPhieu.Name = "btnLapPhieu";
            btnLapPhieu.Size = new Size(116, 36);
            btnLapPhieu.TabIndex = 6;
            btnLapPhieu.Text = "Lập phiếu";
            btnLapPhieu.UseVisualStyleBackColor = false;
            // 
            // txtSoCuon
            // 
            txtSoCuon.BackColor = Color.WhiteSmoke;
            txtSoCuon.BorderStyle = BorderStyle.FixedSingle;
            txtSoCuon.Location = new Point(14, 153);
            txtSoCuon.Name = "txtSoCuon";
            txtSoCuon.ReadOnly = true;
            txtSoCuon.Size = new Size(276, 31);
            txtSoCuon.TabIndex = 5;
            txtSoCuon.Text = "0";
            // 
            // lblSoCuon
            // 
            lblSoCuon.AutoSize = true;
            lblSoCuon.Font = new Font("Segoe UI", 9.75F);
            lblSoCuon.ForeColor = Color.FromArgb(66, 82, 71);
            lblSoCuon.Location = new Point(14, 131);
            lblSoCuon.Name = "lblSoCuon";
            lblSoCuon.Size = new Size(164, 23);
            lblSoCuon.TabIndex = 4;
            lblSoCuon.Text = "Tổng số cuốn mượn";
            // 
            // dtpHanTra
            // 
            dtpHanTra.CustomFormat = "dd/MM/yyyy";
            dtpHanTra.Format = DateTimePickerFormat.Custom;
            dtpHanTra.Location = new Point(14, 95);
            dtpHanTra.Name = "dtpHanTra";
            dtpHanTra.Size = new Size(276, 31);
            dtpHanTra.TabIndex = 3;
            // 
            // lblHanTra
            // 
            lblHanTra.AutoSize = true;
            lblHanTra.Font = new Font("Segoe UI", 9.75F);
            lblHanTra.ForeColor = Color.FromArgb(66, 82, 71);
            lblHanTra.Location = new Point(14, 73);
            lblHanTra.Name = "lblHanTra";
            lblHanTra.Size = new Size(142, 23);
            lblHanTra.TabIndex = 2;
            lblHanTra.Text = "Hạn trả (14 ngày)";
            // 
            // dtpNgayMuon
            // 
            dtpNgayMuon.CustomFormat = "dd/MM/yyyy";
            dtpNgayMuon.Format = DateTimePickerFormat.Custom;
            dtpNgayMuon.Location = new Point(14, 37);
            dtpNgayMuon.Name = "dtpNgayMuon";
            dtpNgayMuon.Size = new Size(276, 31);
            dtpNgayMuon.TabIndex = 1;
            // 
            // lblNgayMuon
            // 
            lblNgayMuon.AutoSize = true;
            lblNgayMuon.Font = new Font("Segoe UI", 9.75F);
            lblNgayMuon.ForeColor = Color.FromArgb(66, 82, 71);
            lblNgayMuon.Location = new Point(14, 15);
            lblNgayMuon.Name = "lblNgayMuon";
            lblNgayMuon.Size = new Size(100, 23);
            lblNgayMuon.TabIndex = 0;
            lblNgayMuon.Text = "Ngày mượn";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Dock = DockStyle.Bottom;
            lblTrangThai.Font = new Font("Segoe UI", 9.75F);
            lblTrangThai.ForeColor = Color.FromArgb(66, 82, 71);
            lblTrangThai.Location = new Point(24, 688);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(987, 32);
            lblTrangThai.TabIndex = 3;
            lblTrangThai.Text = "Phiếu mới · 0 cuốn đã chọn";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTrai
            // 
            pnlTrai.Controls.Add(dgvSachChon);
            pnlTrai.Controls.Add(pnlKhungSach);
            pnlTrai.Controls.Add(pnlKhungDocGia);
            pnlTrai.Dock = DockStyle.Fill;
            pnlTrai.Location = new Point(24, 68);
            pnlTrai.Name = "pnlTrai";
            pnlTrai.Size = new Size(667, 620);
            pnlTrai.TabIndex = 1;
            // 
            // dgvSachChon
            // 
            dgvSachChon.AllowUserToAddRows = false;
            dgvSachChon.AllowUserToDeleteRows = false;
            dgvSachChon.AllowUserToResizeRows = false;
            dgvSachChon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSachChon.BackgroundColor = Color.White;
            dgvSachChon.BorderStyle = BorderStyle.None;
            dgvSachChon.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSachChon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 77, 43);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.5F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(30, 77, 43);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSachChon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSachChon.ColumnHeadersHeight = 40;
            dgvSachChon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSachChon.Columns.AddRange(new DataGridViewColumn[] { colMaSach, colTenSach, colSoLuong, colHanTra, colBoChon });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10.5F);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(24, 36, 28);
            dataGridViewCellStyle5.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(220, 238, 225);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(24, 36, 28);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvSachChon.DefaultCellStyle = dataGridViewCellStyle5;
            dgvSachChon.Dock = DockStyle.Fill;
            dgvSachChon.EnableHeadersVisualStyles = false;
            dgvSachChon.GridColor = Color.FromArgb(226, 231, 227);
            dgvSachChon.Location = new Point(0, 196);
            dgvSachChon.MultiSelect = false;
            dgvSachChon.Name = "dgvSachChon";
            dgvSachChon.ReadOnly = true;
            dgvSachChon.RowHeadersVisible = false;
            dgvSachChon.RowHeadersWidth = 51;
            dgvSachChon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSachChon.Size = new Size(667, 424);
            dgvSachChon.TabIndex = 2;
            // 
            // colMaSach
            // 
            colMaSach.DataPropertyName = "BookCode";
            colMaSach.FillWeight = 55F;
            colMaSach.HeaderText = "Mã";
            colMaSach.MinimumWidth = 6;
            colMaSach.Name = "colMaSach";
            colMaSach.ReadOnly = true;
            // 
            // colTenSach
            // 
            colTenSach.DataPropertyName = "Title";
            colTenSach.FillWeight = 185F;
            colTenSach.HeaderText = "Sách đã chọn";
            colTenSach.MinimumWidth = 6;
            colTenSach.Name = "colTenSach";
            colTenSach.ReadOnly = true;
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "Quantity";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoLuong.DefaultCellStyle = dataGridViewCellStyle2;
            colSoLuong.FillWeight = 70F;
            colSoLuong.HeaderText = "Số lượng";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            // 
            // colHanTra
            // 
            colHanTra.DataPropertyName = "DueDate";
            dataGridViewCellStyle3.Format = "dd/MM/yyyy";
            colHanTra.DefaultCellStyle = dataGridViewCellStyle3;
            colHanTra.FillWeight = 95F;
            colHanTra.HeaderText = "Hạn trả";
            colHanTra.MinimumWidth = 6;
            colHanTra.Name = "colHanTra";
            colHanTra.ReadOnly = true;
            // 
            // colBoChon
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(163, 32, 26);
            colBoChon.DefaultCellStyle = dataGridViewCellStyle4;
            colBoChon.FillWeight = 80F;
            colBoChon.FlatStyle = FlatStyle.Flat;
            colBoChon.HeaderText = "";
            colBoChon.MinimumWidth = 6;
            colBoChon.Name = "colBoChon";
            colBoChon.ReadOnly = true;
            colBoChon.Text = "Bỏ chọn";
            colBoChon.UseColumnTextForButtonValue = true;
            // 
            // pnlKhungSach
            // 
            pnlKhungSach.Controls.Add(khungSach);
            pnlKhungSach.Dock = DockStyle.Top;
            pnlKhungSach.Location = new Point(0, 98);
            pnlKhungSach.Name = "pnlKhungSach";
            pnlKhungSach.Padding = new Padding(0, 0, 0, 14);
            pnlKhungSach.Size = new Size(667, 98);
            pnlKhungSach.TabIndex = 1;
            // 
            // khungSach
            // 
            khungSach.BackColor = Color.White;
            khungSach.Controls.Add(btnThemSach);
            khungSach.Controls.Add(numSoLuongMuon);
            khungSach.Controls.Add(lblSoLuongMuon);
            khungSach.Controls.Add(pnlVienSach);
            khungSach.Controls.Add(lblSach);
            khungSach.Dock = DockStyle.Fill;
            khungSach.Location = new Point(0, 0);
            khungSach.Name = "khungSach";
            khungSach.Padding = new Padding(14);
            khungSach.Size = new Size(667, 84);
            khungSach.TabIndex = 0;
            // 
            // btnThemSach
            // 
            btnThemSach.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThemSach.BackColor = Color.White;
            btnThemSach.FlatAppearance.BorderColor = Color.FromArgb(46, 125, 70);
            btnThemSach.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 245, 238);
            btnThemSach.FlatStyle = FlatStyle.Flat;
            btnThemSach.Font = new Font("Segoe UI", 10.25F);
            btnThemSach.ForeColor = Color.FromArgb(36, 102, 56);
            btnThemSach.Kieu = ThanhPhan.KieuNut.Phu;
            btnThemSach.Location = new Point(513, 33);
            btnThemSach.Name = "btnThemSach";
            btnThemSach.Size = new Size(140, 34);
            btnThemSach.TabIndex = 4;
            btnThemSach.Text = "Thêm vào phiếu";
            btnThemSach.UseVisualStyleBackColor = false;
            // 
            // numSoLuongMuon
            // 
            numSoLuongMuon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numSoLuongMuon.BorderStyle = BorderStyle.FixedSingle;
            numSoLuongMuon.Location = new Point(437, 37);
            numSoLuongMuon.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numSoLuongMuon.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuongMuon.Name = "numSoLuongMuon";
            numSoLuongMuon.Size = new Size(66, 31);
            numSoLuongMuon.TabIndex = 3;
            numSoLuongMuon.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSoLuongMuon
            // 
            lblSoLuongMuon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSoLuongMuon.AutoSize = true;
            lblSoLuongMuon.Font = new Font("Segoe UI", 9.75F);
            lblSoLuongMuon.ForeColor = Color.FromArgb(66, 82, 71);
            lblSoLuongMuon.Location = new Point(437, 15);
            lblSoLuongMuon.Name = "lblSoLuongMuon";
            lblSoLuongMuon.Size = new Size(78, 23);
            lblSoLuongMuon.TabIndex = 2;
            lblSoLuongMuon.Text = "Số lượng";
            // 
            // pnlVienSach
            // 
            pnlVienSach.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlVienSach.BackColor = Color.FromArgb(148, 168, 154);
            pnlVienSach.Controls.Add(cboSach);
            pnlVienSach.Location = new Point(14, 36);
            pnlVienSach.Name = "pnlVienSach";
            pnlVienSach.Padding = new Padding(1);
            pnlVienSach.Size = new Size(411, 29);
            pnlVienSach.TabIndex = 1;
            // 
            // cboSach
            // 
            cboSach.BackColor = Color.White;
            cboSach.Dock = DockStyle.Fill;
            cboSach.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSach.FlatStyle = FlatStyle.Flat;
            cboSach.Location = new Point(1, 1);
            cboSach.Name = "cboSach";
            cboSach.Size = new Size(409, 31);
            cboSach.TabIndex = 0;
            // 
            // lblSach
            // 
            lblSach.AutoSize = true;
            lblSach.Font = new Font("Segoe UI", 9.75F);
            lblSach.ForeColor = Color.FromArgb(66, 82, 71);
            lblSach.Location = new Point(14, 15);
            lblSach.Name = "lblSach";
            lblSach.Size = new Size(46, 23);
            lblSach.TabIndex = 0;
            lblSach.Text = "Sách";
            // 
            // pnlKhungDocGia
            // 
            pnlKhungDocGia.Controls.Add(khungDocGia);
            pnlKhungDocGia.Dock = DockStyle.Top;
            pnlKhungDocGia.Location = new Point(0, 0);
            pnlKhungDocGia.Name = "pnlKhungDocGia";
            pnlKhungDocGia.Padding = new Padding(0, 0, 0, 14);
            pnlKhungDocGia.Size = new Size(667, 98);
            pnlKhungDocGia.TabIndex = 0;
            // 
            // khungDocGia
            // 
            khungDocGia.BackColor = Color.White;
            khungDocGia.Controls.Add(lblGiaTriDangMuon);
            khungDocGia.Controls.Add(lblDangMuon);
            khungDocGia.Controls.Add(lblGiaTriDienThoai);
            khungDocGia.Controls.Add(lblDienThoai);
            khungDocGia.Controls.Add(pnlVienDocGia);
            khungDocGia.Controls.Add(lblDocGia);
            khungDocGia.Dock = DockStyle.Fill;
            khungDocGia.Location = new Point(0, 0);
            khungDocGia.Name = "khungDocGia";
            khungDocGia.Padding = new Padding(14);
            khungDocGia.Size = new Size(667, 84);
            khungDocGia.TabIndex = 0;
            // 
            // lblGiaTriDangMuon
            // 
            lblGiaTriDangMuon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblGiaTriDangMuon.AutoSize = true;
            lblGiaTriDangMuon.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblGiaTriDangMuon.Location = new Point(567, 40);
            lblGiaTriDangMuon.Name = "lblGiaTriDangMuon";
            lblGiaTriDangMuon.Size = new Size(69, 25);
            lblGiaTriDangMuon.TabIndex = 5;
            lblGiaTriDangMuon.Text = "0 cuốn";
            // 
            // lblDangMuon
            // 
            lblDangMuon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDangMuon.AutoSize = true;
            lblDangMuon.Font = new Font("Segoe UI", 9.75F);
            lblDangMuon.ForeColor = Color.FromArgb(66, 82, 71);
            lblDangMuon.Location = new Point(552, 14);
            lblDangMuon.Name = "lblDangMuon";
            lblDangMuon.Size = new Size(101, 23);
            lblDangMuon.TabIndex = 4;
            lblDangMuon.Text = "Đang mượn";
            // 
            // lblGiaTriDienThoai
            // 
            lblGiaTriDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblGiaTriDienThoai.AutoSize = true;
            lblGiaTriDienThoai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblGiaTriDienThoai.Location = new Point(443, 40);
            lblGiaTriDienThoai.Name = "lblGiaTriDienThoai";
            lblGiaTriDienThoai.Size = new Size(30, 25);
            lblGiaTriDienThoai.TabIndex = 3;
            lblGiaTriDienThoai.Text = "—";
            // 
            // lblDienThoai
            // 
            lblDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDienThoai.AutoSize = true;
            lblDienThoai.Font = new Font("Segoe UI", 9.75F);
            lblDienThoai.ForeColor = Color.FromArgb(66, 82, 71);
            lblDienThoai.Location = new Point(435, 14);
            lblDienThoai.Name = "lblDienThoai";
            lblDienThoai.Size = new Size(89, 23);
            lblDienThoai.TabIndex = 2;
            lblDienThoai.Text = "Điện thoại";
            // 
            // pnlVienDocGia
            // 
            pnlVienDocGia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlVienDocGia.BackColor = Color.FromArgb(148, 168, 154);
            pnlVienDocGia.Controls.Add(cboDocGia);
            pnlVienDocGia.Location = new Point(14, 36);
            pnlVienDocGia.Name = "pnlVienDocGia";
            pnlVienDocGia.Padding = new Padding(1);
            pnlVienDocGia.Size = new Size(415, 29);
            pnlVienDocGia.TabIndex = 1;
            // 
            // cboDocGia
            // 
            cboDocGia.BackColor = Color.White;
            cboDocGia.Dock = DockStyle.Fill;
            cboDocGia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDocGia.FlatStyle = FlatStyle.Flat;
            cboDocGia.Location = new Point(1, 1);
            cboDocGia.Name = "cboDocGia";
            cboDocGia.Size = new Size(413, 31);
            cboDocGia.TabIndex = 0;
            // 
            // lblDocGia
            // 
            lblDocGia.AutoSize = true;
            lblDocGia.Font = new Font("Segoe UI", 9.75F);
            lblDocGia.ForeColor = Color.FromArgb(66, 82, 71);
            lblDocGia.Location = new Point(14, 15);
            lblDocGia.Name = "lblDocGia";
            lblDocGia.Size = new Size(68, 23);
            lblDocGia.TabIndex = 0;
            lblDocGia.Text = "Độc giả";
            // 
            // ucLapPhieuMuon
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            Controls.Add(pnlTrai);
            Controls.Add(pnlPhai);
            Controls.Add(lblTrangThai);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            Name = "ucLapPhieuMuon";
            Padding = new Padding(24, 20, 24, 0);
            Size = new Size(1035, 720);
            pnlPhai.ResumeLayout(false);
            khungThongTinPhieu.ResumeLayout(false);
            khungThongTinPhieu.PerformLayout();
            pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSachChon).EndInit();
            pnlKhungSach.ResumeLayout(false);
            khungSach.ResumeLayout(false);
            khungSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuongMuon).EndInit();
            pnlVienSach.ResumeLayout(false);
            pnlKhungDocGia.ResumeLayout(false);
            khungDocGia.ResumeLayout(false);
            khungDocGia.PerformLayout();
            pnlVienDocGia.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlPhai;
        private ThanhPhan.KhungTrang khungThongTinPhieu;
        private Label lblNgayMuon;
        private DateTimePicker dtpNgayMuon;
        private Label lblHanTra;
        private DateTimePicker dtpHanTra;
        private Label lblSoCuon;
        private TextBox txtSoCuon;
        private ThanhPhan.NutBam btnLapPhieu;
        private ThanhPhan.NutBam btnLamMoi;
        private Label lblTrangThai;
        private Panel pnlTrai;
        private Panel pnlKhungDocGia;
        private ThanhPhan.KhungTrang khungDocGia;
        private Label lblDocGia;
        private Panel pnlVienDocGia;
        private ComboBox cboDocGia;
        private Label lblDienThoai;
        private Label lblGiaTriDienThoai;
        private Label lblDangMuon;
        private Label lblGiaTriDangMuon;
        private Panel pnlKhungSach;
        private ThanhPhan.KhungTrang khungSach;
        private Label lblSach;
        private Panel pnlVienSach;
        private ComboBox cboSach;
        private Label lblSoLuongMuon;
        private NumericUpDown numSoLuongMuon;
        private ThanhPhan.NutBam btnThemSach;
        private ThanhPhan.BangDuLieu dgvSachChon;
        private DataGridViewTextBoxColumn colMaSach;
        private DataGridViewTextBoxColumn colTenSach;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colHanTra;
        private DataGridViewButtonColumn colBoChon;
    }
}
