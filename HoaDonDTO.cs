using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HoaDonDTO
    {
        public string MaHD { get; set; }
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public decimal TongTien { get; set; }
        public string MaNV { get; set; }
        public string MaKH { get; set; }

        /// <summary>Có thể null nếu không áp dụng khuyến mãi.</summary>
        public string MaKM { get; set; }
        public string MaBan { get; set; }
        public string TrangThai { get; set; }
    }
}
