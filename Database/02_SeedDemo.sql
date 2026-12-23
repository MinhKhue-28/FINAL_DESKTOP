-- Chỉ dùng cho demo cục bộ. Các tài khoản đăng nhập được ghi trong README.
USE [QLTT];
GO
SET XACT_ABORT ON;
SET DATEFORMAT ymd;
IF DB_NAME() <> N'QLTT' OR NOT EXISTS (
    SELECT 1 FROM sys.extended_properties
    WHERE class = 0 AND name = N'FINAL_DESKTOP_Demo' AND CONVERT(nvarchar(20), value) = N'Empty'
) OR EXISTS (SELECT 1 FROM sys.tables t JOIN sys.partitions p ON p.object_id = t.object_id
    WHERE t.is_ms_shipped = 0 AND p.index_id IN (0,1) AND p.rows > 0)
    THROW 51002, N'Chỉ nạp một lần trên database trống tạo bởi 01_CreateDatabase.sql.', 1;

BEGIN TRANSACTION;

-- VaiTro (5 dòng)
INSERT INTO dbo.VaiTro
    (MaVaiTro, TenVaiTro, MoTa)
VALUES
    ('AD', 'Admin', N'Quản lý tài khoản'),
    ('QL', N'Quản lý', N'Điều hành và duyệt học phí'),
    ('TV', N'Nhân viên tư vấn', N'Tuyển sinh và thu phí'),
    ('KT', N'Nhân viên kỹ thuật', N'Quản lý phòng học'),
    ('GV', N'Giáo viên', N'Giảng dạy và nhập điểm');

-- TaiKhoan (10 dòng)
INSERT INTO dbo.TaiKhoan
    (MaTaiKhoan, MaVaiTro, TenDangNhap, MatKhauHash, HoTen, SDT, Email, TrangThai, SoLanDangNhapSai, KhoaDen, NgayKichHoat, NgayTao)
VALUES
    ('TK01', 'AD', N'demo_admin', N'PBKDF2-SHA256$600000$Ym4UUJWeMeWnCwreH+6nwg==$VVK2vz5l6NrHj/gKxq3i6IPXLcjJ/HffCy+pVruFr0M=', N'Admin Demo 01', N'0000000001', N'demo1@example.com', N'Hoạt động', 0, NULL, '2026-03-05', '2026-03-04'),
    ('TK02', 'QL', N'demo_quanly', N'PBKDF2-SHA256$600000$cEAA7OK4oTvwcZ/zlOx0aA==$y14JPW4DtR/6Ofd94eksro7brfhGPGCj0bn+qtpiXrk=', N'Quản lý Demo 02', N'0000000002', N'demo2@example.com', N'Hoạt động', 0, NULL, '2026-03-05', '2026-03-04'),
    ('TK03', 'TV', N'demo_tuvan', N'PBKDF2-SHA256$600000$zp/DFth7NbbudIgiYJ7FRw==$CokGDboKdxYNsyOaGFaJ5Cu9X/uIuaLIdZnrjoRVZ/U=', N'Tư vấn Demo 03', N'0000000003', N'demo3@example.com', N'Hoạt động', 0, NULL, '2026-03-05', '2026-03-04'),
    ('TK04', 'TV', N'demo_tuvan02', N'PBKDF2-SHA256$600000$f72gHfk+WRVawpIEBUsbew==$QmMXEEl4acaHyMBwGrSCKvmwu7E3Qg+afZLOv1BOmbM=', N'Tư vấn Demo 04', N'0000000004', N'demo4@example.com', N'Hoạt động', 0, NULL, '2026-03-05', '2026-03-04'),
    ('TK05', 'KT', N'demo_kythuat', N'PBKDF2-SHA256$600000$HME2xUxIHOwwUYQaU3BX7Q==$MTfA8T5cmEoYkxm80tkEHcWmdEs+I3UaAYzSPCLFwFs=', N'Kỹ thuật Demo 05', N'0000000005', N'demo5@example.com', N'Hoạt động', 0, NULL, '2026-03-05', '2026-03-04'),
    ('TK06', 'GV', N'demo_giaovien', N'PBKDF2-SHA256$600000$LvptdZOkrPYRbZZs358oTQ==$It7Hd/h+FS1QHMEO0umyw6e1xcjsX/e1FTFaQP8NW+A=', N'Giáo viên Demo 06', N'0000000006', N'demo6@example.com', N'Hoạt động', 0, NULL, '2026-03-05', '2026-03-04'),
    ('TK07', 'GV', N'demo_giaovien02', N'PBKDF2-SHA256$600000$ChvNgx3SzXoYRDKpWjwb7w==$GlyWHR+5qRDvzkFhwtwcRzhg2Xr2BhDROXfuZuu6jrA=', N'Giáo viên Demo 07', N'0000000007', N'demo7@example.com', N'Hoạt động', 0, NULL, '2026-03-05', '2026-03-04'),
    ('TK08', 'GV', N'demo_giaovien03', N'PBKDF2-SHA256$600000$c4dm2/DxWaxiMRgPdXomCg==$dHg25Vr4OW4FqSOO00Ki9waSZLLzJCQ1nhoOY13HptM=', N'Giáo viên Demo 08', N'0000000008', N'demo8@example.com', N'Hoạt động', 0, NULL, '2026-03-05', '2026-03-04'),
    ('TK09', NULL, N'demo_choduyet', N'PBKDF2-SHA256$600000$dlUo1aKsynghyF1S3RBLCg==$ngwTA5qM5anMsGrdPTnLM1KYjAMAdH5S7+7QrBuSFFo=', N'Tài khoản Demo 09', N'0000000009', N'demo9@example.com', N'Chờ kích hoạt', 0, NULL, NULL, '2026-07-10'),
    ('TK10', 'TV', N'demo_dakhoa', N'PBKDF2-SHA256$600000$IVFg9P81A9rqsMiuKuLMRA==$ayXdz1lefckeQ6S/ZIMJj1WyEp4fvMuFpD9tLU3LewE=', N'Tư vấn Demo 10', N'0000000010', N'demo10@example.com', N'Đã khóa', 0, NULL, '2026-03-05', '2026-03-04');

-- NhanVien (6 dòng)
INSERT INTO dbo.NhanVien
    (MaNV, HoTen, SDT, Email, DiaChi, TrangThaiLamViec, MaTaiKhoan)
VALUES
    ('NV01', N'Admin Demo 01', N'0000000001', N'demo1@example.com', N'Địa chỉ mẫu 1', N'Đang làm việc', 'TK01'),
    ('NV02', N'Quản lý Demo 02', N'0000000002', N'demo2@example.com', N'Địa chỉ mẫu 2', N'Đang làm việc', 'TK02'),
    ('NV03', N'Tư vấn Demo 03', N'0000000003', N'demo3@example.com', N'Địa chỉ mẫu 3', N'Đang làm việc', 'TK03'),
    ('NV04', N'Tư vấn Demo 04', N'0000000004', N'demo4@example.com', N'Địa chỉ mẫu 4', N'Đang làm việc', 'TK04'),
    ('NV05', N'Kỹ thuật Demo 05', N'0000000005', N'demo5@example.com', N'Địa chỉ mẫu 5', N'Đang làm việc', 'TK05'),
    ('NV06', N'Tư vấn Demo 10', N'0000000010', N'demo10@example.com', N'Địa chỉ mẫu 6', N'Đã nghỉ', 'TK10');

-- GiaoVien (3 dòng)
INSERT INTO dbo.GiaoVien
    (MaGV, HoTen, SDT, Email, DiaChi, TrinhDoChuyenMon, SoNamKinhNghiem, MoTaKinhNghiem, TrangThaiGiangDay, MaTaiKhoan)
VALUES
    ('GV01', N'Giáo viên Demo 06', N'0000000006', N'demo6@example.com', N'Địa chỉ mẫu 1', N'Thạc sĩ TESOL', 7, N'Luyện thi VSTEP', N'Đang giảng dạy', 'TK06'),
    ('GV02', N'Giáo viên Demo 07', N'0000000007', N'demo7@example.com', N'Địa chỉ mẫu 2', N'Cử nhân Sư phạm Anh', 4, 'TOEIC Listening & Reading', N'Đang giảng dạy', 'TK07'),
    ('GV03', N'Giáo viên Demo 08', N'0000000008', N'demo8@example.com', N'Địa chỉ mẫu 3', N'Thạc sĩ Ngôn ngữ Anh', 6, N'IELTS Academic', N'Đang giảng dạy', 'TK08');

-- KhoaHoc (4 dòng)
INSERT INTO dbo.KhoaHoc
    (MaKhoaHoc, TenKhoaHoc, HocPhiNiemYet, TrinhDo, DauVaoKhuyenNghi, MucTieuDauRa, SoBuoi, SoPhutMoiBuoi, SiSoToiDa, MoTaGiaoTrinh, DiemMucTieu, NguongDiemHoanThanh, TrangThaiTuyenSinh)
