-- Chỉ tạo mới. Không xóa database hoặc thay thế các bảng đã có.
USE [master];
GO
IF DB_ID(N'QLTT') IS NULL
    EXEC(N'CREATE DATABASE [QLTT]');
GO
USE [QLTT];
GO
SET XACT_ABORT ON;
IF DB_NAME() <> N'QLTT' OR EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
    THROW 51001, N'Chỉ chạy trên QLTT trống. Không có bảng nào bị thay thế.', 1;

BEGIN TRANSACTION;
-- TẠO BẢNG VÀ RÀNG BUỘC
-- TÀI KHOẢN - VAI TRÒ - NHÂN VIÊN - GIÁO VIÊN
CREATE TABLE dbo.VaiTro (
    MaVaiTro varchar(10) PRIMARY KEY,
    TenVaiTro nvarchar(50) NOT NULL UNIQUE,
    MoTa nvarchar(200)
);

CREATE TABLE dbo.TaiKhoan (
    MaTaiKhoan varchar(10) PRIMARY KEY,
    MaVaiTro varchar(10) REFERENCES dbo.VaiTro(MaVaiTro),
    TenDangNhap varchar(50) NOT NULL UNIQUE,
    MatKhauHash varchar(255) NOT NULL,
    HoTen nvarchar(100) NOT NULL,
    SDT varchar(10) NOT NULL,
    Email varchar(120) NOT NULL,
    TrangThai nvarchar(30) NOT NULL DEFAULT N'Chờ kích hoạt',
    SoLanDangNhapSai int NOT NULL DEFAULT 0 CHECK (SoLanDangNhapSai >= 0),
    KhoaDen datetime2(0),
    NgayKichHoat datetime2(0),
    NgayTao datetime2(0) NOT NULL DEFAULT GETDATE(),
    CHECK (TrangThai IN (N'Chờ kích hoạt',N'Hoạt động',N'Đã khóa')),
    CHECK (TrangThai <> N'Hoạt động' OR (MaVaiTro IS NOT NULL AND NgayKichHoat IS NOT NULL)),
    CHECK (NgayKichHoat >= NgayTao)
);

CREATE TABLE dbo.NhanVien (
    MaNV varchar(10) PRIMARY KEY,
    HoTen nvarchar(100) NOT NULL,
    SDT varchar(10) NOT NULL,
    Email varchar(120),
    DiaChi nvarchar(200),
    TrangThaiLamViec nvarchar(30) NOT NULL,
    MaTaiKhoan varchar(10) REFERENCES dbo.TaiKhoan(MaTaiKhoan)
);

CREATE TABLE dbo.GiaoVien (
    MaGV varchar(10) PRIMARY KEY,
    HoTen nvarchar(100) NOT NULL,
    SDT varchar(10) NOT NULL,
    Email varchar(120),
    DiaChi nvarchar(200),
    TrinhDoChuyenMon nvarchar(150),
    SoNamKinhNghiem int CHECK (SoNamKinhNghiem >= 0),
    MoTaKinhNghiem nvarchar(250),
    TrangThaiGiangDay nvarchar(30) NOT NULL,
    MaTaiKhoan varchar(10) REFERENCES dbo.TaiKhoan(MaTaiKhoan)
);


-- KHÓA HỌC - PHÒNG HỌC - LỚP HỌC - BUỔI HỌC
CREATE TABLE dbo.KhoaHoc (
    MaKhoaHoc varchar(10) PRIMARY KEY,
    TenKhoaHoc nvarchar(120) NOT NULL,
    HocPhiNiemYet int NOT NULL CHECK (HocPhiNiemYet > 0),
    TrinhDo nvarchar(50) NOT NULL,
    DauVaoKhuyenNghi nvarchar(200),
    MucTieuDauRa nvarchar(150),
    SoBuoi int NOT NULL CHECK (SoBuoi > 0),
    SoPhutMoiBuoi int NOT NULL CHECK (SoPhutMoiBuoi > 0),
    SiSoToiDa int NOT NULL CHECK (SiSoToiDa > 0),
    MoTaGiaoTrinh nvarchar(250),
    DiemMucTieu decimal(5,1) NOT NULL CHECK (DiemMucTieu >= 0),
    NguongDiemHoanThanh decimal(5,1) NOT NULL CHECK (NguongDiemHoanThanh >= 0),
    TrangThaiTuyenSinh nvarchar(30) NOT NULL
);

CREATE TABLE dbo.PhongHoc (
    MaPhong varchar(10) PRIMARY KEY,
    TenPhong nvarchar(60) NOT NULL UNIQUE,
    SucChua int NOT NULL CHECK (SucChua > 0),
    TrangThaiPhong nvarchar(30) NOT NULL,
    GhiChu nvarchar(200)
);

