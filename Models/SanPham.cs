namespace Demo.Models
{
    public class SanPham
    {
        public string MASP { get; set; } = string.Empty;
        public string TENSP { get; set; } = string.Empty;
        public int DONGIA { get; set; }

        public override string ToString() => $"{TENSP} ({DONGIA:N0}đ)";
    }
}
