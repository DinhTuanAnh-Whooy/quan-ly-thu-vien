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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlCongCu = new Panel();
            btnThongKe = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            cboLoaiThongKe = new ComboBox();
            dtpDenNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblTuNgay = new Label();
            btnQuyNay = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            btnThangNay = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            lblTrangThai = new Label();
            dgvThongKe = new QuanLyThuVien.GUI.ThanhPhan.BangDuLieu();
            colHang = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colGiaTri = new DataGridViewTextBoxColumn();
            pnlCongCu.SuspendLayout();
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
            btnThongKe.BackColor = Color.FromArgb(46, 125, 70);
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 10.25F);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(808, 6);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(106, 34);
            btnThongKe.TabIndex = 7;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // cboLoaiThongKe
            // 
            cboLoaiThongKe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiThongKe.FlatStyle = FlatStyle.Flat;
            cboLoaiThongKe.Items.AddRange(new object[] { "Sách mượn nhiều nhất", "Lượt mượn theo thể loại", "Lượt mượn theo tháng", "Phí phạt theo độc giả" });
            cboLoaiThongKe.Location = new Point(588, 9);
            cboLoaiThongKe.Name = "cboLoaiThongKe";
            cboLoaiThongKe.Size = new Size(210, 31);
            cboLoaiThongKe.TabIndex = 6;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(468, 9);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(114, 31);
            dtpDenNgay.TabIndex = 5;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new Font("Segoe UI", 9.75F);
            lblDenNgay.ForeColor = Color.FromArgb(66, 82, 71);
            lblDenNgay.Location = new Point(390, 13);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(83, 23);
            lblDenNgay.TabIndex = 4;
            lblDenNgay.Text = "Đến ngày";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(270, 9);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(114, 31);
            dtpTuNgay.TabIndex = 3;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new Font("Segoe UI", 9.75F);
            lblTuNgay.ForeColor = Color.FromArgb(66, 82, 71);
            lblTuNgay.Location = new Point(202, 13);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(71, 23);
            lblTuNgay.TabIndex = 2;
            lblTuNgay.Text = "Từ ngày";
            // 
            // btnQuyNay
            // 
            btnQuyNay.BackColor = Color.White;
            btnQuyNay.FlatAppearance.BorderColor = Color.FromArgb(46, 125, 70);
            btnQuyNay.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 245, 238);
            btnQuyNay.FlatStyle = FlatStyle.Flat;
            btnQuyNay.Font = new Font("Segoe UI", 10.25F);
            btnQuyNay.ForeColor = Color.FromArgb(36, 102, 56);
            btnQuyNay.Kieu = ThanhPhan.KieuNut.Phu;
            btnQuyNay.Location = new Point(108, 6);
            btnQuyNay.Name = "btnQuyNay";
            btnQuyNay.Size = new Size(88, 34);
            btnQuyNay.TabIndex = 1;
            btnQuyNay.Text = "Quý này";
            btnQuyNay.UseVisualStyleBackColor = false;
            btnQuyNay.Click += btnQuyNay_Click;
            // 
            // btnThangNay
            // 
            btnThangNay.BackColor = Color.White;
            btnThangNay.FlatAppearance.BorderColor = Color.FromArgb(46, 125, 70);
            btnThangNay.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 245, 238);
            btnThangNay.FlatStyle = FlatStyle.Flat;
            btnThangNay.Font = new Font("Segoe UI", 10.25F);
            btnThangNay.ForeColor = Color.FromArgb(36, 102, 56);
            btnThangNay.Kieu = ThanhPhan.KieuNut.Phu;
            btnThangNay.Location = new Point(0, 6);
            btnThangNay.Name = "btnThangNay";
            btnThangNay.Size = new Size(100, 34);
            btnThangNay.TabIndex = 0;
            btnThangNay.Text = "Tháng này";
            btnThangNay.UseVisualStyleBackColor = false;
            btnThangNay.Click += btnThangNay_Click;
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
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.AllowUserToDeleteRows = false;
            dgvThongKe.AllowUserToResizeRows = false;
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.BackgroundColor = Color.White;
            dgvThongKe.BorderStyle = BorderStyle.None;
            dgvThongKe.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvThongKe.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 77, 43);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(30, 77, 43);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvThongKe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvThongKe.ColumnHeadersHeight = 40;
            dgvThongKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvThongKe.Columns.AddRange(new DataGridViewColumn[] { colHang, colTen, colGiaTri });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.25F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(24, 36, 28);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 238, 225);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(24, 36, 28);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvThongKe.DefaultCellStyle = dataGridViewCellStyle3;
            dgvThongKe.Dock = DockStyle.Fill;
            dgvThongKe.EnableHeadersVisualStyles = false;
            dgvThongKe.GridColor = Color.FromArgb(226, 231, 227);
            dgvThongKe.Location = new Point(24, 118);
            dgvThongKe.MultiSelect = false;
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.ReadOnly = true;
            dgvThongKe.RowHeadersVisible = false;
            dgvThongKe.RowHeadersWidth = 51;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.Size = new Size(916, 570);
            dgvThongKe.TabIndex = 2;
            // 
            // colHang
            // 
            colHang.DataPropertyName = "Hang";
            colHang.FillWeight = 48F;
            colHang.HeaderText = "Hạng";
            colHang.MinimumWidth = 6;
            colHang.Name = "colHang";
            colHang.ReadOnly = true;
            // 
            // colTen
            // 
            colTen.DataPropertyName = "Ten";
            colTen.FillWeight = 200F;
            colTen.HeaderText = "Tên sách";
            colTen.MinimumWidth = 6;
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colGiaTri
            // 
            colGiaTri.DataPropertyName = "GiaTri";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colGiaTri.DefaultCellStyle = dataGridViewCellStyle2;
            colGiaTri.FillWeight = 85F;
            colGiaTri.HeaderText = "Lượt mượn";
            colGiaTri.MinimumWidth = 6;
            colGiaTri.Name = "colGiaTri";
            colGiaTri.ReadOnly = true;
            // 
            // ucThongKe
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            Controls.Add(dgvThongKe);
            Controls.Add(lblTrangThai);
            Controls.Add(pnlCongCu);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            Name = "ucThongKe";
            Padding = new Padding(24, 20, 24, 0);
            Size = new Size(964, 720);
            Load += ucThongKe_Load;
            pnlCongCu.ResumeLayout(false);
            pnlCongCu.PerformLayout();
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
        private Label lblTrangThai;
        private ThanhPhan.BangDuLieu dgvThongKe;
        private DataGridViewTextBoxColumn colHang;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colGiaTri;
    }
}
