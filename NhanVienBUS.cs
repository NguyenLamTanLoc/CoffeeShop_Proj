using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
     public class NhanVienBUS
     {
           private readonly NhanVienDAO _nhanVienDAO = new NhanVienDAO();
            public DataTable LayDanhSachNhanVien() // Hoặc List<NhanVienDTO> tùy thiết kế DAO của bạn
            {
                return _nhanVienDAO.LayDanhSachNhanVien();
            }

            public bool ThemNhanVien(NhanVienDTO nhanVien)
            {
                return _nhanVienDAO.ThemNhanVien(nhanVien);
            }

            public bool SuaNhanVien(NhanVienDTO nhanVien)
            {
                return _nhanVienDAO.SuaNhanVien(nhanVien);
            }

            public bool XoaNhanVien(string maNV)
            {
                return _nhanVienDAO.XoaNhanVien(maNV);
            }

            public NhanVienDTO LayNhanVienTheoMa(string maNV)
            {
                return _nhanVienDAO.LayNhanVienTheoMa(maNV);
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
