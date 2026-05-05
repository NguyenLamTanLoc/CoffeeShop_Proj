using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietHoaDonDTO
    {
        public string MaHD { get; set; }
        public string MaSP { get; set; }
        public string TenSP { get; set; }   // dùng hiển thị trên UI, không lưu DB
        public int SoLuong { get; set; }
        public decimal GiaBanThucTe { get; set; }

        /// <summary>Tính nhanh thành tiền từng dòng (không lưu DB).</summary>
        public decimal ThanhTien => SoLuong * GiaBanThucTe;
    }
}