CREATE TABLE dbo.LopHoc (
    MaLop varchar(10) PRIMARY KEY,
    TenLop nvarchar(100) NOT NULL,
    MaKhoaHoc varchar(10) NOT NULL REFERENCES dbo.KhoaHoc(MaKhoaHoc),
    NgayKhaiGiang date NOT NULL,
    MaGVPhuTrach varchar(10) NOT NULL REFERENCES dbo.GiaoVien(MaGV),
    SiSoDuocDuyet int NOT NULL CHECK (SiSoDuocDuyet > 0),
    HocPhiApDung int NOT NULL CHECK (HocPhiApDung > 0),
    TrangThaiLop nvarchar(30) NOT NULL,
    LyDoHuy nvarchar(200),
    TrangThaiBangDiem nvarchar(30) NOT NULL DEFAULT N'Chưa chốt',
    NgayChotDiem date,
    CHECK (TrangThaiLop <> N'Đã hủy' OR LyDoHuy IS NOT NULL),
    CHECK (TrangThaiBangDiem <> N'Đã chốt' OR NgayChotDiem IS NOT NULL)
);

CREATE TABLE dbo.BuoiHoc (
    MaBuoiHoc varchar(10) PRIMARY KEY,
    MaLop varchar(10) NOT NULL REFERENCES dbo.LopHoc(MaLop),
    NgayHoc date NOT NULL,
    MaGV varchar(10) NOT NULL REFERENCES dbo.GiaoVien(MaGV),
    MaPhong varchar(10) NOT NULL REFERENCES dbo.PhongHoc(MaPhong),
    TrangThaiBuoiHoc nvarchar(30) NOT NULL,
    GioBatDau time(0) NOT NULL,
    GioKetThuc time(0) NOT NULL,
    MaBuoiHocGoc varchar(10) REFERENCES dbo.BuoiHoc(MaBuoiHoc),
    LyDoHuy nvarchar(200),
    GhiChu nvarchar(200),
    ThoiDiemXacNhanDienRa datetime2(0),
    CHECK (GioKetThuc > GioBatDau),
    CHECK (MaBuoiHocGoc <> MaBuoiHoc),
    CHECK (TrangThaiBuoiHoc <> N'Đã hủy' OR LyDoHuy IS NOT NULL),
    CHECK (TrangThaiBuoiHoc <> N'Đã diễn ra' OR ThoiDiemXacNhanDienRa IS NOT NULL)
);

-- HỌC VIÊN - KHÁCH HÀNG TIỀM NĂNG - CHI TIẾT KHÓA QUAN TÂM
CREATE TABLE dbo.HocVien (
    MaHV varchar(8) PRIMARY KEY CHECK (MaHV LIKE 'HV[0-9][0-9][0-9][0-9][0-9][0-9]'),
    HoTen nvarchar(100) NOT NULL,
    NgaySinh date NOT NULL,
    GioiTinh nvarchar(10),
    SDT varchar(10) NOT NULL CHECK (LEN(SDT)=10 AND SDT LIKE '0%' AND SDT NOT LIKE '%[^0-9]%'),
    Email varchar(120) NOT NULL CHECK (Email LIKE '_%@_%._%'),
    DiaChi nvarchar(200),
    TrinhDoDauVao nvarchar(50),
    MucTieuHoc nvarchar(150),
    TenPH nvarchar(100),
    SDTPH varchar(10),
    QuanHePH nvarchar(30),
    TrangThaiHoSo nvarchar(30) NOT NULL,
    NgayLapHoSo date NOT NULL,
    MaNVLap varchar(10) NOT NULL REFERENCES dbo.NhanVien(MaNV),
    CHECK (NgaySinh < NgayLapHoSo),
    CHECK (DATEADD(year,18,NgaySinh) <= NgayLapHoSo OR
          (TenPH IS NOT NULL AND SDTPH IS NOT NULL AND QuanHePH IS NOT NULL))
);

CREATE TABLE dbo.KhachHangTiemNang (
    MaKHTN varchar(10) PRIMARY KEY,
    HoTen nvarchar(100) NOT NULL,
    SDT varchar(10) NOT NULL,
    Email varchar(120),
    MaNVPhuTrach varchar(10) NOT NULL REFERENCES dbo.NhanVien(MaNV),
    TrangThai nvarchar(30) NOT NULL,
    LyDoTuChoi nvarchar(200),
    MaHV varchar(8) REFERENCES dbo.HocVien(MaHV),
    CHECK (TrangThai <> N'Từ chối' OR LyDoTuChoi IS NOT NULL),
    CHECK (TrangThai <> N'Đã đăng ký' OR MaHV IS NOT NULL)
);

