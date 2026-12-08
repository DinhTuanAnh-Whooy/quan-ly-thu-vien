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
            DataGridViewCellStyle kieuSoDauSach = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlPhai = new Panel();
            khungNhap = new ThanhPhan.KhungTrang();
            btnLamMoi = new ThanhPhan.NutBam();
            btnXoa = new ThanhPhan.NutBam();
            btnSua = new ThanhPhan.NutBam();
            btnThem = new ThanhPhan.NutBam();
            txtMoTa = new TextBox();
            lblMoTa = new Label();
            txtTenTheLoai = new TextBox();
            lblTenTheLoai = new Label();
            txtMaTheLoai = new TextBox();
            lblMaTheLoai = new Label();
            lblTrangThai = new Label();
            dgvTheLoai = new ThanhPhan.BangDuLieu();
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
            khungNhap.Size = new Size(304, 336);
            khungNhap.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Kieu = ThanhPhan.KieuNut.Phu;
            btnLamMoi.Location = new Point(14, 284);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 34);
            btnLamMoi.TabIndex = 9;
            btnLamMoi.Text = "Làm mới";
            // 
            // btnXoa
            // 
            btnXoa.Kieu = ThanhPhan.KieuNut.Xoa;
            btnXoa.Location = new Point(204, 242);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 34);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xóa";
            // 
            // btnSua
            // 
            btnSua.Kieu = ThanhPhan.KieuNut.Phu;
            btnSua.Location = new Point(109, 242);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(86, 34);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(14, 242);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(86, 34);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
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
            lblMoTa.Size = new Size(44, 17);
            lblMoTa.TabIndex = 4;
            lblMoTa.Text = "Mô tả";
            // 
            // txtTenTheLoai
            // 
            txtTenTheLoai.BorderStyle = BorderStyle.FixedSingle;
            txtTenTheLoai.Location = new Point(14, 95);
            txtTenTheLoai.Name = "txtTenTheLoai";
            txtTenTheLoai.Size = new Size(276, 26);
            txtTenTheLoai.TabIndex = 3;
            // 
            // lblTenTheLoai
            // 
            lblTenTheLoai.AutoSize = true;
            lblTenTheLoai.Font = new Font("Segoe UI", 9.75F);
            lblTenTheLoai.ForeColor = Color.FromArgb(66, 82, 71);
            lblTenTheLoai.Location = new Point(14, 73);
            lblTenTheLoai.Name = "lblTenTheLoai";
            lblTenTheLoai.Size = new Size(83, 17);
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
            txtMaTheLoai.Size = new Size(276, 26);
            txtMaTheLoai.TabIndex = 1;
            // 
            // lblMaTheLoai
            // 
            lblMaTheLoai.AutoSize = true;
            lblMaTheLoai.Font = new Font("Segoe UI", 9.75F);
            lblMaTheLoai.ForeColor = Color.FromArgb(66, 82, 71);
            lblMaTheLoai.Location = new Point(14, 15);
            lblMaTheLoai.Name = "lblMaTheLoai";
            lblMaTheLoai.Size = new Size(80, 17);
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
            dgvTheLoai.Columns.AddRange(new DataGridViewColumn[] { colMaTheLoai, colTenTheLoai, colMoTa, colSoDauSach });
            dgvTheLoai.Dock = DockStyle.Fill;
            dgvTheLoai.Location = new Point(24, 68);
            dgvTheLoai.Name = "dgvTheLoai";
            dgvTheLoai.Size = new Size(596, 620);
            dgvTheLoai.TabIndex = 1;
            // 
            // colMaTheLoai
            // 
            colMaTheLoai.DataPropertyName = "CategoryCode";
            colMaTheLoai.FillWeight = 55F;
            colMaTheLoai.HeaderText = "Mã";
            colMaTheLoai.Name = "colMaTheLoai";
            colMaTheLoai.ReadOnly = true;
            // 
            // colTenTheLoai
            // 
            colTenTheLoai.DataPropertyName = "CategoryName";
            colTenTheLoai.FillWeight = 140F;
            colTenTheLoai.HeaderText = "Tên thể loại";
            colTenTheLoai.Name = "colTenTheLoai";
            colTenTheLoai.ReadOnly = true;
            // 
            // colMoTa
            // 
            colMoTa.DataPropertyName = "Description";
            colMoTa.FillWeight = 185F;
            colMoTa.HeaderText = "Mô tả";
            colMoTa.Name = "colMoTa";
            colMoTa.ReadOnly = true;
            // 
            // colSoDauSach
            // 
            colSoDauSach.DataPropertyName = "SoDauSach";
            kieuSoDauSach.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoDauSach.DefaultCellStyle = kieuSoDauSach;
            colSoDauSach.FillWeight = 85F;
            colSoDauSach.HeaderText = "Số đầu sách";
            colSoDauSach.Name = "colSoDauSach";
            colSoDauSach.ReadOnly = true;
            // 
            // ucTheLoai
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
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
