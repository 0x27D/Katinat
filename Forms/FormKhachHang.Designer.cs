namespace Demo.Forms
{
    partial class FormKhachHang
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
            dgvKhachHang = new DataGridView();
            pnlForm = new Panel();
            btnXoa = new Button();
            btnLuu = new Button();
            btnThem = new Button();
            numDiemTL = new NumericUpDown();
            lblDiemTL = new Label();
            txtSDTKH = new TextBox();
            lblSDTKH = new Label();
            txtTenKH = new TextBox();
            lblTenKH = new Label();
            txtMaKH = new TextBox();
            lblMaKH = new Label();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDiemTL).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(26, 35, 50);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1020, 55);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(255, 200, 80);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1020, 55);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "👤 QUẢN LÝ KHÁCH HÀNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.BackgroundColor = Color.White;
            dgvKhachHang.Location = new Point(10, 65);
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.RowTemplate.Height = 25;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(680, 580);
            dgvKhachHang.TabIndex = 1;
            // 
            // pnlForm
            // 
            pnlForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlForm.BackColor = Color.White;
            pnlForm.BorderStyle = BorderStyle.FixedSingle;
            pnlForm.Controls.Add(btnXoa);
            pnlForm.Controls.Add(btnLuu);
            pnlForm.Controls.Add(btnThem);
            pnlForm.Controls.Add(numDiemTL);
            pnlForm.Controls.Add(lblDiemTL);
            pnlForm.Controls.Add(txtSDTKH);
            pnlForm.Controls.Add(lblSDTKH);
            pnlForm.Controls.Add(txtTenKH);
            pnlForm.Controls.Add(lblTenKH);
            pnlForm.Controls.Add(txtMaKH);
            pnlForm.Controls.Add(lblMaKH);
            pnlForm.Location = new Point(700, 65);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(310, 390);
            pnlForm.TabIndex = 2;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(190, 60, 60);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(12, 334);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(285, 40);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "🗑 Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(40, 140, 90);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(12, 284);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(285, 40);
            btnLuu.TabIndex = 9;
            btnLuu.Text = "💾 Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(26, 100, 180);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(12, 234);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(285, 40);
            btnThem.TabIndex = 8;
            btnThem.Text = "➕ Thêm mới";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // numDiemTL
            // 
            numDiemTL.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            numDiemTL.Location = new Point(12, 186);
            numDiemTL.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numDiemTL.Name = "numDiemTL";
            numDiemTL.Size = new Size(285, 25);
            numDiemTL.TabIndex = 7;
            // 
            // lblDiemTL
            // 
            lblDiemTL.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblDiemTL.ForeColor = Color.DimGray;
            lblDiemTL.Location = new Point(12, 166);
            lblDiemTL.Name = "lblDiemTL";
            lblDiemTL.Size = new Size(285, 18);
            lblDiemTL.TabIndex = 6;
            lblDiemTL.Text = "Điểm tích lũy (KAT):";
            // 
            // txtSDTKH
            // 
            txtSDTKH.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtSDTKH.Location = new Point(12, 138);
            txtSDTKH.Name = "txtSDTKH";
            txtSDTKH.Size = new Size(285, 25);
            txtSDTKH.TabIndex = 5;
            // 
            // lblSDTKH
            // 
            lblSDTKH.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSDTKH.ForeColor = Color.DimGray;
            lblSDTKH.Location = new Point(12, 118);
            lblSDTKH.Name = "lblSDTKH";
            lblSDTKH.Size = new Size(285, 18);
            lblSDTKH.TabIndex = 4;
            lblSDTKH.Text = "Số điện thoại:";
            // 
            // txtTenKH
            // 
            txtTenKH.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtTenKH.Location = new Point(12, 90);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(285, 25);
            txtTenKH.TabIndex = 3;
            // 
            // lblTenKH
            // 
            lblTenKH.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblTenKH.ForeColor = Color.DimGray;
            lblTenKH.Location = new Point(12, 70);
            lblTenKH.Name = "lblTenKH";
            lblTenKH.Size = new Size(285, 18);
            lblTenKH.TabIndex = 2;
            lblTenKH.Text = "Tên khách hàng:";
            // 
            // txtMaKH
            // 
            txtMaKH.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtMaKH.Location = new Point(12, 42);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.ReadOnly = true;
            txtMaKH.Size = new Size(285, 25);
            txtMaKH.TabIndex = 1;
            // 
            // lblMaKH
            // 
            lblMaKH.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblMaKH.ForeColor = Color.DimGray;
            lblMaKH.Location = new Point(12, 22);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Size = new Size(285, 18);
            lblMaKH.TabIndex = 0;
            lblMaKH.Text = "Mã khách hàng:";
            // 
            // FormKhachHang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 250);
            ClientSize = new Size(1020, 660);
            Controls.Add(pnlForm);
            Controls.Add(dgvKhachHang);
            Controls.Add(pnlTop);
            Name = "FormKhachHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khách hàng – Katinat";
            pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDiemTL).EndInit();
            ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvKhachHang;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblMaKH;
        private System.Windows.Forms.TextBox txtMaKH;
        private System.Windows.Forms.Label lblTenKH;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.Label lblSDTKH;
        private System.Windows.Forms.TextBox txtSDTKH;
        private System.Windows.Forms.Label lblDiemTL;
        private System.Windows.Forms.NumericUpDown numDiemTL;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
    }
}