CREATE TABLE dbo.ChiTietKhoaQuanTam (
    MaKHTN varchar(10) REFERENCES dbo.KhachHangTiemNang(MaKHTN),
    MaKhoaHoc varchar(10) REFERENCES dbo.KhoaHoc(MaKhoaHoc),
    NgayQuanTam date NOT NULL,
    PRIMARY KEY (MaKHTN, MaKhoaHoc)
);

-- GHI DANH - ĐỢT ĐÓNG HỌC PHÍ - PHIẾU THU
CREATE TABLE dbo.GhiDanh (
    MaGhiDanh varchar(10) PRIMARY KEY,
    MaHV varchar(8) NOT NULL REFERENCES dbo.HocVien(MaHV),
    MaLop varchar(10) NOT NULL REFERENCES dbo.LopHoc(MaLop),
    NgayGhiDanh date NOT NULL,
    MaNVLap varchar(10) NOT NULL REFERENCES dbo.NhanVien(MaNV),
    HocPhiGoc int NOT NULL CHECK (HocPhiGoc > 0),
    TongTienGiam int NOT NULL DEFAULT 0,
    HocPhiPhaiThu int NOT NULL,
    TrangThaiDuyet nvarchar(30) NOT NULL,
    MaNguoiDuyet varchar(10) REFERENCES dbo.NhanVien(MaNV),
    NgayDuyet date,
    LyDoTuChoi nvarchar(200),
    TrangThaiGhiDanh nvarchar(30) NOT NULL,
    NgayBatDauHoc date,
    NgayKetThucHoc date,
    UNIQUE (MaHV, MaLop),
    CHECK (TongTienGiam BETWEEN 0 AND HocPhiGoc),
    CHECK (HocPhiPhaiThu = HocPhiGoc - TongTienGiam),
    CHECK (TongTienGiam <= HocPhiGoc * 0.20 OR TrangThaiDuyet IN (N'Chờ duyệt',N'Đã duyệt',N'Từ chối')),
    CHECK (TrangThaiDuyet NOT IN (N'Đã duyệt',N'Từ chối') OR (MaNguoiDuyet IS NOT NULL AND NgayDuyet IS NOT NULL)),
    CHECK (TrangThaiDuyet <> N'Từ chối' OR LyDoTuChoi IS NOT NULL),
    CHECK (NgayDuyet >= NgayGhiDanh),
    CHECK (NgayKetThucHoc >= NgayBatDauHoc)
);

CREATE TABLE dbo.DotDongHocPhi (
    MaDotDong varchar(10) PRIMARY KEY,
    MaGhiDanh varchar(10) NOT NULL REFERENCES dbo.GhiDanh(MaGhiDanh),
    SoThuTuDot int NOT NULL CHECK (SoThuTuDot BETWEEN 1 AND 3),
    HanDong date NOT NULL,
    SoTienPhaiDong int NOT NULL CHECK (SoTienPhaiDong > 0),
    UNIQUE (MaGhiDanh, SoThuTuDot)
);

CREATE TABLE dbo.PhieuThu (
    MaPhieuThu varchar(10) PRIMARY KEY,
    SoBienLai varchar(25) NOT NULL UNIQUE,
    MaDotDong varchar(10) NOT NULL REFERENCES dbo.DotDongHocPhi(MaDotDong),
    NgayThu date NOT NULL,
    SoTien int NOT NULL CHECK (SoTien > 0),
    PhuongThucThanhToan nvarchar(30) NOT NULL,
    MaGiaoDich varchar(50),
    MaNVThu varchar(10) NOT NULL REFERENCES dbo.NhanVien(MaNV),
    TrangThaiPhieu nvarchar(30) NOT NULL,
    DaIn bit NOT NULL DEFAULT 0,
    ThoiDiemIn datetime2(0),
    LoaiPhieu nvarchar(30) NOT NULL,
    MaPhieuGoc varchar(10) REFERENCES dbo.PhieuThu(MaPhieuThu),
    GhiChu nvarchar(200),
    CHECK (PhuongThucThanhToan IN (N'Tiền mặt',N'Chuyển khoản',N'Quẹt thẻ')),
    CHECK (PhuongThucThanhToan <> N'Chuyển khoản' OR MaGiaoDich IS NOT NULL),
    CHECK (DaIn = 0 OR ThoiDiemIn IS NOT NULL),
    CHECK (MaPhieuGoc <> MaPhieuThu),
    CHECK ((LoaiPhieu=N'Thu học phí' AND MaPhieuGoc IS NULL) OR
          (LoaiPhieu IN (N'Hủy',N'Điều chỉnh tăng',N'Điều chỉnh giảm') AND MaPhieuGoc IS NOT NULL AND GhiChu IS NOT NULL))
);

