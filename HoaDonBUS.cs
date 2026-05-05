using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAO;
using DTO;

namespace BUS
{
    /// <summary>
    /// Lớp Business Use-case Service cho Hóa Đơn.
    /// Chứa toàn bộ nghiệp vụ: validate, tính toán giảm giá, điều phối gọi DAO.
    /// GUI chỉ được phép gọi qua lớp BUS – không gọi thẳng xuống DAO.
    /// </summary>
    public class HoaDonBUS
    {
        private readonly HoaDonDAO _hoaDonDAO = new HoaDonDAO();

        // ── KIỂM TRA KHUYẾN MÃI ───────────────────────────────────────────────
        /// <summary>
        /// Kiểm tra mã KM có tồn tại trong DB và đơn hàng có đủ GiaTriToiThieu không.
        /// </summary>
        /// <param name="maKM">Mã khuyến mãi cần kiểm tra.</param>
        /// <param name="tongTien">Tổng tiền trước giảm của đơn hàng.</param>
        /// <param name="phanTramGiam">Out: % giảm (0.0 nếu KM không hợp lệ).</param>
        /// <returns>True nếu KM hợp lệ và có thể áp dụng.</returns>
        public bool KiemTraKhuyenMai(string maKM, decimal tongTien,
                                     out double phanTramGiam)
        {
            phanTramGiam = 0;

            if (string.IsNullOrWhiteSpace(maKM))
                return false;

            DataTable dt = _hoaDonDAO.LayThongTinKhuyenMai(maKM);

            if (dt.Rows.Count == 0)
                return false;   // Mã KM không tồn tại

            decimal giaTriToiThieu = (decimal)dt.Rows[0]["GiaTriToiThieu"];
            if (tongTien < giaTriToiThieu)
                return false;   // Chưa đủ giá trị tối thiểu

            phanTramGiam = Convert.ToDouble(dt.Rows[0]["PhanTramGiam"]);
            return true;
        }

        // ── TÍNH TIỀN SAU GIẢM ───────────────────────────────────────────────
        public decimal TinhTongTienSauGiam(decimal tongTienGoc, double phanTramGiam)
        {
            return Math.Round(tongTienGoc * (1 - (decimal)phanTramGiam), 0);
        }

        // ── THANH TOÁN – điều phối nghiệp vụ rồi gọi DAO ────────────────────
        /// <summary>
        /// Validate đầu vào → tính giảm giá → gọi HoaDonDAO.ThanhToanHoaDon.
        /// </summary>
        /// <returns>MaHD vừa tạo thành công.</returns>
        public string ThanhToanHoaDon(HoaDonDTO hd, List<ChiTietHoaDonDTO> listCTHD)
        {
            // Validate
            if (listCTHD == null || listCTHD.Count == 0)
                throw new Exception("Giỏ hàng không được để trống.");

            if (string.IsNullOrWhiteSpace(hd.MaNV))
                throw new Exception("Chưa chọn nhân viên.");

            if (string.IsNullOrWhiteSpace(hd.MaKH))
                throw new Exception("Chưa chọn khách hàng.");

            // Tính tổng tiền gốc từ giỏ hàng
            decimal tongGoc = 0;
            foreach (var ct in listCTHD)
                tongGoc += ct.ThanhTien;

            // Áp dụng khuyến mãi nếu có
            if (!string.IsNullOrWhiteSpace(hd.MaKM))
            {
                if (KiemTraKhuyenMai(hd.MaKM, tongGoc, out double ptGiam))
                    hd.TongTien = TinhTongTienSauGiam(tongGoc, ptGiam);
                else
                    throw new Exception(
                        $"Mã khuyến mãi '{hd.MaKM}' không hợp lệ hoặc " +
                        $"đơn hàng chưa đủ giá trị tối thiểu.");
            }
            else
            {
                hd.TongTien = tongGoc;
                hd.MaKM = null;   // đảm bảo lưu NULL vào DB
            }

            // Gọi DAO thực hiện ghi DB (có Transaction bên trong DAO)
            return _hoaDonDAO.ThanhToanHoaDon(hd, listCTHD);
        }

        public DataTable ThongKeHoaDon(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
            {
                throw new Exception("Khoảng thời gian không hợp lệ: 'Từ ngày' không được lớn hơn 'Đến ngày'.");
            }

            return _hoaDonDAO.LayDanhSachHoaDonTheoNgay(tuNgay, denNgay);
        }
    }
}