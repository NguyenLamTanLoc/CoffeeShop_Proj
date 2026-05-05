using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class SanPhamBUS
    {
        private readonly SanPhamDAO _sanPhamDAO = new SanPhamDAO();

        public List<SanPhamDTO> LayDanhSachSanPham()
        {
            // Có thể thêm các nghiệp vụ lọc sản phẩm (ví dụ: chỉ lấy sản phẩm còn hàng) tại đây
            return _sanPhamDAO.LayDanhSachSanPham();
        }

        public bool ThemSanPham(SanPhamDTO sanPham)
        {
            return _sanPhamDAO.ThemSanPham(sanPham);
        }

        public bool SuaSanPham(SanPhamDTO sanPham)
        {
            return _sanPhamDAO.SuaSanPham(sanPham);
        }

        public bool XoaSanPham(string maSP)
        {
            return _sanPhamDAO.XoaSanPham(maSP);
        }

        public SanPhamDTO LaySanPhamTheoMa(string maSP)
        {
            return _sanPhamDAO.LaySanPhamTheoMa(maSP);
        }

        public DataTable LayDanhSachSanPhamFull()
        {
            return _sanPhamDAO.LayDanhSachSanPhamFull();
        }
    }
}
