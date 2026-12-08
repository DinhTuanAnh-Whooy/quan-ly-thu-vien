namespace QuanLyThuVien.GUI
{
    partial class ucDanhSachPhieu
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
            DataGridViewCellStyle kieuNgayMuon = new DataGridViewCellStyle();
            DataGridViewCellStyle kieuHanTra = new DataGridViewCellStyle();
            DataGridViewCellStyle kieuSo = new DataGridViewCellStyle();
            DataGridViewCellStyle kieuPhiPhat = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlCongCu = new Panel();
            btnTim = new ThanhPhan.NutBam();
            cboTrangThai = new ComboBox();
            txtTuKhoa = new TextBox();
            lblTrangThai = new Label();
            pnlNoiDung = new Panel();
            dgvChiTiet = new ThanhPhan.BangDuLieu();
            colCtTenSach = new DataGridViewTextBoxColumn();
            colCtSoLuong = new DataGridViewTextBoxColumn();
            colCtDaTra = new DataGridViewTextBoxColumn();
            colCtConLai = new DataGridViewTextBoxColumn();
            colCtPhiPhat = new DataGridViewTextBoxColumn();
            lblChiTiet = new Label();
            dgvPhieuMuon = new ThanhPhan.BangDuLieu();
            colMaPhieu = new DataGridViewTextBoxColumn();
            colDocGia = new DataGridViewTextBoxColumn();
            colNhanVien = new DataGridViewTextBoxColumn();
            colNgayMuon = new DataGridViewTextBoxColumn();
            colHanTra = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            pnlCongCu.SuspendLayout();
            pnlNoiDung.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuMuon).BeginInit();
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
            lblTieuDe.Text = "Danh sách phiếu";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCongCu
            // 
            pnlCongCu.Controls.Add(btnTim);
            pnlCongCu.Controls.Add(cboTrangThai);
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
            btnTim.Location = new Point(444, 5);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(80, 34);
            btnTim.TabIndex = 2;
            btnTim.Text = "Tìm";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FlatStyle = FlatStyle.Flat;
            cboTrangThai.Items.AddRange(new object[] { "Mọi trạng thái", "Đang mượn", "Quá hạn", "Đã trả", "Đã hủy" });
            cboTrangThai.Location = new Point(268, 8);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(166, 27);
            cboTrangThai.TabIndex = 1;
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.BorderStyle = BorderStyle.FixedSingle;
            txtTuKhoa.Location = new Point(0, 8);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.PlaceholderText = "Mã phiếu hoặc tên độc giả";
            txtTuKhoa.Size = new Size(258, 26);
            txtTuKhoa.TabIndex = 0;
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
            lblTrangThai.Text = "Tổng 0 phiếu";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlNoiDung
            // 
            pnlNoiDung.Controls.Add(dgvChiTiet);
            pnlNoiDung.Controls.Add(lblChiTiet);
            pnlNoiDung.Controls.Add(dgvPhieuMuon);
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Location = new Point(24, 114);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.Size = new Size(916, 574);
            pnlNoiDung.TabIndex = 2;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colCtTenSach, colCtSoLuong, colCtDaTra, colCtConLai, colCtPhiPhat });
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Location = new Point(0, 300);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.Size = new Size(916, 274);
            dgvChiTiet.TabIndex = 2;
            // 
            // colCtTenSach
            // 
            colCtTenSach.DataPropertyName = "Title";
            colCtTenSach.FillWeight = 210F;
            colCtTenSach.HeaderText = "Sách";
            colCtTenSach.Name = "colCtTenSach";
            colCtTenSach.ReadOnly = true;
            // 
            // colCtSoLuong
            // 
            colCtSoLuong.DataPropertyName = "Quantity";
            kieuSo.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCtSoLuong.DefaultCellStyle = kieuSo;
            colCtSoLuong.FillWeight = 90F;
            colCtSoLuong.HeaderText = "SL mượn";
            colCtSoLuong.Name = "colCtSoLuong";
            colCtSoLuong.ReadOnly = true;
            // 
            // colCtDaTra
            // 
            colCtDaTra.DataPropertyName = "ReturnedQuantity";
            colCtDaTra.DefaultCellStyle = kieuSo;
            colCtDaTra.FillWeight = 90F;
            colCtDaTra.HeaderText = "Đã trả";
            colCtDaTra.Name = "colCtDaTra";
            colCtDaTra.ReadOnly = true;
            // 
            // colCtConLai -> Ngày trả (ReturnDate)
            // 
            colCtConLai.DataPropertyName = "ReturnDate";
            kieuNgayMuon.NullValue = "—";
            colCtConLai.DefaultCellStyle = kieuNgayMuon;
            colCtConLai.FillWeight = 95F;
            colCtConLai.HeaderText = "Ngày trả";
            colCtConLai.Name = "colCtConLai";
            colCtConLai.ReadOnly = true;
            // 
            // colCtPhiPhat
            // 
            colCtPhiPhat.DataPropertyName = "PhiPhat";
            kieuPhiPhat.Alignment = DataGridViewContentAlignment.MiddleRight;
            kieuPhiPhat.Format = "#,##0 đ";
            colCtPhiPhat.DefaultCellStyle = kieuPhiPhat;
            colCtPhiPhat.FillWeight = 110F;
            colCtPhiPhat.HeaderText = "Phí phạt";
            colCtPhiPhat.Name = "colCtPhiPhat";
            colCtPhiPhat.ReadOnly = true;
            // 
            // lblChiTiet
            // 
            lblChiTiet.Dock = DockStyle.Top;
            lblChiTiet.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblChiTiet.Location = new Point(0, 260);
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Padding = new Padding(0, 0, 0, 6);
            lblChiTiet.Size = new Size(916, 40);
            lblChiTiet.TabIndex = 1;
            lblChiTiet.Text = "Chi tiết phiếu";
            lblChiTiet.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dgvPhieuMuon
            // 
            dgvPhieuMuon.Columns.AddRange(new DataGridViewColumn[] { colMaPhieu, colDocGia, colNhanVien, colNgayMuon, colHanTra, colTrangThai });
            dgvPhieuMuon.Dock = DockStyle.Top;
            dgvPhieuMuon.Location = new Point(0, 0);
            dgvPhieuMuon.Name = "dgvPhieuMuon";
            dgvPhieuMuon.Size = new Size(916, 260);
            dgvPhieuMuon.TabIndex = 0;
            // 
            // colMaPhieu
            // 
            colMaPhieu.DataPropertyName = "BorrowCode";
            colMaPhieu.FillWeight = 60F;
            colMaPhieu.HeaderText = "Phiếu";
            colMaPhieu.Name = "colMaPhieu";
            colMaPhieu.ReadOnly = true;
            // 
            // colDocGia
            // 
            colDocGia.DataPropertyName = "ReaderName";
            colDocGia.FillWeight = 155F;
            colDocGia.HeaderText = "Độc giả";
            colDocGia.Name = "colDocGia";
            colDocGia.ReadOnly = true;
            // 
            // colNhanVien
            // 
            colNhanVien.DataPropertyName = "StaffName";
            colNhanVien.FillWeight = 140F;
            colNhanVien.HeaderText = "Nhân viên lập";
            colNhanVien.Name = "colNhanVien";
            colNhanVien.ReadOnly = true;
            // 
            // colNgayMuon
            // 
            colNgayMuon.DataPropertyName = "BorrowDate";
            kieuNgayMuon.Format = "dd/MM/yyyy";
            colNgayMuon.DefaultCellStyle = kieuNgayMuon;
            colNgayMuon.FillWeight = 95F;
            colNgayMuon.HeaderText = "Ngày mượn";
            colNgayMuon.Name = "colNgayMuon";
            colNgayMuon.ReadOnly = true;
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
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "Status";
            colTrangThai.FillWeight = 100F;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // ucDanhSachPhieu
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            Controls.Add(pnlNoiDung);
            Controls.Add(lblTrangThai);
            Controls.Add(pnlCongCu);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            Name = "ucDanhSachPhieu";
            Padding = new Padding(24, 20, 24, 0);
            Size = new Size(964, 720);
            pnlCongCu.ResumeLayout(false);
            pnlCongCu.PerformLayout();
            pnlNoiDung.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuMuon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlCongCu;
        private TextBox txtTuKhoa;
        private ComboBox cboTrangThai;
        private ThanhPhan.NutBam btnTim;
        private Label lblTrangThai;
        private Panel pnlNoiDung;
        private ThanhPhan.BangDuLieu dgvPhieuMuon;
        private DataGridViewTextBoxColumn colMaPhieu;
        private DataGridViewTextBoxColumn colDocGia;
        private DataGridViewTextBoxColumn colNhanVien;
        private DataGridViewTextBoxColumn colNgayMuon;
        private DataGridViewTextBoxColumn colHanTra;
        private DataGridViewTextBoxColumn colTrangThai;
        private Label lblChiTiet;
        private ThanhPhan.BangDuLieu dgvChiTiet;
        private DataGridViewTextBoxColumn colCtTenSach;
        private DataGridViewTextBoxColumn colCtSoLuong;
        private DataGridViewTextBoxColumn colCtDaTra;
        private DataGridViewTextBoxColumn colCtConLai;
        private DataGridViewTextBoxColumn colCtPhiPhat;
    }
}
