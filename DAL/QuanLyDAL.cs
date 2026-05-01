using Microsoft.Data.SqlClient;
using Demo.Models;
using System.Data;

namespace Demo.DAL
{
    public class QuanLyDAL
    {
        public List<QuanLy> GetAll(string? maCN = null, DateTime? ngay = null)
        {
            var list = new List<QuanLy>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT q.MACN, q.MAHH, hh.TENHH, q.NGAYQL,
                                  q.TONDAU, q.NHAP, q.XUAT, q.TONCUOI, q.CHENHLECH
                           FROM QUANLY q
                           JOIN HANGHOA hh ON q.MAHH = hh.MAHH
                           WHERE 1=1";
            if (maCN != null) sql += " AND q.MACN = @MACN";
            if (ngay != null) sql += " AND q.NGAYQL = @NGAY";
            sql += " ORDER BY q.NGAYQL DESC, q.MACN, q.MAHH";

            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            if (maCN != null) cmd.Parameters.AddWithValue("@MACN", maCN);
            if (ngay != null) cmd.Parameters.AddWithValue("@NGAY", ngay.Value.Date);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new QuanLy
                {
                    MACN = reader["MACN"].ToString()!,
                    MAHH = reader["MAHH"].ToString()!,
                    TENHH = reader["TENHH"].ToString()!,
                    NGAYQL = Convert.ToDateTime(reader["NGAYQL"]),
                    TONDAU = Convert.ToInt32(reader["TONDAU"]),
                    NHAP = Convert.ToInt32(reader["NHAP"]),
                    XUAT = Convert.ToInt32(reader["XUAT"]),
                    TONCUOI = Convert.ToInt32(reader["TONCUOI"]),
                    CHENHLECH = Convert.ToInt32(reader["CHENHLECH"])
                });
            }
            return list;
        }

        public bool Save(QuanLy ql)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            
            // Upsert (Cập nhật nếu tồn tại, Thêm nếu chưa)
            string sql = @"
                IF EXISTS (SELECT 1 FROM QUANLY WHERE MACN=@MACN AND MAHH=@MAHH AND NGAYQL=@NGAYQL)
                BEGIN
                    UPDATE QUANLY 
                    SET TONDAU=@TONDAU, NHAP=@NHAP, XUAT=@XUAT 
                    WHERE MACN=@MACN AND MAHH=@MAHH AND NGAYQL=@NGAYQL
                END
                ELSE
                BEGIN
                    EXEC sp_ThemQuanLyKho @MACN, @MAHH, @NGAYQL, @TONDAU, @NHAP, @XUAT
                END";

            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MACN", ql.MACN);
            cmd.Parameters.AddWithValue("@MAHH", ql.MAHH);
            cmd.Parameters.AddWithValue("@NGAYQL", ql.NGAYQL.Date);
            cmd.Parameters.AddWithValue("@TONDAU", ql.TONDAU);
            cmd.Parameters.AddWithValue("@NHAP", ql.NHAP);
            cmd.Parameters.AddWithValue("@XUAT", ql.XUAT);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(string maCN, string maHH, DateTime ngay)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "DELETE FROM QUANLY WHERE MACN=@MACN AND MAHH=@MAHH AND NGAYQL=@NGAY";
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MACN", maCN);
            cmd.Parameters.AddWithValue("@MAHH", maHH);
            cmd.Parameters.AddWithValue("@NGAY", ngay.Date);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<HangHoa> GetAllHangHoa()
        {
            var list = new List<HangHoa>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT MAHH, TENHH, DVT FROM HANGHOA ORDER BY TENHH";
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new HangHoa
                {
                    MAHH = reader["MAHH"].ToString()!,
                    TENHH = reader["TENHH"].ToString()!,
                    DVT = reader["DVT"].ToString()!
                });
            }
            return list;
        }

        public List<ChinHanh> GetAllChinHanh()
        {
            var list = new List<ChinHanh>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT MACN, TENCN, DCHICN, SDTCN, MANV_QL FROM CHINHANH ORDER BY TENCN";
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ChinHanh
                {
                    MACN = reader["MACN"].ToString()!,
                    TENCN = reader["TENCN"].ToString()!,
                    DCHICN = reader["DCHICN"].ToString()!,
                    SDTCN = reader["SDTCN"].ToString()!.Trim(),
                    MANV_QL = reader["MANV_QL"].ToString()!
                });
            }
            return list;
        }
    }
}