--  CHUYÊN CẦN - BÀI KIỂM TRA - ĐIỂM BÀI KIỂM TRA - KẾT QUẢ HỌC TẬP - CHỨNG NHẬN
CREATE TABLE dbo.ChuyenCan (
    MaDiemDanh varchar(10) PRIMARY KEY,
    MaGhiDanh varchar(10) NOT NULL REFERENCES dbo.GhiDanh(MaGhiDanh),
    MaBuoiHoc varchar(10) NOT NULL REFERENCES dbo.BuoiHoc(MaBuoiHoc),
    TrangThaiDiemDanh nvarchar(30) NOT NULL,
    LyDoVang nvarchar(200),
    GhiChu nvarchar(200),
    ThoiDiemDiemDanh datetime2(0) NOT NULL DEFAULT GETDATE(),
    UNIQUE (MaGhiDanh, MaBuoiHoc),
    CHECK (TrangThaiDiemDanh IN (N'Có mặt',N'Đi trễ',N'Vắng có phép',N'Vắng không phép'))
);

CREATE TABLE dbo.BaiKiemTra (
    MaBaiKiemTra varchar(10) PRIMARY KEY,
    MaKhoaHoc varchar(10) NOT NULL REFERENCES dbo.KhoaHoc(MaKhoaHoc),
    TenBaiKiemTra nvarchar(100) NOT NULL,
    LoaiBaiKiemTra nvarchar(50) NOT NULL,
    ThangDiemToiDa decimal(5,1) NOT NULL CHECK (ThangDiemToiDa > 0),
    BuocDiem decimal(5,1) NOT NULL CHECK (BuocDiem > 0),
    TrongSo decimal(5,2) NOT NULL CHECK (TrongSo > 0 AND TrongSo <= 100),
    TrangThai nvarchar(30) NOT NULL
);

CREATE TABLE dbo.DiemBaiKiemTra (
    MaGhiDanh varchar(10) REFERENCES dbo.GhiDanh(MaGhiDanh),
    MaBaiKiemTra varchar(10) REFERENCES dbo.BaiKiemTra(MaBaiKiemTra),
    DiemSo decimal(5,1) NOT NULL CHECK (DiemSo >= 0),
    MaNguoiNhap varchar(10) NOT NULL REFERENCES dbo.TaiKhoan(MaTaiKhoan),
    NgayNhap date NOT NULL,
    GhiChu nvarchar(200),
    PRIMARY KEY (MaGhiDanh, MaBaiKiemTra)
);

CREATE TABLE dbo.KetQuaHocTap (
    MaKetQua varchar(10) PRIMARY KEY,
    MaGhiDanh varchar(10) NOT NULL UNIQUE REFERENCES dbo.GhiDanh(MaGhiDanh),
    DiemTongKet decimal(5,1) NOT NULL CHECK (DiemTongKet >= 0),
    XepLoai nvarchar(30) NOT NULL,
    NhanXetDiemManh nvarchar(250),
    NhanXetDiemYeu nvarchar(250),
    MaKhoaHocDeXuat varchar(10) REFERENCES dbo.KhoaHoc(MaKhoaHoc),
    NgayCapNhat date NOT NULL
);

CREATE TABLE dbo.ChungNhan (
    MaChungNhan varchar(10) PRIMARY KEY,
    SoChungNhan varchar(30) NOT NULL UNIQUE,
    MaGhiDanh varchar(10) NOT NULL UNIQUE REFERENCES dbo.GhiDanh(MaGhiDanh),
    NgayCap date NOT NULL
);

-- KIỂM TRA TÍNH DUY NHẤT
CREATE UNIQUE INDEX UQ_NV_TK ON dbo.NhanVien(MaTaiKhoan) WHERE MaTaiKhoan IS NOT NULL;
CREATE UNIQUE INDEX UQ_GV_TK ON dbo.GiaoVien(MaTaiKhoan) WHERE MaTaiKhoan IS NOT NULL;
CREATE UNIQUE INDEX UQ_KH_HV ON dbo.KhachHangTiemNang(MaHV) WHERE MaHV IS NOT NULL;
EXEC sys.sp_addextendedproperty @name=N'FINAL_DESKTOP_Demo', @value=N'Empty';
COMMIT;
PRINT N'Đã tạo 19 bảng. Tiếp tục chạy 02_SeedDemo.sql.';
GO
