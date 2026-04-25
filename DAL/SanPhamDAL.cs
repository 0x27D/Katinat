using Microsoft.Data.SqlClient;
using Demo.Models;

namespace Demo.DAL
{
    public class SanPhamDAL
    {
        public List<SanPham> GetAll()
        {
            var list = new List<SanPham>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_SanPham_GetAll", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new SanPham
                {
                    MASP = reader["MASP"].ToString()!,
                    TENSP = reader["TENSP"].ToString()!,
                    DONGIA = Convert.ToInt32(reader["DONGIA"])
                });
            }
            return list;
        }

        public SanPham? GetByMa(string maSP)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_SanPham_GetByMa", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaSP", maSP);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new SanPham
                {
                    MASP = reader["MASP"].ToString()!,
                    TENSP = reader["TENSP"].ToString()!,
                    DONGIA = Convert.ToInt32(reader["DONGIA"])
                };
            }
            return null;
        }

        public string Add(SanPham sp)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_SanPham_Insert", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            // Không truyền @MaSP nữa vì SQL tự sinh
            cmd.Parameters.AddWithValue("@TenSP", sp.TENSP);
            cmd.Parameters.AddWithValue("@DonGia", sp.DONGIA);
            
            var result = cmd.ExecuteScalar();
            return result?.ToString() ?? string.Empty;
        }

        public bool Update(SanPham sp)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_SanPham_Update", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TenSP", sp.TENSP);
            cmd.Parameters.AddWithValue("@DonGia", sp.DONGIA);
            cmd.Parameters.AddWithValue("@MaSP", sp.MASP);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(string maSP)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_SanPham_Delete", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaSP", maSP);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool MaExists(string maSP)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_SanPham_Exists", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaSP", maSP);
            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}
