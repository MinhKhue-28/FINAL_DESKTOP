using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.DAL
{
    // Tầng truy cập dữ liệu của Học viên: viết SQL bằng ADO.NET (SqlConnection, SqlCommand) đọc ghi bảng HocVien
    public class HocVienDAL
    {
        // Danh sách cột và tên bảng dùng chung cho các câu SQL bên dưới
        private const string Cot = "MaHV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, TrinhDoDauVao, MucTieuHoc, TenPH, SDTPH, QuanHePH, TrangThaiHoSo, NgayLapHoSo, MaNVLap";
        private const string Bang = "dbo.HocVien";

        // Tạo kết nối từ chuỗi QLTTEntities trong App.config, để cả nhóm chỉ cần sửa 1 chỗ
        private static SqlConnection TaoKetNoi()
        {
            ConnectionStringSettings cauHinh = ConfigurationManager.ConnectionStrings["QLTTEntities"];
            if (cauHinh == null)
                throw new InvalidOperationException("Thiếu cấu hình kết nối QLTTEntities trong App.config.");

            // Lấy chuỗi SQL Server bên trong cấu hình dùng chung với các module EF.
            var chuoiNgoai = new DbConnectionStringBuilder { ConnectionString = cauHinh.ConnectionString };
            if (chuoiNgoai.TryGetValue("provider connection string", out object chuoiSql))
                return new SqlConnection(Convert.ToString(chuoiSql));

            return new SqlConnection(cauHinh.ConnectionString);
        }

        // Lấy danh sách học viên. Từ khóa tìm trong mã, họ tên, SĐT. Trạng thái "Tất cả" thì không lọc
        public List<HocVienDTO> LayDanhSach(string tuKhoa, string trangThaiHoSo)
        {
            string tuTim = (tuKhoa ?? "").Trim();
            string trangThai = (trangThaiHoSo ?? "").Trim();
            if (trangThai == "Tất cả trạng thái")
                trangThai = "";

            const string sql = "SELECT " + Cot + " FROM " + Bang +
                " WHERE (@TrangThai = N'' OR TrangThaiHoSo = @TrangThai)" +
                " AND (@TuKhoa = N'' OR CHARINDEX(@TuKhoa, MaHV) > 0" +
                " OR CHARINDEX(@TuKhoa, HoTen) > 0 OR CHARINDEX(@TuKhoa, SDT) > 0) ORDER BY MaHV";
            var ketQua = new List<HocVienDTO>();
            using (SqlConnection ketNoi = TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, ketNoi))
            {
                ThemThamSo(cmd, "@TrangThai", SqlDbType.NVarChar, 30, trangThai);
                ThemThamSo(cmd, "@TuKhoa", SqlDbType.NVarChar, -1, tuTim);
                ketNoi.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        ketQua.Add(DocHocVien(r));
            }
            return ketQua;
        }

        // Lấy tất cả SĐT đã có, để lúc nhập Excel dò trùng
        public HashSet<string> LayTapSoDienThoai()
        {
            var ketQua = new HashSet<string>();
            using (SqlConnection ketNoi = TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand("SELECT SDT FROM " + Bang, ketNoi))
            {
                ketNoi.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        ketQua.Add(r.GetString(0));
            }
            return ketQua;
        }

        // Thêm 1 học viên, trả về mã mới
        public string ThemMoi(HocVienDTO hv, string maNVLap)
        {
            return ChenHoSo(new List<HocVienDTO> { hv }, maNVLap, false)[0];
        }

        // Thêm nhiều học viên từ Excel, trả về số đã thêm
        public int ThemNhieu(List<HocVienDTO> danhSach, string maNVLap)
        {
            return danhSach == null || danhSach.Count == 0 ? 0 : ChenHoSo(danhSach, maNVLap, true).Count;
        }

        // Hàm thêm dùng chung cho Thêm và Nhập Excel. Tất cả chạy trong 1 giao dịch: lỗi 1 dòng là hủy hết, không nhập dở dang
        private static List<string> ChenHoSo(List<HocVienDTO> danhSach, string maNVLap, bool nhapExcel)
        {
            if (string.IsNullOrWhiteSpace(maNVLap))
                throw new InvalidOperationException("Tài khoản hiện tại cần liên kết hồ sơ nhân viên để lập hồ sơ học viên.");

            var maMoi = new List<string>();
            using (SqlConnection ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                {
                    // Người lập hồ sơ phải là nhân viên có thật
                    using (var kiemTra = new SqlCommand("SELECT COUNT(*) FROM dbo.NhanVien WHERE MaNV = @MaNV", ketNoi, giaoDich))
                    {
                        ThemThamSo(kiemTra, "@MaNV", SqlDbType.VarChar, 10, maNVLap);
                        if ((int)kiemTra.ExecuteScalar() == 0)
                            throw new InvalidOperationException("Mã nhân viên lập hồ sơ không tồn tại.");
                    }

                    // Giữ khóa tới khi commit để hai người không sinh trùng mã học viên.
                    int so;
                    using (var layMa = new SqlCommand("SELECT ISNULL(MAX(CONVERT(int, SUBSTRING(MaHV, 3, 6))), 0) FROM " + Bang + " WITH (TABLOCKX, HOLDLOCK)", ketNoi, giaoDich))
                        so = (int)layMa.ExecuteScalar();

                    // Mã học viên dạng HV + 6 số, tối đa HV999999
                    if (danhSach.Count > 999999 - so)
                        throw new InvalidOperationException("Đã hết mã học viên theo định dạng HV và 6 chữ số.");

                    DateTime ngayLap = DateTime.Today;
                    foreach (HocVienDTO hv in danhSach)
                    {
                        // Nhập Excel thì dò trùng SĐT lại 1 lần nữa, phòng khi có người vừa thêm trong lúc đang xem trước
                        if (nhapExcel)
                        {
                            using (var trung = new SqlCommand("SELECT COUNT(*) FROM " + Bang + " WHERE SDT = @SDT", ketNoi, giaoDich))
                            {
                                ThemThamSo(trung, "@SDT", SqlDbType.VarChar, 10, hv.SDT);
                                if ((int)trung.ExecuteScalar() > 0)
                                    throw new InvalidOperationException("Có số điện thoại đã tồn tại. Hãy tải lại bản xem trước trước khi nhập.");
                            }
                        }

                        // Mã mới = số lớn nhất + 1, vd HV000012 rồi tới HV000013
                        string ma = "HV" + (++so).ToString("D6");
                        const string sql = "INSERT INTO " + Bang + " (" + Cot + ") VALUES (@MaHV, @HoTen, @NgaySinh, @GioiTinh, @SDT, @Email, @DiaChi, @TrinhDoDauVao, @MucTieuHoc, @TenPH, @SDTPH, @QuanHePH, @TrangThaiHoSo, @NgayLapHoSo, @MaNVLap)";
                        using (var cmd = new SqlCommand(sql, ketNoi, giaoDich))
                        {
                            GanDuLieu(cmd, hv);
                            ThemThamSo(cmd, "@MaHV", SqlDbType.VarChar, 8, ma);
                            ThemThamSo(cmd, "@NgayLapHoSo", SqlDbType.Date, 0, ngayLap);
                            ThemThamSo(cmd, "@MaNVLap", SqlDbType.VarChar, 10, maNVLap);
                            cmd.ExecuteNonQuery();
                        }
                        maMoi.Add(ma);
                    }
                    giaoDich.Commit();
                }
            }
            return maMoi;
        }

        // Sửa hồ sơ theo mã. Không sửa mã, ngày lập và người lập
        public void CapNhat(HocVienDTO hv)
        {
            const string sql = "UPDATE " + Bang + " SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, SDT = @SDT, Email = @Email, DiaChi = @DiaChi, TrinhDoDauVao = @TrinhDoDauVao, MucTieuHoc = @MucTieuHoc, TenPH = @TenPH, SDTPH = @SDTPH, QuanHePH = @QuanHePH, TrangThaiHoSo = @TrangThaiHoSo WHERE MaHV = @MaHV";
            using (SqlConnection ketNoi = TaoKetNoi())
            using (var cmd = new SqlCommand(sql, ketNoi))
            {
                GanDuLieu(cmd, hv);
                ThemThamSo(cmd, "@MaHV", SqlDbType.VarChar, 8, hv.MaHV);
                ketNoi.Open();
                if (cmd.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("Không tìm thấy hồ sơ " + hv.MaHV + ".");
            }
        }

        // Xóa hồ sơ. Lỗi 547 là học viên đang có dữ liệu ở bảng khác (ghi danh, điểm...) nên SQL không cho xóa
        public void Xoa(string maHV)
        {
            const string sql = "DELETE FROM " + Bang + " WHERE MaHV = @MaHV";
            using (SqlConnection ketNoi = TaoKetNoi())
            using (var cmd = new SqlCommand(sql, ketNoi))
            {
                ThemThamSo(cmd, "@MaHV", SqlDbType.VarChar, 8, maHV);
                ketNoi.Open();
                try
                {
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Không tìm thấy hồ sơ " + maHV + ".");
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    throw new InvalidOperationException("Hồ sơ đã có dữ liệu liên kết. Bạn có thể cập nhật trạng thái thay vì xóa.", ex);
                }
            }
        }

        // Gán giá trị từ DTO vào tham số @ của câu SQL (dùng tham số để tránh lỗi SQL injection)
        private static void GanDuLieu(SqlCommand cmd, HocVienDTO hv)
        {
            ThemThamSo(cmd, "@HoTen", SqlDbType.NVarChar, 100, hv.HoTen);
            ThemThamSo(cmd, "@NgaySinh", SqlDbType.Date, 0, hv.NgaySinh);
            ThemThamSo(cmd, "@GioiTinh", SqlDbType.NVarChar, 10, hv.GioiTinh);
            ThemThamSo(cmd, "@SDT", SqlDbType.VarChar, 10, hv.SDT);
            ThemThamSo(cmd, "@Email", SqlDbType.VarChar, 120, hv.Email);
            ThemThamSo(cmd, "@DiaChi", SqlDbType.NVarChar, 200, hv.DiaChi);
            ThemThamSo(cmd, "@TrinhDoDauVao", SqlDbType.NVarChar, 50, hv.TrinhDoDauVao);
            ThemThamSo(cmd, "@MucTieuHoc", SqlDbType.NVarChar, 150, hv.MucTieuHoc);
            ThemThamSo(cmd, "@TenPH", SqlDbType.NVarChar, 100, hv.TenPH);
            ThemThamSo(cmd, "@SDTPH", SqlDbType.VarChar, 10, hv.SDTPH);
            ThemThamSo(cmd, "@QuanHePH", SqlDbType.NVarChar, 30, hv.QuanHePH);
            ThemThamSo(cmd, "@TrangThaiHoSo", SqlDbType.NVarChar, 30, hv.TrangThaiHoSo);
        }

        // Thêm 1 tham số, giá trị null thì gửi DBNull
        private static void ThemThamSo(SqlCommand cmd, string ten, SqlDbType kieu, int kichThuoc, object giaTri)
        {
            SqlParameter p = kichThuoc == 0 ? cmd.Parameters.Add(ten, kieu) : cmd.Parameters.Add(ten, kieu, kichThuoc);
            p.Value = giaTri ?? DBNull.Value;
        }

        // Đọc 1 cột chữ, cột null thì trả null
        private static string DocChuoi(SqlDataReader r, int cot)
        {
            return r.IsDBNull(cot) ? null : r.GetString(cot);
        }

        // Đọc 1 dòng kết quả SQL thành HocVienDTO, thứ tự cột theo hằng Cot ở trên
        private static HocVienDTO DocHocVien(SqlDataReader r)
        {
            return new HocVienDTO
            {
                MaHV = DocChuoi(r, 0),
                HoTen = DocChuoi(r, 1),
                NgaySinh = r.GetDateTime(2),
                GioiTinh = DocChuoi(r, 3),
                SDT = DocChuoi(r, 4),
                Email = DocChuoi(r, 5),
                DiaChi = DocChuoi(r, 6),
                TrinhDoDauVao = DocChuoi(r, 7),
                MucTieuHoc = DocChuoi(r, 8),
                TenPH = DocChuoi(r, 9),
                SDTPH = DocChuoi(r, 10),
                QuanHePH = DocChuoi(r, 11),
                TrangThaiHoSo = DocChuoi(r, 12),
                NgayLapHoSo = r.GetDateTime(13),
                MaNVLap = DocChuoi(r, 14)
            };
        }
    }
}