VALUES
    ('VST-01', N'Luyện đề VSTEP B1', 1800000, 'B1', N'A2 vững, thi thử 3.0–3.5', N'Thi thử đạt từ 4 điểm', 6, 120, 6, N'Ôn viết thư, luyện nói và chữa đề', 4, 4, N'Đang tuyển sinh'),
    ('TOE-01', N'Luyện đề TOEIC L&R 550', 1680000, '550', N'Thi thử 450–540', N'Thi thử đạt từ 550 điểm', 6, 120, 6, N'Nghe hội thoại và đọc thư tín', 550, 550, N'Đang tuyển sinh'),
    ('TOE-02', N'Luyện đề TOEIC L&R 750', 2160000, '750', N'Thi thử 620–730', N'Thi thử đạt từ 750 điểm', 6, 120, 5, N'Bẫy nghe và đọc nhanh nhiều đoạn', 750, 750, N'Đang tuyển sinh'),
    ('IEL-01', N'Luyện đề IELTS Academic 5.5', 3200000, '5.5', N'Overall 4.5–5.0', N'Thi thử đạt từ 5.5 điểm', 8, 120, 6, N'Chữa đề bốn kỹ năng, phản hồi bài viết', 5.5, 5.5, N'Đang tuyển sinh');

-- BaiKiemTra (8 dòng)
INSERT INTO dbo.BaiKiemTra
    (MaBaiKiemTra, MaKhoaHoc, TenBaiKiemTra, LoaiBaiKiemTra, ThangDiemToiDa, BuocDiem, TrongSo, TrangThai)
VALUES
    ('KT01', 'VST-01', N'Kiểm tra tiến độ', 'VSTEP', 10, 0.5, 30, N'Đang áp dụng'),
    ('KT02', 'VST-01', N'Thi thử cuối khóa', 'VSTEP', 10, 0.5, 70, N'Đang áp dụng'),
    ('KT03', 'TOE-01', N'Kiểm tra tiến độ', 'TOEIC', 990, 5, 30, N'Đang áp dụng'),
    ('KT04', 'TOE-01', N'Thi thử cuối khóa', 'TOEIC', 990, 5, 70, N'Đang áp dụng'),
    ('KT05', 'TOE-02', N'Kiểm tra tiến độ', 'TOEIC', 990, 5, 30, N'Đang áp dụng'),
    ('KT06', 'TOE-02', N'Thi thử cuối khóa', 'TOEIC', 990, 5, 70, N'Đang áp dụng'),
    ('KT07', 'IEL-01', N'Kiểm tra tiến độ', 'IELTS', 9, 0.5, 30, N'Đang áp dụng'),
    ('KT08', 'IEL-01', N'Thi thử cuối khóa', 'IELTS', 9, 0.5, 70, N'Đang áp dụng');

-- HocVien (36 dòng)
INSERT INTO dbo.HocVien
    (MaHV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, TrinhDoDauVao, MucTieuHoc, TenPH, SDTPH, QuanHePH, TrangThaiHoSo, NgayLapHoSo, MaNVLap)
