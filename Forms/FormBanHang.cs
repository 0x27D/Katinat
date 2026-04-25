using Demo.BLL;
using Demo.Models;

namespace Demo.Forms
{
    public partial class FormBanHang : Form
    {
        private readonly SanPhamBLL _spBLL = new();
        private readonly KhachHangBLL _khBLL = new();
        private readonly HoaDonBLL _hdBLL = new();
        private readonly NhanVienBLL _nvBLL = new();
        private readonly List<ChiTietHoaDon> _gioHang = new();

        public FormBanHang()
        {
            InitializeComponent();
            LoadData();
            WireEvents();
        }

        private void LoadData()
        {
            var sps = _spBLL.GetAll();

            cboSanPham.DataSource = sps;
            cboSanPham.DisplayMember = "TENSP";
            cboSanPham.ValueMember = "MASP";

            // Load danh sách khách hàng thực có
            RefreshCustomerList();
            cboKhachHang.DisplayMember = "DisplayMember";
            cboKhachHang.ValueMember = "MAKH";
            
            // Bật tìm kiếm thông minh: Cho phép gõ SĐT để tìm nhanh
            cboKhachHang.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboKhachHang.AutoCompleteSource = AutoCompleteSource.ListItems;

            lblMaHDVal.Text = _hdBLL.GenerateMaHD();
            lblDonGiaVal.Text = "0 đ";
            lblTongTien.Text = "Tổng tiền: 0 đ";
            lblTienThua.Text = "Tiền thừa: -- đ";

            // Load danh sách nhân viên
            var nvs = _nvBLL.GetAll();
            cboNhanVien.DataSource = nvs;
            cboNhanVien.DisplayMember = "DisplayName";
            cboNhanVien.ValueMember = "MANV";

            SetupGrid();
        }
        private void RefreshCustomerList()
        {
            var dsKh = _khBLL.GetAll();
            cboKhachHang.DataSource = null;
            cboKhachHang.DataSource = dsKh;
            cboKhachHang.DisplayMember = "DisplayMember";
            cboKhachHang.ValueMember = "MAKH";
        }

        private void SetupGrid()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = _gioHang;
            var headers = new Dictionary<string, string>
            {
                { "MAHD", "Mã HĐ" }, { "MASP", "Mã SP" }, { "TENSP", "Tên SP" },
                { "SLSP", "Số lượng" }, { "DONGIA", "Đơn giá" }, { "THANHTIEN", "Thành tiền" }
            };
            foreach (DataGridViewColumn col in dgvGioHang.Columns)
                if (headers.TryGetValue(col.Name, out var h)) col.HeaderText = h;

            if (dgvGioHang.Columns["MAHD"] != null) dgvGioHang.Columns["MAHD"].Visible = false; // Ẩn mã HĐ vì đã có ở header
            if (dgvGioHang.Columns["DONGIA"] != null)
                dgvGioHang.Columns["DONGIA"].DefaultCellStyle.Format = "N0";
            if (dgvGioHang.Columns["THANHTIEN"] != null)
                dgvGioHang.Columns["THANHTIEN"].DefaultCellStyle.Format = "N0";
        }

        private void WireEvents()
        {
            cboSanPham.SelectedIndexChanged += CboSanPham_SelectedIndexChanged;
            btnThem.Click += BtnThem_Click;
            btnXoaDong.Click += BtnXoaDong_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnThanhToan.Click += BtnThanhToan_Click;
            txtTienNhan.TextChanged += TxtTienNhan_TextChanged;
            btnThemKH.Click += BtnThemKH_Click;
        }

        private void BtnThemKH_Click(object? sender, EventArgs e)
        {
            var f = new FormKhachHang();
            f.ShowDialog();
            RefreshCustomerList(); // Cập nhật lại danh sách sau khi thêm mới
        }

