using Microsoft.Data.SqlClient;

namespace Demo.DAL
{
    public static class DatabaseHelper
    {
        // Sử dụng Server=localhost;Database=QL_KATINAT1; và kết nối theo User/Password được lưu ở GlobalConfig
        public static string GetConnectionString()
        {
            if (string.IsNullOrEmpty(GlobalConfig.Username))
            {
                // Mặc định kết nối bằng Windows Authentication nếu chưa đăng nhập (để test hoặc trường hợp đặc biệt)
                return "Server=localhost;Database=QL_KATINAT1;Trusted_Connection=True;TrustServerCertificate=True;";
            }
            
            // Sử dụng SQL Server Authentication
            return $"Server=localhost;Database=QL_KATINAT1;User Id={GlobalConfig.Username};Password={GlobalConfig.Password};TrustServerCertificate=True;";
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
