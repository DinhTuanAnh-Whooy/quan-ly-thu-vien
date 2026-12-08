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
            DataGridViewCellStyle kieuSo = new DataGridViewCellStyle();
            DataGridViewCellStyle kieuNgayTre = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlCongCu = new Panel();
            lblThongTinPhieu = new Label();
            btnTimPhieu = new ThanhPhan.NutBam();
            txtMaPhieu = new TextBox();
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
            dgvSachTra = new ThanhPhan.BangDuLieu();
            colChonTra = new DataGridViewCheckBoxColumn();
            colTenSach = new DataGridViewTextBoxColumn();
            colSoLuongMuon = new DataGridViewTextBoxColumn();
            colDaTra = new DataGridViewTextBoxColumn();
            colSoLuongTra = new DataGridViewTextBoxColumn();
            colNgayTre = new DataGridViewTextBoxColumn();
            pnlCongCu.SuspendLayout();
            pnlPhai.SuspendLayout();
            khungTraSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSachTra).BeginInit();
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
            pnlCongCu.Controls.Add(txtMaPhieu);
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
            lblThongTinPhieu.Location = new Point(352, 12);
            lblThongTinPhieu.Name = "lblThongTinPhieu";
            lblThongTinPhieu.Size = new Size(118, 19);
            lblThongTinPhieu.TabIndex = 2;
            lblThongTinPhieu.Text = "Chưa chọn phiếu";
            // 
            // btnTimPhieu
            // 
            btnTimPhieu.Kieu = ThanhPhan.KieuNut.Phu;
            btnTimPhieu.Location = new Point(234, 5);
            btnTimPhieu.Name = "btnTimPhieu";
            btnTimPhieu.Size = new Size(104, 34);
            btnTimPhieu.TabIndex = 1;
            btnTimPhieu.Text = "Tìm phiếu";
            // 
            // txtMaPhieu
            // 
            txtMaPhieu.BorderStyle = BorderStyle.FixedSingle;
            txtMaPhieu.Location = new Point(0, 8);
            txtMaPhieu.Name = "txtMaPhieu";
            txtMaPhieu.PlaceholderText = "Nhập mã phiếu (VD: 1)";
            txtMaPhieu.Size = new Size(224, 26);
            txtMaPhieu.TabIndex = 0;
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
            // dgvSachTra
            // 
            dgvSachTra.Columns.AddRange(new DataGridViewColumn[] { colChonTra, colTenSach, colSoLuongMuon, colDaTra, colSoLuongTra, colNgayTre });
            dgvSachTra.Dock = DockStyle.Fill;
            dgvSachTra.Location = new Point(24, 114);
            dgvSachTra.Name = "dgvSachTra";
            dgvSachTra.ReadOnly = false;
            dgvSachTra.Size = new Size(596, 574);
            dgvSachTra.TabIndex = 2;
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
            // ucTraSach
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 247);
            Controls.Add(dgvSachTra);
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
            ((System.ComponentModel.ISupportInitialize)dgvSachTra).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlCongCu;
        private TextBox txtMaPhieu;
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
        private ThanhPhan.BangDuLieu dgvSachTra;
        private DataGridViewCheckBoxColumn colChonTra;
        private DataGridViewTextBoxColumn colTenSach;
        private DataGridViewTextBoxColumn colSoLuongMuon;
        private DataGridViewTextBoxColumn colDaTra;
        private DataGridViewTextBoxColumn colSoLuongTra;
        private DataGridViewTextBoxColumn colNgayTre;
    }
}
