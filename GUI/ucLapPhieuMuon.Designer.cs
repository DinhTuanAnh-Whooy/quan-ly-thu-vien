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
            DataGridViewCellStyle kieuSoLuong = new DataGridViewCellStyle();
            DataGridViewCellStyle kieuHanTra = new DataGridViewCellStyle();
            DataGridViewCellStyle kieuNutBo = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlPhai = new Panel();
            khungThongTinPhieu = new ThanhPhan.KhungTrang();
            btnLamMoi = new ThanhPhan.NutBam();
            btnLapPhieu = new ThanhPhan.NutBam();
            txtSoCuon = new TextBox();
            lblSoCuon = new Label();
            dtpHanTra = new DateTimePicker();
            lblHanTra = new Label();
            dtpNgayMuon = new DateTimePicker();
            lblNgayMuon = new Label();
            lblTrangThai = new Label();
            pnlTrai = new Panel();
            dgvSachChon = new ThanhPhan.BangDuLieu();
            colMaSach = new DataGridViewTextBoxColumn();
            colTenSach = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colHanTra = new DataGridViewTextBoxColumn();
            colBoChon = new DataGridViewButtonColumn();
            pnlKhungSach = new Panel();
            khungSach = new ThanhPhan.KhungTrang();
            btnThemSach = new ThanhPhan.NutBam();
            numSoLuongMuon = new NumericUpDown();
            lblSoLuongMuon = new Label();
            pnlVienSach = new Panel();
            cboSach = new ComboBox();
            lblSach = new Label();
            pnlKhungDocGia = new Panel();
            khungDocGia = new ThanhPhan.KhungTrang();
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
            pnlVienSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuongMuon).BeginInit();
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
            lblTieuDe.Size = new Size(916, 48);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Lập phiếu mượn";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPhai
            // 
            pnlPhai.Controls.Add(khungThongTinPhieu);
            pnlPhai.Dock = DockStyle.Right;
            pnlPhai.Location = new Point(620, 68);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Padding = new Padding(16, 0, 0, 0);
            pnlPhai.Size = new Size(320, 620);
            pnlPhai.TabIndex = 2;
            // 
            // khungThongTinPhieu
            // 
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
            khungThongTinPhieu.Size = new Size(304, 252);
            khungThongTinPhieu.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Kieu = ThanhPhan.KieuNut.Phu;
            btnLamMoi.Location = new Point(140, 198);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 36);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "Làm mới";
            // 
            // btnLapPhieu
            // 
            btnLapPhieu.Location = new Point(14, 198);
            btnLapPhieu.Name = "btnLapPhieu";
            btnLapPhieu.Size = new Size(116, 36);
            btnLapPhieu.TabIndex = 6;
            btnLapPhieu.Text = "Lập phiếu";
            // 
            // txtSoCuon
            // 
            txtSoCuon.BackColor = Color.WhiteSmoke;
            txtSoCuon.BorderStyle = BorderStyle.FixedSingle;
            txtSoCuon.Location = new Point(14, 153);
            txtSoCuon.Name = "txtSoCuon";
            txtSoCuon.ReadOnly = true;
            txtSoCuon.Size = new Size(276, 26);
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
            lblSoCuon.Size = new Size(134, 17);
            lblSoCuon.TabIndex = 4;
            lblSoCuon.Text = "Tổng số cuốn mượn";
            // 
            // dtpHanTra
            // 
            dtpHanTra.CustomFormat = "dd/MM/yyyy";
            dtpHanTra.Format = DateTimePickerFormat.Custom;
            dtpHanTra.Location = new Point(14, 95);
            dtpHanTra.Name = "dtpHanTra";
            dtpHanTra.Size = new Size(276, 26);
            dtpHanTra.TabIndex = 3;
            // 
            // lblHanTra
            // 
            lblHanTra.AutoSize = true;
            lblHanTra.Font = new Font("Segoe UI", 9.75F);
            lblHanTra.ForeColor = Color.FromArgb(66, 82, 71);
            lblHanTra.Location = new Point(14, 73);
            lblHanTra.Name = "lblHanTra";
            lblHanTra.Size = new Size(116, 17);
            lblHanTra.TabIndex = 2;
            lblHanTra.Text = "Hạn trả (14 ngày)";
            // 
            // dtpNgayMuon
            // 
            dtpNgayMuon.CustomFormat = "dd/MM/yyyy";
            dtpNgayMuon.Format = DateTimePickerFormat.Custom;
            dtpNgayMuon.Location = new Point(14, 37);
            dtpNgayMuon.Name = "dtpNgayMuon";
            dtpNgayMuon.Size = new Size(276, 26);
            dtpNgayMuon.TabIndex = 1;
            // 
            // lblNgayMuon
            // 
            lblNgayMuon.AutoSize = true;
            lblNgayMuon.Font = new Font("Segoe UI", 9.75F);
            lblNgayMuon.ForeColor = Color.FromArgb(66, 82, 71);
            lblNgayMuon.Location = new Point(14, 15);
            lblNgayMuon.Name = "lblNgayMuon";
            lblNgayMuon.Size = new Size(78, 17);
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
            lblTrangThai.Size = new Size(916, 32);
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
            pnlTrai.Size = new Size(596, 620);
            pnlTrai.TabIndex = 1;
            // 
            // dgvSachChon
            // 
            dgvSachChon.Columns.AddRange(new DataGridViewColumn[] { colMaSach, colTenSach, colSoLuong, colHanTra, colBoChon });
            dgvSachChon.Dock = DockStyle.Fill;
            dgvSachChon.Location = new Point(0, 196);
            dgvSachChon.Name = "dgvSachChon";
            dgvSachChon.Size = new Size(596, 424);
            dgvSachChon.TabIndex = 2;
            // 
            // colMaSach
            // 
            colMaSach.DataPropertyName = "BookCode";
            colMaSach.FillWeight = 55F;
            colMaSach.HeaderText = "Mã";
            colMaSach.Name = "colMaSach";
            colMaSach.ReadOnly = true;
            // 
            // colTenSach
            // 
            colTenSach.DataPropertyName = "Title";
            colTenSach.FillWeight = 185F;
            colTenSach.HeaderText = "Sách đã chọn";
            colTenSach.Name = "colTenSach";
            colTenSach.ReadOnly = true;
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "Quantity";
            kieuSoLuong.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoLuong.DefaultCellStyle = kieuSoLuong;
            colSoLuong.FillWeight = 70F;
            colSoLuong.HeaderText = "Số lượng";
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            // 
            // colHanTra
            // 
            colHanTra.DataPropertyName = "DueDate";
            kieuHanTra.Format = "dd/MM/yyyy";
            colHanTra.DefaultCellStyle = kieuHanTra;
            colHanTra.FillWeight = 95F;
            colHanTra.HeaderText = "Hạn trả";
            colHanTra.Name = "colHanTra";
            colHanTra.ReadOnly = true;
            // 
            // colBoChon
            // 
            kieuNutBo.Alignment = DataGridViewContentAlignment.MiddleCenter;
            kieuNutBo.ForeColor = Color.FromArgb(163, 32, 26);
            colBoChon.DefaultCellStyle = kieuNutBo;
            colBoChon.FillWeight = 80F;
            colBoChon.FlatStyle = FlatStyle.Flat;
            colBoChon.HeaderText = "";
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
            pnlKhungSach.Size = new Size(596, 98);
            pnlKhungSach.TabIndex = 1;
            // 
            // khungSach
            // 
            khungSach.Controls.Add(btnThemSach);
            khungSach.Controls.Add(numSoLuongMuon);
            khungSach.Controls.Add(lblSoLuongMuon);
            khungSach.Controls.Add(pnlVienSach);
            khungSach.Controls.Add(lblSach);
            khungSach.Dock = DockStyle.Fill;
            khungSach.Location = new Point(0, 0);
            khungSach.Name = "khungSach";
            khungSach.Size = new Size(596, 84);
            khungSach.TabIndex = 0;
            // 
            // btnThemSach
            // 
            btnThemSach.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThemSach.Kieu = ThanhPhan.KieuNut.Phu;
            btnThemSach.Location = new Point(442, 33);
            btnThemSach.Name = "btnThemSach";
            btnThemSach.Size = new Size(140, 34);
            btnThemSach.TabIndex = 4;
            btnThemSach.Text = "Thêm vào phiếu";
            // 
            // numSoLuongMuon
            // 
            numSoLuongMuon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numSoLuongMuon.BorderStyle = BorderStyle.FixedSingle;
            numSoLuongMuon.Location = new Point(366, 37);
            numSoLuongMuon.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numSoLuongMuon.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuongMuon.Name = "numSoLuongMuon";
            numSoLuongMuon.Size = new Size(66, 26);
            numSoLuongMuon.TabIndex = 3;
            numSoLuongMuon.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSoLuongMuon
            // 
            lblSoLuongMuon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSoLuongMuon.AutoSize = true;
            lblSoLuongMuon.Font = new Font("Segoe UI", 9.75F);
            lblSoLuongMuon.ForeColor = Color.FromArgb(66, 82, 71);
            lblSoLuongMuon.Location = new Point(366, 15);
            lblSoLuongMuon.Name = "lblSoLuongMuon";
            lblSoLuongMuon.Size = new Size(63, 17);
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
            pnlVienSach.Size = new Size(340, 29);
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
            cboSach.Size = new Size(338, 27);
            cboSach.TabIndex = 0;
            // 
            // lblSach
            // 
            lblSach.AutoSize = true;
            lblSach.Font = new Font("Segoe UI", 9.75F);
            lblSach.ForeColor = Color.FromArgb(66, 82, 71);
            lblSach.Location = new Point(14, 15);
            lblSach.Name = "lblSach";
            lblSach.Size = new Size(37, 17);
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
            pnlKhungDocGia.Size = new Size(596, 98);
            pnlKhungDocGia.TabIndex = 0;
            // 
            // khungDocGia
            // 
            khungDocGia.Controls.Add(lblGiaTriDangMuon);
            khungDocGia.Controls.Add(lblDangMuon);
            khungDocGia.Controls.Add(lblGiaTriDienThoai);
            khungDocGia.Controls.Add(lblDienThoai);
            khungDocGia.Controls.Add(pnlVienDocGia);
            khungDocGia.Controls.Add(lblDocGia);
            khungDocGia.Dock = DockStyle.Fill;
            khungDocGia.Location = new Point(0, 0);
            khungDocGia.Name = "khungDocGia";
            khungDocGia.Size = new Size(596, 84);
            khungDocGia.TabIndex = 0;
            // 
            // lblGiaTriDangMuon
            // 
            lblGiaTriDangMuon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblGiaTriDangMuon.AutoSize = true;
            lblGiaTriDangMuon.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblGiaTriDangMuon.Location = new Point(496, 40);
            lblGiaTriDangMuon.Name = "lblGiaTriDangMuon";
            lblGiaTriDangMuon.Size = new Size(58, 19);
            lblGiaTriDangMuon.TabIndex = 5;
            lblGiaTriDangMuon.Text = "0 cuốn";
            // 
            // lblDangMuon
            // 
            lblDangMuon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDangMuon.AutoSize = true;
            lblDangMuon.Font = new Font("Segoe UI", 9.75F);
            lblDangMuon.ForeColor = Color.FromArgb(66, 82, 71);
            lblDangMuon.Location = new Point(496, 15);
            lblDangMuon.Name = "lblDangMuon";
            lblDangMuon.Size = new Size(78, 17);
            lblDangMuon.TabIndex = 4;
            lblDangMuon.Text = "Đang mượn";
            // 
            // lblGiaTriDienThoai
            // 
            lblGiaTriDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblGiaTriDienThoai.AutoSize = true;
            lblGiaTriDienThoai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblGiaTriDienThoai.Location = new Point(372, 40);
            lblGiaTriDienThoai.Name = "lblGiaTriDienThoai";
            lblGiaTriDienThoai.Size = new Size(20, 19);
            lblGiaTriDienThoai.TabIndex = 3;
            lblGiaTriDienThoai.Text = "—";
            // 
            // lblDienThoai
            // 
            lblDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDienThoai.AutoSize = true;
            lblDienThoai.Font = new Font("Segoe UI", 9.75F);
            lblDienThoai.ForeColor = Color.FromArgb(66, 82, 71);
            lblDienThoai.Location = new Point(372, 15);
            lblDienThoai.Name = "lblDienThoai";
            lblDienThoai.Size = new Size(71, 17);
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
            pnlVienDocGia.Size = new Size(344, 29);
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
            cboDocGia.Size = new Size(342, 27);
            cboDocGia.TabIndex = 0;
            // 
            // lblDocGia
            // 
            lblDocGia.AutoSize = true;
            lblDocGia.Font = new Font("Segoe UI", 9.75F);
            lblDocGia.ForeColor = Color.FromArgb(66, 82, 71);
            lblDocGia.Location = new Point(14, 15);
            lblDocGia.Name = "lblDocGia";
            lblDocGia.Size = new Size(54, 17);
            lblDocGia.TabIndex = 0;
            lblDocGia.Text = "Độc giả";
            // 
            // ucLapPhieuMuon
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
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
            Size = new Size(964, 720);
            pnlPhai.ResumeLayout(false);
            khungThongTinPhieu.ResumeLayout(false);
            khungThongTinPhieu.PerformLayout();
            pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSachChon).EndInit();
            pnlKhungSach.ResumeLayout(false);
            khungSach.ResumeLayout(false);
            khungSach.PerformLayout();
            pnlVienSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numSoLuongMuon).EndInit();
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
