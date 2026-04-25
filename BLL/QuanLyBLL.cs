using Demo.DAL;
using Demo.Models;

namespace Demo.BLL
{
    public class QuanLyBLL
    {
        private readonly QuanLyDAL _dal = new();

        public List<QuanLy> GetAll(string? maCN = null, DateTime? ngay = null) => _dal.GetAll(maCN, ngay);
        public List<HangHoa> GetAllHangHoa() => _dal.GetAllHangHoa();
        public List<ChinHanh> GetAllChinHanh() => _dal.GetAllChinHanh();

        /// <summary>Tính tồn cuối: TONCUOI = TONDAU + NHAP - XUAT</summary>
        public static int TinhTonCuoi(int tonDau, int nhap, int xuat) => tonDau + nhap - xuat;

        public (bool ok, string error) Save(QuanLy ql)
        {
            var (ok, err) = Validate(ql);
            if (!ok) return (false, err);
            // Gọi phương thức Save mới trong DAL (tự động INSERT/UPDATE)
            return (_dal.Save(ql), "Lưu dữ liệu thất bại.");
        }

        public bool Delete(string maCN, string maHH, DateTime ngay) => _dal.Delete(maCN, maHH, ngay);

        private static (bool, string) Validate(QuanLy ql)
        {
            if (ql.TONDAU < 0) return (false, "Tồn đầu phải >= 0.");
            if (ql.NHAP < 0) return (false, "Số lượng nhập phải >= 0.");
            if (ql.XUAT < 0) return (false, "Số lượng xuất phải >= 0.");
            int tonCuoi = ql.TONDAU + ql.NHAP - ql.XUAT;
            if (tonCuoi < 0) return (false, "Tồn cuối không được âm (Xuất vượt quá tồn đầu + nhập).");
            return (true, "");
        }
    }
}
