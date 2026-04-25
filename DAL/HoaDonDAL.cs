using Microsoft.Data.SqlClient;
using Demo.Models;

namespace Demo.DAL
{
    public class HoaDonDAL
    {
        public List<HoaDon> GetAll()
        {
            var list = new List<HoaDon>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_HoaDon_GetAll", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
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
            TIENNHAN = Convert.ToInt32(reader["TIENNHAN"]),
            TIENTHUA = Convert.ToInt32(reader["TIENTHUA"]),
            MAKH = reader["MAKH"].ToString()!,
            MANV = reader["MANV"].ToString()!
        };

        public (bool ok, string msg) AddHoaDon(HoaDon hd, List<ChiTietHoaDon> chiTiet)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();
            try
            {
                // 1. Chèn Hóa đơn
                // Lưu ý: TONGTIEN và TIENTHUA gửi 0, Trigger sẽ tự cập nhật sau khi chèn Chi tiết
                using var cmdHD = new SqlCommand("proc_HoaDon_Insert", conn, transaction);
                cmdHD.CommandType = System.Data.CommandType.StoredProcedure;
                cmdHD.Parameters.AddWithValue("@MaHD", hd.MAHD);
                cmdHD.Parameters.AddWithValue("@MaBan", hd.MABAN);
                cmdHD.Parameters.AddWithValue("@NgayHD", hd.NGAYHD);
                cmdHD.Parameters.AddWithValue("@TongTien", hd.TONGTIEN); // Gửi tổng thật để Trigger tích điểm
                cmdHD.Parameters.AddWithValue("@TienNhan", hd.TIENNHAN);
                cmdHD.Parameters.AddWithValue("@TienThua", hd.TIENTHUA); // Gửi tiền thừa thật
                cmdHD.Parameters.AddWithValue("@MaKH", hd.MAKH);
                cmdHD.Parameters.AddWithValue("@MaNV", hd.MANV);
                cmdHD.ExecuteNonQuery();

                // 2. Chèn Chi tiết hóa đơn
                foreach (var ct in chiTiet)
                {
                    using var cmdCT = new SqlCommand("proc_CTHoaDon_Insert", conn, transaction);
                    cmdCT.CommandType = System.Data.CommandType.StoredProcedure;
                    cmdCT.Parameters.AddWithValue("@MaHD", hd.MAHD);
                    cmdCT.Parameters.AddWithValue("@MaSP", ct.MASP);
                    cmdCT.Parameters.AddWithValue("@SlSP", ct.SLSP);
                    cmdCT.Parameters.AddWithValue("@ThanhTien", 0); // Trigger trg_TinhThanhTienChiTiet sẽ tính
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
            // Sử dụng Subquery để đảm bảo luôn trả về 1 dòng (kể cả khi bảng trống)
            string sql = "SELECT 'HD' + CAST(ISNULL((SELECT MAX(CAST(REPLACE(MAHD, 'HD', '') AS INT)) FROM HOADON), 0) + 1 AS VARCHAR)";
            using var cmd = new SqlCommand(sql, conn);
            return cmd.ExecuteScalar()?.ToString() ?? "HD1";
        }

        public List<ChiTietHoaDon> GetChiTiet(string maHD)
        {
            var list = new List<ChiTietHoaDon>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("proc_HoaDon_GetChiTiet", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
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
            using var cmd = new SqlCommand("proc_HoaDon_Delete", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaHD", maHD);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
