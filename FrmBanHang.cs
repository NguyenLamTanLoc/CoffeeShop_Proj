using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class FrmBanHang : Form
    {
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();
        private readonly SanPhamBUS _sanPhamBUS = new SanPhamBUS();   // ✅ dùng BUS
        private readonly NhanVienBUS _nhanVienBUS = new NhanVienBUS();  // ✅ dùng BUS
        private readonly KhachHangBUS _khachHangBUS = new KhachHangBUS(); // ✅ dùng BUS

        private List<ChiTietHoaDonDTO> _gioHang = new List<ChiTietHoaDonDTO>();
        private double _phanTramGiam = 0;
        private string _maKMHopLe = null;

        public FrmBanHang()
        {
            InitializeComponent();
        }

        private void FrmBanHang_Load(object sender, EventArgs e)
        {
            LoadSanPham();
            LoadNhanVienVaKhachHang();
            KhoiTaoGioHangGrid();
        }

        private void LoadSanPham()
        {
            var dsSP = _sanPhamBUS.LayDanhSachSanPham(); // ✅
            cboSanPham.DataSource = dsSP;
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";
        }

        private void LoadNhanVienVaKhachHang()
        {
            // ✅ Không gọi DataProvider từ GUI nữa
            var dtNV = _nhanVienBUS.LayDanhSachNhanVien();
            cboNhanVien.DataSource = dtNV;
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";

            var dtKH = _khachHangBUS.LayDanhSachKhachHang();
            cboKhachHang.DataSource = dtKH;
            cboKhachHang.DisplayMember = "HoTen";
            cboKhachHang.ValueMember = "MaKH";
        }

        private void KhoiTaoGioHangGrid()
        {
            dgvGioHang.AutoGenerateColumns = false;
            dgvGioHang.Columns.Clear();

            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Mã SP", DataPropertyName = "MaSP", Width = 80 });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Tên SP", DataPropertyName = "TenSP", Width = 180 });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "SL", DataPropertyName = "SoLuong", Width = 50 });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Đơn giá",
                DataPropertyName = "GiaBanThucTe",
                Width = 100,
                DefaultCellStyle = { Format = "#,##0",
                                     Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Thành tiền",
                DataPropertyName = "ThanhTien",
                Width = 110,
                DefaultCellStyle = { Format = "#,##0",
                                     Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            // ✅ Kiểm tra cast an toàn
            SanPhamDTO sp = cboSanPham.SelectedItem as SanPhamDTO;

            // Nếu sp bị null (không cast được), lập tức thoát hàm
            if (sp == null) return;

            int soLuong = (int)nudSoLuong.Value;
            var existing = _gioHang.Find(x => x.MaSP == sp.MaSP);

            if (existing != null)
                existing.SoLuong += soLuong;
            else
                _gioHang.Add(new ChiTietHoaDonDTO
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    SoLuong = soLuong,
                    GiaBanThucTe = sp.GiaBan
                });

            RefreshGioHang();
        }

        private void RefreshGioHang()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = new BindingList<ChiTietHoaDonDTO>(_gioHang);
            TinhVaHienThiTongTien();
        }

        private void TinhVaHienThiTongTien()
        {
            decimal tongGoc = _gioHang.Sum(ct => ct.ThanhTien); // ✅ dùng LINQ

            if (_phanTramGiam > 0)
            {
                decimal tongSauGiam = _hoaDonBUS.TinhTongTienSauGiam(tongGoc, _phanTramGiam);
                lblTongTien.Text =
                    $"Tổng: {tongGoc:#,##0}đ  →  Sau giảm ({_phanTramGiam * 100:0}%): " +
                    $"{tongSauGiam:#,##0}đ";
            }
            else
            {
                lblTongTien.Text = $"Tổng: {tongGoc:#,##0}đ";
            }
        }

        private void btnApDungKM_Click(object sender, EventArgs e)
        {
            string maKM = txtMaKM.Text.Trim();

            if (string.IsNullOrEmpty(maKM))
            {
                _phanTramGiam = 0;
                _maKMHopLe = null;
                TinhVaHienThiTongTien();
                return;
            }

            decimal tongGoc = _gioHang.Sum(ct => ct.ThanhTien);

            if (_hoaDonBUS.KiemTraKhuyenMai(maKM, tongGoc, out double ptGiam))
            {
                _phanTramGiam = ptGiam;
                _maKMHopLe = maKM;
                MessageBox.Show($"Áp dụng KM thành công! Giảm {ptGiam * 100:0}%",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _phanTramGiam = 0;
                _maKMHopLe = null;
                MessageBox.Show(
                    "Mã khuyến mãi không hợp lệ hoặc đơn hàng chưa đủ điều kiện.",
                    "Lỗi KM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            TinhVaHienThiTongTien();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Tính tổng tiền trước để gán vào hd.TongTien
            decimal tongGoc = _gioHang.Sum(ct => ct.ThanhTien);
            decimal tongSauGiam = _hoaDonBUS.TinhTongTienSauGiam(tongGoc, _phanTramGiam);

            var hd = new HoaDonDTO
            {
                NgayLap = DateTime.Now,
                MaNV = cboNhanVien.SelectedValue?.ToString(),
                MaKH = cboKhachHang.SelectedValue?.ToString(),
                MaKM = _maKMHopLe,
                TongTien = tongSauGiam  // ✅ gán trước khi truyền vào BUS
            };

            try
            {
                string maHDMoi = _hoaDonBUS.ThanhToanHoaDon(hd, _gioHang);

                MessageBox.Show(
                    $"Thanh toán thành công!\n" +
                    $"Mã hóa đơn : {maHDMoi}\n" +
                    $"Tổng tiền  : {hd.TongTien:#,##0}đ",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (MessageBox.Show("In hóa đơn?", "In Bill", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Truyền thêm _gioHang vào FrmInBill để load lên Report
                    var frmIn = new FrmInBill(maHDMoi, hd.TongTien, _gioHang);
                    frmIn.ShowDialog();
                }

                // Reset form
                _gioHang.Clear();
                _phanTramGiam = 0;
                _maKMHopLe = null;
                txtMaKM.Clear();
                RefreshGioHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi thanh toán",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvGioHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _gioHang.Count) return;

            // ✅ Hiện tên món trong hộp thoại xác nhận
            var item = _gioHang[e.RowIndex];
            if (MessageBox.Show($"Xóa '{item.TenSP}' khỏi giỏ hàng?", "Xác nhận",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _gioHang.RemoveAt(e.RowIndex);
                RefreshGioHang();
            }
        }
    }
}