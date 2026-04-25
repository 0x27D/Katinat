using Demo.DAL;
using Demo.Models;

namespace Demo.BLL
{
    public class NhanVienBLL
    {
        private readonly NhanVienDAL _dal = new();

        public List<NhanVien> GetAll() => _dal.GetAll();
        public NhanVien? GetByMa(string maNV) => _dal.GetByMa(maNV);

        private static (bool, string) Validate(NhanVien nv, bool isUpdate = false)
        {
            if (!isUpdate && string.IsNullOrWhiteSpace(nv.MANV)) 
            {
                 // Mã sẽ tự sinh nếu không phải Update, nên không bắt lỗi ở đây
            }
            if (string.IsNullOrWhiteSpace(nv.TENNV)) return (false, "Tên nhân viên không được trống.");
            if (nv.SDTNV.Length != 10 || !nv.SDTNV.All(char.IsDigit))
                return (false, "Số điện thoại phải đủ 10 chữ số.");
            if (nv.NGSINH > DateTime.Today)
                return (false, "Ngày sinh không được lớn hơn ngày hiện tại.");
            if (string.IsNullOrWhiteSpace(nv.MACN))
                return (false, "Vui lòng chọn chi nhánh.");
            return (true, "");
        }

        public (bool ok, string error) Add(NhanVien nv)
        {
            var (ok, err) = Validate(nv, false);
            if (!ok) return (false, err);
            
            string newMaNV = _dal.Add(nv);
            if (!string.IsNullOrEmpty(newMaNV))
            {
                nv.MANV = newMaNV;
                return (true, "");
            }
            return (false, "Thêm thất bại.");
        }

        public (bool ok, string error) Update(NhanVien nv)
        {
            var (ok, err) = Validate(nv, true);
            if (!ok) return (false, err);
            if (!_dal.MaExists(nv.MANV)) return (false, "Nhân viên không tồn tại.");
            return (_dal.Update(nv), "Cập nhật thất bại.");
        }

        public (bool ok, string error) Delete(string maNV)
        {
            if (!_dal.MaExists(maNV)) return (false, "Nhân viên không tồn tại.");
            try { return (_dal.Delete(maNV), "Xóa thất bại."); }
            catch { return (false, "Không thể xóa vì nhân viên đã liên kết với hóa đơn hoặc chi nhánh."); }
        }
    }
}
