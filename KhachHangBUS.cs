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
    public class KhachHangBUS
    {
        private readonly KhachHangDAO _khachHangDAO = new KhachHangDAO();

        public DataTable LayDanhSachKhachHang()
        {
            return _khachHangDAO.LayDanhSachKhachHang();
        }

        public bool ThemKhachHang(KhachHangDTO khachHang)
        {
            return _khachHangDAO.ThemKhachHang(khachHang);
        }

        public bool SuaKhachHang(KhachHangDTO khachHang)
        {
            return _khachHangDAO.SuaKhachHang(khachHang);
        }

        public bool XoaKhachHang(string maKH)
        {
            return _khachHangDAO.XoaKhachHang(maKH);
        }

        public KhachHangDTO LayKhachHangTheoMa(string maKH)
        {
            return _khachHangDAO.LayKhachHangTheoMa(maKH);
        }

        public DataTable LayDanhSachKhachHangFull()
        {
            return _khachHangDAO.LayDanhSachKhachHangFull();
        }
    }
}
