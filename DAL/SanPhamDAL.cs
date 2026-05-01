using Microsoft.Data.SqlClient;
using Demo.Models;
using System.Data;

namespace Demo.DAL
{
    public class SanPhamDAL
    {
        public List<SanPham> GetAll()
        {
            var list = new List<SanPham>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT * FROM SANPHAM", conn);
            cmd.CommandType = CommandType.Text;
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
            using var cmd = new SqlCommand("SELECT * FROM SANPHAM WHERE MASP = @MaSP", conn);
            cmd.CommandType = CommandType.Text;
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

        public string GenerateMaSP()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT 'SP' + RIGHT('00000000' + CAST(ISNULL((SELECT MAX(CAST(REPLACE(MASP, 'SP', '') AS INT)) FROM SANPHAM), 0) + 1 AS VARCHAR), 8)";
            using var cmd = new SqlCommand(sql, conn);
            return cmd.ExecuteScalar()?.ToString() ?? "SP00000001";
        }

        public string Add(SanPham sp)
        {
            string newMaSP = GenerateMaSP();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("sp_ThemSanPham", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MASP", newMaSP);
            cmd.Parameters.AddWithValue("@TENSP", sp.TENSP);
            cmd.Parameters.AddWithValue("@DONGIA", sp.DONGIA);
            
            cmd.ExecuteNonQuery();
            return newMaSP;
        }

        public bool Update(SanPham sp)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "UPDATE SANPHAM SET TENSP=@TenSP, DONGIA=@DonGia WHERE MASP=@MaSP";
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@TenSP", sp.TENSP);
            cmd.Parameters.AddWithValue("@DonGia", sp.DONGIA);
            cmd.Parameters.AddWithValue("@MaSP", sp.MASP);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(string maSP)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "DELETE FROM SANPHAM WHERE MASP = @MaSP";
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MaSP", maSP);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool MaExists(string maSP)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT COUNT(*) FROM SANPHAM WHERE MASP=@MaSP";
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MaSP", maSP);
            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}
