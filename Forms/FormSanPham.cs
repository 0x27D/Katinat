using Demo.BLL;
using Demo.Models;

namespace Demo.Forms
{
    public partial class FormSanPham : Form
    {
        private readonly SanPhamBLL _bll = new();

        public FormSanPham()
        {
            InitializeComponent();
            LoadData();
            WireEvents();
        }

        private void LoadData()
        {
            dgvSanPham.DataSource = _bll.GetAll();
            var headers = new Dictionary<string, string> { { "MASP", "Mã SP" }, { "TENSP", "Tên sản phẩm" }, { "DONGIA", "Đơn giá (đ)" } };
            foreach (DataGridViewColumn col in dgvSanPham.Columns)
                if (headers.TryGetValue(col.Name, out var h)) col.HeaderText = h;
            dgvSanPham.Columns["DONGIA"].DefaultCellStyle.Format = "N0";
        }

        private void WireEvents()
        {
            dgvSanPham.SelectionChanged += Dgv_SelectionChanged;
            btnThem.Click += (s, e) => PrepareThem();
            btnLuu.Click += BtnLuu_Click;
            btnXoa.Click += BtnXoa_Click;
        }

        private void Dgv_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow?.DataBoundItem is SanPham sp)
            {
                txtMaSP.Text = sp.MASP;
                txtTenSP.Text = sp.TENSP;
                numDonGia.Value = sp.DONGIA;
                txtMaSP.ReadOnly = true;
                txtMaSP.BackColor = Color.FromArgb(240, 240, 240);
            }
        }

        private void PrepareThem()
        {
            txtMaSP.Text = "(Tự động)"; 
            txtTenSP.Text = ""; 
            numDonGia.Value = 10000;
            txtMaSP.ReadOnly = true; // Luôn để ReadOnly vì SQL tự sinh
            txtMaSP.BackColor = Color.FromArgb(240, 240, 240);
            txtTenSP.Focus();
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            var sp = new SanPham { MASP = txtMaSP.Text.Trim(), TENSP = txtTenSP.Text.Trim(), DONGIA = (int)numDonGia.Value };
            var (ok, err) = txtMaSP.Text == "(Tự động)" ? _bll.Add(sp) : _bll.Update(sp);
            if (ok)
            {
                MessageBox.Show("✅ Lưu thành công!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                txtMaSP.Text = sp.MASP; // Cập nhật lại mã thực tế
                txtMaSP.ReadOnly = true;
                txtMaSP.BackColor = Color.FromArgb(240, 240, 240);
            }
            else MessageBox.Show($"❌ {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text)) return;
            if (MessageBox.Show($"Xóa SP '{txtTenSP.Text}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var (ok, err) = _bll.Delete(txtMaSP.Text.Trim());
                if (ok) { MessageBox.Show("✅ Xóa thành công!"); LoadData(); txtMaSP.Text = ""; txtTenSP.Text = ""; }
                else MessageBox.Show($"❌ {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
