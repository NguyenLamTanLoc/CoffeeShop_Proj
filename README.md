# CoffeeShop_Proj

Ứng dụng quản lý quán cà phê dạng desktop cho Windows, được viết bằng C# WinForms và SQL Server. Dự án hỗ trợ đăng nhập nhân viên, quản lý nhân viên - khách hàng - sản phẩm, tạo và thanh toán hóa đơn, áp dụng khuyến mãi, thống kê doanh thu và in hóa đơn bằng ReportViewer.

## Tính năng

- Đăng nhập nhân viên và đăng xuất
- Bán hàng với giỏ hàng, chọn nhân viên và khách hàng
- Áp dụng mã khuyến mãi theo điều kiện giá trị tối thiểu
- Tạo hóa đơn và lưu chi tiết trong một SQL transaction
- Quản lý nhân viên, khách hàng và sản phẩm
- Thống kê hóa đơn theo khoảng ngày và tổng doanh thu
- In hóa đơn dưới dạng báo cáo RDLC

## Công nghệ

- C# / .NET Framework 4.7.2
- Windows Forms
- Microsoft SQL Server
- ADO.NET và `SqlParameter`
- Microsoft Report Viewer (`Microsoft.ReportingServices.ReportViewerControl.Winforms`)
- Microsoft SQL Server Types

## Kiến trúc

Dự án áp dụng kiến trúc phân tầng:

```text
GUI             Giao diện WinForms: đăng nhập, bán hàng, quản lý, thống kê, in bill
  └─ BUS       Nghiệp vụ và validation
      └─ DAO    Truy vấn SQL Server
          └─ DTO    Dữ liệu dùng để trao đổi giữa các tầng
```

Luồng bán hàng chính:

```text
FrmDangnhap -> FrmMain -> FrmBanHang
                              ├─ SanPhamBUS / NhanVienBUS / KhachHangBUS
                              └─ HoaDonBUS -> HoaDonDAO -> SQL Server
                                        └─ FrmInBill (RDLC Report Viewer)
```

Các lớp đáng chú ý:

- `Program.cs`: entry point, khởi động `FrmDangnhap`
- `DataProvider.cs`: singleton quản lý connection string và thao tác ADO.NET
- `HoaDonBUS.cs`: kiểm tra khuyến mãi, tính tổng tiền và điều phối thanh toán
- `HoaDonDAO.cs`: lưu hóa đơn và chi tiết bằng `SqlTransaction`
- `FrmBanHang.cs`: giỏ hàng, khuyến mãi và thanh toán
- `FrmQuanLy.cs`: CRUD nhân viên, khách hàng và sản phẩm
- `FrmReport.cs`: thống kê hóa đơn theo ngày
- `FrmInBill.cs`: hiển thị hóa đơn bằng Report Viewer
- `DB/CuaHangCoffee_Update_Duy.sql`: script tạo và khởi tạo cơ sở dữ liệu

## Cơ sở dữ liệu

Hai script SQL có trong thư mục `DB/`:

- `CuaHangCoffee_Update_Duy.sql`: tạo database `CuaHangCoffe` cùng các bảng chính và dữ liệu mẫu
- `CuaHangCoffee.sql`: bản script database đầy đủ hơn từ SQL Server

Các thực thể chính gồm:

- `NhanVien`
- `KhachHang`
- `SanPham`
- `KhuyenMai`
- `HoaDon`
- `ChiTietHoaDon`

## Yêu cầu môi trường

- Windows
- Visual Studio có hỗ trợ `.NET desktop development` và Windows Forms
- `.NET Framework 4.7.2`
- SQL Server hoặc SQL Server Express
- SQL Server Management Studio (khuyến nghị)

Các gói NuGet được khai báo trong `packages.config`:

- `Microsoft.ReportingServices.ReportViewerControl.Winforms` 150.1652.0
- `Microsoft.SqlServer.Types` 14.0.314.76

## Cài đặt và chạy

1. Clone repository:

```bash
git clone https://github.com/NguyenLamTanLoc/CoffeeShop_Proj.git
cd CoffeeShop_Proj
```

2. Mở SQL Server Management Studio, chạy script phù hợp trong thư mục `DB/` để tạo database.

3. Mở `DataProvider.cs` và cập nhật connection string cho máy của bạn:

```csharp
private readonly string _connectionString =
    @"Data Source=localhost;Initial Catalog=CuaHangCoffe;Integrated Security=True;";
```

Trong đó:

- `Data Source`: tên instance SQL Server
- `Initial Catalog`: tên database đã tạo
- `Integrated Security=True`: sử dụng Windows Authentication

Nếu dùng SQL Server Authentication, thay bằng `User ID=...;Password=...` và giữ thông tin đăng nhập ngoài mã nguồn.

4. Mở repository bằng Visual Studio và restore NuGet packages.

5. Repository hiện lưu các lớp GUI, BUS, DAO, DTO trong cùng thư mục gốc. Một số tệp `.csproj` cũng chứa đường dẫn project reference hướng đến thư mục sibling hoặc đường dẫn cũ. Nếu Visual Studio báo project reference không hợp lệ, tạo lại hoặc cập nhật các reference trong `GUI.csproj`, `BUS.csproj`, `DAO.csproj` và `DTO.csproj` sao cho trỏ đúng thư mục chứa dự án hiện tại.

6. Build và chạy dự án chứa `Program.cs`:

```text
GUI.csproj -> Start
```

Hoặc build bằng Developer Command Prompt:

```cmd
msbuild GUI.csproj /p:Configuration=Debug
```

Sau đó chạy file:

```text
bin\Debug\GUI.exe
```

## Đăng nhập

Ứng dụng đọc tài khoản từ bảng `NhanVien` bằng cặp `MaNV` và `MatKhau`. Khi database chưa có dữ liệu cột mật khẩu hoặc nhân viên mẫu, hãy thêm bản ghi phù hợp trước khi đăng nhập.

## Lưu ý

- Script SQL và connection string có thể khác nhau về tên database: `CuaHangCaffee`, `CuaHangCoffee` hoặc `CuaHangCoffe`. Cần thống nhất một tên database trong script và `DataProvider.cs`.
- `App.config` không tồn tại trong commit hiện tại dù `GUI.csproj` có khai báo; connection string hiện được lưu trực tiếp trong `DataProvider.cs`.
- Thư mục `Coffee_temp_code/` chứa code thử nghiệm hoặc phiên bản cũ và không nằm trong project hiện tại.
- Mật khẩu nhân viên chưa được mã hóa trong DAO hiện tại. Không sử dụng dữ liệu tài khoản thật nếu triển khai ứng dụng ra môi trường công cộng.
- Đường dẫn file .mdf/.ldf trong SQL script có thể trỏ tới thư mục máy cá nhân; hãy chỉnh lại trước khi tạo database.
