using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;

namespace BUS
{
    public class KhachHangBUS
    {
        private readonly KhachHangDAO _khachHangDAO = new KhachHangDAO();

        public DataTable LayDanhSachKhachHang() // Hoặc List<KhachHangDTO>
        {
            return _khachHangDAO.LayDanhSachKhachHang();
        }
    }
}
