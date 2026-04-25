using Demo.DAL;
using Demo.Models;

namespace Demo.BLL
{
    public class KhachHangBLL
    {
        private readonly KhachHangDAL _dal = new();

        public List<KhachHang> GetAll() => _dal.GetAll();
        public KhachHang? GetByMa(string maKH) => _dal.GetByMa(maKH);

        private static (bool, string) ValidateSDT(string sdt)
        {
            if (sdt.Length != 10) return (false, "Số điện thoại phải đủ 10 chữ số.");
            if (!sdt.All(char.IsDigit)) return (false, "Số điện thoại chỉ được chứa chữ số.");
            return (true, "");
        }

        public (bool ok, string error) Add(KhachHang kh)
        {
            if (string.IsNullOrWhiteSpace(kh.TENKH)) return (false, "Tên khách hàng không được trống.");
            var (sdtOk, sdtErr) = ValidateSDT(kh.SDTKH);
            if (!sdtOk) return (false, sdtErr);
            
            string newMaKH = _dal.Add(kh);
            if (!string.IsNullOrEmpty(newMaKH))
            {
                kh.MAKH = newMaKH; // Cập nhật lại mã cho đối tượng kh
                return (true, "");
            }
            return (false, "Thêm thất bại.");
        }

        public (bool ok, string error) Update(KhachHang kh)
        {
            if (string.IsNullOrWhiteSpace(kh.TENKH)) return (false, "Tên khách hàng không được trống.");
            var (sdtOk, sdtErr) = ValidateSDT(kh.SDTKH);
            if (!sdtOk) return (false, sdtErr);
            if (!_dal.MaExists(kh.MAKH)) return (false, "Khách hàng không tồn tại.");
            return (_dal.Update(kh), "Cập nhật thất bại.");
        }

        public (bool ok, string error) Delete(string maKH)
        {
            if (!_dal.MaExists(maKH)) return (false, "Khách hàng không tồn tại.");
            try { return (_dal.Delete(maKH), "Xóa thất bại."); }
            catch { return (false, "Không thể xóa vì khách hàng đã có hóa đơn liên kết."); }
        }

        /// <summary>Cộng điểm tích lũy: cứ 10.000đ → 1 điểm KAT</summary>
        public bool CongDiemTichLuy(string maKH, int tongTien)
        {
            int diemCong = tongTien / 10000;
            if (diemCong <= 0) return true;
            return _dal.UpdateDiemTL(maKH, diemCong);
        }
    }
}
