namespace QuanLyThuVien.GUI
{
    partial class ucTraSach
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
            DataGridViewCellStyle kieuNgay = new DataGridViewCellStyle();
            DataGridViewCellStyle kieuSo = new DataGridViewCellStyle();
            DataGridViewCellStyle kieuNgayTre = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlCongCu = new Panel();
            lblThongTinPhieu = new Label();
            btnTimPhieu = new ThanhPhan.NutBam();
            txtTuKhoa = new TextBox();
            pnlPhai = new Panel();
            khungTraSach = new ThanhPhan.KhungTrang();
            btnLamMoi = new ThanhPhan.NutBam();
            btnTraSach = new ThanhPhan.NutBam();
            chkDaThanhToan = new CheckBox();
            txtLyDoPhat = new TextBox();
            lblLyDoPhat = new Label();
            txtTongPhiPhat = new TextBox();
            lblTongPhiPhat = new Label();
            txtSoCuonTra = new TextBox();
            lblSoCuonTra = new Label();
            dtpNgayTra = new DateTimePicker();
            lblNgayTra = new Label();
            lblTrangThai = new Label();
            pnlTrai = new Panel();
            dgvSachTra = new ThanhPhan.BangDuLieu();
            colChonTra = new DataGridViewCheckBoxColumn();
            colTenSach = new DataGridViewTextBoxColumn();
            colSoLuongMuon = new DataGridViewTextBoxColumn();
            colDaTra = new DataGridViewTextBoxColumn();
            colSoLuongTra = new DataGridViewTextBoxColumn();
            colNgayTre = new DataGridViewTextBoxColumn();
            lblSachTrongPhieu = new Label();
            dgvPhieuChuaTra = new ThanhPhan.BangDuLieu();
            colMaPhieu = new DataGridViewTextBoxColumn();
            colDocGia = new DataGridViewTextBoxColumn();
            colNgayMuon = new DataGridViewTextBoxColumn();
            colHanTra = new DataGridViewTextBoxColumn();
            colTrangThaiPhieu = new DataGridViewTextBoxColumn();
            lblPhieuChuaTra = new Label();
            pnlCongCu.SuspendLayout();
            pnlPhai.SuspendLayout();
            khungTraSach.SuspendLayout();
            pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSachTra).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuChuaTra).BeginInit();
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
            lblTieuDe.Text = "Trả sách";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCongCu
            // 
            pnlCongCu.Controls.Add(lblThongTinPhieu);
            pnlCongCu.Controls.Add(btnTimPhieu);
            pnlCongCu.Controls.Add(txtTuKhoa);
            pnlCongCu.Dock = DockStyle.Top;
            pnlCongCu.Location = new Point(24, 66);
            pnlCongCu.Name = "pnlCongCu";
            pnlCongCu.Size = new Size(916, 48);
            pnlCongCu.TabIndex = 1;
            // 
            // lblThongTinPhieu
            // 
            lblThongTinPhieu.AutoSize = true;
            lblThongTinPhieu.ForeColor = Color.FromArgb(66, 82, 71);
            lblThongTinPhieu.Location = new Point(386, 12);
            lblThongTinPhieu.Name = "lblThongTinPhieu";
            lblThongTinPhieu.Size = new Size(118, 19);
            lblThongTinPhieu.TabIndex = 2;
            lblThongTinPhieu.Text = "Chưa chọn phiếu";
            // 
            // btnTimPhieu
            // 
            btnTimPhieu.Kieu = ThanhPhan.KieuNut.Phu;
            btnTimPhieu.Location = new Point(278, 5);
            btnTimPhieu.Name = "btnTimPhieu";
            btnTimPhieu.Size = new Size(96, 34);
            btnTimPhieu.TabIndex = 1;
            btnTimPhieu.Text = "Tìm phiếu";
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.BorderStyle = BorderStyle.FixedSingle;
            txtTuKhoa.Location = new Point(0, 8);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.PlaceholderText = "Mã phiếu, tên độc giả hoặc mã thẻ";
            txtTuKhoa.Size = new Size(268, 26);
            txtTuKhoa.TabIndex = 0;
            // 
            // pnlPhai
            // 
            pnlPhai.Controls.Add(khungTraSach);
            pnlPhai.Dock = DockStyle.Right;
            pnlPhai.Location = new Point(620, 114);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Padding = new Padding(16, 0, 0, 0);
            pnlPhai.Size = new Size(320, 574);
            pnlPhai.TabIndex = 3;
            // 
            // khungTraSach
            // 
            khungTraSach.Controls.Add(btnLamMoi);
            khungTraSach.Controls.Add(btnTraSach);
            khungTraSach.Controls.Add(chkDaThanhToan);
            khungTraSach.Controls.Add(txtLyDoPhat);
            khungTraSach.Controls.Add(lblLyDoPhat);
            khungTraSach.Controls.Add(txtTongPhiPhat);
            khungTraSach.Controls.Add(lblTongPhiPhat);
            khungTraSach.Controls.Add(txtSoCuonTra);
            khungTraSach.Controls.Add(lblSoCuonTra);
            khungTraSach.Controls.Add(dtpNgayTra);
            khungTraSach.Controls.Add(lblNgayTra);
            khungTraSach.Dock = DockStyle.Top;
            khungTraSach.Location = new Point(16, 0);
            khungTraSach.Name = "khungTraSach";
            khungTraSach.Size = new Size(304, 344);
            khungTraSach.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Kieu = ThanhPhan.KieuNut.Phu;
            btnLamMoi.Location = new Point(184, 290);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(106, 36);
            btnLamMoi.TabIndex = 10;
            btnLamMoi.Text = "Làm mới";
            // 
            // btnTraSach
            // 
            btnTraSach.Location = new Point(14, 290);
            btnTraSach.Name = "btnTraSach";
            btnTraSach.Size = new Size(160, 36);
            btnTraSach.TabIndex = 9;
            btnTraSach.Text = "Trả sách đã chọn";
            // 
            // chkDaThanhToan
            // 
            chkDaThanhToan.AutoSize = true;
            chkDaThanhToan.Font = new Font("Segoe UI", 9.75F);
            chkDaThanhToan.ForeColor = Color.FromArgb(66, 82, 71);
            chkDaThanhToan.Location = new Point(14, 252);
            chkDaThanhToan.Name = "chkDaThanhToan";
            chkDaThanhToan.Size = new Size(176, 21);
            chkDaThanhToan.TabIndex = 8;
            chkDaThanhToan.Text = "Đã thanh toán tiền phạt";
            chkDaThanhToan.UseVisualStyleBackColor = true;
            // 
            // txtLyDoPhat
            // 
            txtLyDoPhat.BorderStyle = BorderStyle.FixedSingle;
            txtLyDoPhat.Location = new Point(14, 213);
            txtLyDoPhat.Name = "txtLyDoPhat";
            txtLyDoPhat.Size = new Size(276, 26);
            txtLyDoPhat.TabIndex = 7;
            txtLyDoPhat.Text = "Trả sách muộn";
            // 
            // lblLyDoPhat
            // 
            lblLyDoPhat.AutoSize = true;
            lblLyDoPhat.Font = new Font("Segoe UI", 9.75F);
            lblLyDoPhat.ForeColor = Color.FromArgb(66, 82, 71);
            lblLyDoPhat.Location = new Point(14, 191);
            lblLyDoPhat.Name = "lblLyDoPhat";
            lblLyDoPhat.Size = new Size(76, 17);
            lblLyDoPhat.TabIndex = 6;
            lblLyDoPhat.Text = "Lý do phạt";
            // 
            // txtTongPhiPhat
            // 
            txtTongPhiPhat.BackColor = Color.WhiteSmoke;
            txtTongPhiPhat.BorderStyle = BorderStyle.FixedSingle;
            txtTongPhiPhat.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            txtTongPhiPhat.ForeColor = Color.FromArgb(179, 38, 30);
            txtTongPhiPhat.Location = new Point(14, 153);
            txtTongPhiPhat.Name = "txtTongPhiPhat";
            txtTongPhiPhat.ReadOnly = true;
            txtTongPhiPhat.Size = new Size(276, 26);
            txtTongPhiPhat.TabIndex = 5;
            txtTongPhiPhat.Text = "0 đ";
            txtTongPhiPhat.TextAlign = HorizontalAlignment.Right;
            // 
            // lblTongPhiPhat
            // 
            lblTongPhiPhat.AutoSize = true;
            lblTongPhiPhat.Font = new Font("Segoe UI", 9.75F);
            lblTongPhiPhat.ForeColor = Color.FromArgb(66, 82, 71);
            lblTongPhiPhat.Location = new Point(14, 131);
            lblTongPhiPhat.Name = "lblTongPhiPhat";
            lblTongPhiPhat.Size = new Size(189, 17);
            lblTongPhiPhat.TabIndex = 4;
            lblTongPhiPhat.Text = "Tổng phí phạt (2.000 đ / ngày)";
            // 
            // txtSoCuonTra
            // 
            txtSoCuonTra.BackColor = Color.WhiteSmoke;
            txtSoCuonTra.BorderStyle = BorderStyle.FixedSingle;
            txtSoCuonTra.Location = new Point(14, 95);
            txtSoCuonTra.Name = "txtSoCuonTra";
            txtSoCuonTra.ReadOnly = true;
            txtSoCuonTra.Size = new Size(276, 26);
            txtSoCuonTra.TabIndex = 3;
            txtSoCuonTra.Text = "0";
            // 
            // lblSoCuonTra
            // 
            lblSoCuonTra.AutoSize = true;
            lblSoCuonTra.Font = new Font("Segoe UI", 9.75F);
            lblSoCuonTra.ForeColor = Color.FromArgb(66, 82, 71);
            lblSoCuonTra.Location = new Point(14, 73);
            lblSoCuonTra.Name = "lblSoCuonTra";
            lblSoCuonTra.Size = new Size(80, 17);
            lblSoCuonTra.TabIndex = 2;
            lblSoCuonTra.Text = "Số cuốn trả";
            // 
            // dtpNgayTra
            // 
            dtpNgayTra.CustomFormat = "dd/MM/yyyy";
            dtpNgayTra.Format = DateTimePickerFormat.Custom;
            dtpNgayTra.Location = new Point(14, 37);
            dtpNgayTra.Name = "dtpNgayTra";
            dtpNgayTra.Size = new Size(276, 26);
            dtpNgayTra.TabIndex = 1;
            // 
            // lblNgayTra
            // 
            lblNgayTra.AutoSize = true;
            lblNgayTra.Font = new Font("Segoe UI", 9.75F);
            lblNgayTra.ForeColor = Color.FromArgb(66, 82, 71);
            lblNgayTra.Location = new Point(14, 15);
            lblNgayTra.Name = "lblNgayTra";
            lblNgayTra.Size = new Size(60, 17);
            lblNgayTra.TabIndex = 0;
            lblNgayTra.Text = "Ngày trả";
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
            lblTrangThai.Text = "Đã chọn 0 / 0 cuốn";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTrai
            // 
            pnlTrai.Controls.Add(dgvSachTra);
            pnlTrai.Controls.Add(lblSachTrongPhieu);
            pnlTrai.Controls.Add(dgvPhieuChuaTra);
            pnlTrai.Controls.Add(lblPhieuChuaTra);
            pnlTrai.Dock = DockStyle.Fill;
            pnlTrai.Location = new Point(24, 114);
            pnlTrai.Name = "pnlTrai";
            pnlTrai.Size = new Size(596, 574);
            pnlTrai.TabIndex = 2;
            // 
            // dgvSachTra
            // 
            dgvSachTra.Columns.AddRange(new DataGridViewColumn[] { colChonTra, colTenSach, colSoLuongMuon, colDaTra, colSoLuongTra, colNgayTre });
            dgvSachTra.Dock = DockStyle.Fill;
            dgvSachTra.Location = new Point(0, 290);
            dgvSachTra.Name = "dgvSachTra";
            dgvSachTra.ReadOnly = false;
            dgvSachTra.Size = new Size(596, 284);
            dgvSachTra.TabIndex = 3;
            // 
            // colChonTra
            // 
            colChonTra.DataPropertyName = "ChonTra";
            colChonTra.FillWeight = 45F;
            colChonTra.HeaderText = "Trả";
            colChonTra.Name = "colChonTra";
            // 
            // colTenSach
            // 
            colTenSach.DataPropertyName = "Title";
            colTenSach.FillWeight = 180F;
            colTenSach.HeaderText = "Sách";
            colTenSach.Name = "colTenSach";
            colTenSach.ReadOnly = true;
            // 
            // colSoLuongMuon
            // 
            colSoLuongMuon.DataPropertyName = "Quantity";
            kieuSo.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoLuongMuon.DefaultCellStyle = kieuSo;
            colSoLuongMuon.FillWeight = 75F;
            colSoLuongMuon.HeaderText = "Đã mượn";
            colSoLuongMuon.Name = "colSoLuongMuon";
            colSoLuongMuon.ReadOnly = true;
            // 
            // colDaTra
            // 
            colDaTra.DataPropertyName = "ReturnedQuantity";
            colDaTra.DefaultCellStyle = kieuSo;
            colDaTra.FillWeight = 65F;
            colDaTra.HeaderText = "Đã trả";
            colDaTra.Name = "colDaTra";
            colDaTra.ReadOnly = true;
            // 
            // colSoLuongTra
            // 
            colSoLuongTra.DataPropertyName = "SoLuongTra";
            colSoLuongTra.DefaultCellStyle = kieuSo;
            colSoLuongTra.FillWeight = 70F;
            colSoLuongTra.HeaderText = "SL trả";
            colSoLuongTra.Name = "colSoLuongTra";
            // 
            // colNgayTre
            // 
            colNgayTre.DataPropertyName = "SoNgayTre";
            kieuNgayTre.Alignment = DataGridViewContentAlignment.MiddleRight;
            kieuNgayTre.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
            kieuNgayTre.ForeColor = Color.FromArgb(179, 38, 30);
            colNgayTre.DefaultCellStyle = kieuNgayTre;
            colNgayTre.FillWeight = 75F;
            colNgayTre.HeaderText = "Ngày trễ";
            colNgayTre.Name = "colNgayTre";
            colNgayTre.ReadOnly = true;
            // 
            // lblSachTrongPhieu
            // 
            lblSachTrongPhieu.Dock = DockStyle.Top;
            lblSachTrongPhieu.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSachTrongPhieu.Location = new Point(0, 250);
            lblSachTrongPhieu.Name = "lblSachTrongPhieu";
            lblSachTrongPhieu.Padding = new Padding(0, 0, 0, 6);
            lblSachTrongPhieu.Size = new Size(596, 40);
            lblSachTrongPhieu.TabIndex = 2;
            lblSachTrongPhieu.Text = "Chi tiết sách chưa trả";
            lblSachTrongPhieu.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dgvPhieuChuaTra
            // 
            dgvPhieuChuaTra.Columns.AddRange(new DataGridViewColumn[] { colMaPhieu, colDocGia, colNgayMuon, colHanTra, colTrangThaiPhieu });
            dgvPhieuChuaTra.Dock = DockStyle.Top;
            dgvPhieuChuaTra.Location = new Point(0, 30);
            dgvPhieuChuaTra.Name = "dgvPhieuChuaTra";
            dgvPhieuChuaTra.Size = new Size(596, 220);
            dgvPhieuChuaTra.TabIndex = 1;
            // 
            // colMaPhieu
            // 
            colMaPhieu.DataPropertyName = "BorrowCode";
            colMaPhieu.FillWeight = 58F;
            colMaPhieu.HeaderText = "Phiếu";
            colMaPhieu.Name = "colMaPhieu";
            colMaPhieu.ReadOnly = true;
            // 
            // colDocGia
            // 
            colDocGia.DataPropertyName = "ReaderName";
            colDocGia.FillWeight = 160F;
            colDocGia.HeaderText = "Độc giả";
            colDocGia.Name = "colDocGia";
            colDocGia.ReadOnly = true;
            // 
            // colNgayMuon
            // 
            colNgayMuon.DataPropertyName = "BorrowDate";
            kieuNgay.Format = "dd/MM/yyyy";
            colNgayMuon.DefaultCellStyle = kieuNgay;
            colNgayMuon.FillWeight = 95F;
            colNgayMuon.HeaderText = "Ngày mượn";
            colNgayMuon.Name = "colNgayMuon";
            colNgayMuon.ReadOnly = true;
            // 
            // colHanTra
            // 
            colHanTra.DataPropertyName = "DueDate";
            colHanTra.DefaultCellStyle = kieuNgay;
            colHanTra.FillWeight = 95F;
            colHanTra.HeaderText = "Hạn trả";
            colHanTra.Name = "colHanTra";
            colHanTra.ReadOnly = true;
            // 
            // colTrangThaiPhieu
            // 
            colTrangThaiPhieu.DataPropertyName = "Status";
            colTrangThaiPhieu.FillWeight = 95F;
            colTrangThaiPhieu.HeaderText = "Trạng thái";
            colTrangThaiPhieu.Name = "colTrangThaiPhieu";
            colTrangThaiPhieu.ReadOnly = true;
            // 
            // lblPhieuChuaTra
            // 
            lblPhieuChuaTra.Dock = DockStyle.Top;
            lblPhieuChuaTra.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPhieuChuaTra.Location = new Point(0, 0);
            lblPhieuChuaTra.Name = "lblPhieuChuaTra";
            lblPhieuChuaTra.Padding = new Padding(0, 0, 0, 6);
            lblPhieuChuaTra.Size = new Size(596, 30);
            lblPhieuChuaTra.TabIndex = 0;
            lblPhieuChuaTra.Text = "Danh sách phiếu chưa trả";
            lblPhieuChuaTra.TextAlign = ContentAlignment.BottomLeft;
            // 
            // ucTraSach
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            Controls.Add(pnlTrai);
            Controls.Add(pnlPhai);
            Controls.Add(lblTrangThai);
            Controls.Add(pnlCongCu);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Color.FromArgb(24, 36, 28);
            Name = "ucTraSach";
            Padding = new Padding(24, 20, 24, 0);
            Size = new Size(964, 720);
            pnlCongCu.ResumeLayout(false);
            pnlCongCu.PerformLayout();
            pnlPhai.ResumeLayout(false);
            khungTraSach.ResumeLayout(false);
            khungTraSach.PerformLayout();
            pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSachTra).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuChuaTra).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlCongCu;
        private TextBox txtTuKhoa;
        private ThanhPhan.NutBam btnTimPhieu;
        private Label lblThongTinPhieu;
        private Panel pnlPhai;
        private ThanhPhan.KhungTrang khungTraSach;
        private Label lblNgayTra;
        private DateTimePicker dtpNgayTra;
        private Label lblSoCuonTra;
        private TextBox txtSoCuonTra;
        private Label lblTongPhiPhat;
        private TextBox txtTongPhiPhat;
        private Label lblLyDoPhat;
        private TextBox txtLyDoPhat;
        private CheckBox chkDaThanhToan;
        private ThanhPhan.NutBam btnTraSach;
        private ThanhPhan.NutBam btnLamMoi;
        private Label lblTrangThai;
        private Panel pnlTrai;
        private Label lblPhieuChuaTra;
        private ThanhPhan.BangDuLieu dgvPhieuChuaTra;
        private DataGridViewTextBoxColumn colMaPhieu;
        private DataGridViewTextBoxColumn colDocGia;
        private DataGridViewTextBoxColumn colNgayMuon;
        private DataGridViewTextBoxColumn colHanTra;
        private DataGridViewTextBoxColumn colTrangThaiPhieu;
        private Label lblSachTrongPhieu;
        private ThanhPhan.BangDuLieu dgvSachTra;
        private DataGridViewCheckBoxColumn colChonTra;
        private DataGridViewTextBoxColumn colTenSach;
        private DataGridViewTextBoxColumn colSoLuongMuon;
        private DataGridViewTextBoxColumn colDaTra;
        private DataGridViewTextBoxColumn colSoLuongTra;
        private DataGridViewTextBoxColumn colNgayTre;
    }
}
