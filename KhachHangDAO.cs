using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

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
            string query = "SELECT MaKH, HoTen FROM KhachHang";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable LayDanhSachKhachHangFull()
        {
            string query = "SELECT MaKH, HoTen, GioiTinh, SDT FROM KhachHang ORDER BY HoTen";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool ThemKhachHang(KhachHangDTO khachHang)
        {
            try
            {
                string query = "INSERT INTO KhachHang (MaKH, HoTen, GioiTinh, SDT) " +
                    "VALUES (@MaKH, @HoTen, @GioiTinh, @SDT)";

                object result = DataProvider.Instance.ExecuteScalar(query,
                    new SqlParameter[] {
                        new SqlParameter("@MaKH", khachHang.MaKH),
                        new SqlParameter("@HoTen", khachHang.HoTen),
                        new SqlParameter("@GioiTinh", khachHang.GioiTinh ?? ""),
                        new SqlParameter("@SDT", khachHang.SDT ?? "")
                    });

                return result != null;
            }
            catch { return false; }
        }

        public bool SuaKhachHang(KhachHangDTO khachHang)
        {
            try
            {
                string query = "UPDATE KhachHang SET HoTen = @HoTen, GioiTinh = @GioiTinh, " +
                    "SDT = @SDT WHERE MaKH = @MaKH";

                int result = DataProvider.Instance.ExecuteNonQuery(query,
                    new SqlParameter[] {
                        new SqlParameter("@MaKH", khachHang.MaKH),
                        new SqlParameter("@HoTen", khachHang.HoTen),
                        new SqlParameter("@GioiTinh", khachHang.GioiTinh ?? ""),
                        new SqlParameter("@SDT", khachHang.SDT ?? "")
                    });

                return result > 0;
            }
            catch { return false; }
        }

        public bool XoaKhachHang(string maKH)
        {
            try
            {
                string query = "DELETE FROM KhachHang WHERE MaKH = @MaKH";
                int result = DataProvider.Instance.ExecuteNonQuery(query,
                    new SqlParameter[] {
                        new SqlParameter("@MaKH", maKH)
                    });

                return result > 0;
            }
            catch { return false; }
        }

        public KhachHangDTO LayKhachHangTheoMa(string maKH)
        {
            try
            {
                string query = "SELECT * FROM KhachHang WHERE MaKH = @MaKH";
                DataTable dt = DataProvider.Instance.ExecuteQuery(query,
                    new SqlParameter[] {
                        new SqlParameter("@MaKH", maKH)
                    });

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    return new KhachHangDTO
                    {
                        MaKH = row["MaKH"].ToString(),
                        HoTen = row["HoTen"].ToString(),
                        GioiTinh = row["GioiTinh"].ToString(),
                        SDT = row["SDT"].ToString()
                    };
                }
                return null;
            }
            catch { return null; }
        }
    }
}
