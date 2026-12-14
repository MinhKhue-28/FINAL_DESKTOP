# FINAL_DESKTOP

Đồ án WinForms quản lý trung tâm Anh ngữ.

## Phiên bản dùng chung

Nhóm dùng **.NET Framework 4.8** để phát triển. Bản chung trên [`develop`](https://github.com/MinhKhue-28/FINAL_DESKTOP/tree/develop) đã có Đăng nhập và Điều hướng (`FrmMain`).

Một số nhánh tạo trước vẫn có mã nguồn đặt ở **4.7**. Trước khi làm chức năng, hãy Pull `develop`, quay lại nhánh được giao và merge `develop` vào nhánh đang làm. Bước này đưa cấu hình 4.8 và code dùng chung về cùng nhau. Nếu Visual Studio thiếu bộ công cụ build 4.8, hãy cài **.NET Framework 4.8 Developer Pack**.

**Để bắt đầu lập trình, dùng nhánh [`develop`](https://github.com/MinhKhue-28/FINAL_DESKTOP/tree/develop).** Bản dùng chung trên `develop` chạy .NET Framework 4.8. Mã nguồn khởi tạo hiện tại trên `main` vẫn dùng .NET Framework 4.7.

## Bắt đầu làm việc

Bản dùng chung trên `develop` đã tích hợp Đăng nhập và Điều hướng (`FrmMain`).

1. Sau khi clone, mở `FINAL_DESKTOP.sln` trong Visual Studio, chuyển sang `develop` và bấm **Git → Pull** để lấy bản mới nhất. Bấm **F5** để chạy thử.
2. Khi làm chức năng riêng, chuyển sang nhánh đã được giao, rồi merge `develop` vào nhánh đang làm để nhận `FrmMain` và code dùng chung mới nhất.
3. Khi phần việc đã chạy thử, commit và push lên nhánh của mình, rồi mở Pull Request với **base = `develop`** và **compare = nhánh của mình**.

## Tổ chức mã nguồn

- `Database/` dành cho script SQL Server. Hai file SQL hiện được chia sẻ trong Docs của nhóm.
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

Mở `FINAL_DESKTOP.sln` trong Visual Studio trên Windows với workload .NET desktop development và bộ tham chiếu .NET Framework 4.8.

Trên `develop`, dự án dùng Entity Framework 6.5.2 và SQL Server. Nếu chưa có cơ sở dữ liệu `QLTT`, lấy hai file SQL trong Docs của nhóm, chạy script tạo cơ sở dữ liệu trước rồi chạy script nạp dữ liệu mẫu. Cấu hình mặc định kết nối cơ sở dữ liệu QLTT trên máy cục bộ bằng Windows Authentication. Nếu dùng instance khác, chỉnh data source trong FINAL_DESKTOP/App.config trước khi chạy.
