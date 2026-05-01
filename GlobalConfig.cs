namespace Demo
{
    public static class GlobalConfig
    {
        public static string Username { get; set; } = string.Empty;
        public static string Password { get; set; } = string.Empty;
        public static string CurrentUserRole { get; set; } = string.Empty; // "QuanLyRole" or "ThuNganRole"
    }
}
