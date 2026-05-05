using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class KhachHangDAO
    {
        /// <summary>
        /// Lấy danh sách khách hàng từ Database để hiển thị lên ComboBox
        /// </summary>
        /// <returns>DataTable chứa dữ liệu khách hàng</returns>
        public DataTable LayDanhSachKhachHang()
        {
            // Cần đảm bảo câu truy vấn có chứa 2 cột "MaKH" và "HoTen" 
            // để khớp với cboKhachHang.DisplayMember và cboKhachHang.ValueMember bên GUI
            string query = "SELECT MaKH, HoTen FROM KhachHang";

            // Gọi DataProvider để thực thi truy vấn. 
            // Cấu trúc này đồng nhất với cách bạn đang làm việc với database.
            return DataProvider.Instance.ExecuteQuery(query);
        }
    }
}
