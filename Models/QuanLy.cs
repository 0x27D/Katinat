namespace Demo.Models
{
    public class QuanLy
    {
        public string MACN { get; set; } = string.Empty;
        public string MAHH { get; set; } = string.Empty;
        public string TENHH { get; set; } = string.Empty;
        public DateTime NGAYQL { get; set; }
        public int TONDAU { get; set; }
        public int NHAP { get; set; }
        public int XUAT { get; set; }
        public int TONCUOI { get; set; }
        public int CHENHLECH { get; set; }
    }

    public class HangHoa
    {
        public string MAHH { get; set; } = string.Empty;
        public string TENHH { get; set; } = string.Empty;
        public string DVT { get; set; } = string.Empty;   // Đơn vị tính

        public override string ToString() => TENHH;
    }

    public class ChinHanh
    {
        public string MACN { get; set; } = string.Empty;
        public string TENCN { get; set; } = string.Empty;
        public string DCHICN { get; set; } = string.Empty;
        public string SDTCN { get; set; } = string.Empty;
        public string MANV_QL { get; set; } = string.Empty;

        public override string ToString() => TENCN;
    }
}
