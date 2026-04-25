namespace Demo.Forms
{
    partial class FormQuanLyTonKho
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnLoc = new System.Windows.Forms.Button();
            this.dtpLocNgay = new System.Windows.Forms.DateTimePicker();
            this.chkLocNgay = new System.Windows.Forms.CheckBox();
            this.cboChinHanh = new System.Windows.Forms.ComboBox();
            this.lblFilterCN = new System.Windows.Forms.Label();
            this.dgvQuanLy = new System.Windows.Forms.DataGridView();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.lblTonCuoi = new System.Windows.Forms.Label();
            this.numChenhlech = new System.Windows.Forms.NumericUpDown();
            this.lblChenhlech = new System.Windows.Forms.Label();
            this.numXuat = new System.Windows.Forms.NumericUpDown();
            this.lblXuat = new System.Windows.Forms.Label();
            this.numNhap = new System.Windows.Forms.NumericUpDown();
            this.lblNhap = new System.Windows.Forms.Label();
            this.numTonDau = new System.Windows.Forms.NumericUpDown();
            this.lblTonDau = new System.Windows.Forms.Label();
            this.dtpNgayQL = new System.Windows.Forms.DateTimePicker();
            this.lblNgayQL = new System.Windows.Forms.Label();
            this.cboHangHoa = new System.Windows.Forms.ComboBox();
            this.lblHH = new System.Windows.Forms.Label();
            this.cboChinHanhForm = new System.Windows.Forms.ComboBox();
            this.lblCN = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuanLy)).BeginInit();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numChenhlech)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numXuat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNhap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTonDau)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1200, 55);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(200)))), ((int)(((byte)(80)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1200, 55);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📦 QUẢN LÝ TỒN KHO";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilter.Controls.Add(this.btnLoc);
            this.pnlFilter.Controls.Add(this.dtpLocNgay);
            this.pnlFilter.Controls.Add(this.chkLocNgay);
            this.pnlFilter.Controls.Add(this.cboChinHanh);
            this.pnlFilter.Controls.Add(this.lblFilterCN);
            this.pnlFilter.Location = new System.Drawing.Point(10, 65);
            this.pnlFilter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(860, 48);
            this.pnlFilter.TabIndex = 1;
            // 
            // btnLoc
            // 
            this.btnLoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoc.FlatAppearance.BorderSize = 0;
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.ForeColor = System.Drawing.Color.White;
            this.btnLoc.Location = new System.Drawing.Point(604, 10);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(90, 28);
            this.btnLoc.TabIndex = 4;
            this.btnLoc.Text = "🔍 Lọc";
            this.btnLoc.UseVisualStyleBackColor = false;
            // 
            // dtpLocNgay
            // 
            this.dtpLocNgay.Enabled = false;
            this.dtpLocNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLocNgay.Location = new System.Drawing.Point(448, 12);
            this.dtpLocNgay.Name = "dtpLocNgay";
            this.dtpLocNgay.Size = new System.Drawing.Size(140, 23);
            this.dtpLocNgay.TabIndex = 3;
            // 
            // chkLocNgay
            // 
            this.chkLocNgay.Location = new System.Drawing.Point(322, 14);
            this.chkLocNgay.Name = "chkLocNgay";
            this.chkLocNgay.Size = new System.Drawing.Size(120, 22);
            this.chkLocNgay.TabIndex = 2;
            this.chkLocNgay.Text = "Lọc theo ngày:";
            // 
            // cboChinHanh
            // 
            this.cboChinHanh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChinHanh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboChinHanh.FormattingEnabled = true;
            this.cboChinHanh.Location = new System.Drawing.Point(88, 12);
            this.cboChinHanh.Name = "cboChinHanh";
            this.cboChinHanh.Size = new System.Drawing.Size(220, 25);
            this.cboChinHanh.TabIndex = 1;
            // 
            // lblFilterCN
            // 
            this.lblFilterCN.Location = new System.Drawing.Point(10, 14);
            this.lblFilterCN.Name = "lblFilterCN";
            this.lblFilterCN.Size = new System.Drawing.Size(75, 22);
            this.lblFilterCN.TabIndex = 0;
            this.lblFilterCN.Text = "Chi nhánh:";
            this.lblFilterCN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvQuanLy
            // 
            this.dgvQuanLy.AllowUserToAddRows = false;
            this.dgvQuanLy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuanLy.BackgroundColor = System.Drawing.Color.White;
            this.dgvQuanLy.Location = new System.Drawing.Point(10, 123);
            this.dgvQuanLy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvQuanLy.Name = "dgvQuanLy";
            this.dgvQuanLy.ReadOnly = true;
            this.dgvQuanLy.RowHeadersVisible = false;
            this.dgvQuanLy.RowTemplate.Height = 25;
            this.dgvQuanLy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuanLy.Size = new System.Drawing.Size(860, 520);
            this.dgvQuanLy.TabIndex = 2;
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.btnXoa);
            this.pnlForm.Controls.Add(this.btnSua);
            this.pnlForm.Controls.Add(this.btnThem);
            this.pnlForm.Controls.Add(this.lblTonCuoi);
            this.pnlForm.Controls.Add(this.numChenhlech);
            this.pnlForm.Controls.Add(this.lblChenhlech);
            this.pnlForm.Controls.Add(this.numXuat);
            this.pnlForm.Controls.Add(this.lblXuat);
            this.pnlForm.Controls.Add(this.numNhap);
            this.pnlForm.Controls.Add(this.lblNhap);
            this.pnlForm.Controls.Add(this.numTonDau);
            this.pnlForm.Controls.Add(this.lblTonDau);
            this.pnlForm.Controls.Add(this.dtpNgayQL);
            this.pnlForm.Controls.Add(this.lblNgayQL);
            this.pnlForm.Controls.Add(this.cboHangHoa);
            this.pnlForm.Controls.Add(this.lblHH);
            this.pnlForm.Controls.Add(this.cboChinHanhForm);
            this.pnlForm.Controls.Add(this.lblCN);
            this.pnlForm.Location = new System.Drawing.Point(880, 65);
            this.pnlForm.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(310, 580);
            this.pnlForm.TabIndex = 3;
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(10, 505);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(285, 40);
            this.btnXoa.TabIndex = 17;
            this.btnXoa.Text = "🗑 Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(10, 455);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(285, 40);
            this.btnSua.TabIndex = 16;
            this.btnSua.Text = "✏ Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(140)))), ((int)(((byte)(90)))));
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(10, 405);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(285, 40);
            this.btnThem.TabIndex = 15;
            this.btnThem.Text = "➕ Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            // 
            // lblTonCuoi
            // 
            this.lblTonCuoi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTonCuoi.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTonCuoi.Location = new System.Drawing.Point(10, 363);
            this.lblTonCuoi.Name = "lblTonCuoi";
            this.lblTonCuoi.Size = new System.Drawing.Size(285, 30);
            this.lblTonCuoi.TabIndex = 14;
            this.lblTonCuoi.Text = "Tồn cuối: 0";
            // 
            // numChenhlech
            // 
            this.numChenhlech.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numChenhlech.Location = new System.Drawing.Point(10, 325);
            this.numChenhlech.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numChenhlech.Name = "numChenhlech";
            this.numChenhlech.Size = new System.Drawing.Size(285, 25);
            this.numChenhlech.TabIndex = 13;
            // 
            // lblChenhlech
            // 
            this.lblChenhlech.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblChenhlech.ForeColor = System.Drawing.Color.DimGray;
            this.lblChenhlech.Location = new System.Drawing.Point(10, 305);
            this.lblChenhlech.Name = "lblChenhlech";
            this.lblChenhlech.Size = new System.Drawing.Size(285, 18);
            this.lblChenhlech.TabIndex = 12;
            this.lblChenhlech.Text = "Chênh lệch:";
            // 
            // numXuat
            // 
            this.numXuat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numXuat.Location = new System.Drawing.Point(10, 267);
            this.numXuat.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numXuat.Name = "numXuat";
            this.numXuat.Size = new System.Drawing.Size(285, 25);
            this.numXuat.TabIndex = 11;
            // 
            // lblXuat
            // 
            this.lblXuat.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblXuat.ForeColor = System.Drawing.Color.DimGray;
            this.lblXuat.Location = new System.Drawing.Point(10, 247);
            this.lblXuat.Name = "lblXuat";
            this.lblXuat.Size = new System.Drawing.Size(285, 18);
            this.lblXuat.TabIndex = 10;
            this.lblXuat.Text = "Số lượng xuất:";
            // 
            // numNhap
            // 
            this.numNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numNhap.Location = new System.Drawing.Point(10, 209);
            this.numNhap.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numNhap.Name = "numNhap";
            this.numNhap.Size = new System.Drawing.Size(285, 25);
            this.numNhap.TabIndex = 9;
            // 
            // lblNhap
            // 
            this.lblNhap.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhap.ForeColor = System.Drawing.Color.DimGray;
            this.lblNhap.Location = new System.Drawing.Point(10, 189);
            this.lblNhap.Name = "lblNhap";
            this.lblNhap.Size = new System.Drawing.Size(285, 18);
            this.lblNhap.TabIndex = 8;
            this.lblNhap.Text = "Số lượng nhập:";
            // 
            // numTonDau
            // 
            this.numTonDau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numTonDau.Location = new System.Drawing.Point(10, 151);
            this.numTonDau.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numTonDau.Name = "numTonDau";
            this.numTonDau.Size = new System.Drawing.Size(285, 25);
            this.numTonDau.TabIndex = 7;
            // 
            // lblTonDau
            // 
            this.lblTonDau.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTonDau.ForeColor = System.Drawing.Color.DimGray;
            this.lblTonDau.Location = new System.Drawing.Point(10, 131);
            this.lblTonDau.Name = "lblTonDau";
            this.lblTonDau.Size = new System.Drawing.Size(285, 18);
            this.lblTonDau.TabIndex = 6;
            this.lblTonDau.Text = "Tồn đầu:";
            // 
            // dtpNgayQL
            // 
            this.dtpNgayQL.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayQL.Location = new System.Drawing.Point(10, 105);
            this.dtpNgayQL.Name = "dtpNgayQL";
            this.dtpNgayQL.Size = new System.Drawing.Size(285, 23);
            this.dtpNgayQL.TabIndex = 5;
            // 
            // lblNgayQL
            // 
            this.lblNgayQL.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNgayQL.ForeColor = System.Drawing.Color.DimGray;
            this.lblNgayQL.Location = new System.Drawing.Point(10, 85);
            this.lblNgayQL.Name = "lblNgayQL";
            this.lblNgayQL.Size = new System.Drawing.Size(285, 18);
            this.lblNgayQL.TabIndex = 4;
            this.lblNgayQL.Text = "Ngày quản lý:";
            // 
            // cboHangHoa
            // 
            this.cboHangHoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHangHoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboHangHoa.FormattingEnabled = true;
            this.cboHangHoa.Location = new System.Drawing.Point(10, 52);
            this.cboHangHoa.Name = "cboHangHoa";
            this.cboHangHoa.Size = new System.Drawing.Size(285, 25);
            this.cboHangHoa.TabIndex = 3;
            // 
            // lblHH
            // 
            this.lblHH.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblHH.ForeColor = System.Drawing.Color.DimGray;
            this.lblHH.Location = new System.Drawing.Point(10, 32);
            this.lblHH.Name = "lblHH";
            this.lblHH.Size = new System.Drawing.Size(285, 18);
            this.lblHH.TabIndex = 2;
            this.lblHH.Text = "Hàng hóa:";
            // 
            // cboChinHanhForm
            // 
            this.cboChinHanhForm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChinHanhForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboChinHanhForm.FormattingEnabled = true;
            this.cboChinHanhForm.Location = new System.Drawing.Point(10, 31);
            this.cboChinHanhForm.Name = "cboChinHanhForm";
            this.cboChinHanhForm.Size = new System.Drawing.Size(285, 25);
            this.cboChinHanhForm.TabIndex = 1;
            // 
            // lblCN
            // 
            this.lblCN.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblCN.ForeColor = System.Drawing.Color.DimGray;
            this.lblCN.Location = new System.Drawing.Point(10, 11);
            this.lblCN.Name = "lblCN";
            this.lblCN.Size = new System.Drawing.Size(285, 18);
            this.lblCN.TabIndex = 0;
            this.lblCN.Text = "Chi nhánh:";
            // 
            // FormQuanLyTonKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1200, 660);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.dgvQuanLy);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlTop);
            this.Name = "FormQuanLyTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Tồn kho – Katinat";
            this.pnlTop.ResumeLayout(false);
            this.pnlFilter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuanLy)).EndInit();
            this.pnlForm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numChenhlech)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numXuat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNhap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTonDau)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblFilterCN;
        private System.Windows.Forms.ComboBox cboChinHanh;
        private System.Windows.Forms.CheckBox chkLocNgay;
        private System.Windows.Forms.DateTimePicker dtpLocNgay;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.DataGridView dgvQuanLy;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblCN;
        private System.Windows.Forms.ComboBox cboChinHanhForm;
        private System.Windows.Forms.Label lblHH;
        private System.Windows.Forms.ComboBox cboHangHoa;
        private System.Windows.Forms.Label lblNgayQL;
        private System.Windows.Forms.DateTimePicker dtpNgayQL;
        private System.Windows.Forms.Label lblTonDau;
        private System.Windows.Forms.NumericUpDown numTonDau;
        private System.Windows.Forms.Label lblNhap;
        private System.Windows.Forms.NumericUpDown numNhap;
        private System.Windows.Forms.Label lblXuat;
        private System.Windows.Forms.NumericUpDown numXuat;
        private System.Windows.Forms.Label lblChenhlech;
        private System.Windows.Forms.NumericUpDown numChenhlech;
        private System.Windows.Forms.Label lblTonCuoi;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}
