using DTO;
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
    public partial class FrmMain : Form
    {
        //Thêm một biến cờ (flag) để theo dõi trạng thái
        public bool LaDangXuat = false;

        // Biến lưu trữ nhân viên đang đăng nhập hệ thống
        private NhanVienDTO _nhanVienDangNhap;
        public FrmMain()
        {
            InitializeComponent();
        }

        // ✅ Constructor nhận dữ liệu từ FrmLogin truyền sang
        public FrmMain(NhanVienDTO nhanVien)
        {
            InitializeComponent();
            _nhanVienDangNhap = nhanVien;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Hiển thị tên nhân viên lên tiêu đề của phần mềm
            if (_nhanVienDangNhap != null)
            {
                this.Text = $"Hệ Thống Quản Lý Quán Cà Phê - Nhân viên: {_nhanVienDangNhap.HoTen}";
            }
        }

        /// Hàm hỗ trợ mở Form con bên trong FrmMain (MDI Child)
        /// Ngăn chặn việc mở 1 form nhiều lần
        private void MoFormCon(Form frmCon)
        {
            // Kiểm tra xem form con này đã được mở chưa
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.Name == frmCon.Name)
                {
                    frm.Activate(); // Nếu mở rồi thì focus (đưa lên trên cùng)
                    return;
                }
            }

            // Nếu chưa mở thì cấu hình nó là form con và hiển thị
            frmCon.MdiParent = this;
            frmCon.Dock = DockStyle.Fill; // Cho form con tự động phình to lấp đầy form cha
            frmCon.Show();
        }

        private void btnBanHang_Click(object sender, EventArgs e)
        {
            // Mở FrmBanHang
            FrmBanHang frm = new FrmBanHang();
            MoFormCon(frm);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            // Mở FrmReport
            FrmReport frm = new FrmReport();
            MoFormCon(frm);
        }

        private void btnQuanLy_Click(object sender, EventArgs e)
        {
            FrmQuanLy frm = new FrmQuanLy();
            MoFormCon(frm);
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // 1. Báo cho hệ thống biết là đang Đăng xuất (chứ không phải tắt phần mềm)
                LaDangXuat = true;

                // 2. CHỈ ĐÓNG FRMMAIN LẠI. KHÔNG ĐƯỢC GỌI NEW FRMDANGNHAP Ở ĐÂY!
                this.Close();
            }
        }
    }
}
