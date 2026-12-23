# FINAL_DESKTOP

Ứng dụng WinForms quản lý trung tâm Anh ngữ. Bản nộp trên `main` đã kèm bộ SQL demo trong thư mục [Database](Database).

## Chạy thử trên Windows

Cài Visual Studio với **.NET desktop development**, **.NET Framework 4.8 Developer Pack**, SQL Server Database Engine (có thể dùng Express) và SQL Server Management Studio (SSMS).

```powershell
git clone -b main https://github.com/MinhKhue-28/FINAL_DESKTOP.git
cd FINAL_DESKTOP
```

### 1. Tạo dữ liệu demo

Trong SSMS, dùng Windows Authentication kết nối tới SQL Server cục bộ với quyền tạo database. Chọn instance chưa có `QLTT`. Nếu đã có `QLTT` của nhóm, hãy dùng instance riêng để thử demo và giữ nguyên dữ liệu cũ.

Mở lần lượt từng file dưới đây trong SSMS, nhấn **Execute** và kiểm tra thành công trước khi chạy file tiếp theo trên cùng instance.

1. [01_CreateDatabase.sql](Database/01_CreateDatabase.sql) tạo `QLTT` và 19 bảng nghiệp vụ.
2. [02_SeedDemo.sql](Database/02_SeedDemo.sql) nạp dữ liệu và tài khoản demo một lần trên database trống vừa tạo.
3. [03_BaoTriPhongHoc.sql](Database/03_BaoTriPhongHoc.sql) bổ sung bảng bảo trì phòng học.

Chỉ cần thiết lập một lần. Nếu gặp lỗi 51001 hoặc 51002, kiểm tra lại instance và trạng thái database. Không xóa database đang có để chạy lại.

### 2. Kết nối và chạy

1. Mở `FINAL_DESKTOP.sln` trong Visual Studio. Nhấp phải vào solution và chọn **Restore NuGet Packages** để tải các thư viện, gồm Entity Framework 6.5.2.
2. Trong [App.config](FINAL_DESKTOP/App.config), kiểm tra cả **3** giá trị `Data Source` (kể cả `data source` viết thường). Giữ `.` nếu dùng instance mặc định. Nếu SSMS kết nối tới `.\SQLEXPRESS`, đổi cả ba thành `.\SQLEXPRESS`. Giữ nguyên `Initial Catalog=QLTT` và Windows Authentication.
3. Nhấn **F5**. Nếu kết nối lỗi, kiểm tra dịch vụ SQL Server và quyền truy cập `QLTT` của tài khoản Windows đang chạy Visual Studio.

### 3. Đăng nhập thử

Mật khẩu chung là `Demo@2026!`. Chỉ dùng trên máy demo cục bộ. Không triển khai các tài khoản công khai này trên hệ thống thật và không chuyển tiền thật khi thử VietQR.

| Vai trò | Tên đăng nhập | Chức năng gợi ý |
| --- | --- | --- |
| Quản lý | `demo_quanly` | Báo cáo R01 |
| Nhân viên tư vấn | `demo_tuvan` | Hồ sơ học viên, ghi danh |
| Giáo viên | `demo_giaovien` | Điểm danh, nhập điểm |
| Nhân viên kỹ thuật | `demo_kythuat` | Phòng học, bảo trì |
| Admin | `demo_admin` | Phân quyền |

Bộ mẫu dựa trên dữ liệu gốc của nhóm, đã thay thông tin nhận dạng và thông tin giao dịch. Có 36 học viên, 6 lớp, 25 ghi danh và 34 phiếu thu. Để kiểm tra nhanh, đăng nhập bằng `demo_quanly`, mở **Báo cáo → Học viên theo tháng**, chọn **04/2026 đến 07/2026** và bấm **Xem**. Số học viên mới dự kiến lần lượt là **5, 5, 3, 23**.

## Tổ chức mã nguồn

- `Database/` chứa script SQL Server và dữ liệu mẫu.
- `FINAL_DESKTOP/Main/` chứa cửa sổ chính và điều hướng.
- `FINAL_DESKTOP/Common/` chứa các thành phần giao diện dùng chung.
- `FINAL_DESKTOP/Modules/HocVien/` dùng ADO.NET theo GUI → BLL → DAL. DTO hỗ trợ truyền dữ liệu.
- `FINAL_DESKTOP/Modules/NhanSu/` dùng LINQ to SQL.
- Các module nghiệp vụ còn lại dùng Entity Framework làm công nghệ truy cập dữ liệu chính, với model chung trong `FINAL_DESKTOP/Data/EntityFramework/`.
- `Modules/BaoCao/` chứa màn hình điều hướng và bốn report R01, R02, R04, R05.
- `Modules/GhiDanh/PhieuThu/` chứa report phiếu thu, mẫu report thứ năm.
- `Modules/GhiDanh/ThanhToan/VietQR/` dành cho QR thanh toán động. Thu ngân xác nhận thực thu thủ công.

[Xem wireframe FigJam](https://www.figma.com/board/pvm5p8x0BP3ZQsizIA7Hjq/WIREFRAME_DESKTOP?node-id=0-1)

## Làm việc trên GitHub

- `main` giữ bản demo và bản nộp. `develop` dùng để tích hợp.
- Tạo `feature/<ten-chuc-nang>` hoặc `report/<ten-bao-cao>` từ `develop`, rồi mở Pull Request vào `develop`.
- Màn hình Báo cáo dùng `feature/bao-cao`. Bốn report con và phiếu thu dùng nhánh riêng.
- `feature/vietqr-thanh-toan` dành cho phần VietQR.
- Khi di chuyển file hoặc đổi thư mục, tạo commit riêng và cập nhật đường dẫn trong project. Báo nhóm để cập nhật nhánh trước khi tiếp tục sửa các file đó.
