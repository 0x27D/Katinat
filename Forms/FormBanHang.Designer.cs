namespace Demo.Forms
{
    partial class FormBanHang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblTitle = new Label();
            pnlLeft = new Panel();
            btnThem = new Button();
            lblDonGiaVal = new Label();
            lblDonGia = new Label();
            txtSoLuong = new TextBox();
            lblSoLuong = new Label();
            cboSanPham = new ComboBox();
            lblSanPham = new Label();
            lblSepSP = new Label();
            txtMaBan = new TextBox();
            lblMaBan = new Label();
            cboNhanVien = new ComboBox();
            lblMaNV = new Label();
            cboKhachHang = new ComboBox();
            lblKhachHang = new Label();
            dtpNgay = new DateTimePicker();
            lblNgay = new Label();
            lblMaHDVal = new Label();
            lblMaHD = new Label();
            pnlRight = new Panel();
            btnLamMoi = new Button();
            btnXoaDong = new Button();
            btnThanhToan = new Button();
            lblTienThua = new Label();
            txtTienNhan = new TextBox();
            lblTienNhanLbl = new Label();
            lblTongTien = new Label();
            dgvGioHang = new DataGridView();
            btnThemKH = new Button();
            pnlTop.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(26, 35, 50);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(990, 55);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(255, 200, 80);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(990, 55);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "FORM BÁN HÀNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLeft
            // 
            pnlLeft.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlLeft.BackColor = Color.White;
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Controls.Add(btnThem);
            pnlLeft.Controls.Add(lblDonGiaVal);
            pnlLeft.Controls.Add(lblDonGia);
            pnlLeft.Controls.Add(txtSoLuong);
            pnlLeft.Controls.Add(lblSoLuong);
            pnlLeft.Controls.Add(cboSanPham);
            pnlLeft.Controls.Add(lblSanPham);
            pnlLeft.Controls.Add(lblSepSP);
            pnlLeft.Controls.Add(txtMaBan);
            pnlLeft.Controls.Add(lblMaBan);
            pnlLeft.Controls.Add(cboNhanVien);
            pnlLeft.Controls.Add(lblMaNV);
            pnlLeft.Controls.Add(cboKhachHang);
            pnlLeft.Controls.Add(lblKhachHang);
            pnlLeft.Controls.Add(dtpNgay);
            pnlLeft.Controls.Add(lblNgay);
            pnlLeft.Controls.Add(lblMaHDVal);
            pnlLeft.Controls.Add(lblMaHD);
            pnlLeft.Controls.Add(btnThemKH);
            pnlLeft.Location = new Point(10, 65);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(310, 600);
            pnlLeft.TabIndex = 1;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(40, 140, 90);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(10, 521);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(285, 38);
            btnThem.TabIndex = 17;
            btnThem.Text = "THÊM VÀO GIỎ";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // lblDonGiaVal
            // 
            lblDonGiaVal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblDonGiaVal.ForeColor = Color.DarkGreen;
            lblDonGiaVal.Location = new Point(10, 489);
            lblDonGiaVal.Name = "lblDonGiaVal";
            lblDonGiaVal.Size = new Size(285, 24);
            lblDonGiaVal.TabIndex = 16;
            // 
            // lblDonGia
            // 
            lblDonGia.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblDonGia.ForeColor = Color.DimGray;
            lblDonGia.Location = new Point(10, 469);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(285, 18);
            lblDonGia.TabIndex = 15;
            lblDonGia.Text = "Đơn giá:";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtSoLuong.Location = new Point(10, 431);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(285, 25);
            txtSoLuong.TabIndex = 14;
            txtSoLuong.Text = "1";
            // 
            // lblSoLuong
            // 
            lblSoLuong.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSoLuong.ForeColor = Color.DimGray;
            lblSoLuong.Location = new Point(10, 411);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(285, 18);
            lblSoLuong.TabIndex = 13;
            lblSoLuong.Text = "Số lượng:";
            // 
            // cboSanPham
            // 
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(10, 375);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(285, 25);
            cboSanPham.TabIndex = 12;
            // 
            // lblSanPham
            // 
            lblSanPham.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSanPham.ForeColor = Color.DimGray;
            lblSanPham.Location = new Point(10, 355);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(285, 18);
            lblSanPham.TabIndex = 11;
            lblSanPham.Text = "Sản phẩm:";
            // 
            // lblSepSP
            // 
            lblSepSP.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSepSP.ForeColor = Color.Gray;
            lblSepSP.Location = new Point(10, 327);
            lblSepSP.Name = "lblSepSP";
            lblSepSP.Size = new Size(285, 22);
            lblSepSP.TabIndex = 10;
            lblSepSP.Text = "── Thêm sản phẩm ──";
            lblSepSP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtMaBan
            // 
            txtMaBan.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtMaBan.Location = new Point(10, 287);
            txtMaBan.Name = "txtMaBan";
            txtMaBan.Size = new Size(285, 25);
            txtMaBan.TabIndex = 9;
            txtMaBan.Text = "T01";
            // 
            // lblMaBan
            // 
            lblMaBan.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblMaBan.ForeColor = Color.DimGray;
            lblMaBan.Location = new Point(10, 267);
            lblMaBan.Name = "lblMaBan";
            lblMaBan.Size = new Size(285, 18);
            lblMaBan.TabIndex = 8;
            lblMaBan.Text = "Mã bàn:";
            // 
            // cboNhanVien
            // 
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(10, 231);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(285, 25);
            cboNhanVien.TabIndex = 7;
            // 
            // lblMaNV
            // 
            lblMaNV.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblMaNV.ForeColor = Color.DimGray;
            lblMaNV.Location = new Point(10, 211);
            lblMaNV.Name = "lblMaNV";
            lblMaNV.Size = new Size(285, 18);
            lblMaNV.TabIndex = 6;
            lblMaNV.Text = "Nhân viên:";
            // 
            // cboKhachHang
            // 
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDown;
            cboKhachHang.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(10, 175);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(245, 25);
            cboKhachHang.TabIndex = 5;
            // 
            // btnThemKH
            // 
            btnThemKH.BackColor = Color.FromArgb(26, 100, 180);
            btnThemKH.Cursor = Cursors.Hand;
            btnThemKH.FlatAppearance.BorderSize = 0;
            btnThemKH.FlatStyle = FlatStyle.Flat;
            btnThemKH.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnThemKH.ForeColor = Color.White;
            btnThemKH.Location = new Point(260, 174);
            btnThemKH.Name = "btnThemKH";
            btnThemKH.Size = new Size(35, 27);
            btnThemKH.TabIndex = 18;
            btnThemKH.Text = "+";
            btnThemKH.UseVisualStyleBackColor = false;
            // 
            // lblKhachHang
            // 
            lblKhachHang.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblKhachHang.ForeColor = Color.DimGray;
            lblKhachHang.Location = new Point(10, 155);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(285, 18);
            lblKhachHang.TabIndex = 4;
            lblKhachHang.Text = "Khách hàng:";
            // 
            // dtpNgay
            // 
            dtpNgay.Enabled = false;
            dtpNgay.Format = DateTimePickerFormat.Short;
            dtpNgay.Location = new Point(10, 119);
            dtpNgay.Name = "dtpNgay";
            dtpNgay.Size = new Size(285, 23);
            dtpNgay.TabIndex = 3;
            // 
            // lblNgay
            // 
            lblNgay.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblNgay.ForeColor = Color.DimGray;
            lblNgay.Location = new Point(10, 99);
            lblNgay.Name = "lblNgay";
            lblNgay.Size = new Size(285, 18);
            lblNgay.TabIndex = 2;
            lblNgay.Text = "Ngày:";
            // 
            // lblMaHDVal
            // 
            lblMaHDVal.BorderStyle = BorderStyle.FixedSingle;
            lblMaHDVal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblMaHDVal.ForeColor = Color.FromArgb(26, 100, 180);
            lblMaHDVal.Location = new Point(10, 53);
            lblMaHDVal.Name = "lblMaHDVal";
            lblMaHDVal.Size = new Size(285, 28);
            lblMaHDVal.TabIndex = 1;
            // 
            // lblMaHD
            // 
            lblMaHD.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblMaHD.ForeColor = Color.DimGray;
            lblMaHD.Location = new Point(10, 25);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new Size(285, 18);
            lblMaHD.TabIndex = 0;
            lblMaHD.Text = "Mã hóa đơn:";
            // 
            // pnlRight
            // 
            pnlRight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlRight.BackColor = Color.White;
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(btnLamMoi);
            pnlRight.Controls.Add(btnXoaDong);
            pnlRight.Controls.Add(btnThanhToan);
            pnlRight.Controls.Add(lblTienThua);
            pnlRight.Controls.Add(txtTienNhan);
            pnlRight.Controls.Add(lblTienNhanLbl);
            pnlRight.Controls.Add(lblTongTien);
            pnlRight.Controls.Add(dgvGioHang);
            pnlRight.Location = new Point(330, 65);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(640, 600);
            pnlRight.TabIndex = 2;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLamMoi.BackColor = Color.FromArgb(100, 110, 130);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(448, 522);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(180, 42);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "LÀM MỚI";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnXoaDong
            // 
            btnXoaDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXoaDong.BackColor = Color.FromArgb(190, 60, 60);
            btnXoaDong.Cursor = Cursors.Hand;
            btnXoaDong.FlatAppearance.BorderSize = 0;
            btnXoaDong.FlatStyle = FlatStyle.Flat;
            btnXoaDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnXoaDong.ForeColor = Color.White;
            btnXoaDong.Location = new Point(262, 522);
            btnXoaDong.Name = "btnXoaDong";
            btnXoaDong.Size = new Size(180, 42);
            btnXoaDong.TabIndex = 6;
            btnXoaDong.Text = "XÓA DÒNG";
            btnXoaDong.UseVisualStyleBackColor = false;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnThanhToan.BackColor = Color.FromArgb(26, 100, 180);
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(8, 522);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(248, 42);
            btnThanhToan.TabIndex = 5;
            btnThanhToan.Text = "THANH TOÁN";
            btnThanhToan.TextAlign = ContentAlignment.MiddleCenter;
            btnThanhToan.UseVisualStyleBackColor = false;
            // 
            // lblTienThua
            // 
            lblTienThua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTienThua.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblTienThua.ForeColor = Color.DarkGreen;
            lblTienThua.Location = new Point(8, 484);
            lblTienThua.Name = "lblTienThua";
            lblTienThua.Size = new Size(622, 28);
            lblTienThua.TabIndex = 4;
            lblTienThua.Text = "Tiền thừa: -- đ";
            // 
            // txtTienNhan
            // 
            txtTienNhan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtTienNhan.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            txtTienNhan.Location = new Point(205, 448);
            txtTienNhan.Name = "txtTienNhan";
            txtTienNhan.Size = new Size(180, 27);
            txtTienNhan.TabIndex = 3;
            // 
            // lblTienNhanLbl
            // 
            lblTienNhanLbl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTienNhanLbl.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblTienNhanLbl.Location = new Point(8, 448);
            lblTienNhanLbl.Name = "lblTienNhanLbl";
            lblTienNhanLbl.Size = new Size(190, 26);
            lblTienNhanLbl.TabIndex = 2;
            lblTienNhanLbl.Text = "Tiền khách đưa (đ):";
            lblTienNhanLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTongTien.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            lblTongTien.ForeColor = Color.FromArgb(26, 35, 50);
            lblTongTien.Location = new Point(8, 408);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(622, 32);
            lblTongTien.TabIndex = 1;
            lblTongTien.Text = "Tổng tiền: 0 đ";
            // 
            // dgvGioHang
            // 
            dgvGioHang.AllowUserToAddRows = false;
            dgvGioHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.BackgroundColor = Color.White;
            dgvGioHang.BorderStyle = BorderStyle.None;
            dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGioHang.Location = new Point(8, 10);
            dgvGioHang.Name = "dgvGioHang";
            dgvGioHang.ReadOnly = true;
            dgvGioHang.RowHeadersVisible = false;
            dgvGioHang.RowTemplate.Height = 25;
            dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGioHang.Size = new Size(622, 390);
            dgvGioHang.TabIndex = 0;
            // 
            // FormBanHang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 250);
            ClientSize = new Size(990, 680);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Controls.Add(pnlTop);
            Name = "FormBanHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bán Hàng – Katinat";
            pnlTop.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblMaHD;
        private System.Windows.Forms.Label lblMaHDVal;
        private System.Windows.Forms.Label lblNgay;
        private System.Windows.Forms.DateTimePicker dtpNgay;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblMaNV;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label lblMaBan;
        private System.Windows.Forms.TextBox txtMaBan;
        private System.Windows.Forms.Label lblSepSP;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.Label lblDonGiaVal;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblTienNhanLbl;
        private System.Windows.Forms.TextBox txtTienNhan;
        private System.Windows.Forms.Label lblTienThua;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnXoaDong;
        private System.Windows.Forms.Button btnThemKH;
        private System.Windows.Forms.Button btnLamMoi;
    }
}
