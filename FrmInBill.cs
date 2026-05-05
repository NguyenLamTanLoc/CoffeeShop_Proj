using DTO;
using Microsoft.Reporting.WinForms;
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
    public partial class FrmInBill : Form
    {
        private string _maHD;
        private decimal _tongTien;
        private List<ChiTietHoaDonDTO> _chiTiet;

        // Cập nhật constructor để nhận thêm List giỏ hàng
        public FrmInBill(string maHD, decimal tongTien, List<ChiTietHoaDonDTO> chiTiet)
        {
            InitializeComponent();
            _maHD = maHD;
            _tongTien = tongTien;
            _chiTiet = chiTiet;
        }

        private void FrmInBill_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Reset lại đường dẫn để xóa các cấu hình bị kẹt hoặc bị sai trong Designer
                reportViewer1.LocalReport.ReportPath = null;

                // 2. Gọi file RDLC dưới dạng Tài nguyên nhúng (EmbeddedResource)
                // Cú pháp chuẩn phải có tên Project ở đầu: TênProject.TenFile.rdlc
                reportViewer1.LocalReport.ReportEmbeddedResource = "GUI.FrmInBill.rdlc";

                // 3. Cài đặt các Parameter (Thông tin chung như Mã HD, Tổng Tiền)
                ReportParameter[] param = new ReportParameter[]
                {
            new ReportParameter("pMaHD", _maHD),
            new ReportParameter("pTongTien", _tongTien.ToString("#,##0") + "đ")
                };
                reportViewer1.LocalReport.SetParameters(param);

                // 4. Cài đặt DataSource (Danh sách chi tiết các món đã mua)
                ReportDataSource rds = new ReportDataSource("DataSetChiTiet", _chiTiet);

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(rds);

                // 5. Render báo cáo
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                // Bắt lỗi chi tiết nhất nếu có
                string loiChiTiet = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Lỗi chi tiết: " + loiChiTiet, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
