using Demo.DAL;
using Demo.Models;

namespace Demo.BLL
{
    public class SanPhamBLL
    {
        private readonly SanPhamDAL _dal = new();

        public List<SanPham> GetAll() => _dal.GetAll();
        public SanPham? GetByMa(string maSP) => _dal.GetByMa(maSP);

        public (bool ok, string error) Add(SanPham sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TENSP)) return (false, "Tên sản phẩm không được trống.");
            if (sp.DONGIA <= 0) return (false, "Đơn giá phải lớn hơn 0.");
            
            string newMaSP = _dal.Add(sp);
            if (!string.IsNullOrEmpty(newMaSP))
            {
                sp.MASP = newMaSP; // Cập nhật lại mã cho đối tượng sp
                return (true, "");
            }
            return (false, "Thêm thất bại.");
        }

        public (bool ok, string error) Update(SanPham sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TENSP)) return (false, "Tên sản phẩm không được trống.");
            if (sp.DONGIA <= 0) return (false, "Đơn giá phải lớn hơn 0.");
            if (!_dal.MaExists(sp.MASP)) return (false, "Sản phẩm không tồn tại.");
            return (_dal.Update(sp), "Cập nhật thất bại.");
        }

        public (bool ok, string error) Delete(string maSP)
        {
            if (!_dal.MaExists(maSP)) return (false, "Sản phẩm không tồn tại.");
            try { return (_dal.Delete(maSP), "Xóa thất bại."); }
            catch { return (false, "Không thể xóa vì sản phẩm đã có trong hóa đơn."); }
        }
    }
}
