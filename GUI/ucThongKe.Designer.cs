namespace QuanLyThuVien.GUI
{
    partial class ucThongKe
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
            DataGridViewCellStyle kieuGiaTri = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlCongCu = new Panel();
            btnThongKe = new ThanhPhan.NutBam();
            cboLoaiThongKe = new ComboBox();
            dtpDenNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblTuNgay = new Label();
            btnQuyNay = new ThanhPhan.NutBam();
            btnThangNay = new ThanhPhan.NutBam();
            pnlPhai = new Panel();
            khungBieuDo = new ThanhPhan.KhungTrang();
            pnlBieuDo = new Panel();
            lblBieuDo = new Label();
            lblTrangThai = new Label();
            dgvThongKe = new ThanhPhan.BangDuLieu();
            colHang = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colGiaTri = new DataGridViewTextBoxColumn();
            pnlCongCu.SuspendLayout();
            pnlPhai.SuspendLayout();
            khungBieuDo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).BeginInit();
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
            lblTieuDe.Text = "Thống kê";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCongCu
            // 
            pnlCongCu.Controls.Add(btnThongKe);
            pnlCongCu.Controls.Add(cboLoaiThongKe);
            pnlCongCu.Controls.Add(dtpDenNgay);
            pnlCongCu.Controls.Add(lblDenNgay);
            pnlCongCu.Controls.Add(dtpTuNgay);
            pnlCongCu.Controls.Add(lblTuNgay);
            pnlCongCu.Controls.Add(btnQuyNay);
            pnlCongCu.Controls.Add(btnThangNay);
            pnlCongCu.Dock = DockStyle.Top;
            pnlCongCu.Location = new Point(24, 66);
            pnlCongCu.Name = "pnlCongCu";
            pnlCongCu.Size = new Size(916, 52);
            pnlCongCu.TabIndex = 1;
            // 
            // btnThongKe
            // 
            btnThongKe.Location = new Point(808, 6);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(106, 34);
            btnThongKe.TabIndex = 7;
            btnThongKe.Text = "Thống kê";
            // 
            // cboLoaiThongKe
            // 
            cboLoaiThongKe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiThongKe.FlatStyle = FlatStyle.Flat;
            cboLoaiThongKe.Items.AddRange(new object[] { "Sách mượn nhiều nhất", "Lượt mượn theo thể loại", "Lượt mượn theo tháng", "Phí phạt theo độc giả" });
            cboLoaiThongKe.Location = new Point(588, 9);
            cboLoaiThongKe.Name = "cboLoaiThongKe";
            cboLoaiThongKe.Size = new Size(210, 27);
            cboLoaiThongKe.TabIndex = 6;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(464, 9);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(114, 26);
            dtpDenNgay.TabIndex = 5;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new Font("Segoe UI", 9.75F);
            lblDenNgay.ForeColor = Color.FromArgb(66, 82, 71);
            lblDenNgay.Location = new Point(394, 13);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(66, 17);
            lblDenNgay.TabIndex = 4;
            lblDenNgay.Text = "Đến ngày";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(270, 9);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(114, 26);
            dtpTuNgay.TabIndex = 3;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new Font("Segoe UI", 9.75F);
            lblTuNgay.ForeColor = Color.FromArgb(66, 82, 71);
            lblTuNgay.Location = new Point(208, 13);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(58, 17);
            lblTuNgay.TabIndex = 2;
            lblTuNgay.Text = "Từ ngày";
            // 
            // btnQuyNay
            // 
            btnQuyNay.Kieu = ThanhPhan.KieuNut.Phu;
            btnQuyNay.Location = new Point(108, 6);
            btnQuyNay.Name = "btnQuyNay";
            btnQuyNay.Size = new Size(88, 34);
            btnQuyNay.TabIndex = 1;
            btnQuyNay.Text = "Quý này";
            // 
            // btnThangNay
            // 
            btnThangNay.Kieu = ThanhPhan.KieuNut.Phu;
            btnThangNay.Location = new Point(0, 6);
            btnThangNay.Name = "btnThangNay";
            btnThangNay.Size = new Size(100, 34);
            btnThangNay.TabIndex = 0;
            btnThangNay.Text = "Tháng này";
            // 
            // pnlPhai
            // 
            pnlPhai.Controls.Add(khungBieuDo);
            pnlPhai.Dock = DockStyle.Right;
            pnlPhai.Location = new Point(512, 118);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Padding = new Padding(16, 0, 0, 0);
            pnlPhai.Size = new Size(428, 570);
            pnlPhai.TabIndex = 3;
            // 
            // khungBieuDo
            // 
            khungBieuDo.Controls.Add(pnlBieuDo);
            khungBieuDo.Controls.Add(lblBieuDo);
            khungBieuDo.Dock = DockStyle.Fill;
            khungBieuDo.Location = new Point(16, 0);
            khungBieuDo.Name = "khungBieuDo";
            khungBieuDo.Size = new Size(412, 570);
            khungBieuDo.TabIndex = 0;
            // 
            // pnlBieuDo
            // 
            pnlBieuDo.BackColor = Color.White;
            pnlBieuDo.Dock = DockStyle.Fill;
            pnlBieuDo.Location = new Point(14, 46);
            pnlBieuDo.Name = "pnlBieuDo";
            pnlBieuDo.Size = new Size(384, 510);
            pnlBieuDo.TabIndex = 1;
            // 
            // lblBieuDo
            // 
            lblBieuDo.Dock = DockStyle.Top;
            lblBieuDo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBieuDo.Location = new Point(14, 14);
            lblBieuDo.Name = "lblBieuDo";
            lblBieuDo.Size = new Size(384, 32);
            lblBieuDo.TabIndex = 0;
            lblBieuDo.Text = "Lượt mượn theo sách";
            lblBieuDo.TextAlign = ContentAlignment.TopLeft;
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
            lblTrangThai.Text = "Tổng 0 lượt mượn · Phí phạt đã thu 0 đ";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvThongKe
            // 
            dgvThongKe.Columns.AddRange(new DataGridViewColumn[] { colHang, colTen, colGiaTri });
            dgvThongKe.Dock = DockStyle.Fill;
            dgvThongKe.Location = new Point(24, 118);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.Size = new Size(488, 570);
            dgvThongKe.TabIndex = 2;
            // 
            // colHang
            // 
            colHang.DataPropertyName = "Hang";
            colHang.FillWeight = 48F;
            colHang.HeaderText = "Hạng";
            colHang.Name = "colHang";
            colHang.ReadOnly = true;
            // 
            // colTen
            // 
            colTen.DataPropertyName = "Ten";
            colTen.FillWeight = 200F;
            colTen.HeaderText = "Tên sách";
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colGiaTri
            // 
            colGiaTri.DataPropertyName = "GiaTri";
            kieuGiaTri.Alignment = DataGridViewContentAlignment.MiddleRight;
            colGiaTri.DefaultCellStyle = kieuGiaTri;
            colGiaTri.FillWeight = 85F;
            colGiaTri.HeaderText = "Lượt mượn";
            colGiaTri.Name = "colGiaTri";
            colGiaTri.ReadOnly = true;
            // 
            // ucThongKe
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            Controls.Add(dgvThongKe);
            Controls.Add(pnlPhai);
            Controls.Add(lblTrangThai);
            Controls.Add(pnlCongCu);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            Name = "ucThongKe";
            Padding = new Padding(24, 20, 24, 0);
            Size = new Size(964, 720);
            pnlCongCu.ResumeLayout(false);
            pnlCongCu.PerformLayout();
            pnlPhai.ResumeLayout(false);
            khungBieuDo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlCongCu;
        private ThanhPhan.NutBam btnThangNay;
        private ThanhPhan.NutBam btnQuyNay;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpDenNgay;
        private ComboBox cboLoaiThongKe;
        private ThanhPhan.NutBam btnThongKe;
        private Panel pnlPhai;
        private ThanhPhan.KhungTrang khungBieuDo;
        private Label lblBieuDo;
        private Panel pnlBieuDo;
        private Label lblTrangThai;
        private ThanhPhan.BangDuLieu dgvThongKe;
        private DataGridViewTextBoxColumn colHang;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colGiaTri;
    }
}
