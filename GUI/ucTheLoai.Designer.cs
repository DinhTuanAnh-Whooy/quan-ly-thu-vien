namespace QuanLyThuVien.GUI
{
    partial class ucTheLoai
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
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlPhai = new Panel();
            khungNhap = new QuanLyThuVien.GUI.ThanhPhan.KhungTrang();
            btnLamMoi = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            btnXoa = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            btnSua = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            btnThem = new QuanLyThuVien.GUI.ThanhPhan.NutBam();
            txtMoTa = new TextBox();
            lblMoTa = new Label();
            txtTenTheLoai = new TextBox();
            lblTenTheLoai = new Label();
            txtMaTheLoai = new TextBox();
            lblMaTheLoai = new Label();
            lblTrangThai = new Label();
            dgvTheLoai = new QuanLyThuVien.GUI.ThanhPhan.BangDuLieu();
            colMaTheLoai = new DataGridViewTextBoxColumn();
            colTenTheLoai = new DataGridViewTextBoxColumn();
            colMoTa = new DataGridViewTextBoxColumn();
            colSoDauSach = new DataGridViewTextBoxColumn();
            pnlPhai.SuspendLayout();
            khungNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).BeginInit();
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
            lblTieuDe.Text = "Quản lý thể loại";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPhai
            // 
            pnlPhai.Controls.Add(khungNhap);
            pnlPhai.Dock = DockStyle.Right;
            pnlPhai.Location = new Point(620, 68);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Padding = new Padding(16, 0, 0, 0);
            pnlPhai.Size = new Size(320, 620);
            pnlPhai.TabIndex = 2;
            // 
            // khungNhap
            // 
            khungNhap.BackColor = Color.White;
            khungNhap.Controls.Add(btnLamMoi);
            khungNhap.Controls.Add(btnXoa);
            khungNhap.Controls.Add(btnSua);
            khungNhap.Controls.Add(btnThem);
            khungNhap.Controls.Add(txtMoTa);
            khungNhap.Controls.Add(lblMoTa);
            khungNhap.Controls.Add(txtTenTheLoai);
            khungNhap.Controls.Add(lblTenTheLoai);
            khungNhap.Controls.Add(txtMaTheLoai);
            khungNhap.Controls.Add(lblMaTheLoai);
            khungNhap.Dock = DockStyle.Top;
            khungNhap.Location = new Point(16, 0);
            khungNhap.Name = "khungNhap";
            khungNhap.Padding = new Padding(14);
            khungNhap.Size = new Size(304, 336);
            khungNhap.TabIndex = 0;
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
            btnLamMoi.Location = new Point(14, 284);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 34);
            btnLamMoi.TabIndex = 9;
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
            btnXoa.Location = new Point(204, 242);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 34);
            btnXoa.TabIndex = 8;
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
            btnSua.Location = new Point(109, 242);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(86, 34);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(46, 125, 70);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10.25F);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(14, 242);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(86, 34);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtMoTa
            // 
            txtMoTa.BorderStyle = BorderStyle.FixedSingle;
            txtMoTa.Location = new Point(14, 155);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(276, 72);
            txtMoTa.TabIndex = 5;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 9.75F);
            lblMoTa.ForeColor = Color.FromArgb(66, 82, 71);
            lblMoTa.Location = new Point(14, 133);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(55, 23);
            lblMoTa.TabIndex = 4;
            lblMoTa.Text = "Mô tả";
            // 
            // txtTenTheLoai
            // 
            txtTenTheLoai.BorderStyle = BorderStyle.FixedSingle;
            txtTenTheLoai.Location = new Point(14, 95);
            txtTenTheLoai.Name = "txtTenTheLoai";
            txtTenTheLoai.Size = new Size(276, 31);
            txtTenTheLoai.TabIndex = 3;
            // 
            // lblTenTheLoai
            // 
            lblTenTheLoai.AutoSize = true;
            lblTenTheLoai.Font = new Font("Segoe UI", 9.75F);
            lblTenTheLoai.ForeColor = Color.FromArgb(66, 82, 71);
            lblTenTheLoai.Location = new Point(14, 73);
            lblTenTheLoai.Name = "lblTenTheLoai";
            lblTenTheLoai.Size = new Size(98, 23);
            lblTenTheLoai.TabIndex = 2;
            lblTenTheLoai.Text = "Tên thể loại";
            // 
            // txtMaTheLoai
            // 
            txtMaTheLoai.BackColor = Color.WhiteSmoke;
            txtMaTheLoai.BorderStyle = BorderStyle.FixedSingle;
            txtMaTheLoai.Location = new Point(14, 37);
            txtMaTheLoai.Name = "txtMaTheLoai";
            txtMaTheLoai.PlaceholderText = "Tự động";
            txtMaTheLoai.ReadOnly = true;
            txtMaTheLoai.Size = new Size(276, 31);
            txtMaTheLoai.TabIndex = 1;
            // 
            // lblMaTheLoai
            // 
            lblMaTheLoai.AutoSize = true;
            lblMaTheLoai.Font = new Font("Segoe UI", 9.75F);
            lblMaTheLoai.ForeColor = Color.FromArgb(66, 82, 71);
            lblMaTheLoai.Location = new Point(14, 15);
            lblMaTheLoai.Name = "lblMaTheLoai";
            lblMaTheLoai.Size = new Size(96, 23);
            lblMaTheLoai.TabIndex = 0;
            lblMaTheLoai.Text = "Mã thể loại";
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
            lblTrangThai.Text = "Đang chọn: (chưa chọn thể loại) · Tổng 0 bản ghi";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvTheLoai
            // 
            dgvTheLoai.AllowUserToAddRows = false;
            dgvTheLoai.AllowUserToDeleteRows = false;
            dgvTheLoai.AllowUserToResizeRows = false;
            dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheLoai.BackgroundColor = Color.White;
            dgvTheLoai.BorderStyle = BorderStyle.None;
            dgvTheLoai.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTheLoai.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(30, 77, 43);
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = Color.White;
            dataGridViewCellStyle10.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(30, 77, 43);
            dataGridViewCellStyle10.SelectionForeColor = Color.White;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.True;
            dgvTheLoai.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            dgvTheLoai.ColumnHeadersHeight = 40;
            dgvTheLoai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTheLoai.Columns.AddRange(new DataGridViewColumn[] { colMaTheLoai, colTenTheLoai, colMoTa, colSoDauSach });
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = SystemColors.Window;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 10.25F);
            dataGridViewCellStyle12.ForeColor = Color.FromArgb(24, 36, 28);
            dataGridViewCellStyle12.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(220, 238, 225);
            dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(24, 36, 28);
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            dgvTheLoai.DefaultCellStyle = dataGridViewCellStyle12;
            dgvTheLoai.Dock = DockStyle.Fill;
            dgvTheLoai.EnableHeadersVisualStyles = false;
            dgvTheLoai.GridColor = Color.FromArgb(226, 231, 227);
            dgvTheLoai.Location = new Point(24, 68);
            dgvTheLoai.MultiSelect = false;
            dgvTheLoai.Name = "dgvTheLoai";
            dgvTheLoai.ReadOnly = true;
            dgvTheLoai.RowHeadersVisible = false;
            dgvTheLoai.RowHeadersWidth = 51;
            dgvTheLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheLoai.Size = new Size(596, 620);
            dgvTheLoai.TabIndex = 1;
            // 
            // colMaTheLoai
            // 
            colMaTheLoai.DataPropertyName = "CategoryCode";
            colMaTheLoai.FillWeight = 55F;
            colMaTheLoai.HeaderText = "Mã";
            colMaTheLoai.MinimumWidth = 6;
            colMaTheLoai.Name = "colMaTheLoai";
            colMaTheLoai.ReadOnly = true;
            // 
            // colTenTheLoai
            // 
            colTenTheLoai.DataPropertyName = "CategoryName";
            colTenTheLoai.FillWeight = 140F;
            colTenTheLoai.HeaderText = "Tên thể loại";
            colTenTheLoai.MinimumWidth = 6;
            colTenTheLoai.Name = "colTenTheLoai";
            colTenTheLoai.ReadOnly = true;
            // 
            // colMoTa
            // 
            colMoTa.DataPropertyName = "Description";
            colMoTa.FillWeight = 185F;
            colMoTa.HeaderText = "Mô tả";
            colMoTa.MinimumWidth = 6;
            colMoTa.Name = "colMoTa";
            colMoTa.ReadOnly = true;
            // 
            // colSoDauSach
            // 
            colSoDauSach.DataPropertyName = "SoDauSach";
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoDauSach.DefaultCellStyle = dataGridViewCellStyle11;
            colSoDauSach.FillWeight = 85F;
            colSoDauSach.HeaderText = "Số đầu sách";
            colSoDauSach.MinimumWidth = 6;
            colSoDauSach.Name = "colSoDauSach";
            colSoDauSach.ReadOnly = true;
            // 
            // ucTheLoai
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            Controls.Add(dgvTheLoai);
            Controls.Add(pnlPhai);
            Controls.Add(lblTrangThai);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            Name = "ucTheLoai";
            Padding = new Padding(24, 20, 24, 0);
            Size = new Size(964, 720);
            pnlPhai.ResumeLayout(false);
            khungNhap.ResumeLayout(false);
            khungNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlPhai;
        private ThanhPhan.KhungTrang khungNhap;
        private Label lblMaTheLoai;
        private TextBox txtMaTheLoai;
        private Label lblTenTheLoai;
        private TextBox txtTenTheLoai;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private ThanhPhan.NutBam btnThem;
        private ThanhPhan.NutBam btnSua;
        private ThanhPhan.NutBam btnXoa;
        private ThanhPhan.NutBam btnLamMoi;
        private Label lblTrangThai;
        private ThanhPhan.BangDuLieu dgvTheLoai;
        private DataGridViewTextBoxColumn colMaTheLoai;
        private DataGridViewTextBoxColumn colTenTheLoai;
        private DataGridViewTextBoxColumn colMoTa;
        private DataGridViewTextBoxColumn colSoDauSach;
    }
}
