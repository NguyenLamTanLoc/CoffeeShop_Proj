using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class FrmQuanLy : Form
    {
        private readonly NhanVienBUS _nhanVienBUS = new NhanVienBUS();
        private readonly SanPhamBUS _sanPhamBUS = new SanPhamBUS();
        private readonly KhachHangBUS _khachHangBUS = new KhachHangBUS();
        
        private NhanVienDTO _currentNhanVien = null;
        private SanPhamDTO _currentSanPham = null;
        private KhachHangDTO _currentKhachHang = null;

        public FrmQuanLy()
        {
            InitializeComponent();
        }

        private void FrmQuanLy_Load(object sender, EventArgs e)
        {
            LoadNhanVienGrid();
            LoadSanPhamGrid();
            LoadKhachHangGrid();
            InitializeDatePicker();
        }

        // ═══════════════════════════════════════ NHÂN VIÊN ═══════════════════════════════════════

        private void InitializeDatePicker()
        {
            dtpNhanVienNgaySinh.Value = DateTime.Now.AddYears(-25);
        }

        private void LoadNhanVienGrid()
        {
            try
            {
                var dtNV = _nhanVienBUS.LayDanhSachNhanVien();
                dgvNhanVien.DataSource = dtNV;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSanPhamGrid()
        {
            try
            {
                var dtSP = _sanPhamBUS.LayDanhSachSanPhamFull();
                dgvSanPham.DataSource = dtSP;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearNhanVienControls()
        {
            txtMaNV.Clear();
            txtHoTenNV.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtpNhanVienNgaySinh.Value = DateTime.Now.AddYears(-25);
            txtMatKhau.Clear();
            chkLaQuanLy.Checked = false;
            _currentNhanVien = null;
        }

        private void ClearSanPhamControls()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtGiaBan.Clear();
            chkTrangThaiSP.Checked = true;
            _currentSanPham = null;
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                string maNV = row.Cells["MaNV"]?.Value?.ToString();

                if (!string.IsNullOrEmpty(maNV))
                {
                    _currentNhanVien = _nhanVienBUS.LayNhanVienTheoMa(maNV);
                    if (_currentNhanVien != null)
                    {
                        txtMaNV.Text = _currentNhanVien.MaNV;
                        txtHoTenNV.Text = _currentNhanVien.HoTen;
                        cboGioiTinh.SelectedItem = _currentNhanVien.GioiTinh;
                        dtpNhanVienNgaySinh.Value = _currentNhanVien.NgaySinh;
                        txtMatKhau.Text = _currentNhanVien.MatKhau;
                        chkLaQuanLy.Checked = _currentNhanVien.LaQuanLy;
                    }
                }
            }
        }

        private void btnThemNhanVien_Click(object sender, EventArgs e)
        {
            if (!ValidateNhanVienInput())
                return;

            if (_currentNhanVien == null) // Thêm mới
            {
                var nvMoi = new NhanVienDTO
                {
                    MaNV = txtMaNV.Text.Trim(),
                    HoTen = txtHoTenNV.Text.Trim(),
                    GioiTinh = cboGioiTinh.SelectedItem?.ToString() ?? "Nam",
                    NgaySinh = dtpNhanVienNgaySinh.Value,
                    MatKhau = txtMatKhau.Text,
                    LaQuanLy = chkLaQuanLy.Checked
                };

                if (_nhanVienBUS.ThemNhanVien(nvMoi))
                {
                    MessageBox.Show("Thêm nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhanVienGrid();
                    ClearNhanVienControls();
                }
                else
                {
                    MessageBox.Show("Thêm nhân viên thất bại! Kiểm tra mã nhân viên có bị trùng không.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Để thêm mới, vui lòng xóa dữ liệu hiện tại hoặc nhấn Mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSuaNhanVien_Click(object sender, EventArgs e)
        {
            if (_currentNhanVien == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên để sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateNhanVienInput())
                return;

            _currentNhanVien.HoTen = txtHoTenNV.Text.Trim();
            _currentNhanVien.GioiTinh = cboGioiTinh.SelectedItem?.ToString() ?? "Nam";
            _currentNhanVien.NgaySinh = dtpNhanVienNgaySinh.Value;
            _currentNhanVien.MatKhau = txtMatKhau.Text;
            _currentNhanVien.LaQuanLy = chkLaQuanLy.Checked;

            if (_nhanVienBUS.SuaNhanVien(_currentNhanVien))
            {
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNhanVienGrid();
                ClearNhanVienControls();
            }
            else
            {
                MessageBox.Show("Cập nhật nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaNhanVien_Click(object sender, EventArgs e)
        {
            if (_currentNhanVien == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa nhân viên '{_currentNhanVien.HoTen}'?", 
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_nhanVienBUS.XoaNhanVien(_currentNhanVien.MaNV))
                {
                    MessageBox.Show("Xóa nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhanVienGrid();
                    ClearNhanVienControls();
                }
                else
                {
                    MessageBox.Show("Xóa nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNewNhanVien_Click(object sender, EventArgs e)
        {
            ClearNhanVienControls();
        }

        private bool ValidateNhanVienInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTenNV.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTenNV.Focus();
                return false;
            }

            return true;
        }

        // ═══════════════════════════════════════ SẢN PHẨM ═══════════════════════════════════════

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];
                string maSP = row.Cells["MaSP"]?.Value?.ToString();

                if (!string.IsNullOrEmpty(maSP))
                {
                    _currentSanPham = _sanPhamBUS.LaySanPhamTheoMa(maSP);
                    if (_currentSanPham != null)
                    {
                        txtMaSP.Text = _currentSanPham.MaSP;
                        txtTenSP.Text = _currentSanPham.TenSP;
                        txtGiaBan.Text = _currentSanPham.GiaBan.ToString();
                        chkTrangThaiSP.Checked = _currentSanPham.TrangThai;
                    }
                }
            }
        }

        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            if (!ValidateSanPhamInput())
                return;

            if (_currentSanPham == null) // Thêm mới
            {
                var spMoi = new SanPhamDTO
                {
                    MaSP = txtMaSP.Text.Trim(),
                    TenSP = txtTenSP.Text.Trim(),
                    GiaBan = decimal.Parse(txtGiaBan.Text),
                    TrangThai = chkTrangThaiSP.Checked
                };

                if (_sanPhamBUS.ThemSanPham(spMoi))
                {
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSanPhamGrid();
                    ClearSanPhamControls();
                }
                else
                {
                    MessageBox.Show("Thêm sản phẩm thất bại! Kiểm tra mã sản phẩm có bị trùng không.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Để thêm mới, vui lòng xóa dữ liệu hiện tại hoặc nhấn Mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSuaSanPham_Click(object sender, EventArgs e)
        {
            if (_currentSanPham == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateSanPhamInput())
                return;

            _currentSanPham.TenSP = txtTenSP.Text.Trim();
            _currentSanPham.GiaBan = decimal.Parse(txtGiaBan.Text);
            _currentSanPham.TrangThai = chkTrangThaiSP.Checked;

            if (_sanPhamBUS.SuaSanPham(_currentSanPham))
            {
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSanPhamGrid();
                ClearSanPhamControls();
            }
            else
            {
                MessageBox.Show("Cập nhật sản phẩm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaSanPham_Click(object sender, EventArgs e)
        {
            if (_currentSanPham == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm '{_currentSanPham.TenSP}'?", 
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_sanPhamBUS.XoaSanPham(_currentSanPham.MaSP))
                {
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSanPhamGrid();
                    ClearSanPhamControls();
                }
                else
                {
                    MessageBox.Show("Xóa sản phẩm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNewSanPham_Click(object sender, EventArgs e)
        {
            ClearSanPhamControls();
        }

        private bool ValidateSanPhamInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sản phẩm", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSP.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSP.Focus();
                return false;
            }

            if (!decimal.TryParse(txtGiaBan.Text, out decimal giaBan) || giaBan <= 0)
            {
                MessageBox.Show("Vui lòng nhập giá bán hợp lệ (> 0)", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaBan.Focus();
                return false;
            }

            return true;
        }

        // ═════════════════════════════════════ KHÁCH HÀNG ═════════════════════════════════════

        private void LoadKhachHangGrid()
        {
            try
            {
                var dtKH = _khachHangBUS.LayDanhSachKhachHangFull();
                dgvKhachHang.DataSource = dtKH;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearKhachHangControls()
        {
            txtMaKH.Clear();
            txtHoTenKH.Clear();
            cboGioiTinhKH.SelectedIndex = 0;
            txtSDT.Clear();
            _currentKhachHang = null;
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                string maKH = row.Cells["MaKH"]?.Value?.ToString();

                if (!string.IsNullOrEmpty(maKH))
                {
                    _currentKhachHang = _khachHangBUS.LayKhachHangTheoMa(maKH);
                    if (_currentKhachHang != null)
                    {
                        txtMaKH.Text = _currentKhachHang.MaKH;
                        txtHoTenKH.Text = _currentKhachHang.HoTen;
                        cboGioiTinhKH.SelectedItem = _currentKhachHang.GioiTinh;
                        txtSDT.Text = _currentKhachHang.SDT;
                    }
                }
            }
        }

        private void btnThemKhachHang_Click(object sender, EventArgs e)
        {
            if (!ValidateKhachHangInput())
                return;

            if (_currentKhachHang == null)
            {
                var khMoi = new KhachHangDTO
                {
                    MaKH = txtMaKH.Text.Trim(),
                    HoTen = txtHoTenKH.Text.Trim(),
                    GioiTinh = cboGioiTinhKH.SelectedItem?.ToString() ?? "Nam",
                    SDT = txtSDT.Text.Trim()
                };

                if (_khachHangBUS.ThemKhachHang(khMoi))
                {
                    MessageBox.Show("Thêm khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadKhachHangGrid();
                    ClearKhachHangControls();
                }
                else
                {
                    MessageBox.Show("Thêm khách hàng thất bại! Kiểm tra mã khách hàng có bị trùng không.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Để thêm mới, vui lòng xóa dữ liệu hiện tại hoặc nhấn Mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSuaKhachHang_Click(object sender, EventArgs e)
        {
            if (_currentKhachHang == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateKhachHangInput())
                return;

            _currentKhachHang.HoTen = txtHoTenKH.Text.Trim();
            _currentKhachHang.GioiTinh = cboGioiTinhKH.SelectedItem?.ToString() ?? "Nam";
            _currentKhachHang.SDT = txtSDT.Text.Trim();

            if (_khachHangBUS.SuaKhachHang(_currentKhachHang))
            {
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKhachHangGrid();
                ClearKhachHangControls();
            }
            else
            {
                MessageBox.Show("Cập nhật khách hàng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaKhachHang_Click(object sender, EventArgs e)
        {
            if (_currentKhachHang == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa khách hàng '{_currentKhachHang.HoTen}'?", 
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_khachHangBUS.XoaKhachHang(_currentKhachHang.MaKH))
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadKhachHangGrid();
                    ClearKhachHangControls();
                }
                else
                {
                    MessageBox.Show("Xóa khách hàng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNewKhachHang_Click(object sender, EventArgs e)
        {
            ClearKhachHangControls();
        }

        private bool ValidateKhachHangInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng nhập mã khách hàng", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKH.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTenKH.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTenKH.Focus();
                return false;
            }

            return true;
        }
    }
}
