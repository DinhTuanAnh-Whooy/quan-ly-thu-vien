namespace QuanLyThuVien.GUI
{
    partial class ucTimKiem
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
            DataGridViewCellStyle kieuNamXB = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlTieuChi = new Panel();
            khungTieuChi = new ThanhPhan.KhungTrang();
            btnDatLai = new ThanhPhan.NutBam();
            btnTim = new ThanhPhan.NutBam();
            cboSapXep = new ComboBox();
            lblSapXep = new Label();
            numNamDen = new NumericUpDown();
            lblNamDen = new Label();
            numNamTu = new NumericUpDown();
            lblNamTu = new Label();
            cboTheLoai = new ComboBox();
            lblTheLoai = new Label();
            txtTacGia = new TextBox();
            lblTacGia = new Label();
            txtTenSach = new TextBox();
            lblTenSach = new Label();
            lblTrangThai = new Label();
            dgvKetQua = new ThanhPhan.BangDuLieu();
            colMaSach = new DataGridViewTextBoxColumn();
            colTenSach = new DataGridViewTextBoxColumn();
            colTacGia = new DataGridViewTextBoxColumn();
            colTheLoai = new DataGridViewTextBoxColumn();
            colNamXB = new DataGridViewTextBoxColumn();
            colTinhTrang = new DataGridViewTextBoxColumn();
            pnlTieuChi.SuspendLayout();
            khungTieuChi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNamDen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNamTu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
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
            lblTieuDe.Text = "Tìm kiếm sách";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTieuChi
            // 
            pnlTieuChi.Controls.Add(khungTieuChi);
            pnlTieuChi.Dock = DockStyle.Top;
            pnlTieuChi.Location = new Point(24, 66);
            pnlTieuChi.Name = "pnlTieuChi";
            pnlTieuChi.Padding = new Padding(0, 4, 0, 14);
            pnlTieuChi.Size = new Size(916, 146);
            pnlTieuChi.TabIndex = 1;
            // 
            // khungTieuChi
            // 
            khungTieuChi.Controls.Add(btnDatLai);
            khungTieuChi.Controls.Add(btnTim);
            khungTieuChi.Controls.Add(cboSapXep);
            khungTieuChi.Controls.Add(lblSapXep);
            khungTieuChi.Controls.Add(numNamDen);
            khungTieuChi.Controls.Add(lblNamDen);
            khungTieuChi.Controls.Add(numNamTu);
            khungTieuChi.Controls.Add(lblNamTu);
            khungTieuChi.Controls.Add(cboTheLoai);
            khungTieuChi.Controls.Add(lblTheLoai);
            khungTieuChi.Controls.Add(txtTacGia);
            khungTieuChi.Controls.Add(lblTacGia);
            khungTieuChi.Controls.Add(txtTenSach);
            khungTieuChi.Controls.Add(lblTenSach);
            khungTieuChi.Dock = DockStyle.Fill;
            khungTieuChi.Location = new Point(0, 4);
            khungTieuChi.Name = "khungTieuChi";
            khungTieuChi.Size = new Size(916, 128);
            khungTieuChi.TabIndex = 0;
            // 
            // btnDatLai
            // 
            btnDatLai.Kieu = ThanhPhan.KieuNut.Phu;
            btnDatLai.Location = new Point(14, 78);
            btnDatLai.Name = "btnDatLai";
            btnDatLai.Size = new Size(96, 34);
            btnDatLai.TabIndex = 13;
            btnDatLai.Text = "Đặt lại";
            // 
            // btnTim
            // 
            btnTim.Location = new Point(822, 32);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(80, 34);
            btnTim.TabIndex = 12;
            btnTim.Text = "Tìm";
            // 
            // cboSapXep
            // 
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.FlatStyle = FlatStyle.Flat;
            cboSapXep.Items.AddRange(new object[] { "Tên A → Z", "Tên Z → A", "Năm XB mới nhất", "Năm XB cũ nhất", "Còn nhiều nhất" });
            cboSapXep.Location = new Point(664, 36);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(148, 27);
            cboSapXep.TabIndex = 11;
            // 
            // lblSapXep
            // 
            lblSapXep.AutoSize = true;
            lblSapXep.Font = new Font("Segoe UI", 9.75F);
            lblSapXep.ForeColor = Color.FromArgb(66, 82, 71);
            lblSapXep.Location = new Point(664, 14);
            lblSapXep.Name = "lblSapXep";
            lblSapXep.Size = new Size(56, 17);
            lblSapXep.TabIndex = 10;
            lblSapXep.Text = "Sắp xếp";
            // 
            // numNamDen
            // 
            numNamDen.BorderStyle = BorderStyle.FixedSingle;
            numNamDen.Location = new Point(580, 36);
            numNamDen.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNamDen.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            numNamDen.Name = "numNamDen";
            numNamDen.Size = new Size(74, 26);
            numNamDen.TabIndex = 9;
            numNamDen.Value = new decimal(new int[] { 2100, 0, 0, 0 });
            // 
            // lblNamDen
            // 
            lblNamDen.AutoSize = true;
            lblNamDen.Font = new Font("Segoe UI", 9.75F);
            lblNamDen.ForeColor = Color.FromArgb(66, 82, 71);
            lblNamDen.Location = new Point(580, 14);
            lblNamDen.Name = "lblNamDen";
            lblNamDen.Size = new Size(30, 17);
            lblNamDen.TabIndex = 8;
            lblNamDen.Text = "đến";
            // 
            // numNamTu
            // 
            numNamTu.BorderStyle = BorderStyle.FixedSingle;
            numNamTu.Location = new Point(496, 36);
            numNamTu.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNamTu.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            numNamTu.Name = "numNamTu";
            numNamTu.Size = new Size(74, 26);
            numNamTu.TabIndex = 7;
            numNamTu.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // lblNamTu
            // 
            lblNamTu.AutoSize = true;
            lblNamTu.Font = new Font("Segoe UI", 9.75F);
            lblNamTu.ForeColor = Color.FromArgb(66, 82, 71);
            lblNamTu.Location = new Point(496, 14);
            lblNamTu.Name = "lblNamTu";
            lblNamTu.Size = new Size(72, 17);
            lblNamTu.TabIndex = 6;
            lblNamTu.Text = "Năm XB từ";
            // 
            // cboTheLoai
            // 
            cboTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTheLoai.FlatStyle = FlatStyle.Flat;
            cboTheLoai.Items.AddRange(new object[] { "Tất cả" });
            cboTheLoai.Location = new Point(362, 36);
            cboTheLoai.Name = "cboTheLoai";
            cboTheLoai.Size = new Size(124, 27);
            cboTheLoai.TabIndex = 5;
            // 
            // lblTheLoai
            // 
            lblTheLoai.AutoSize = true;
            lblTheLoai.Font = new Font("Segoe UI", 9.75F);
            lblTheLoai.ForeColor = Color.FromArgb(66, 82, 71);
            lblTheLoai.Location = new Point(362, 14);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Size = new Size(57, 17);
            lblTheLoai.TabIndex = 4;
            lblTheLoai.Text = "Thể loại";
            // 
            // txtTacGia
            // 
            txtTacGia.BorderStyle = BorderStyle.FixedSingle;
            txtTacGia.Location = new Point(202, 36);
            txtTacGia.Name = "txtTacGia";
            txtTacGia.Size = new Size(150, 26);
            txtTacGia.TabIndex = 3;
            // 
            // lblTacGia
            // 
            lblTacGia.AutoSize = true;
            lblTacGia.Font = new Font("Segoe UI", 9.75F);
            lblTacGia.ForeColor = Color.FromArgb(66, 82, 71);
            lblTacGia.Location = new Point(202, 14);
            lblTacGia.Name = "lblTacGia";
            lblTacGia.Size = new Size(51, 17);
            lblTacGia.TabIndex = 2;
            lblTacGia.Text = "Tác giả";
            // 
            // txtTenSach
            // 
            txtTenSach.BorderStyle = BorderStyle.FixedSingle;
            txtTenSach.Location = new Point(14, 36);
            txtTenSach.Name = "txtTenSach";
            txtTenSach.Size = new Size(178, 26);
            txtTenSach.TabIndex = 1;
            // 
            // lblTenSach
            // 
            lblTenSach.AutoSize = true;
            lblTenSach.Font = new Font("Segoe UI", 9.75F);
            lblTenSach.ForeColor = Color.FromArgb(66, 82, 71);
            lblTenSach.Location = new Point(14, 14);
            lblTenSach.Name = "lblTenSach";
            lblTenSach.Size = new Size(62, 17);
            lblTenSach.TabIndex = 0;
            lblTenSach.Text = "Tên sách";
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
            lblTrangThai.Text = "Tìm thấy 0 sách";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvKetQua
            // 
            dgvKetQua.Columns.AddRange(new DataGridViewColumn[] { colMaSach, colTenSach, colTacGia, colTheLoai, colNamXB, colTinhTrang });
            dgvKetQua.Dock = DockStyle.Fill;
            dgvKetQua.Location = new Point(24, 212);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.Size = new Size(916, 476);
            dgvKetQua.TabIndex = 2;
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
            colTenSach.FillWeight = 200F;
            colTenSach.HeaderText = "Tên sách";
            colTenSach.Name = "colTenSach";
            colTenSach.ReadOnly = true;
            // 
            // colTacGia
            // 
            colTacGia.DataPropertyName = "Author";
            colTacGia.FillWeight = 135F;
            colTacGia.HeaderText = "Tác giả";
            colTacGia.Name = "colTacGia";
            colTacGia.ReadOnly = true;
            // 
            // colTheLoai
            // 
            colTheLoai.DataPropertyName = "CategoryName";
            colTheLoai.FillWeight = 100F;
            colTheLoai.HeaderText = "Thể loại";
            colTheLoai.Name = "colTheLoai";
            colTheLoai.ReadOnly = true;
            // 
            // colNamXB
            // 
            colNamXB.DataPropertyName = "PublishYear";
            kieuNamXB.Alignment = DataGridViewContentAlignment.MiddleRight;
            colNamXB.DefaultCellStyle = kieuNamXB;
            colNamXB.FillWeight = 75F;
            colNamXB.HeaderText = "Năm XB";
            colNamXB.Name = "colNamXB";
            colNamXB.ReadOnly = true;
            // 
            // colTinhTrang
            // 
            colTinhTrang.DataPropertyName = "TinhTrang";
            colTinhTrang.FillWeight = 95F;
            colTinhTrang.HeaderText = "Tình trạng";
            colTinhTrang.Name = "colTinhTrang";
            colTinhTrang.ReadOnly = true;
            // 
            // ucTimKiem
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            Controls.Add(dgvKetQua);
            Controls.Add(lblTrangThai);
            Controls.Add(pnlTieuChi);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            Name = "ucTimKiem";
            Padding = new Padding(24, 20, 24, 0);
            Size = new Size(964, 720);
            pnlTieuChi.ResumeLayout(false);
            khungTieuChi.ResumeLayout(false);
            khungTieuChi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNamDen).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNamTu).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlTieuChi;
        private ThanhPhan.KhungTrang khungTieuChi;
        private Label lblTenSach;
        private TextBox txtTenSach;
        private Label lblTacGia;
        private TextBox txtTacGia;
        private Label lblTheLoai;
        private ComboBox cboTheLoai;
        private Label lblNamTu;
        private NumericUpDown numNamTu;
        private Label lblNamDen;
        private NumericUpDown numNamDen;
        private Label lblSapXep;
        private ComboBox cboSapXep;
        private ThanhPhan.NutBam btnTim;
        private ThanhPhan.NutBam btnDatLai;
        private Label lblTrangThai;
        private ThanhPhan.BangDuLieu dgvKetQua;
        private DataGridViewTextBoxColumn colMaSach;
        private DataGridViewTextBoxColumn colTenSach;
        private DataGridViewTextBoxColumn colTacGia;
        private DataGridViewTextBoxColumn colTheLoai;
        private DataGridViewTextBoxColumn colNamXB;
        private DataGridViewTextBoxColumn colTinhTrang;
    }
}
