namespace Demo.Models
{
    public class KhachHang
    {
        public string MAKH { get; set; } = string.Empty;
        public string TENKH { get; set; } = string.Empty;
        public int DIEMTL { get; set; }
        public string SDTKH { get; set; } = string.Empty;

        public string DisplayMember => $"{TENKH} - {SDTKH}";

        public override string ToString() => DisplayMember;
    }
}
