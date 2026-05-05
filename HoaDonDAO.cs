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
    public class HoaDonDAO
    {
        // ── THANH TOÁN (có SqlTransaction) ────────────────────────────────────
        /// <summary>
        /// Ghi hóa đơn + toàn bộ chi tiết vào DB trong một Transaction.
        /// Nếu bất kỳ bước nào lỗi → tự động Rollback, ném Exception lên BUS.
        /// </summary>
        /// <returns>MaHD đã lưu thành công.</returns>
        public string ThanhToanHoaDon(HoaDonDTO hd, List<ChiTietHoaDonDTO> listCTHD)
        {
            using (var conn = new SqlConnection(DataProvider.Instance.ConnectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // ── BƯỚC 1: Sinh MaHD tự động theo thời gian ────────────
                    hd.MaHD = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    // ── BƯỚC 2: Insert vào bảng HoaDon ──────────────────────
                    string sqlHD = @"INSERT INTO HoaDon (MaHD, NgayLap, TongTien, MaNV, MaKH, MaKM) VALUES (@MaHD, @NgayLap, @TongTien, @MaNV, @MaKH, @MaKM)";

                    using (var cmdHD = new SqlCommand(sqlHD, conn, transaction))
                    {
                        cmdHD.Parameters.AddWithValue("@MaHD", hd.MaHD);
                        cmdHD.Parameters.AddWithValue("@NgayLap", hd.NgayLap);
                        cmdHD.Parameters.AddWithValue("@TongTien", hd.TongTien);
                        cmdHD.Parameters.AddWithValue("@MaNV", hd.MaNV);
                        cmdHD.Parameters.AddWithValue("@MaKH", hd.MaKH);
                        // MaKM có thể NULL
                        cmdHD.Parameters.Add(new SqlParameter("@MaKM", (object)hd.MaKM ?? DBNull.Value));

                        cmdHD.ExecuteNonQuery();
                    }

                    // ── BƯỚC 3: Insert từng dòng vào ChiTietHoaDon ──────────
                    string sqlCT = @"INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, GiaBanThucTe) VALUES (@MaHD, @MaSP, @SoLuong, @GiaBanThucTe)";

                    foreach (var ct in listCTHD)
                    {
                        using (var cmdCT = new SqlCommand(sqlCT, conn, transaction))
                        {
                            cmdCT.Parameters.AddWithValue("@MaHD", hd.MaHD);
                            cmdCT.Parameters.AddWithValue("@MaSP", ct.MaSP);
                            cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                            cmdCT.Parameters.AddWithValue("@GiaBanThucTe", ct.GiaBanThucTe);
                            cmdCT.ExecuteNonQuery();
                        }
                    }

                    // ── BƯỚC 4: Commit nếu toàn bộ thành công ───────────────
                    transaction.Commit();
                    return hd.MaHD;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Lỗi thanh toán hóa đơn: " + ex.Message, ex);
                }
            }
        }

        // ── LẤY THÔNG TIN KHUYẾN MÃI ─────────────────────────────────────────
        public DataTable LayThongTinKhuyenMai(string maKM)
        {
            string sql = @"
                SELECT GiaTriToiThieu, PhanTramGiam
                FROM   KhuyenMai
                WHERE  MaKM = @MaKM";

            return DataProvider.Instance.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@MaKM", maKM)
            });
        }

        // ── LẤY DANH SÁCH HÓA ĐƠN (báo cáo) ─────────────────────────────────
        public DataTable LayDanhSachHoaDon()
        {
            string sql = @"
                SELECT hd.MaHD, hd.NgayLap, hd.TongTien,
                       nv.HoTen AS TenNV,
                       kh.HoTen AS TenKH,
                       km.TenKM
                FROM   HoaDon hd
                LEFT JOIN NhanVien  nv ON hd.MaNV = nv.MaNV
                LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                LEFT JOIN KhuyenMai km ON hd.MaKM = km.MaKM
                ORDER  BY hd.NgayLap DESC";

            return DataProvider.Instance.ExecuteQuery(sql);
        }

        // ── LẤY CHI TIẾT HÓA ĐƠN để in bill ─────────────────────────────────
        public DataTable LayChiTietHoaDon(string maHD)
        {
            string sql = @"
                SELECT ct.MaSP,
                       sp.TenSP,
                       ct.SoLuong,
                       ct.GiaBanThucTe,
                       (ct.SoLuong * ct.GiaBanThucTe) AS ThanhTien
                FROM   ChiTietHoaDon ct
                INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
                WHERE  ct.MaHD = @MaHD";

            return DataProvider.Instance.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@MaHD", maHD)
            });
        }

        // ── LẤY HEADER HÓA ĐƠN để in bill ───────────────────────────────────
        public DataTable LayHeaderHoaDon(string maHD)
        {
            string sql = @"
                SELECT hd.MaHD, hd.NgayLap, hd.TongTien,
                       nv.HoTen AS TenNV,
                       kh.HoTen AS TenKH,
                       ISNULL(km.TenKM, N'Không có') AS TenKM,
                       ISNULL(km.PhanTramGiam, 0)    AS PhanTramGiam
                FROM   HoaDon hd
                LEFT JOIN NhanVien  nv ON hd.MaNV = nv.MaNV
                LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                LEFT JOIN KhuyenMai km ON hd.MaKM = km.MaKM
                WHERE  hd.MaHD = @MaHD";

            return DataProvider.Instance.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@MaHD", maHD)
            });
        }

        public DataTable LayDanhSachHoaDonTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            // Lấy từ 00:00:00 của ngày bắt đầu đến 23:59:59 của ngày kết thúc
            string query = "SELECT MaHD, NgayLap, TongTien, MaNV, MaKH, MaKM FROM HoaDon " +
                           "WHERE NgayLap >= @TuNgay AND NgayLap <= @DenNgay " +
                           "ORDER BY NgayLap DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1).AddTicks(-1))
            };

            return DataProvider.Instance.ExecuteQuery(query, parameters);
        }
    }
}