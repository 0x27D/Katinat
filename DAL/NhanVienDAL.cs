using Microsoft.Data.SqlClient;
using Demo.Models;

namespace Demo.DAL
{
    public class NhanVienDAL
    {
        public List<NhanVien> GetAll()
        {
            var list = new List<NhanVien>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_NhanVien_GetAll", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapReader(reader));
            }
            return list;
        }

        public NhanVien? GetByMa(string maNV)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_NhanVien_GetByMa", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            using var reader = cmd.ExecuteReader();
            if (reader.Read()) return MapReader(reader);
            return null;
        }

        private static NhanVien MapReader(SqlDataReader reader) => new NhanVien
        {
            MANV = reader["MANV"].ToString()!,
            TENNV = reader["TENNV"].ToString()!,
            GT = reader["GT"].ToString()!,
            NGSINH = Convert.ToDateTime(reader["NGSINH"]),
            DCHI = reader["DCHI"].ToString()!,
            SDTNV = reader["SDTNV"].ToString()!.Trim(),
            MACN = reader["MACN"].ToString()!
        };

        public string Add(NhanVien nv)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_NhanVien_Insert", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            // Không truyền @MaNV nữa vì SQL tự sinh
            cmd.Parameters.AddWithValue("@TenNV", nv.TENNV);
            cmd.Parameters.AddWithValue("@GT", nv.GT);
            cmd.Parameters.AddWithValue("@NgSinh", nv.NGSINH);
            cmd.Parameters.AddWithValue("@DChi", nv.DCHI);
            cmd.Parameters.AddWithValue("@SdtNV", nv.SDTNV);
            cmd.Parameters.AddWithValue("@MaCN", nv.MACN);
            
            var result = cmd.ExecuteScalar();
            return result?.ToString() ?? string.Empty;
        }

        public bool Update(NhanVien nv)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_NhanVien_Update", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TenNV", nv.TENNV);
            cmd.Parameters.AddWithValue("@GT", nv.GT);
            cmd.Parameters.AddWithValue("@NgSinh", nv.NGSINH);
            cmd.Parameters.AddWithValue("@DChi", nv.DCHI);
            cmd.Parameters.AddWithValue("@SdtNV", nv.SDTNV);
            cmd.Parameters.AddWithValue("@MaCN", nv.MACN);
            cmd.Parameters.AddWithValue("@MaNV", nv.MANV);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(string maNV)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_NhanVien_Delete", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool MaExists(string maNV)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_NhanVien_Exists", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}
