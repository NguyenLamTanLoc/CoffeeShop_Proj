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

     public class NhanVienBUS
     {
           private readonly NhanVienDAO _nhanVienDAO = new NhanVienDAO();

            public DataTable LayDanhSachNhanVien() // Hoặc List<NhanVienDTO> tùy thiết kế DAO của bạn
            {
                return _nhanVienDAO.LayDanhSachNhanVien();
            }

        public NhanVienDTO KiemTraDangNhap(string maNV, string matKhau)
        {
            // Kiểm tra rủi ro dữ liệu đầu vào (Validation)
            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(matKhau))
            {
                return null;
            }

            // Gọi xuống DAO để truy vấn CSDL
            return _nhanVienDAO.KiemTraDangNhap(maNV, matKhau);
        }
    }
}
