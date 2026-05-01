using Demo.DAL;

namespace Demo.Forms
{
    public partial class FormMain : Form
    {
        private Form? _activeChild;

        public FormMain()
        {
            InitializeComponent();
            CheckDBConnection();
            ApplyPermissions();
            WireEvents();
        }

        private void ApplyPermissions()
        {
            // Hiển thị thông tin người đăng nhập
            lblStatus.Text += $" | Người dùng: {GlobalConfig.Username} ({GlobalConfig.CurrentUserRole})";

            if (GlobalConfig.CurrentUserRole == "ThuNganRole")
            {
                // Thu ngân chỉ được dùng Bán hàng và Khách hàng
                btnTonKho.Enabled = false;
                btnTonKho.BackColor = Color.Gray;
                
                btnSanPham.Enabled = false;
                btnSanPham.BackColor = Color.Gray;

                btnNhanVien.Enabled = false;
                btnNhanVien.BackColor = Color.Gray;
            }
        }

        private void CheckDBConnection()
        {
            bool ok = DatabaseHelper.TestConnection();
            lblStatus.Text = ok
                ? "✅ Đã kết nối cơ sở dữ liệu thành công."
                : "❌ Không thể kết nối cơ sở dữ liệu. Kiểm tra SQL Server.";
            lblStatus.ForeColor = ok ? Color.FromArgb(30, 160, 100) : Color.Crimson;
        }

        private void WireEvents()
        {
            btnBanHang.Click += (s, e) => ShowForm(new FormBanHang());
            btnTonKho.Click += (s, e) => ShowForm(new FormQuanLyTonKho());
            btnSanPham.Click += (s, e) => ShowForm(new FormSanPham());
            btnKhachHang.Click += (s, e) => ShowForm(new FormKhachHang());
            btnNhanVien.Click += (s, e) => ShowForm(new FormNhanVien());
        }

        private void ShowForm(Form form)
        {
            _activeChild?.Close();
            _activeChild?.Dispose();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(form);
            form.Show();
            _activeChild = form;
        }
    }
}
