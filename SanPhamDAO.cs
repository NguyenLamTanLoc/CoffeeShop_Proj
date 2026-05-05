using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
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
    }
}