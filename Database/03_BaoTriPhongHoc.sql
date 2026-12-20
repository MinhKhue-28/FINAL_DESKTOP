USE [QLTT];
GO

IF OBJECT_ID(N'dbo.BaoTriPhongHoc', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BaoTriPhongHoc
    (
        MaBaoTri int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        MaPhong varchar(10) NOT NULL REFERENCES dbo.PhongHoc(MaPhong),
        ThietBi nvarchar(100) NOT NULL,
        NgayGhiNhan date NOT NULL,
        MaTaiKhoan varchar(10) NOT NULL REFERENCES dbo.TaiKhoan(MaTaiKhoan),
        NoiDung nvarchar(500) NOT NULL,
        TrangThaiXuLy nvarchar(30) NOT NULL
          CHECK (TrangThaiXuLy IN (N'Chờ xử lý', N'Đang xử lý', N'Đã hoàn tất'))
    );
END;
GO
