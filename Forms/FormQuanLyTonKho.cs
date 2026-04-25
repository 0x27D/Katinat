using Demo.BLL;
using Demo.Models;

namespace Demo.Forms
{
    public partial class FormQuanLyTonKho : Form
    {
        private readonly QuanLyBLL _bll = new();

        public FormQuanLyTonKho()
        {
            InitializeComponent();
            LoadData();
            WireEvents();
        }

        private void LoadData()
        {
            var chinHanhs = _bll.GetAllChinHanh();
            var hangHoas = _bll.GetAllHangHoa();

            var filterCN = chinHanhs.ToList(); filterCN.Insert(0, new ChinHanh { MACN = "", TENCN = "--- Tất cả ---" });
            cboChinHanh.DataSource = filterCN;
            cboChinHanh.DisplayMember = "TENCN";
            cboChinHanh.ValueMember = "MACN";

            cboChinHanhForm.DataSource = chinHanhs;
            cboChinHanhForm.DisplayMember = "TENCN";
            cboChinHanhForm.ValueMember = "MACN";

            var formHH = hangHoas.ToList();
            if (formHH.Count > 0)
            {
                cboHangHoa.DataSource = formHH;
                cboHangHoa.DisplayMember = "TENHH";
                cboHangHoa.ValueMember = "MAHH";
            }

            dgvQuanLy.DataSource = _bll.GetAll();
            FormatGrid();
        }

        private void FormatGrid()
        {
            var headers = new Dictionary<string, string>
            {
                { "MACN", "Chi nhánh" }, { "MAHH", "Mã HH" }, { "NGAYQL", "Ngày QL" },
                { "TONDAU", "Tồn đầu" }, { "NHAP", "Nhập" }, { "XUAT", "Xuất" },
                { "CHENHLECH", "Chênh lệch" }, { "TONCUOI", "Tồn cuối" }
            };
            foreach (DataGridViewColumn col in dgvQuanLy.Columns)
                if (headers.TryGetValue(col.Name, out var h)) col.HeaderText = h;
        }

        private void WireEvents()
        {
            btnLoc.Click += BtnLoc_Click;
            chkLocNgay.CheckedChanged += (s, e) => dtpLocNgay.Enabled = chkLocNgay.Checked;
            dgvQuanLy.SelectionChanged += DgvQuanLy_SelectionChanged;

            numTonDau.ValueChanged += (s, e) => CalcTonCuoi();
            numNhap.ValueChanged += (s, e) => CalcTonCuoi();
            numXuat.ValueChanged += (s, e) => CalcTonCuoi();

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
        }

        private void BtnLoc_Click(object? sender, EventArgs e)
        {
            string macn = cboChinHanh.SelectedValue?.ToString() ?? "";
            DateTime? ngay = chkLocNgay.Checked ? dtpLocNgay.Value.Date : null;

            dgvQuanLy.DataSource = _bll.GetAll(macn, ngay);
        }

        private void CalcTonCuoi()
        {
            var cuoi = QuanLyBLL.TinhTonCuoi((int)numTonDau.Value, (int)numNhap.Value, (int)numXuat.Value);
            lblTonCuoi.Text = $"Tồn cuối: {cuoi}";
        }

        private void DgvQuanLy_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvQuanLy.CurrentRow?.DataBoundItem is QuanLy ql)
            {
                cboChinHanhForm.SelectedValue = ql.MACN;
                cboHangHoa.SelectedValue = ql.MAHH;
                dtpNgayQL.Value = ql.NGAYQL;
                numTonDau.Value = ql.TONDAU;
                numNhap.Value = ql.NHAP;
                numXuat.Value = ql.XUAT;
                numChenhlech.Value = ql.CHENHLECH;
                
                cboChinHanhForm.Enabled = false;
                cboHangHoa.Enabled = false;
                dtpNgayQL.Enabled = false;
            }
        }

        private QuanLy BuildModel() => new QuanLy
        {
            MACN = cboChinHanhForm.SelectedValue?.ToString() ?? "",
            MAHH = cboHangHoa.SelectedValue?.ToString() ?? "",
            NGAYQL = dtpNgayQL.Value.Date,
            TONDAU = (int)numTonDau.Value,
            NHAP = (int)numNhap.Value,
            XUAT = (int)numXuat.Value,
            CHENHLECH = (int)numChenhlech.Value
        };

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (!cboChinHanhForm.Enabled)
            {
                cboChinHanhForm.Enabled = true; cboHangHoa.Enabled = true; dtpNgayQL.Enabled = true;
                numTonDau.Value = 0; numNhap.Value = 0; numXuat.Value = 0; numChenhlech.Value = 0;
                MessageBox.Show("Hãy nhập thông tin mới và nhấn nút này thêm một lần để lưu.");
                return;
            }
            var (ok, err) = _bll.Save(BuildModel());
            if (ok) { MessageBox.Show("✅ Thêm thành công!"); LoadData(); } else MessageBox.Show($"❌ {err}", "Lỗi");
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (cboChinHanhForm.Enabled) { MessageBox.Show("Vui lòng chọn một bản ghi từ danh sách để sửa."); return; }
            var (ok, err) = _bll.Save(BuildModel());
            if (ok) { MessageBox.Show("✅ Cập nhật thành công!"); LoadData(); } else MessageBox.Show($"❌ {err}", "Lỗi");
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            var macn = cboChinHanhForm.SelectedValue?.ToString();
            var mahh = cboHangHoa.SelectedValue?.ToString();
            var ngay = dtpNgayQL.Value.Date;
            if (string.IsNullOrEmpty(macn) || string.IsNullOrEmpty(mahh)) return;

            if (MessageBox.Show("Xóa bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var ok = _bll.Delete(macn, mahh, ngay);
                if (ok) { MessageBox.Show("✅ Xóa thành công!"); LoadData(); } else MessageBox.Show($"❌ Xóa thất bại.", "Lỗi");
            }
        }
    }
}
