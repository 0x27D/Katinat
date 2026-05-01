using Microsoft.Data.SqlClient;
using Demo.Models;
using System.Data;

namespace Demo.DAL
{
    public class KhachHangDAL
    {
        public List<KhachHang> GetAll()
        {
            var list = new List<KhachHang>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT * FROM KHACHHANG", conn);
            cmd.CommandType = CommandType.Text;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new KhachHang
                {
                    MAKH = reader["MAKH"].ToString()!,
                    TENKH = reader["TENKH"].ToString()!,
                    DIEMTL = Convert.ToInt32(reader["DIEMTL"]),
                    SDTKH = reader["SDTKH"].ToString()!.Trim()
                });
            }
            return list;
        }

        public KhachHang? GetByMa(string maKH)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT * FROM KHACHHANG WHERE MAKH = @MaKH", conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MaKH", maKH);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new KhachHang
                {
                    MAKH = reader["MAKH"].ToString()!,
                    TENKH = reader["TENKH"].ToString()!,
                    DIEMTL = Convert.ToInt32(reader["DIEMTL"]),
                    SDTKH = reader["SDTKH"].ToString()!.Trim()
                };
            }
            return null;
        }

        public string GenerateMaKH()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT 'KH' + RIGHT('000' + CAST(ISNULL((SELECT MAX(CAST(REPLACE(MAKH, 'KH', '') AS INT)) FROM KHACHHANG), 0) + 1 AS VARCHAR), 3)";
            using var cmd = new SqlCommand(sql, conn);
            return cmd.ExecuteScalar()?.ToString() ?? "KH001";
        }

        public string Add(KhachHang kh)
        {
            string newMaKH = GenerateMaKH();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("sp_ThemKhachHang", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MAKH", newMaKH);
            cmd.Parameters.AddWithValue("@TEN", kh.TENKH);
            cmd.Parameters.AddWithValue("@SDT", kh.SDTKH);
            cmd.ExecuteNonQuery();
            return newMaKH;
        }

        public bool Update(KhachHang kh)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("UPDATE KHACHHANG SET TENKH=@TenKH, DIEMTL=@DiemTL, SDTKH=@SdtKH WHERE MAKH=@MaKH", conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MaKH", kh.MAKH);
            cmd.Parameters.AddWithValue("@TenKH", kh.TENKH);
            cmd.Parameters.AddWithValue("@DiemTL", kh.DIEMTL);
            cmd.Parameters.AddWithValue("@SdtKH", kh.SDTKH);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(string maKH)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "DELETE FROM KHACHHANG WHERE MAKH = @MAKH";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MAKH", maKH);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateDiemTL(string maKH, int diemCong)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("UPDATE KHACHHANG SET DIEMTL = DIEMTL + @DiemCong WHERE MAKH=@MaKH", conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MaKH", maKH);
            cmd.Parameters.AddWithValue("@DiemCong", diemCong);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool MaExists(string maKH)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM KHACHHANG WHERE MAKH=@MaKH", conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MaKH", maKH);
            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}
