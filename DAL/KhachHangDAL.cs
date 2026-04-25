using Microsoft.Data.SqlClient;
using Demo.Models;

namespace Demo.DAL
{
    public class KhachHangDAL
    {
        public List<KhachHang> GetAll()
        {
            var list = new List<KhachHang>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_KhachHang_GetAll", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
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
            using var cmd = new SqlCommand("proc_KhachHang_GetByMa", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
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

        public string Add(KhachHang kh)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_KhachHang_Insert", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            // Không truyền @MaKH nữa vì SQL sẽ tự sinh
            cmd.Parameters.AddWithValue("@TenKH", kh.TENKH);
            cmd.Parameters.AddWithValue("@DiemTL", kh.DIEMTL);
            cmd.Parameters.AddWithValue("@SdtKH", kh.SDTKH);
            
            var result = cmd.ExecuteScalar();
            return result?.ToString() ?? string.Empty; // Trả về mã mới sinh (ví dụ: KH11)
        }

        public bool Update(KhachHang kh)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_KhachHang_Update", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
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
            using var cmd = new SqlCommand("proc_KhachHang_UpdateDiem", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaKH", maKH);
            cmd.Parameters.AddWithValue("@DiemCong", diemCong);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool MaExists(string maKH)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_KhachHang_Exists", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaKH", maKH);
            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}
