using BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class FrmReport : Form
    {
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();
        public FrmReport()
        {
            InitializeComponent();
        }
        private void FrmReport_Load(object sender, EventArgs e)
        {
            // Mặc định khi mở Form sẽ thống kê hóa đơn trong ngày hôm nay
            dtpTuNgay.Value = DateTime.Now;
            dtpDenNgay.Value = DateTime.Now;
            ThongKeDuLieu();
        }
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            ThongKeDuLieu();
        }

        private void ThongKeDuLieu()
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value;
                DateTime denNgay = dtpDenNgay.Value;

                // 1. Gọi BUS để lấy dữ liệu
                DataTable dt = _hoaDonBUS.ThongKeHoaDon(tuNgay, denNgay);

                // 2. Gán dữ liệu lên DataGridView
                dgvThongKe.DataSource = dt;

                // Tuỳ chỉnh lại tiêu đề cột cho đẹp
                if (dgvThongKe.Columns.Count > 0)
                {
                    dgvThongKe.Columns["MaHD"].HeaderText = "Mã HĐ";
                    dgvThongKe.Columns["NgayLap"].HeaderText = "Ngày Lập";
                    dgvThongKe.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvThongKe.Columns["TongTien"].HeaderText = "Tổng Tiền";
                    dgvThongKe.Columns["TongTien"].DefaultCellStyle.Format = "#,##0";
                    dgvThongKe.Columns["MaNV"].HeaderText = "Mã NV";
                    dgvThongKe.Columns["MaKH"].HeaderText = "Mã KH";
                    dgvThongKe.Columns["MaKM"].HeaderText = "Mã KM";
                }

                // 3. Tính tổng doanh thu
                decimal tongDoanhThu = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["TongTien"] != DBNull.Value)
                    {
                        tongDoanhThu += Convert.ToDecimal(row["TongTien"]);
                    }
                }

                // 4. Hiển thị lên Label
                lblTongDoanhThu.Text = $"Tổng Doanh Thu: {tongDoanhThu:#,##0} VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
