namespace Demo.Models
{
    public class NhanVien
    {
        public string MANV { get; set; } = string.Empty;
        public string TENNV { get; set; } = string.Empty;
        public string GT { get; set; } = string.Empty;
        public DateTime NGSINH { get; set; }
        public string DCHI { get; set; } = string.Empty;
        public string SDTNV { get; set; } = string.Empty;
        public string MACN { get; set; } = string.Empty;

        public string DisplayName => $"{TENNV} ({MANV})";

        public override string ToString() => $"{TENNV} ({MANV})";
    }
}
