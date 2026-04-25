namespace Demo.Models
{
    public class ChiNhanh
    {
        public string MACN { get; set; } = string.Empty;
        public string TENCN { get; set; } = string.Empty;
        public string SDTCN { get; set; } = string.Empty;
        public string DCHICN { get; set; } = string.Empty;
        public string MANV_QL { get; set; } = string.Empty;

        public string DisplayName => $"{TENCN} ({MACN})";

        public override string ToString() => DisplayName;
    }
}
