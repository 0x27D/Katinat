using Microsoft.Data.SqlClient;
using Demo.Models;
using System.Collections.Generic;
using System.Data;

namespace Demo.DAL
{
    public class ChiNhanhDAL
    {
        public List<ChiNhanh> GetAll()
        {
            var list = new List<ChiNhanh>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            // Tôi sẽ dùng Proc luôn cho đồng bộ
            using var cmd = new SqlCommand("proc_ChiNhanh_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ChiNhanh
                {
                    MACN = reader["MACN"].ToString()!,
                    TENCN = reader["TENCN"].ToString()!,
                    SDTCN = reader["SDTCN"].ToString()!,
                    DCHICN = reader["DCHICN"].ToString()!,
                    MANV_QL = reader["MANV_QL"].ToString()!
                });
            }
            return list;
        }
    }
}