        private void CboSanPham_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is SanPham sp)
                lblDonGiaVal.Text = sp.DONGIA.ToString("N0") + " đ";
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is not SanPham sp) return;
            if (!int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!"); return;
            }

            var existing = _gioHang.FirstOrDefault(x => x.MASP == sp.MASP);
            if (existing != null)
            {
                existing.SLSP += sl;
                existing.THANHTIEN = HoaDonBLL.TinhThanhTien(existing.SLSP, existing.DONGIA);
            }
            else
            {
                _gioHang.Add(new ChiTietHoaDon
                {
                    MAHD = lblMaHDVal.Text,
                    MASP = sp.MASP,
                    TENSP = sp.TENSP,
                    SLSP = sl,
                    DONGIA = (int)sp.DONGIA,
                    THANHTIEN = HoaDonBLL.TinhThanhTien(sl, (int)sp.DONGIA)
                });
            }

            SetupGrid();
            TinhTongTien();
        }

        private void TinhTongTien()
        {
            long sum = _gioHang.Sum(x => (long)x.THANHTIEN);
            lblTongTien.Text = $"Tổng tiền: {sum:N0} đ";
            TxtTienNhan_TextChanged(null, EventArgs.Empty);
        }

        private void BtnXoaDong_Click(object? sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow?.DataBoundItem is ChiTietHoaDon ct)
            {
                _gioHang.Remove(ct);
                SetupGrid();
                TinhTongTien();
            }
        }

        private void BtnLamMoi_Click(object? sender, EventArgs e)
        {
            _gioHang.Clear();
            lblMaHDVal.Text = _hdBLL.GenerateMaHD();
            txtTienNhan.Text = "";
            txtSoLuong.Text = "1";
            SetupGrid();
            TinhTongTien();
        }

        private void TxtTienNhan_TextChanged(object? sender, EventArgs e)
        {
            long sum = _gioHang.Sum(x => (long)x.THANHTIEN);
            if (sum == 0)
            {
                lblTienThua.Text = "Tiền thừa: -- đ";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTienNhan.Text))
            {
                lblTienThua.Text = "Tiền thừa: [Chưa nhập tiền]";
                return;
            }

            if (long.TryParse(txtTienNhan.Text, out long tienNhan))
            {
                if (tienNhan >= sum)
                {
                    lblTienThua.Text = $"Tiền thừa: {(tienNhan - sum):N0} đ";
                    lblTienThua.ForeColor = Color.DarkGreen;
                }
                else
                {
                    lblTienThua.Text = "Tiền thừa: [Khách đưa thiếu]";
                    lblTienThua.ForeColor = Color.Crimson;
                }
            }
            else
            {
                lblTienThua.Text = "Tiền thừa: [Vui lòng nhập số]";
                lblTienThua.ForeColor = Color.OrangeRed;
            }
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            if (_gioHang.Count == 0) { MessageBox.Show("Giỏ hàng rỗng!"); return; }

            int tongTien = _gioHang.Sum(x => x.THANHTIEN);
            int tienNhan = 0;
            if (!string.IsNullOrWhiteSpace(txtTienNhan.Text)) int.TryParse(txtTienNhan.Text, out tienNhan);
            if (tienNhan < tongTien)
            {
                var cf = MessageBox.Show("Khách đưa chưa đủ tiền. Vẫn thanh toán?", "Cảnh báo", MessageBoxButtons.YesNo);
                if (cf == DialogResult.No) return;
            }

            if (cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng hoặc thêm mới khách hàng trước khi thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên thực hiện thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hd = new HoaDon
            {
                MAHD = lblMaHDVal.Text,
                NGAYHD = DateTime.Now, // Lấy ngày giờ thực tế khi nhấn nút
                MANV = cboNhanVien.SelectedValue.ToString()!,
                MAKH = cboKhachHang.SelectedValue.ToString()!,
                MABAN = txtMaBan.Text.Trim(),
                TONGTIEN = tongTien,
                TIENNHAN = tienNhan,
                TIENTHUA = Math.Max(0, tienNhan - tongTien)
            };

            var (ok, err) = _hdBLL.TaoHoaDon(hd, _gioHang, hd.MAKH);
            if (ok)
            {
                MessageBox.Show("✅ Thanh toán thành công!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnLamMoi_Click(sender, e);
            }
            else
            {
                MessageBox.Show($"❌ Lỗi: {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
