namespace Demo.Models
{
    public class HoaDon
    {
        public string MAHD { get; set; } = string.Empty;
        public string MABAN { get; set; } = string.Empty;
        public DateTime NGAYHD { get; set; } = DateTime.Now;
        public int TONGTIEN { get; set; }
        public int TIENNHAN { get; set; }
        public int TIENTHUA { get; set; }
        public string MAKH { get; set; } = string.Empty;
        public string MANV { get; set; } = string.Empty;
    }

    public class ChiTietHoaDon
    {
        public string MAHD { get; set; } = string.Empty;
        public string MASP { get; set; } = string.Empty;
        public string TENSP { get; set; } = string.Empty;
        public int SLSP { get; set; }
        public int DONGIA { get; set; }
        public int THANHTIEN { get; set; }
    }
}
