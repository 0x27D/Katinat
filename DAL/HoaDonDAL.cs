using Microsoft.Data.SqlClient;
using Demo.Models;
using System.Data;

namespace Demo.DAL
{
    public class HoaDonDAL
    {
        public List<HoaDon> GetAll()
        {
            var list = new List<HoaDon>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT * FROM HOADON ORDER BY NGAYHD DESC", conn);
            cmd.CommandType = CommandType.Text;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapReader(reader));
            }
            return list;
        }

        private static HoaDon MapReader(SqlDataReader reader) => new HoaDon
        {
            MAHD = reader["MAHD"].ToString()!,
            MABAN = reader["MABAN"].ToString()!,
            NGAYHD = Convert.ToDateTime(reader["NGAYHD"]),
            TONGTIEN = Convert.ToInt32(reader["TONGTIEN"]),
            TIENNHAN = reader["TIENNHAN"] != DBNull.Value ? Convert.ToInt32(reader["TIENNHAN"]) : 0,
            TIENTHUA = reader["TIENTHUA"] != DBNull.Value ? Convert.ToInt32(reader["TIENTHUA"]) : 0,
            MAKH = reader["MAKH"]?.ToString() ?? "",
            MANV = reader["MANV"]?.ToString() ?? ""
        };

        public (bool ok, string msg) AddHoaDon(HoaDon hd, List<ChiTietHoaDon> chiTiet)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();
            try
            {
                // 1. Chèn Hóa đơn
                using var cmdHD = new SqlCommand("sp_ThemHoaDon", conn, transaction);
                cmdHD.CommandType = CommandType.StoredProcedure;
                cmdHD.Parameters.AddWithValue("@MAHD", hd.MAHD);
                cmdHD.Parameters.AddWithValue("@MABAN", hd.MABAN);
                cmdHD.Parameters.AddWithValue("@TIENNHAN", hd.TIENNHAN);
                cmdHD.Parameters.AddWithValue("@MAKH", hd.MAKH);
                cmdHD.Parameters.AddWithValue("@MANV", hd.MANV);
                cmdHD.ExecuteNonQuery();

                // 2. Chèn Chi tiết hóa đơn
                foreach (var ct in chiTiet)
                {
                    using var cmdCT = new SqlCommand("sp_InsertCTHD_Smart", conn, transaction);
                    cmdCT.CommandType = CommandType.StoredProcedure;
                    cmdCT.Parameters.AddWithValue("@MAHD", hd.MAHD);
                    cmdCT.Parameters.AddWithValue("@MASP", ct.MASP);
                    cmdCT.Parameters.AddWithValue("@SL", ct.SLSP);
                    cmdCT.Parameters.AddWithValue("@DONGIA", ct.DONGIA);
                    cmdCT.ExecuteNonQuery();
                }

                transaction.Commit();
                return (true, "");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return (false, ex.Message);
            }
        }

        public string GenerateMaHD()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT 'HD' + CAST(ISNULL((SELECT MAX(CAST(REPLACE(MAHD, 'HD', '') AS INT)) FROM HOADON), 0) + 1 AS VARCHAR)";
            using var cmd = new SqlCommand(sql, conn);
            return cmd.ExecuteScalar()?.ToString() ?? "HD1";
        }

        public List<ChiTietHoaDon> GetChiTiet(string maHD)
        {
            var list = new List<ChiTietHoaDon>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"
                SELECT C.MAHD, C.MASP, S.TENSP, C.SLSP, S.DONGIA, C.THANHTIEN 
                FROM CT_HOADON C 
                JOIN SANPHAM S ON C.MASP = S.MASP 
                WHERE C.MAHD = @MaHD";
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MaHD", maHD);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ChiTietHoaDon
                {
                    MAHD = reader["MAHD"].ToString()!,
                    MASP = reader["MASP"].ToString()!,
                    TENSP = reader["TENSP"].ToString()!,
                    SLSP = Convert.ToInt32(reader["SLSP"]),
                    DONGIA = Convert.ToInt32(reader["DONGIA"]),
                    THANHTIEN = Convert.ToInt32(reader["THANHTIEN"])
                });
            }
            return list;
        }

        public bool Delete(string maHD)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();
            try
            {
                // Delete CT_HOADON first
                using var cmd1 = new SqlCommand("DELETE FROM CT_HOADON WHERE MAHD = @MaHD", conn, transaction);
                cmd1.Parameters.AddWithValue("@MaHD", maHD);
                cmd1.ExecuteNonQuery();

                // Delete HOADON
                using var cmd2 = new SqlCommand("DELETE FROM HOADON WHERE MAHD = @MaHD", conn, transaction);
                cmd2.Parameters.AddWithValue("@MaHD", maHD);
                int rows = cmd2.ExecuteNonQuery();

                transaction.Commit();
                return rows > 0;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }
    }
}
