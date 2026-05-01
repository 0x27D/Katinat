using Microsoft.Data.SqlClient;
using Demo.Models;
using System.Data;

namespace Demo.DAL
{
    public class NhanVienDAL
    {
        public List<NhanVien> GetAll()
        {
            var list = new List<NhanVien>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT * FROM NHANVIEN", conn);
            cmd.CommandType = CommandType.Text;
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
            using var cmd = new SqlCommand("SELECT * FROM NHANVIEN WHERE MANV = @MaNV", conn);
            cmd.CommandType = CommandType.Text;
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

        public string GenerateMaNV()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT 'NV' + RIGHT('00000000' + CAST(ISNULL((SELECT MAX(CAST(REPLACE(MANV, 'NV', '') AS INT)) FROM NHANVIEN), 0) + 1 AS VARCHAR), 8)";
            using var cmd = new SqlCommand(sql, conn);
            return cmd.ExecuteScalar()?.ToString() ?? "NV00000001";
        }

        public string Add(NhanVien nv)
        {
            string newMaNV = GenerateMaNV();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("sp_ThemNhanVien", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MANV", newMaNV);
            cmd.Parameters.AddWithValue("@TEN", nv.TENNV);
            cmd.Parameters.AddWithValue("@GT", nv.GT);
            cmd.Parameters.AddWithValue("@NGSINH", nv.NGSINH);
            cmd.Parameters.AddWithValue("@DCHI", nv.DCHI);
            cmd.Parameters.AddWithValue("@SDT", nv.SDTNV);
            cmd.Parameters.AddWithValue("@MACN", nv.MACN);
            
            cmd.ExecuteNonQuery();
            return newMaNV;
        }

        public bool Update(NhanVien nv)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "UPDATE NHANVIEN SET TENNV=@TenNV, GT=@GT, NGSINH=@NgSinh, DCHI=@DChi, SDTNV=@SdtNV, MACN=@MaCN WHERE MANV=@MaNV";
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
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
            string sql = "DELETE FROM NHANVIEN WHERE MANV = @MaNV";
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool MaExists(string maNV)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT COUNT(*) FROM NHANVIEN WHERE MANV=@MaNV";
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}
