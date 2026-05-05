using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class SanPhamDAO
    {
        public List<SanPhamDTO> LayDanhSachSanPham()
        {
            var list = new List<SanPhamDTO>();
            DataTable dt = DataProvider.Instance.ExecuteQuery(
                "SELECT MaSP, TenSP, GiaBan FROM SanPham ORDER BY TenSP");

            foreach (DataRow row in dt.Rows)
                list.Add(new SanPhamDTO
                {
                    MaSP = row["MaSP"].ToString(),
                    TenSP = row["TenSP"].ToString(),
                    GiaBan = (decimal)row["GiaBan"]
                });

            return list;
        }

        public DataTable LayDanhSachSanPhamFull()
        {
            return DataProvider.Instance.ExecuteQuery(
                "SELECT MaSP, TenSP, GiaBan, TrangThai FROM SanPham ORDER BY TenSP");
        }

        public bool ThemSanPham(SanPhamDTO sanPham)
        {
            try
            {
                string query = "INSERT INTO SanPham (MaSP, TenSP, GiaBan, TrangThai) " +
                    "VALUES (@MaSP, @TenSP, @GiaBan, @TrangThai)";

                object result = DataProvider.Instance.ExecuteScalar(query,
                    new SqlParameter[] {
                        new SqlParameter("@MaSP", sanPham.MaSP),
                        new SqlParameter("@TenSP", sanPham.TenSP),
                        new SqlParameter("@GiaBan", sanPham.GiaBan),
                        new SqlParameter("@TrangThai", sanPham.TrangThai ? 1 : 0)
                    });

                return result != null;
            }
            catch { return false; }
        }

        public bool SuaSanPham(SanPhamDTO sanPham)
        {
            try
            {
                string query = "UPDATE SanPham SET TenSP = @TenSP, GiaBan = @GiaBan, " +
                    "TrangThai = @TrangThai WHERE MaSP = @MaSP";

                int result = DataProvider.Instance.ExecuteNonQuery(query,
                    new SqlParameter[] {
                        new SqlParameter("@MaSP", sanPham.MaSP),
                        new SqlParameter("@TenSP", sanPham.TenSP),
                        new SqlParameter("@GiaBan", sanPham.GiaBan),
                        new SqlParameter("@TrangThai", sanPham.TrangThai ? 1 : 0)
                    });

                return result > 0;
            }
            catch { return false; }
        }

        public bool XoaSanPham(string maSP)
        {
            try
            {
                string query = "DELETE FROM SanPham WHERE MaSP = @MaSP";
                int result = DataProvider.Instance.ExecuteNonQuery(query,
                    new SqlParameter[] {
                        new SqlParameter("@MaSP", maSP)
                    });

                return result > 0;
            }
            catch { return false; }
        }

        public SanPhamDTO LaySanPhamTheoMa(string maSP)
        {
            try
            {
                string query = "SELECT * FROM SanPham WHERE MaSP = @MaSP";
                DataTable dt = DataProvider.Instance.ExecuteQuery(query,
                    new SqlParameter[] {
                        new SqlParameter("@MaSP", maSP)
                    });

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    return new SanPhamDTO
                    {
                        MaSP = row["MaSP"].ToString(),
                        TenSP = row["TenSP"].ToString(),
                        GiaBan = (decimal)row["GiaBan"],
                        TrangThai = (bool)row["TrangThai"]
                    };
                }
                return null;
            }
            catch { return null; }
        }
    }
}