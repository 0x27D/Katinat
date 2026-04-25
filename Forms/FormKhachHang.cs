using Demo.BLL;
using Demo.Models;

namespace Demo.Forms
{
    public partial class FormKhachHang : Form
    {
        private readonly KhachHangBLL _bll = new();

        public FormKhachHang()
        {
            InitializeComponent();
            LoadData();
            WireEvents();
        }

        private void LoadData()
        {
            dgvKhachHang.DataSource = _bll.GetAll();
            var headers = new Dictionary<string, string>
            {
                { "MAKH", "Mã KH" }, { "TENKH", "Tên khách hàng" },
                { "DIEMTL", "Điểm KAT" }, { "SDTKH", "Số điện thoại" }
            };
            foreach (DataGridViewColumn col in dgvKhachHang.Columns)
                if (headers.TryGetValue(col.Name, out var h)) col.HeaderText = h;
        }

        private void WireEvents()
        {
            dgvKhachHang.SelectionChanged += DgvKhachHang_SelectionChanged;
            btnThem.Click += (s, e) => PrepareThem();
            btnLuu.Click += BtnLuu_Click;
            btnXoa.Click += BtnXoa_Click;
        }

        private void DgvKhachHang_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow?.DataBoundItem is KhachHang kh)
            {
                txtMaKH.Text = kh.MAKH;
                txtTenKH.Text = kh.TENKH;
                txtSDTKH.Text = kh.SDTKH;
                numDiemTL.Value = kh.DIEMTL;
                txtMaKH.ReadOnly = true;
                txtMaKH.BackColor = Color.FromArgb(240, 240, 240);
            }
        }

        private void PrepareThem()
        {
            txtMaKH.Text = "(Tự động)"; 
            txtTenKH.Text = ""; 
            txtSDTKH.Text = ""; 
            numDiemTL.Value = 0;
            txtMaKH.ReadOnly = true;
            txtMaKH.BackColor = Color.FromArgb(240, 240, 240);
            txtTenKH.Focus();
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            var kh = new KhachHang
            {
                MAKH = txtMaKH.Text.Trim(),
                TENKH = txtTenKH.Text.Trim(),
                SDTKH = txtSDTKH.Text.Trim(),
                DIEMTL = (int)numDiemTL.Value
            };
            // Nếu mã là (Tự động) thì gọi hàm Add, ngược lại gọi Update
            var (ok, err) = txtMaKH.Text == "(Tự động)" ? _bll.Add(kh) : _bll.Update(kh);
            if (ok)
            {
                MessageBox.Show("✅ Lưu thành công!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                txtMaKH.Text = kh.MAKH; // Cập nhật lại mã thực tế vừa sinh ra
                txtMaKH.ReadOnly = true;
                txtMaKH.BackColor = Color.FromArgb(240, 240, 240);
            }
            else MessageBox.Show($"❌ {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text)) return;
            if (MessageBox.Show($"Xóa khách hàng '{txtTenKH.Text}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var (ok, err) = _bll.Delete(txtMaKH.Text.Trim());
                if (ok) { MessageBox.Show("✅ Xóa thành công!"); LoadData(); txtMaKH.Text = ""; txtTenKH.Text = ""; }
                else MessageBox.Show($"❌ {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
