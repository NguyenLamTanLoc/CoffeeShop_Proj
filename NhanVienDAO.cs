using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class NhanVienDAO
    {
        public DataTable LayDanhSachNhanVien()
        {
            // Thay đổi câu truy vấn sao cho khớp với tên bảng và cột trong Database của bạn
            string query = "SELECT MaNV, HoTen FROM NhanVien";

            // Giả sử bạn đang dùng class DataProvider để chạy SQL (giống các form khác)
            return DataProvider.Instance.ExecuteQuery(query);
        }

        /// <summary>
        /// Kiểm tra đăng nhập, trả về đối tượng NhanVienDTO nếu thành công, ngược lại trả về null
        /// </summary>
        public NhanVienDTO KiemTraDangNhap(string maNV, string matKhau)
        {
            string query = "SELECT MaNV, HoTen, MatKhau FROM NhanVien WHERE MaNV = @MaNV AND MatKhau = @MatKhau";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@MatKhau", matKhau)
            };

            DataTable dt = DataProvider.Instance.ExecuteQuery(query, param);

            // Nếu có kết quả trả về tức là đăng nhập đúng
            if (dt.Rows.Count > 0)
            {
                return new NhanVienDTO
                {
                    MaNV = dt.Rows[0]["MaNV"].ToString(),
                    HoTen = dt.Rows[0]["HoTen"].ToString(),
                    MatKhau = dt.Rows[0]["MatKhau"].ToString()
                };
            }

            return null; // Đăng nhập thất bại
        }
    }
}