VALUES
    ('HV000001', N'Học viên Demo 11', '2004-01-01', N'Nữ', N'0000000011', N'demo11@example.com', N'Địa chỉ mẫu 1', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Đã hoàn thành', '2026-04-21', 'NV03'),
    ('HV000002', N'Học viên Demo 12', '2000-01-01', 'Nam', N'0000000012', N'demo12@example.com', N'Địa chỉ mẫu 2', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Đã hoàn thành', '2026-04-24', 'NV03'),
    ('HV000003', N'Học viên Demo 13', '2007-01-01', N'Nữ', N'0000000013', N'demo13@example.com', N'Địa chỉ mẫu 3', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Mới', '2026-04-16', 'NV04'),
    ('HV000004', N'Học viên Demo 14', '2003-01-01', N'Nữ', N'0000000014', N'demo14@example.com', N'Địa chỉ mẫu 4', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Đã hoàn thành', '2026-04-23', 'NV03'),
    ('HV000005', N'Học viên Demo 15', '1999-01-01', 'Nam', N'0000000015', N'demo15@example.com', N'Địa chỉ mẫu 5', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Đã nghỉ', '2026-04-26', 'NV03'),
    ('HV000006', N'Học viên Demo 16', '2006-01-01', N'Nữ', N'0000000016', N'demo16@example.com', N'Địa chỉ mẫu 6', '540', 'TOEIC L&R 550', NULL, NULL, NULL, N'Đã hoàn thành', '2026-05-16', 'NV04'),
    ('HV000007', N'Học viên Demo 17', '2002-01-01', 'Nam', N'0000000017', N'demo17@example.com', N'Địa chỉ mẫu 7', '460', 'TOEIC L&R 550', NULL, NULL, NULL, N'Đã hoàn thành', '2026-05-19', 'NV03'),
    ('HV000008', N'Học viên Demo 18', '1998-01-01', N'Nữ', N'0000000018', N'demo18@example.com', N'Địa chỉ mẫu 8', '475', 'TOEIC L&R 550', NULL, NULL, NULL, N'Đã hoàn thành', '2026-05-26', 'NV03'),
    ('HV000009', N'Học viên Demo 19', '2005-01-01', 'Nam', N'0000000019', N'demo19@example.com', N'Địa chỉ mẫu 9', '490', 'TOEIC L&R 550', NULL, NULL, NULL, N'Đã nghỉ', '2026-05-18', 'NV04'),
    ('HV000010', N'Học viên Demo 20', '2001-01-01', N'Nữ', N'0000000020', N'demo20@example.com', N'Địa chỉ mẫu 10', '505', 'TOEIC L&R 550', NULL, NULL, NULL, N'Đã hoàn thành', '2026-05-21', 'NV03'),
    ('HV000011', N'Học viên Demo 21', '2009-01-01', N'Nữ', N'0000000021', N'demo21@example.com', N'Địa chỉ mẫu 11', '700', 'TOEIC L&R 750', N'Phụ huynh Demo 22', N'0000000022', 'Cha', N'Đã nghỉ', '2026-06-27', 'NV03'),
    ('HV000012', N'Học viên Demo 23', '2004-01-01', 'Nam', N'0000000023', N'demo22@example.com', N'Địa chỉ mẫu 12', '715', 'TOEIC L&R 750', NULL, NULL, NULL, N'Đã hoàn thành', '2026-06-19', 'NV03'),
    ('HV000013', N'Học viên Demo 24', '2000-01-01', 'Nam', N'0000000024', N'demo23@example.com', N'Địa chỉ mẫu 13', '730', 'TOEIC L&R 750', NULL, NULL, NULL, N'Đã nghỉ', '2026-06-22', 'NV04'),
    ('HV000014', N'Học viên Demo 25', '2010-01-01', N'Nữ', N'0000000025', N'demo24@example.com', N'Địa chỉ mẫu 14', '5.0', 'IELTS Academic 5.5', N'Phụ huynh Demo 26', N'0000000026', N'Mẹ', N'Đang học', '2026-07-23', 'NV03'),
    ('HV000015', N'Học viên Demo 27', '2003-01-01', 'Nam', N'0000000027', N'demo25@example.com', N'Địa chỉ mẫu 15', '4.5', 'IELTS Academic 5.5', NULL, NULL, NULL, N'Đang học', '2026-07-15', 'NV03'),
    ('HV000016', N'Học viên Demo 28', '1999-01-01', N'Nữ', N'0000000028', N'demo26@example.com', N'Địa chỉ mẫu 16', '5.0', 'IELTS Academic 5.5', NULL, NULL, NULL, N'Đang học', '2026-07-18', 'NV04'),
    ('HV000017', N'Học viên Demo 29', '2006-01-01', N'Nữ', N'0000000029', N'demo27@example.com', N'Địa chỉ mẫu 17', '4.5', 'IELTS Academic 5.5', NULL, NULL, NULL, N'Đang học', '2026-07-21', 'NV03'),
    ('HV000018', N'Học viên Demo 30', '2002-01-01', 'Nam', N'0000000030', N'demo28@example.com', N'Địa chỉ mẫu 18', '5.0', 'IELTS Academic 5.5', NULL, NULL, NULL, N'Mới', '2026-07-17', 'NV03'),
    ('HV000019', N'Học viên Demo 31', '1998-01-01', N'Nữ', N'0000000031', N'demo29@example.com', N'Địa chỉ mẫu 19', '4.5', 'IELTS Academic 5.5', NULL, NULL, NULL, N'Mới', '2026-07-20', 'NV04'),
    ('HV000020', N'Học viên Demo 32', '2005-01-01', 'Nam', N'0000000032', N'demo30@example.com', N'Địa chỉ mẫu 20', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Đã ghi danh', '2026-07-27', 'NV03'),
    ('HV000021', N'Học viên Demo 33', '2001-01-01', N'Nữ', N'0000000033', N'demo31@example.com', N'Địa chỉ mẫu 21', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Đã ghi danh', '2026-07-19', 'NV03'),
    ('HV000022', N'Học viên Demo 34', '1997-01-01', N'Nữ', N'0000000034', N'demo32@example.com', N'Địa chỉ mẫu 22', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Đã ghi danh', '2026-07-26', 'NV04'),
    ('HV000023', N'Học viên Demo 35', '2004-01-01', 'Nam', N'0000000035', N'demo33@example.com', N'Địa chỉ mẫu 23', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Mới', '2026-07-18', 'NV03'),
    ('HV000024', N'Học viên Demo 36', '2000-01-01', N'Nữ', N'0000000036', N'demo34@example.com', N'Địa chỉ mẫu 24', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Mới', '2026-07-21', 'NV03'),
    ('HV000025', N'Học viên Demo 37', '2007-01-01', 'Nam', N'0000000037', N'demo35@example.com', N'Địa chỉ mẫu 25', '475', 'TOEIC L&R 550', NULL, NULL, NULL, N'Mới', '2026-07-24', 'NV04'),
    ('HV000026', N'Học viên Demo 38', '2003-01-01', N'Nữ', N'0000000038', N'demo36@example.com', N'Địa chỉ mẫu 26', '490', 'TOEIC L&R 550', NULL, NULL, NULL, N'Mới', '2026-07-20', 'NV03'),
    ('HV000027', N'Học viên Demo 39', '1999-01-01', N'Nữ', N'0000000039', N'demo37@example.com', N'Địa chỉ mẫu 27', '505', 'TOEIC L&R 550', NULL, NULL, NULL, N'Mới', '2026-07-23', 'NV03'),
    ('HV000028', N'Học viên Demo 40', '2006-01-01', 'Nam', N'0000000040', N'demo38@example.com', N'Địa chỉ mẫu 28', '520', 'TOEIC L&R 550', NULL, NULL, NULL, N'Đã ghi danh', '2026-07-26', 'NV04'),
    ('HV000029', N'Học viên Demo 41', '2002-01-01', N'Nữ', N'0000000041', N'demo39@example.com', N'Địa chỉ mẫu 29', '535', 'TOEIC L&R 550', NULL, NULL, NULL, N'Mới', '2026-07-18', 'NV03'),
    ('HV000030', N'Học viên Demo 42', '1998-01-01', 'Nam', N'0000000042', N'demo40@example.com', N'Địa chỉ mẫu 30', '455', 'TOEIC L&R 550', NULL, NULL, NULL, N'Đã ghi danh', '2026-07-25', 'NV03'),
    ('HV000031', N'Học viên Demo 43', '2005-01-01', N'Nữ', N'0000000043', N'demo41@example.com', N'Địa chỉ mẫu 31', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Mới', '2026-07-28', 'NV04'),
    ('HV000032', N'Học viên Demo 44', '2001-01-01', 'Nam', N'0000000044', N'demo42@example.com', N'Địa chỉ mẫu 32', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Mới', '2026-07-26', 'NV03'),
    ('HV000033', N'Học viên Demo 45', '1997-01-01', N'Nữ', N'0000000045', N'demo43@example.com', N'Địa chỉ mẫu 33', 'A2', 'VSTEP B1', NULL, NULL, NULL, N'Mới', '2026-07-27', 'NV03'),
    ('HV000034', N'Học viên Demo 46', '2004-01-01', N'Nữ', N'0000000046', N'demo44@example.com', N'Địa chỉ mẫu 34', '515', 'TOEIC L&R 550', NULL, NULL, NULL, N'Mới', '2026-07-29', 'NV04'),
    ('HV000035', N'Học viên Demo 47', '2000-01-01', N'Nữ', N'0000000047', N'demo45@example.com', N'Địa chỉ mẫu 35', '4.5', 'IELTS Academic 5.5', NULL, NULL, NULL, N'Mới', '2026-07-27', 'NV03'),
    ('HV000036', N'Học viên Demo 48', '2007-01-01', 'Nam', N'0000000048', N'demo46@example.com', N'Địa chỉ mẫu 36', '730', 'TOEIC L&R 750', NULL, NULL, NULL, N'Mới', '2026-07-28', 'NV03');

-- KhachHangTiemNang (39 dòng)
INSERT INTO dbo.KhachHangTiemNang
    (MaKHTN, HoTen, SDT, Email, MaNVPhuTrach, TrangThai, LyDoTuChoi, MaHV)
VALUES
    ('KH01', N'Học viên Demo 11', N'0000000011', N'demo11@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000001'),
    ('KH02', N'Học viên Demo 12', N'0000000012', N'demo12@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000002'),
    ('KH03', N'Học viên Demo 13', N'0000000013', N'demo13@example.com', 'NV04', N'Đã đăng ký', NULL, 'HV000003'),
    ('KH04', N'Học viên Demo 14', N'0000000014', N'demo14@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000004'),
    ('KH05', N'Học viên Demo 15', N'0000000015', N'demo15@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000005'),
    ('KH06', N'Học viên Demo 17', N'0000000017', N'demo17@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000007'),
    ('KH07', N'Học viên Demo 18', N'0000000018', N'demo18@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000008'),
    ('KH08', N'Học viên Demo 19', N'0000000019', N'demo19@example.com', 'NV04', N'Đã đăng ký', NULL, 'HV000009'),
    ('KH09', N'Học viên Demo 20', N'0000000020', N'demo20@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000010'),
    ('KH10', N'Học viên Demo 21', N'0000000021', N'demo21@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000011'),
    ('KH11', N'Học viên Demo 24', N'0000000024', N'demo23@example.com', 'NV04', N'Đã đăng ký', NULL, 'HV000013'),
    ('KH12', N'Học viên Demo 25', N'0000000025', N'demo24@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000014'),
    ('KH13', N'Học viên Demo 27', N'0000000027', N'demo25@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000015'),
    ('KH14', N'Học viên Demo 28', N'0000000028', N'demo26@example.com', 'NV04', N'Đã đăng ký', NULL, 'HV000016'),
    ('KH15', N'Học viên Demo 29', N'0000000029', N'demo27@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000017'),
    ('KH16', N'Học viên Demo 31', N'0000000031', N'demo29@example.com', 'NV04', N'Đã đăng ký', NULL, 'HV000019'),
    ('KH17', N'Học viên Demo 32', N'0000000032', N'demo30@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000020'),
    ('KH18', N'Học viên Demo 33', N'0000000033', N'demo31@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000021'),
    ('KH19', N'Học viên Demo 34', N'0000000034', N'demo32@example.com', 'NV04', N'Đã đăng ký', NULL, 'HV000022'),
    ('KH20', N'Học viên Demo 35', N'0000000035', N'demo33@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000023'),
    ('KH21', N'Học viên Demo 37', N'0000000037', N'demo35@example.com', 'NV04', N'Đã đăng ký', NULL, 'HV000025'),
    ('KH22', N'Học viên Demo 38', N'0000000038', N'demo36@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000026'),
    ('KH23', N'Học viên Demo 39', N'0000000039', N'demo37@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000027'),
    ('KH24', N'Học viên Demo 40', N'0000000040', N'demo38@example.com', 'NV04', N'Đã đăng ký', NULL, 'HV000028'),
    ('KH25', N'Học viên Demo 41', N'0000000041', N'demo39@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000029'),
    ('KH26', N'Học viên Demo 43', N'0000000043', N'demo41@example.com', 'NV04', N'Đã đăng ký', NULL, 'HV000031'),
    ('KH27', N'Học viên Demo 44', N'0000000044', N'demo42@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000032'),
    ('KH28', N'Học viên Demo 45', N'0000000045', N'demo43@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000033'),
    ('KH29', N'Học viên Demo 46', N'0000000046', N'demo44@example.com', 'NV04', N'Đã đăng ký', NULL, 'HV000034'),
    ('KH30', N'Học viên Demo 47', N'0000000047', N'demo45@example.com', 'NV03', N'Đã đăng ký', NULL, 'HV000035'),
    ('KH31', N'Khách Demo 49', N'0000000049', NULL, 'NV03', N'Mới', NULL, NULL),
    ('KH32', N'Khách Demo 50', N'0000000050', NULL, 'NV04', N'Từ chối', N'Không phù hợp lịch tối', NULL),
    ('KH33', N'Khách Demo 51', N'0000000051', NULL, 'NV03', N'Đã tư vấn', NULL, NULL),
    ('KH34', N'Khách Demo 52', N'0000000052', NULL, 'NV04', N'Từ chối', N'Vượt ngân sách', NULL),
    ('KH35', N'Khách Demo 53', N'0000000053', NULL, 'NV03', N'Đã tư vấn', NULL, NULL),
    ('KH36', N'Khách Demo 54', N'0000000054', NULL, 'NV04', N'Đã tư vấn', NULL, NULL),
    ('KH37', N'Khách Demo 55', N'0000000055', NULL, 'NV03', N'Mới', NULL, NULL),
    ('KH38', N'Khách Demo 56', N'0000000056', NULL, 'NV04', N'Đã tư vấn', NULL, NULL),
    ('KH39', N'Khách Demo 57', N'0000000057', NULL, 'NV03', N'Đã tư vấn', NULL, NULL);

-- ChiTietKhoaQuanTam (44 dòng)
INSERT INTO dbo.ChiTietKhoaQuanTam
    (MaKHTN, MaKhoaHoc, NgayQuanTam)
VALUES
    ('KH01', 'VST-01', '2026-04-18'),
    ('KH02', 'VST-01', '2026-04-21'),
    ('KH03', 'VST-01', '2026-04-13'),
    ('KH04', 'VST-01', '2026-04-20'),
    ('KH05', 'VST-01', '2026-04-23'),
    ('KH06', 'TOE-01', '2026-05-16'),
    ('KH06', 'TOE-02', '2026-05-17'),
    ('KH07', 'TOE-01', '2026-05-23'),
    ('KH08', 'TOE-01', '2026-05-15'),
    ('KH08', 'TOE-02', '2026-05-16'),
    ('KH09', 'TOE-01', '2026-05-18'),
    ('KH10', 'TOE-02', '2026-06-24'),
    ('KH11', 'TOE-02', '2026-06-19'),
    ('KH12', 'IEL-01', '2026-07-20'),
    ('KH13', 'IEL-01', '2026-07-12'),
    ('KH14', 'IEL-01', '2026-07-15'),
    ('KH15', 'IEL-01', '2026-07-18'),
    ('KH16', 'IEL-01', '2026-07-17'),
    ('KH17', 'VST-01', '2026-07-24'),
    ('KH18', 'VST-01', '2026-07-16'),
    ('KH19', 'VST-01', '2026-07-23'),
    ('KH19', 'IEL-01', '2026-07-24'),
    ('KH20', 'VST-01', '2026-07-15'),
    ('KH21', 'TOE-01', '2026-07-21'),
    ('KH21', 'TOE-02', '2026-07-22'),
    ('KH22', 'TOE-01', '2026-07-17'),
    ('KH22', 'TOE-02', '2026-07-18'),
    ('KH23', 'TOE-01', '2026-07-20'),
    ('KH24', 'TOE-01', '2026-07-23'),
    ('KH25', 'TOE-01', '2026-07-15'),
    ('KH26', 'VST-01', '2026-07-25'),
    ('KH27', 'VST-01', '2026-07-23'),
    ('KH28', 'VST-01', '2026-07-24'),
    ('KH29', 'TOE-01', '2026-07-26'),
    ('KH30', 'IEL-01', '2026-07-24'),
    ('KH31', 'VST-01', '2026-07-31'),
    ('KH32', 'TOE-01', '2026-07-30'),
    ('KH33', 'TOE-02', '2026-07-29'),
    ('KH34', 'IEL-01', '2026-07-28'),
    ('KH35', 'VST-01', '2026-07-27'),
    ('KH36', 'TOE-01', '2026-07-26'),
    ('KH37', 'TOE-02', '2026-07-25'),
    ('KH38', 'IEL-01', '2026-07-24'),
    ('KH39', 'VST-01', '2026-07-23');

-- PhongHoc (4 dòng)
INSERT INTO dbo.PhongHoc
    (MaPhong, TenPhong, SucChua, TrangThaiPhong, GhiChu)
VALUES
    ('P101', N'Hoa Sứ', 10, N'Hoạt động', NULL),
    ('P102', N'Mộc Lan', 12, N'Hoạt động', N'Có tai nghe'),
    ('P201', N'Hải Đường', 10, N'Hoạt động', NULL),
    ('P202', N'Cẩm Tú', 8, N'Bảo trì', N'Thay máy chiếu');

-- LopHoc (6 dòng)
INSERT INTO dbo.LopHoc
    (MaLop, TenLop, MaKhoaHoc, NgayKhaiGiang, MaGVPhuTrach, SiSoDuocDuyet, HocPhiApDung, TrangThaiLop, LyDoHuy, TrangThaiBangDiem, NgayChotDiem)
VALUES
    ('L01', N'VSTEP B1 tháng 05', 'VST-01', '2026-05-04', 'GV01', 4, 1800000, N'Đã kết thúc', NULL, N'Đã chốt', '2026-05-21'),
    ('L02', N'TOEIC L&R 550 tháng 06', 'TOE-01', '2026-06-01', 'GV02', 5, 1680000, N'Đã kết thúc', NULL, N'Đã chốt', '2026-06-18'),
    ('L03', N'TOEIC L&R 750 tháng 07', 'TOE-02', '2026-07-06', 'GV02', 5, 2160000, N'Đã kết thúc', NULL, N'Đã chốt', '2026-07-23'),
    ('L04', N'IELTS Academic 5.5 tháng 07', 'IEL-01', '2026-07-28', 'GV03', 4, 3200000, N'Đang học', NULL, N'Chưa chốt', NULL),
    ('L05', N'VSTEP B1 tháng 08', 'VST-01', '2026-08-03', 'GV01', 3, 1800000, N'Đang tuyển sinh', NULL, N'Chưa chốt', NULL),
    ('L06', N'TOEIC L&R 550 tháng 08', 'TOE-01', '2026-08-10', 'GV02', 2, 1680000, N'Đang tuyển sinh', NULL, N'Chưa chốt', NULL);

-- BuoiHoc (39 dòng)
INSERT INTO dbo.BuoiHoc
    (MaBuoiHoc, MaLop, NgayHoc, MaGV, MaPhong, TrangThaiBuoiHoc, GioBatDau, GioKetThuc, MaBuoiHocGoc, LyDoHuy, GhiChu, ThoiDiemXacNhanDienRa)
VALUES
    ('B001', 'L01', '2026-05-04', 'GV01', 'P101', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-05-04T20:05:00'),
    ('B002', 'L01', '2026-05-06', 'GV01', 'P101', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-05-06T20:05:00'),
    ('B003', 'L01', '2026-05-11', 'GV01', 'P101', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-05-11T20:05:00'),
    ('B004', 'L01', '2026-05-13', 'GV01', 'P101', N'Đã hủy', '18:00', '20:00', NULL, N'Giáo viên nghỉ ốm', NULL, NULL),
    ('B005', 'L01', '2026-05-15', 'GV01', 'P101', N'Đã diễn ra', '18:00', '20:00', 'B004', NULL, N'Học bù', '2026-05-15T20:05:00'),
    ('B006', 'L01', '2026-05-18', 'GV01', 'P101', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-05-18T20:05:00'),
    ('B007', 'L01', '2026-05-20', 'GV01', 'P101', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-05-20T20:05:00'),
    ('B008', 'L02', '2026-06-01', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-06-01T20:05:00'),
    ('B009', 'L02', '2026-06-03', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-06-03T20:05:00'),
    ('B010', 'L02', '2026-06-08', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-06-08T20:05:00'),
    ('B011', 'L02', '2026-06-10', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-06-10T20:05:00'),
    ('B012', 'L02', '2026-06-15', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-06-15T20:05:00'),
    ('B013', 'L02', '2026-06-17', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-06-17T20:05:00'),
    ('B014', 'L03', '2026-07-06', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-07-06T20:05:00'),
    ('B015', 'L03', '2026-07-08', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-07-08T20:05:00'),
    ('B016', 'L03', '2026-07-13', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-07-13T20:05:00'),
    ('B017', 'L03', '2026-07-15', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-07-15T20:05:00'),
    ('B018', 'L03', '2026-07-20', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-07-20T20:05:00'),
    ('B019', 'L03', '2026-07-22', 'GV02', 'P102', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-07-22T20:05:00'),
    ('B020', 'L04', '2026-07-28', 'GV03', 'P201', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-07-28T20:05:00'),
    ('B021', 'L04', '2026-07-30', 'GV03', 'P201', N'Đã diễn ra', '18:00', '20:00', NULL, NULL, NULL, '2026-07-30T20:05:00'),
    ('B022', 'L04', '2026-08-04', 'GV03', 'P201', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B023', 'L04', '2026-08-06', 'GV03', 'P201', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B024', 'L04', '2026-08-11', 'GV03', 'P201', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B025', 'L04', '2026-08-13', 'GV03', 'P201', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B026', 'L04', '2026-08-18', 'GV03', 'P201', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B027', 'L04', '2026-08-20', 'GV03', 'P201', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B028', 'L05', '2026-08-03', 'GV01', 'P101', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B029', 'L05', '2026-08-05', 'GV01', 'P101', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B030', 'L05', '2026-08-10', 'GV01', 'P101', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B031', 'L05', '2026-08-12', 'GV01', 'P101', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B032', 'L05', '2026-08-17', 'GV01', 'P101', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B033', 'L05', '2026-08-19', 'GV01', 'P101', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B034', 'L06', '2026-08-10', 'GV02', 'P102', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B035', 'L06', '2026-08-12', 'GV02', 'P102', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B036', 'L06', '2026-08-17', 'GV02', 'P102', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B037', 'L06', '2026-08-19', 'GV02', 'P102', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B038', 'L06', '2026-08-24', 'GV02', 'P102', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL),
    ('B039', 'L06', '2026-08-26', 'GV02', 'P102', N'Chưa diễn ra', '18:00', '20:00', NULL, NULL, NULL, NULL);

-- GhiDanh (25 dòng)
INSERT INTO dbo.GhiDanh
    (MaGhiDanh, MaHV, MaLop, NgayGhiDanh, MaNVLap, HocPhiGoc, TongTienGiam, HocPhiPhaiThu, TrangThaiDuyet, MaNguoiDuyet, NgayDuyet, LyDoTuChoi, TrangThaiGhiDanh, NgayBatDauHoc, NgayKetThucHoc)
VALUES
    ('GD01', 'HV000001', 'L01', '2026-04-23', 'NV03', 1800000, 0, 1800000, N'Không cần duyệt', NULL, NULL, NULL, N'Hoàn thành', '2026-05-04', '2026-05-20'),
    ('GD02', 'HV000002', 'L01', '2026-04-27', 'NV03', 1800000, 180000, 1620000, N'Không cần duyệt', NULL, NULL, NULL, N'Hoàn thành', '2026-05-04', '2026-05-20'),
    ('GD04', 'HV000004', 'L01', '2026-04-24', 'NV03', 1800000, 450000, 1350000, N'Đã duyệt', 'NV02', '2026-04-24', NULL, N'Hoàn thành', '2026-05-04', '2026-05-20'),
    ('GD05', 'HV000005', 'L01', '2026-04-28', 'NV03', 1800000, 90000, 1710000, N'Không cần duyệt', NULL, NULL, NULL, N'Chưa hoàn thành', '2026-05-04', '2026-05-20'),
    ('GD06', 'HV000006', 'L02', '2026-05-19', 'NV04', 1680000, 168000, 1512000, N'Không cần duyệt', NULL, NULL, NULL, N'Hoàn thành', '2026-06-01', '2026-06-17'),
    ('GD07', 'HV000007', 'L02', '2026-05-23', 'NV03', 1680000, 0, 1680000, N'Không cần duyệt', NULL, NULL, NULL, N'Hoàn thành', '2026-06-01', '2026-06-17'),
    ('GD08', 'HV000008', 'L02', '2026-05-27', 'NV03', 1680000, 0, 1680000, N'Không cần duyệt', NULL, NULL, NULL, N'Hoàn thành', '2026-06-01', '2026-06-17'),
    ('GD09', 'HV000009', 'L02', '2026-05-20', 'NV04', 1680000, 0, 1680000, N'Không cần duyệt', NULL, NULL, NULL, N'Chưa hoàn thành', '2026-06-01', '2026-06-17'),
    ('GD10', 'HV000010', 'L02', '2026-05-24', 'NV03', 1680000, 168000, 1512000, N'Không cần duyệt', NULL, NULL, NULL, N'Hoàn thành', '2026-06-01', '2026-06-17'),
    ('GD11', 'HV000006', 'L03', '2026-07-02', 'NV03', 2160000, 0, 2160000, N'Không cần duyệt', NULL, NULL, NULL, N'Hoàn thành', '2026-07-06', '2026-07-22'),
    ('GD12', 'HV000007', 'L03', '2026-06-25', 'NV04', 2160000, 0, 2160000, N'Không cần duyệt', NULL, NULL, NULL, N'Hoàn thành', '2026-07-06', '2026-07-22'),
    ('GD13', 'HV000011', 'L03', '2026-06-29', 'NV03', 2160000, 0, 2160000, N'Không cần duyệt', NULL, NULL, NULL, N'Chưa hoàn thành', '2026-07-06', '2026-07-22'),
    ('GD14', 'HV000012', 'L03', '2026-06-22', 'NV03', 2160000, 216000, 1944000, N'Không cần duyệt', NULL, NULL, NULL, N'Hoàn thành', '2026-07-06', '2026-07-22'),
    ('GD15', 'HV000013', 'L03', '2026-06-26', 'NV04', 2160000, 108000, 2052000, N'Không cần duyệt', NULL, NULL, NULL, N'Chưa hoàn thành', '2026-07-06', '2026-07-22'),
    ('GD16', 'HV000014', 'L04', '2026-07-24', 'NV03', 3200000, 0, 3200000, N'Không cần duyệt', NULL, NULL, NULL, N'Đang học', '2026-07-28', NULL),
    ('GD17', 'HV000015', 'L04', '2026-07-17', 'NV03', 3200000, 0, 3200000, N'Không cần duyệt', NULL, NULL, NULL, N'Đang học', '2026-07-28', NULL),
    ('GD18', 'HV000016', 'L04', '2026-07-21', 'NV04', 3200000, 320000, 2880000, N'Không cần duyệt', NULL, NULL, NULL, N'Đang học', '2026-07-28', NULL),
    ('GD19', 'HV000017', 'L04', '2026-07-25', 'NV03', 3200000, 0, 3200000, N'Không cần duyệt', NULL, NULL, NULL, N'Đang học', '2026-07-28', NULL),
    ('GD22', 'HV000020', 'L05', '2026-07-30', 'NV03', 1800000, 180000, 1620000, N'Không cần duyệt', NULL, NULL, NULL, N'Đã ghi danh', NULL, NULL),
    ('GD23', 'HV000021', 'L05', '2026-07-23', 'NV03', 1800000, 0, 1800000, N'Không cần duyệt', NULL, NULL, NULL, N'Đã ghi danh', NULL, NULL),
    ('GD24', 'HV000022', 'L05', '2026-07-27', 'NV04', 1800000, 0, 1800000, N'Không cần duyệt', NULL, NULL, NULL, N'Đã ghi danh', NULL, NULL),
    ('GD30', 'HV000028', 'L06', '2026-07-29', 'NV04', 1680000, 168000, 1512000, N'Không cần duyệt', NULL, NULL, NULL, N'Đã ghi danh', NULL, NULL),
    ('GD32', 'HV000030', 'L06', '2026-07-26', 'NV03', 1680000, 0, 1680000, N'Không cần duyệt', NULL, NULL, NULL, N'Đã ghi danh', NULL, NULL),
    ('GD33', 'HV000031', 'L05', '2026-07-30', 'NV04', 1800000, 450000, 1350000, N'Chờ duyệt', NULL, NULL, NULL, N'Chờ duyệt', NULL, NULL),
    ('GD34', 'HV000032', 'L05', '2026-07-29', 'NV03', 1800000, 450000, 1350000, N'Từ chối', 'NV02', '2026-07-29', N'Thiếu minh chứng ưu đãi nhóm', N'Từ chối', NULL, NULL);

-- DotDongHocPhi (43 dòng)
INSERT INTO dbo.DotDongHocPhi
    (MaDotDong, MaGhiDanh, SoThuTuDot, HanDong, SoTienPhaiDong)
VALUES
    ('D01', 'GD01', 1, '2026-04-23', 900000),
    ('D02', 'GD01', 2, '2026-05-11', 900000),
    ('D03', 'GD02', 1, '2026-04-27', 810000),
    ('D04', 'GD02', 2, '2026-05-11', 810000),
    ('D06', 'GD04', 1, '2026-04-24', 675000),
    ('D07', 'GD04', 2, '2026-05-11', 675000),
    ('D08', 'GD05', 1, '2026-04-28', 855000),
    ('D09', 'GD05', 2, '2026-05-11', 855000),
    ('D10', 'GD06', 1, '2026-05-19', 1512000),
    ('D11', 'GD07', 1, '2026-05-23', 840000),
    ('D12', 'GD07', 2, '2026-06-08', 840000),
    ('D13', 'GD08', 1, '2026-05-27', 840000),
    ('D14', 'GD08', 2, '2026-06-08', 840000),
    ('D15', 'GD09', 1, '2026-05-20', 1680000),
    ('D16', 'GD10', 1, '2026-05-24', 756000),
    ('D17', 'GD10', 2, '2026-06-08', 756000),
    ('D18', 'GD11', 1, '2026-07-02', 1080000),
    ('D19', 'GD11', 2, '2026-07-13', 1080000),
    ('D20', 'GD12', 1, '2026-06-25', 2160000),
    ('D21', 'GD13', 1, '2026-06-29', 1080000),
    ('D22', 'GD13', 2, '2026-07-13', 1080000),
    ('D23', 'GD14', 1, '2026-06-22', 972000),
    ('D24', 'GD14', 2, '2026-07-13', 972000),
    ('D25', 'GD15', 1, '2026-06-26', 1026000),
    ('D26', 'GD15', 2, '2026-07-13', 1026000),
    ('D27', 'GD16', 1, '2026-07-24', 1600000),
    ('D28', 'GD16', 2, '2026-08-06', 1600000),
    ('D29', 'GD17', 1, '2026-07-17', 1600000),
    ('D30', 'GD17', 2, '2026-07-29', 1600000),
    ('D31', 'GD18', 1, '2026-07-21', 1440000),
    ('D32', 'GD18', 2, '2026-08-06', 720000),
    ('D33', 'GD18', 3, '2026-08-13', 720000),
    ('D34', 'GD19', 1, '2026-07-25', 1600000),
    ('D35', 'GD19', 2, '2026-08-06', 1600000),
    ('D39', 'GD22', 1, '2026-07-30', 810000),
    ('D40', 'GD22', 2, '2026-08-10', 810000),
    ('D41', 'GD23', 1, '2026-07-23', 900000),
    ('D42', 'GD23', 2, '2026-08-10', 450000),
    ('D43', 'GD23', 3, '2026-08-17', 450000),
    ('D44', 'GD24', 1, '2026-07-27', 1800000),
    ('D54', 'GD30', 1, '2026-07-29', 1512000),
    ('D57', 'GD32', 1, '2026-07-26', 840000),
    ('D58', 'GD32', 2, '2026-08-17', 840000);

-- PhieuThu (34 dòng)
INSERT INTO dbo.PhieuThu
    (MaPhieuThu, SoBienLai, MaDotDong, NgayThu, SoTien, PhuongThucThanhToan, MaGiaoDich, MaNVThu, TrangThaiPhieu, DaIn, ThoiDiemIn, LoaiPhieu, MaPhieuGoc, GhiChu)
VALUES
    ('PT001', N'BL-DEMO-001', 'D01', '2026-04-23', 900000, N'Chuyển khoản', N'DEMO-TXN-1', 'NV03', N'Hợp lệ', 1, '2026-04-23T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT002', N'BL-DEMO-002', 'D02', '2026-05-10', 900000, N'Chuyển khoản', N'DEMO-TXN-2', 'NV04', N'Hợp lệ', 1, '2026-05-10T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT003', N'BL-DEMO-003', 'D03', '2026-04-27', 810000, N'Quẹt thẻ', NULL, 'NV03', N'Hợp lệ', 1, '2026-04-27T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT004', N'BL-DEMO-004', 'D04', '2026-05-10', 860000, N'Quẹt thẻ', NULL, 'NV04', N'Hợp lệ', 1, '2026-05-10T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT005', N'BL-DEMO-005', 'D04', '2026-05-10', 50000, N'Quẹt thẻ', NULL, 'NV04', N'Hợp lệ', 1, '2026-05-10T16:30:00', N'Điều chỉnh giảm', 'PT004', N'Nhập thừa 50.000 đồng'),
    ('PT007', N'BL-DEMO-006', 'D06', '2026-04-24', 675000, N'Chuyển khoản', N'DEMO-TXN-6', 'NV03', N'Hợp lệ', 1, '2026-04-24T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT008', N'BL-DEMO-007', 'D07', '2026-05-10', 675000, N'Chuyển khoản', N'DEMO-TXN-7', 'NV04', N'Hợp lệ', 1, '2026-05-10T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT009', N'BL-DEMO-008', 'D08', '2026-04-28', 855000, N'Quẹt thẻ', NULL, 'NV03', N'Hợp lệ', 1, '2026-04-28T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT010', N'BL-DEMO-009', 'D09', '2026-05-10', 855000, N'Quẹt thẻ', NULL, 'NV04', N'Hợp lệ', 1, '2026-05-10T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT011', N'BL-DEMO-010', 'D10', '2026-05-19', 1512000, N'Tiền mặt', NULL, 'NV04', N'Hợp lệ', 1, '2026-05-19T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT012', N'BL-DEMO-011', 'D11', '2026-05-23', 840000, N'Chuyển khoản', N'DEMO-TXN-11', 'NV03', N'Hợp lệ', 1, '2026-05-23T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT013', N'BL-DEMO-012', 'D12', '2026-06-07', 840000, N'Chuyển khoản', N'DEMO-TXN-12', 'NV04', N'Hợp lệ', 1, '2026-06-07T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT014', N'BL-DEMO-013', 'D13', '2026-05-27', 840000, N'Quẹt thẻ', NULL, 'NV03', N'Hợp lệ', 1, '2026-05-27T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT015', N'BL-DEMO-014', 'D14', '2026-06-07', 840000, N'Quẹt thẻ', NULL, 'NV04', N'Hợp lệ', 1, '2026-06-07T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT016', N'BL-DEMO-015', 'D15', '2026-05-20', 1680000, N'Tiền mặt', NULL, 'NV04', N'Hợp lệ', 1, '2026-05-20T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT017', N'BL-DEMO-016', 'D16', '2026-05-24', 756000, N'Chuyển khoản', N'DEMO-TXN-16', 'NV03', N'Hợp lệ', 1, '2026-05-24T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT018', N'BL-DEMO-017', 'D17', '2026-06-07', 756000, N'Chuyển khoản', N'DEMO-TXN-17', 'NV04', N'Hợp lệ', 1, '2026-06-07T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT019', N'BL-DEMO-018', 'D18', '2026-07-02', 1080000, N'Quẹt thẻ', NULL, 'NV03', N'Hợp lệ', 1, '2026-07-02T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT020', N'BL-DEMO-019', 'D19', '2026-07-12', 1080000, N'Quẹt thẻ', NULL, 'NV04', N'Hợp lệ', 1, '2026-07-12T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT021', N'BL-DEMO-020', 'D20', '2026-06-25', 2160000, N'Tiền mặt', NULL, 'NV04', N'Hợp lệ', 1, '2026-06-25T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT022', N'BL-DEMO-021', 'D21', '2026-06-29', 1080000, N'Chuyển khoản', N'DEMO-TXN-21', 'NV03', N'Hợp lệ', 1, '2026-06-29T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT023', N'BL-DEMO-022', 'D22', '2026-07-12', 1080000, N'Chuyển khoản', N'DEMO-TXN-22', 'NV04', N'Hợp lệ', 1, '2026-07-12T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT024', N'BL-DEMO-023', 'D23', '2026-06-22', 972000, N'Quẹt thẻ', NULL, 'NV03', N'Hợp lệ', 1, '2026-06-22T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT025', N'BL-DEMO-024', 'D24', '2026-07-12', 972000, N'Quẹt thẻ', NULL, 'NV04', N'Hợp lệ', 1, '2026-07-12T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT026', N'BL-DEMO-025', 'D25', '2026-06-26', 1026000, N'Tiền mặt', NULL, 'NV04', N'Hợp lệ', 1, '2026-06-26T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT027', N'BL-DEMO-026', 'D27', '2026-07-24', 1600000, N'Chuyển khoản', N'DEMO-TXN-26', 'NV03', N'Hợp lệ', 1, '2026-07-24T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT028', N'BL-DEMO-027', 'D29', '2026-07-17', 1600000, N'Quẹt thẻ', NULL, 'NV03', N'Hợp lệ', 1, '2026-07-17T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT029', N'BL-DEMO-028', 'D31', '2026-07-21', 1440000, N'Tiền mặt', NULL, 'NV04', N'Hợp lệ', 1, '2026-07-21T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT030', N'BL-DEMO-029', 'D34', '2026-07-25', 1600000, N'Chuyển khoản', N'DEMO-TXN-29', 'NV03', N'Hợp lệ', 1, '2026-07-25T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT033', N'BL-DEMO-030', 'D39', '2026-07-30', 810000, N'Chuyển khoản', N'DEMO-TXN-30', 'NV03', N'Hợp lệ', 1, '2026-07-30T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT034', N'BL-DEMO-031', 'D41', '2026-07-23', 900000, N'Quẹt thẻ', NULL, 'NV03', N'Hợp lệ', 1, '2026-07-23T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT035', N'BL-DEMO-032', 'D44', '2026-07-27', 1800000, N'Tiền mặt', NULL, 'NV04', N'Hợp lệ', 1, '2026-07-27T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT041', N'BL-DEMO-033', 'D54', '2026-07-29', 1512000, N'Tiền mặt', NULL, 'NV04', N'Hợp lệ', 1, '2026-07-29T15:30:00', N'Thu học phí', NULL, NULL),
    ('PT043', N'BL-DEMO-034', 'D57', '2026-07-26', 840000, N'Quẹt thẻ', NULL, 'NV03', N'Hợp lệ', 1, '2026-07-26T15:30:00', N'Thu học phí', NULL, NULL);

-- ChuyenCan (92 dòng)
INSERT INTO dbo.ChuyenCan
    (MaDiemDanh, MaGhiDanh, MaBuoiHoc, TrangThaiDiemDanh, LyDoVang, GhiChu, ThoiDiemDiemDanh)
VALUES
    ('DD01', 'GD01', 'B001', N'Có mặt', NULL, NULL, '2026-05-04T20:03:00'),
    ('DD02', 'GD01', 'B002', N'Có mặt', NULL, NULL, '2026-05-06T20:03:00'),
    ('DD03', 'GD01', 'B003', N'Có mặt', NULL, NULL, '2026-05-11T20:03:00'),
    ('DD04', 'GD01', 'B005', N'Có mặt', NULL, NULL, '2026-05-15T20:03:00'),
    ('DD05', 'GD01', 'B006', N'Có mặt', NULL, NULL, '2026-05-18T20:03:00'),
    ('DD06', 'GD01', 'B007', N'Có mặt', NULL, NULL, '2026-05-20T20:03:00'),
    ('DD07', 'GD02', 'B001', N'Có mặt', NULL, NULL, '2026-05-04T20:03:00'),
    ('DD08', 'GD02', 'B002', N'Có mặt', NULL, NULL, '2026-05-06T20:03:00'),
    ('DD09', 'GD02', 'B003', N'Có mặt', NULL, NULL, '2026-05-11T20:03:00'),
    ('DD10', 'GD02', 'B005', N'Vắng không phép', NULL, NULL, '2026-05-15T20:03:00'),
    ('DD11', 'GD02', 'B006', N'Có mặt', NULL, NULL, '2026-05-18T20:03:00'),
    ('DD12', 'GD02', 'B007', N'Có mặt', NULL, NULL, '2026-05-20T20:03:00'),
    ('DD19', 'GD04', 'B001', N'Có mặt', NULL, NULL, '2026-05-04T20:03:00'),
    ('DD20', 'GD04', 'B002', N'Có mặt', NULL, NULL, '2026-05-06T20:03:00'),
    ('DD21', 'GD04', 'B003', N'Có mặt', NULL, NULL, '2026-05-11T20:03:00'),
    ('DD22', 'GD04', 'B005', N'Có mặt', NULL, NULL, '2026-05-15T20:03:00'),
    ('DD23', 'GD04', 'B006', N'Có mặt', NULL, NULL, '2026-05-18T20:03:00'),
    ('DD24', 'GD04', 'B007', N'Có mặt', NULL, NULL, '2026-05-20T20:03:00'),
    ('DD25', 'GD05', 'B001', N'Vắng có phép', N'Nghỉ ốm', NULL, '2026-05-04T20:03:00'),
    ('DD26', 'GD05', 'B002', N'Vắng có phép', N'Nghỉ ốm', NULL, '2026-05-06T20:03:00'),
    ('DD27', 'GD05', 'B003', N'Có mặt', NULL, NULL, '2026-05-11T20:03:00'),
    ('DD28', 'GD05', 'B005', N'Có mặt', NULL, NULL, '2026-05-15T20:03:00'),
    ('DD29', 'GD05', 'B006', N'Có mặt', NULL, NULL, '2026-05-18T20:03:00'),
    ('DD30', 'GD05', 'B007', N'Có mặt', NULL, NULL, '2026-05-20T20:03:00'),
    ('DD31', 'GD06', 'B008', N'Có mặt', NULL, NULL, '2026-06-01T20:03:00'),
    ('DD32', 'GD06', 'B009', N'Có mặt', NULL, NULL, '2026-06-03T20:03:00'),
    ('DD33', 'GD06', 'B010', N'Có mặt', NULL, NULL, '2026-06-08T20:03:00'),
    ('DD34', 'GD06', 'B011', N'Có mặt', NULL, NULL, '2026-06-10T20:03:00'),
    ('DD35', 'GD06', 'B012', N'Có mặt', NULL, NULL, '2026-06-15T20:03:00'),
    ('DD36', 'GD06', 'B013', N'Đi trễ', NULL, N'Trễ 10 phút', '2026-06-17T20:03:00'),
    ('DD37', 'GD07', 'B008', N'Có mặt', NULL, NULL, '2026-06-01T20:03:00'),
    ('DD38', 'GD07', 'B009', N'Có mặt', NULL, NULL, '2026-06-03T20:03:00'),
    ('DD39', 'GD07', 'B010', N'Có mặt', NULL, NULL, '2026-06-08T20:03:00'),
    ('DD40', 'GD07', 'B011', N'Vắng có phép', N'Nghỉ ốm', NULL, '2026-06-10T20:03:00'),
    ('DD41', 'GD07', 'B012', N'Đi trễ', NULL, N'Trễ 10 phút', '2026-06-15T20:03:00'),
    ('DD42', 'GD07', 'B013', N'Có mặt', NULL, NULL, '2026-06-17T20:03:00'),
    ('DD43', 'GD08', 'B008', N'Có mặt', NULL, NULL, '2026-06-01T20:03:00'),
    ('DD44', 'GD08', 'B009', N'Có mặt', NULL, NULL, '2026-06-03T20:03:00'),
    ('DD45', 'GD08', 'B010', N'Có mặt', NULL, NULL, '2026-06-08T20:03:00'),
    ('DD46', 'GD08', 'B011', N'Đi trễ', NULL, N'Trễ 10 phút', '2026-06-10T20:03:00'),
    ('DD47', 'GD08', 'B012', N'Có mặt', NULL, NULL, '2026-06-15T20:03:00'),
    ('DD48', 'GD08', 'B013', N'Có mặt', NULL, NULL, '2026-06-17T20:03:00'),
    ('DD49', 'GD09', 'B008', N'Có mặt', NULL, NULL, '2026-06-01T20:03:00'),
    ('DD50', 'GD09', 'B009', N'Có mặt', NULL, NULL, '2026-06-03T20:03:00'),
    ('DD51', 'GD09', 'B010', N'Đi trễ', NULL, N'Trễ 10 phút', '2026-06-08T20:03:00'),
    ('DD52', 'GD09', 'B011', N'Có mặt', NULL, NULL, '2026-06-10T20:03:00'),
    ('DD53', 'GD09', 'B012', N'Có mặt', NULL, NULL, '2026-06-15T20:03:00'),
    ('DD54', 'GD09', 'B013', N'Có mặt', NULL, NULL, '2026-06-17T20:03:00'),
    ('DD55', 'GD10', 'B008', N'Có mặt', NULL, NULL, '2026-06-01T20:03:00'),
    ('DD56', 'GD10', 'B009', N'Đi trễ', NULL, N'Trễ 10 phút', '2026-06-03T20:03:00'),
    ('DD57', 'GD10', 'B010', N'Có mặt', NULL, NULL, '2026-06-08T20:03:00'),
    ('DD58', 'GD10', 'B011', N'Vắng không phép', NULL, NULL, '2026-06-10T20:03:00'),
    ('DD59', 'GD10', 'B012', N'Có mặt', NULL, NULL, '2026-06-15T20:03:00'),
    ('DD60', 'GD10', 'B013', N'Có mặt', NULL, NULL, '2026-06-17T20:03:00'),
    ('DD61', 'GD11', 'B014', N'Đi trễ', NULL, N'Trễ 10 phút', '2026-07-06T20:03:00'),
    ('DD62', 'GD11', 'B015', N'Có mặt', NULL, NULL, '2026-07-08T20:03:00'),
    ('DD63', 'GD11', 'B016', N'Có mặt', NULL, NULL, '2026-07-13T20:03:00'),
    ('DD64', 'GD11', 'B017', N'Có mặt', NULL, NULL, '2026-07-15T20:03:00'),
    ('DD65', 'GD11', 'B018', N'Có mặt', NULL, NULL, '2026-07-20T20:03:00'),
    ('DD66', 'GD11', 'B019', N'Có mặt', NULL, NULL, '2026-07-22T20:03:00'),
    ('DD67', 'GD12', 'B014', N'Có mặt', NULL, NULL, '2026-07-06T20:03:00'),
    ('DD68', 'GD12', 'B015', N'Có mặt', NULL, NULL, '2026-07-08T20:03:00'),
    ('DD69', 'GD12', 'B016', N'Có mặt', NULL, NULL, '2026-07-13T20:03:00'),
    ('DD70', 'GD12', 'B017', N'Có mặt', NULL, NULL, '2026-07-15T20:03:00'),
    ('DD71', 'GD12', 'B018', N'Có mặt', NULL, NULL, '2026-07-20T20:03:00'),
    ('DD72', 'GD12', 'B019', N'Có mặt', NULL, NULL, '2026-07-22T20:03:00'),
    ('DD73', 'GD13', 'B014', N'Có mặt', NULL, NULL, '2026-07-06T20:03:00'),
    ('DD74', 'GD13', 'B015', N'Có mặt', NULL, NULL, '2026-07-08T20:03:00'),
    ('DD75', 'GD13', 'B016', N'Có mặt', NULL, NULL, '2026-07-13T20:03:00'),
    ('DD76', 'GD13', 'B017', N'Có mặt', NULL, NULL, '2026-07-15T20:03:00'),
    ('DD77', 'GD13', 'B018', N'Có mặt', NULL, NULL, '2026-07-20T20:03:00'),
    ('DD78', 'GD13', 'B019', N'Có mặt', NULL, NULL, '2026-07-22T20:03:00'),
    ('DD79', 'GD14', 'B014', N'Có mặt', NULL, NULL, '2026-07-06T20:03:00'),
    ('DD80', 'GD14', 'B015', N'Có mặt', NULL, NULL, '2026-07-08T20:03:00'),
    ('DD81', 'GD14', 'B016', N'Có mặt', NULL, NULL, '2026-07-13T20:03:00'),
    ('DD82', 'GD14', 'B017', N'Vắng không phép', NULL, NULL, '2026-07-15T20:03:00'),
    ('DD83', 'GD14', 'B018', N'Có mặt', NULL, NULL, '2026-07-20T20:03:00'),
    ('DD84', 'GD14', 'B019', N'Có mặt', NULL, NULL, '2026-07-22T20:03:00'),
    ('DD85', 'GD15', 'B014', N'Có mặt', NULL, NULL, '2026-07-06T20:03:00'),
    ('DD86', 'GD15', 'B015', N'Có mặt', NULL, NULL, '2026-07-08T20:03:00'),
    ('DD87', 'GD15', 'B016', N'Có mặt', NULL, NULL, '2026-07-13T20:03:00'),
    ('DD88', 'GD15', 'B017', N'Có mặt', NULL, NULL, '2026-07-15T20:03:00'),
    ('DD89', 'GD15', 'B018', N'Có mặt', NULL, NULL, '2026-07-20T20:03:00'),
    ('DD90', 'GD15', 'B019', N'Có mặt', NULL, NULL, '2026-07-22T20:03:00'),
    ('DD91', 'GD16', 'B020', N'Có mặt', NULL, NULL, '2026-07-28T20:03:00'),
    ('DD92', 'GD17', 'B020', N'Có mặt', NULL, NULL, '2026-07-28T20:03:00'),
    ('DD93', 'GD18', 'B020', N'Có mặt', NULL, NULL, '2026-07-28T20:03:00'),
    ('DD94', 'GD19', 'B020', N'Vắng có phép', N'Nghỉ ốm', NULL, '2026-07-28T20:03:00'),
    ('DD97', 'GD16', 'B021', N'Có mặt', NULL, NULL, '2026-07-30T20:03:00'),
    ('DD98', 'GD17', 'B021', N'Có mặt', NULL, NULL, '2026-07-30T20:03:00'),
    ('DD99', 'GD18', 'B021', N'Đi trễ', NULL, N'Trễ 5 phút', '2026-07-30T20:03:00'),
    ('DD100', 'GD19', 'B021', N'Có mặt', NULL, NULL, '2026-07-30T20:03:00');

-- DiemBaiKiemTra (27 dòng)
INSERT INTO dbo.DiemBaiKiemTra
    (MaGhiDanh, MaBaiKiemTra, DiemSo, MaNguoiNhap, NgayNhap, GhiChu)
VALUES
    ('GD01', 'KT01', 4, 'TK06', '2026-05-11', NULL),
    ('GD01', 'KT02', 5, 'TK06', '2026-05-20', NULL),
    ('GD02', 'KT01', 4.5, 'TK06', '2026-05-11', NULL),
    ('GD02', 'KT02', 4, 'TK06', '2026-05-20', NULL),
    ('GD04', 'KT01', 5, 'TK06', '2026-05-11', NULL),
    ('GD04', 'KT02', 5.5, 'TK06', '2026-05-20', NULL),
    ('GD05', 'KT01', 4, 'TK06', '2026-05-11', NULL),
    ('GD06', 'KT03', 605, 'TK07', '2026-06-08', NULL),
    ('GD06', 'KT04', 660, 'TK07', '2026-06-17', NULL),
    ('GD07', 'KT03', 635, 'TK07', '2026-06-08', NULL),
    ('GD07', 'KT04', 710, 'TK07', '2026-06-17', NULL),
    ('GD08', 'KT03', 560, 'TK07', '2026-06-08', NULL),
    ('GD08', 'KT04', 590, 'TK07', '2026-06-17', NULL),
    ('GD09', 'KT03', 510, 'TK07', '2026-06-08', NULL),
    ('GD09', 'KT04', 540, 'TK07', '2026-06-17', NULL),
    ('GD10', 'KT03', 540, 'TK07', '2026-06-08', NULL),
    ('GD10', 'KT04', 575, 'TK07', '2026-06-17', NULL),
    ('GD11', 'KT05', 720, 'TK07', '2026-07-13', NULL),
    ('GD11', 'KT06', 780, 'TK07', '2026-07-22', NULL),
    ('GD12', 'KT05', 775, 'TK07', '2026-07-13', NULL),
    ('GD12', 'KT06', 815, 'TK07', '2026-07-22', NULL),
    ('GD13', 'KT05', 730, 'TK07', '2026-07-13', NULL),
    ('GD13', 'KT06', 745, 'TK07', '2026-07-22', NULL),
    ('GD14', 'KT05', 735, 'TK07', '2026-07-13', NULL),
    ('GD14', 'KT06', 770, 'TK07', '2026-07-22', NULL),
    ('GD15', 'KT05', 765, 'TK07', '2026-07-13', NULL),
    ('GD15', 'KT06', 800, 'TK07', '2026-07-22', NULL);

-- KetQuaHocTap (13 dòng)
INSERT INTO dbo.KetQuaHocTap
    (MaKetQua, MaGhiDanh, DiemTongKet, XepLoai, NhanXetDiemManh, NhanXetDiemYeu, MaKhoaHocDeXuat, NgayCapNhat)
VALUES
    ('KQ01', 'GD01', 4.7, N'Đạt', N'Bố cục thư rõ', N'Cần luyện nói trôi chảy', NULL, '2026-05-21'),
    ('KQ02', 'GD02', 4.2, N'Đạt', N'Nắm được ý chính', N'Cần nghe thêm hội thoại', NULL, '2026-05-21'),
    ('KQ04', 'GD04', 5.4, N'Đạt', N'Từ vựng tốt', N'Cần nghe thêm hội thoại', NULL, '2026-05-21'),
    ('KQ06', 'GD06', 643.5, N'Đạt', N'Nắm được ý chính', N'Cần tăng tốc độ đọc', 'TOE-02', '2026-06-18'),
    ('KQ07', 'GD07', 687.5, N'Đạt', N'Đọc kỹ yêu cầu', N'Cần nghe thêm hội thoại', 'TOE-02', '2026-06-18'),
    ('KQ08', 'GD08', 581, N'Đạt', N'Từ vựng tốt', N'Chú ý từ đồng nghĩa', NULL, '2026-06-18'),
    ('KQ09', 'GD09', 531, N'Chưa đạt', N'Biết phân bổ thời gian', N'Cần tăng tốc độ đọc', 'TOE-01', '2026-06-18'),
    ('KQ10', 'GD10', 564.5, N'Đạt', N'Nghe chi tiết tốt', N'Cần nghe thêm hội thoại', NULL, '2026-06-18'),
    ('KQ11', 'GD11', 762, N'Đạt', N'Nắm được ý chính', N'Chú ý từ đồng nghĩa', NULL, '2026-07-23'),
    ('KQ12', 'GD12', 803, N'Đạt', N'Đọc kỹ yêu cầu', N'Cần tăng tốc độ đọc', NULL, '2026-07-23'),
    ('KQ13', 'GD13', 740.5, N'Chưa đạt', N'Từ vựng tốt', N'Cần nghe thêm hội thoại', 'TOE-02', '2026-07-23'),
    ('KQ14', 'GD14', 759.5, N'Đạt', N'Biết phân bổ thời gian', N'Chú ý từ đồng nghĩa', NULL, '2026-07-23'),
    ('KQ15', 'GD15', 789.5, N'Đạt', N'Nghe chi tiết tốt', N'Cần tăng tốc độ đọc', NULL, '2026-07-23');

-- ChungNhan (10 dòng)
INSERT INTO dbo.ChungNhan
    (MaChungNhan, SoChungNhan, MaGhiDanh, NgayCap)
VALUES
    ('CN01', N'CN-DEMO-1', 'GD01', '2026-05-22'),
    ('CN02', N'CN-DEMO-2', 'GD02', '2026-05-22'),
    ('CN03', N'CN-DEMO-3', 'GD04', '2026-05-22'),
    ('CN04', N'CN-DEMO-4', 'GD06', '2026-06-19'),
    ('CN05', N'CN-DEMO-5', 'GD07', '2026-06-19'),
    ('CN06', N'CN-DEMO-6', 'GD08', '2026-06-19'),
    ('CN07', N'CN-DEMO-7', 'GD10', '2026-06-19'),
    ('CN08', N'CN-DEMO-8', 'GD11', '2026-07-24'),
    ('CN09', N'CN-DEMO-9', 'GD12', '2026-07-24'),
    ('CN10', N'CN-DEMO-10', 'GD14', '2026-07-24');

EXEC sys.sp_updateextendedproperty @name=N'FINAL_DESKTOP_Demo', @value=N'Seeded';
COMMIT;
PRINT N'Đã nạp dữ liệu demo. Tiếp tục chạy 03_BaoTriPhongHoc.sql.';
GO
