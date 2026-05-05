using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SanPhamDTO
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal GiaBan { get; set; }
        public bool TrangThai { get; set; }

        // Dùng để hiển thị trong ComboBox
        public override string ToString() => $"{TenSP} ({GiaBan:#,##0}đ)";
    }
}
