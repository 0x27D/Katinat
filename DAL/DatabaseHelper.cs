using Microsoft.Data.SqlClient;

namespace Demo.DAL
{
    public static class DatabaseHelper
    {
        private static readonly string _connectionString =
            "Server=localhost;Database=QuanLyKatinat;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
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
