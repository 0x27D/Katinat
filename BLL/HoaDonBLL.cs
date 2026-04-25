using Demo.DAL;
using Demo.Models;

namespace Demo.BLL
{
    public class HoaDonBLL
    {
        private readonly HoaDonDAL _hdDAL = new();
        private readonly KhachHangBLL _khBLL = new();

        public List<HoaDon> GetAll() => _hdDAL.GetAll();
        public List<ChiTietHoaDon> GetChiTiet(string maHD) => _hdDAL.GetChiTiet(maHD);
        public string GenerateMaHD() => _hdDAL.GenerateMaHD();

        /// <summary>
        /// Tính thành tiền cho từng dòng chi tiết
        /// </summary>
        public static int TinhThanhTien(int soLuong, int donGia) => soLuong * donGia;

        /// <summary>
        /// Tính tiền thừa
        /// </summary>
        public static int TinhTienThua(int tienNhan, int tongTien) => tienNhan - tongTien;

        public (bool ok, string error) TaoHoaDon(HoaDon hd, List<ChiTietHoaDon> chiTiet, string maKH)
        {
            if (chiTiet.Count == 0)
                return (false, "Chưa có sản phẩm nào trong hóa đơn.");
            if (hd.TIENNHAN <= 0)
                return (false, "Tiền nhận phải lớn hơn 0.");
            if (hd.TIENNHAN < hd.TONGTIEN)
                return (false, "Tiền nhận không đủ để thanh toán.");
            if (hd.NGAYHD > DateTime.Now)
                return (false, "Ngày hóa đơn không được lớn hơn ngày hiện tại.");

            // Tính lại thành tiền từng dòng
            foreach (var ct in chiTiet)
            {
                ct.MAHD = hd.MAHD;
                ct.THANHTIEN = TinhThanhTien(ct.SLSP, ct.DONGIA);
            }
            hd.TONGTIEN = chiTiet.Sum(ct => ct.THANHTIEN);
            hd.TIENTHUA = TinhTienThua(hd.TIENNHAN, hd.TONGTIEN);

            var (saved, dalError) = _hdDAL.AddHoaDon(hd, chiTiet);
            if (!saved) return (false, $"Lỗi Database: {dalError}");

            return (true, "");
        }
        public bool Delete(string maHD)
        {
            return _hdDAL.Delete(maHD);
        }
    }
}
