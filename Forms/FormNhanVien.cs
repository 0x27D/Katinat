using Demo.BLL;
using Demo.Models;

namespace Demo.Forms
{
    public partial class FormNhanVien : Form
    {
        private readonly NhanVienBLL _bll = new();
        private readonly ChiNhanhBLL _cnBLL = new();

        public FormNhanVien()
        {
            InitializeComponent();
            LoadData();
            WireEvents();
        }

        private void LoadData()
        {
            dgvNhanVien.DataSource = _bll.GetAll();
            var headers = new Dictionary<string, string>
            {
                { "MANV", "Mã NV" }, { "TENNV", "Họ tên" }, { "GT", "Giới tính" },
                { "NGSINH", "Ngày sinh" }, { "DCHI", "Địa chỉ" },
                { "SDTNV", "SĐT" }, { "MACN", "Chi nhánh" }
            };
            foreach (DataGridViewColumn col in dgvNhanVien.Columns)
                if (headers.TryGetValue(col.Name, out var h)) col.HeaderText = h;

            // Load Chi nhánh
            cboChiNhanh.DataSource = _cnBLL.GetAll();
            cboChiNhanh.DisplayMember = "DisplayName";
            cboChiNhanh.ValueMember = "MACN";
        }

        private void WireEvents()
        {
            dgvNhanVien.SelectionChanged += DgvNhanVien_SelectionChanged;
            btnThem.Click += (s, e) => PrepareThem();
            btnLuu.Click += BtnLuu_Click;
            btnXoa.Click += BtnXoa_Click;
        }

        private void DgvNhanVien_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow?.DataBoundItem is NhanVien nv)
            {
                txtMaNV.Text = nv.MANV;
                txtTenNV.Text = nv.TENNV;
                cboGioiTinh.Text = nv.GT;
                dtpNgaySinh.Value = nv.NGSINH;
                txtDiaChi.Text = nv.DCHI;
                txtSDTNV.Text = nv.SDTNV;
                cboChiNhanh.SelectedValue = nv.MACN;
                txtMaNV.ReadOnly = true;
                txtMaNV.BackColor = Color.FromArgb(240, 240, 240);
            }
        }

        private void PrepareThem()
        {
            txtMaNV.Text = "(Tự động)"; 
            txtTenNV.Text = ""; txtDiaChi.Text = "";
            txtSDTNV.Text = ""; 
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
            txtMaNV.ReadOnly = true; // Luôn để ReadOnly vì SQL tự sinh
            txtMaNV.BackColor = Color.FromArgb(240, 240, 240);
            txtTenNV.Focus();
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            var nv = new NhanVien
            {
                MANV = txtMaNV.Text.Trim(),
                TENNV = txtTenNV.Text.Trim(),
                GT = cboGioiTinh.Text,
                NGSINH = dtpNgaySinh.Value.Date,
                DCHI = txtDiaChi.Text.Trim(),
                SDTNV = txtSDTNV.Text.Trim(),
                MACN = cboChiNhanh.SelectedValue?.ToString() ?? ""
            };
            var (ok, err) = txtMaNV.Text == "(Tự động)" ? _bll.Add(nv) : _bll.Update(nv);
            if (ok)
            {
                MessageBox.Show("✅ Lưu thành công!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                txtMaNV.Text = nv.MANV;
                txtMaNV.ReadOnly = true;
                txtMaNV.BackColor = Color.FromArgb(240, 240, 240);
            }
            else MessageBox.Show($"❌ {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text)) return;
            if (MessageBox.Show($"Xóa nhân viên '{txtTenNV.Text}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var (ok, err) = _bll.Delete(txtMaNV.Text.Trim());
                if (ok) { MessageBox.Show("✅ Xóa thành công!"); LoadData(); txtMaNV.Text = ""; txtTenNV.Text = ""; }
                else MessageBox.Show($"❌ {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
