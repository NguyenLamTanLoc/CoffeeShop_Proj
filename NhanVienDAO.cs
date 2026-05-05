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
            string query = "SELECT MaNV, HoTen, GioiTinh, NgaySinh, MatKhau, LaQuanLy FROM NhanVien";

            // Giả sử bạn đang dùng class DataProvider để chạy SQL (giống các form khác)
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool ThemNhanVien(NhanVienDTO nhanVien)
        {
            try
            {
                string query = "INSERT INTO NhanVien (MaNV, HoTen, GioiTinh, NgaySinh, MatKhau, LaQuanLy) " +
                    "VALUES (@MaNV, @HoTen, @GioiTinh, @NgaySinh, @MatKhau, @LaQuanLy)";
                // Sử dụng tham số để tránh SQL Injection va đảm bảo dữ liệu được truyền đúng kiểu
                int result = DataProvider.Instance.ExecuteNonQuery(query,
                    new System.Data.SqlClient.SqlParameter[] {
                        new System.Data.SqlClient.SqlParameter("@MaNV", nhanVien.MaNV),
                        new System.Data.SqlClient.SqlParameter("@HoTen", nhanVien.HoTen),
                        new System.Data.SqlClient.SqlParameter("@GioiTinh", nhanVien.GioiTinh ?? ""),
                        new System.Data.SqlClient.SqlParameter("@NgaySinh", nhanVien.NgaySinh),
                        new System.Data.SqlClient.SqlParameter("@MatKhau", nhanVien.MatKhau ?? ""),
                        new System.Data.SqlClient.SqlParameter("@LaQuanLy", nhanVien.LaQuanLy ? 1 : 0)
                    });
                
                return result > 0;
            }
            catch { return false; }
        }

        public bool SuaNhanVien(NhanVienDTO nhanVien)
        {
            try
            {
                string query = "UPDATE NhanVien SET HoTen = @HoTen, GioiTinh = @GioiTinh, " +
                    "NgaySinh = @NgaySinh, MatKhau = @MatKhau, LaQuanLy = @LaQuanLy WHERE MaNV = @MaNV";

                int result = DataProvider.Instance.ExecuteNonQuery(query,
                    new System.Data.SqlClient.SqlParameter[] {
                        new System.Data.SqlClient.SqlParameter("@MaNV", nhanVien.MaNV),
                        new System.Data.SqlClient.SqlParameter("@HoTen", nhanVien.HoTen),
                        new System.Data.SqlClient.SqlParameter("@GioiTinh", nhanVien.GioiTinh ?? ""),
                        new System.Data.SqlClient.SqlParameter("@NgaySinh", nhanVien.NgaySinh),
                        new System.Data.SqlClient.SqlParameter("@MatKhau", nhanVien.MatKhau ?? ""),
                        new System.Data.SqlClient.SqlParameter("@LaQuanLy", nhanVien.LaQuanLy ? 1 : 0)
                    });

                return result > 0;
            }
            catch { return false; }
        }

        public bool XoaNhanVien(string maNV)
        {
            try
            {
                string query = "DELETE FROM NhanVien WHERE MaNV = @MaNV";
                int result = DataProvider.Instance.ExecuteNonQuery(query,
                    new System.Data.SqlClient.SqlParameter[] {
                        new System.Data.SqlClient.SqlParameter("@MaNV", maNV)
                    });

                return result > 0;
            }
            catch { return false; }
        }

        public NhanVienDTO LayNhanVienTheoMa(string maNV)
        {
            try
            {
                string query = "SELECT * FROM NhanVien WHERE MaNV = @MaNV";
                DataTable dt = DataProvider.Instance.ExecuteQuery(query,
                    new System.Data.SqlClient.SqlParameter[] {
                        new System.Data.SqlClient.SqlParameter("@MaNV", maNV)
                    });

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    return new NhanVienDTO
                    {
                        MaNV = row["MaNV"].ToString(),
                        HoTen = row["HoTen"].ToString(),
                        GioiTinh = row["GioiTinh"].ToString(),
                        NgaySinh = (DateTime)row["NgaySinh"],
                        MatKhau = row["MatKhau"].ToString(),
                        LaQuanLy = (bool)row["LaQuanLy"]
                    };
                }
                return null;
            }
            catch { return null; }
        }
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
