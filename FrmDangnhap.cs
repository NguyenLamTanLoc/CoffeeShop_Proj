using BUS;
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
    public partial class FrmDangnhap : Form
    {
        private readonly NhanVienBUS _nhanVienBUS = new NhanVienBUS();
        public FrmDangnhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            // 1. Kiểm tra nhập liệu trên UI
            if (string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Vui lòng nhập Mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return;
            }

            if (string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            // 2. Gọi BUS kiểm tra đăng nhập
            NhanVienDTO nvDangNhap = _nhanVienBUS.KiemTraDangNhap(maNV, matKhau);

            if (nvDangNhap != null)
            {
                // 3. Đăng nhập thành công -> Gọi FrmMain và truyền nhân viên sang
                FrmMain frmMain = new FrmMain(nvDangNhap);

                this.Hide(); // Tạm ẩn form đăng nhập
                frmMain.ShowDialog(); // Hiện FrmMain

                //KIỂM TRA LÝ DO FRMMAIN BỊ ĐÓNG:
                if (frmMain.LaDangXuat == true)
                {
                    // Trường hợp 1: Người dùng bấm nút "Đăng xuất"
                    this.Show(); // Hiện lại form Đăng nhập
                    txtMatKhau.Clear();
                    txtMaNV.Focus();
                }
                else
                {
                    // Trường hợp 2: Người dùng bấm nút 'X' màu đỏ để tắt FrmMain
                    // -> Thoát hoàn toàn chương trình
                    Application.Exit();
                }

            }
            else
            {
                MessageBox.Show("Mã nhân viên hoặc mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Code cho nút Thoát phần mềm
            Application.Exit();
        }
    }
}
