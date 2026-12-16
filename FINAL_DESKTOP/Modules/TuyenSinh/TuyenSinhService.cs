using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Modules.TuyenSinh
{
    // ===== Dữ liệu hiển thị (DTO) =====

    public class DongKhach
    {
        public string MaKHTN { get; set; }
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string KhoaQuanTam { get; set; }
        public string NgayGhiNhan { get; set; }
        public string NhanVien { get; set; }
        public string TrangThai { get; set; }
        public string MaHV { get; set; }
    }

    public class KhachChiTiet
    {
        public string MaKHTN;
        public string HoTen;
        public string SDT;
        public string Email;
        public string MaNVPhuTrach;
        public string TrangThai;
        public string LyDoTuChoi;
        public string MaHV;
        public List<string> MaKhoa = new List<string>();
    }

    public class MucChon
    {
        public string Ma { get; set; }
        public string Ten { get; set; }
        public override string ToString() { return Ten; }
    }

    public class HocVienMoi
    {
        public string HoTen;
        public string SDT;
        public string Email;
        public DateTime NgaySinh;
        public string GioiTinh;
        public string DiaChi;
        public string TrinhDoDauVao;
        public string MucTieuHoc;
        public string TenPH;
        public string SDTPH;
        public string QuanHePH;
    }

    public class LopGoiY
    {
        public string MaLop { get; set; }
        public string KhoaHoc { get; set; }
        public string KhaiGiang { get; set; }
        public string LichHoc { get; set; }
        public string GiaoVien { get; set; }
        public string HocPhi { get; set; }
        public int ConCho { get; set; }
    }

    public class DongThongKe
    {
        public string Nhom { get; set; }
        public int SoKhach { get; set; }
        public int DaDangKy { get; set; }
        public int TuChoi { get; set; }
        public string TyLe { get; set; }
    }

    public class ThongKeTuyenSinh
    {
        public int Tong, Moi, DaTuVan, DaDangKy, TuChoi;
        public string TyLe;
        public List<DongThongKe> TheoNhanVien = new List<DongThongKe>();
        public List<DongThongKe> TheoKhoa = new List<DongThongKe>();
    }

    // ===== Nghiệp vụ UC10 Quản lý tư vấn tuyển sinh =====
    public class TuyenSinhService
    {
        public const string Moi = "Mới";
        public const string DaTuVan = "Đã tư vấn";
        public const string TuChoi = "Từ chối";
        public const string DaDangKy = "Đã đăng ký";
        public static readonly string[] CacTrangThai = { Moi, DaTuVan, TuChoi, DaDangKy };

        private static readonly string[] GhiDanhLoai = { "Chờ duyệt", "Từ chối", "Đã hủy" };

        private readonly string vaiTro;
        private readonly string maNV;   // nhân viên đang đăng nhập (null nếu là giáo viên)

        public TuyenSinhService(TaiKhoan tk)
        {
            vaiTro = tk.MaVaiTro;
            using (var db = new QLTTEntities())
                maNV = db.NhanViens.Where(n => n.MaTaiKhoan == tk.MaTaiKhoan).Select(n => n.MaNV).FirstOrDefault();
        }

        public bool DuocDung => vaiTro == "TV" || vaiTro == "QL";
        public bool XemDuocThongKe => vaiTro == "QL";

        // ----- danh sách + tìm kiếm -----
        public List<DongKhach> TimKhach(string tuKhoa, string trangThai)
        {
            using (var db = new QLTTEntities())
            {
                IQueryable<KhachHangTiemNang> q = db.KhachHangTiemNangs;
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    string k = tuKhoa.Trim();
                    q = q.Where(x => x.HoTen.Contains(k) || x.SDT.Contains(k) || x.MaKHTN == k);
                }
                if (!string.IsNullOrEmpty(trangThai)) q = q.Where(x => x.TrangThai == trangThai);

                return q.Select(x => new
                {
                    x.MaKHTN, x.HoTen, x.SDT, x.Email, x.TrangThai, x.MaHV,
                    NhanVien = x.NhanVien.HoTen,
                    Khoa = x.ChiTietKhoaQuanTams.Select(c => c.MaKhoaHoc),
                    Ngay = x.ChiTietKhoaQuanTams.Min(c => (DateTime?)c.NgayQuanTam)
                })
                .OrderByDescending(x => x.Ngay).ThenByDescending(x => x.MaKHTN)
                .ToList()
                .Select(x => new DongKhach
                {
                    MaKHTN = x.MaKHTN,
                    HoTen = x.HoTen,
                    SDT = x.SDT,
                    Email = x.Email,
                    KhoaQuanTam = string.Join(", ", x.Khoa),
                    NgayGhiNhan = x.Ngay?.ToString("dd/MM/yyyy"),
                    NhanVien = x.NhanVien,
                    TrangThai = x.TrangThai,
                    MaHV = x.MaHV
                }).ToList();
            }
        }

        public KhachChiTiet LayKhach(string maKHTN)
        {
            using (var db = new QLTTEntities())
            {
                KhachHangTiemNang k = db.KhachHangTiemNangs.Find(maKHTN);
                if (k == null) throw new InvalidOperationException("Không tìm thấy khách hàng " + maKHTN + ".");
                return new KhachChiTiet
                {
                    MaKHTN = k.MaKHTN,
                    HoTen = k.HoTen,
                    SDT = k.SDT,
                    Email = k.Email,
                    MaNVPhuTrach = k.MaNVPhuTrach,
                    TrangThai = k.TrangThai,
                    LyDoTuChoi = k.LyDoTuChoi,
                    MaHV = k.MaHV,
                    MaKhoa = k.ChiTietKhoaQuanTams.Select(c => c.MaKhoaHoc).ToList()
                };
            }
        }

        public List<MucChon> LayNhanVienTuVan()
        {
            using (var db = new QLTTEntities())
                return db.NhanViens
                    .Where(n => n.TrangThaiLamViec == "Đang làm việc"
                             && (n.TaiKhoan.MaVaiTro == "TV" || n.MaNV == maNV))
                    .OrderBy(n => n.MaNV).ToList()
                    .Select(n => new MucChon { Ma = n.MaNV, Ten = n.MaNV + " - " + n.HoTen }).ToList();
        }

        public string MaNVHienTai => maNV;

        public List<MucChon> LayKhoaHoc()
        {
            using (var db = new QLTTEntities())
                return db.KhoaHocs.OrderBy(k => k.MaKhoaHoc).ToList()
                    .Select(k => new MucChon { Ma = k.MaKhoaHoc, Ten = k.MaKhoaHoc + " - " + k.TenKhoaHoc }).ToList();
        }

        // ----- kiểm tra dữ liệu -----
        public static bool SDTHopLe(string sdt)
        {
            return sdt != null && Regex.IsMatch(sdt, @"^0\d{9}$");
        }

        public static bool EmailHopLe(string email)
        {
            return email != null && Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // Khách khác có cùng SĐT hoặc email (để cảnh báo trùng)
        public List<string> TimTrung(string sdt, string email, string boQuaMa)
        {
            using (var db = new QLTTEntities())
            {
                string e = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
                return db.KhachHangTiemNangs
                    .Where(k => k.MaKHTN != boQuaMa && (k.SDT == sdt || (e != null && k.Email == e)))
                    .ToList()
                    .Select(k => k.MaKHTN + " - " + k.HoTen + " - " + k.SDT + " (" + k.TrangThai + ")").ToList();
            }
        }

        private static string KiemTraKhach(KhachChiTiet k)
        {
            if (string.IsNullOrWhiteSpace(k.HoTen)) return "Nhập họ tên khách hàng.";
            if (!SDTHopLe(k.SDT)) return "Số điện thoại gồm 10 chữ số và bắt đầu bằng 0.";
            if (!string.IsNullOrWhiteSpace(k.Email) && !EmailHopLe(k.Email)) return "Email không đúng định dạng.";
            if (k.MaKhoa.Count == 0) return "Chọn ít nhất một khóa học khách quan tâm.";
            if (string.IsNullOrEmpty(k.MaNVPhuTrach)) return "Chọn nhân viên phụ trách.";
            if (!CacTrangThai.Contains(k.TrangThai)) return "Trạng thái tư vấn không hợp lệ.";
            if (k.TrangThai == TuChoi && string.IsNullOrWhiteSpace(k.LyDoTuChoi)) return "Khách từ chối: nhập lý do từ chối.";
            return null;
        }

        // ----- 10.2 Ghi nhận khách + 10.3 Theo dõi tư vấn -----
        public string LuuKhach(KhachChiTiet k)
        {
            k.HoTen = k.HoTen?.Trim();
            k.SDT = k.SDT?.Trim();
            string loi = KiemTraKhach(k);
            if (loi != null) throw new InvalidOperationException(loi);

            using (var db = new QLTTEntities())
            using (var gd = db.Database.BeginTransaction())
            {
                KhachHangTiemNang x;
                if (string.IsNullOrEmpty(k.MaKHTN))
                {
                    if (k.TrangThai == DaDangKy)
                        throw new InvalidOperationException("Khách mới chưa thể ở trạng thái Đã đăng ký. Dùng Chuyển học viên.");
                    x = new KhachHangTiemNang
                    {
                        MaKHTN = GiaoDien.MaKeTiep(db.KhachHangTiemNangs.Select(t => t.MaKHTN).ToList(), "KH", 2)
                    };
                    db.KhachHangTiemNangs.Add(x);
                }
                else
                {
                    x = db.KhachHangTiemNangs.Find(k.MaKHTN);
                    if (x.MaHV != null && k.TrangThai != DaDangKy)
                        throw new InvalidOperationException("Khách đã chuyển thành học viên " + x.MaHV + ", không đổi trạng thái được.");
                    if (x.MaHV == null && k.TrangThai == DaDangKy)
                        throw new InvalidOperationException("Muốn chuyển sang Đã đăng ký, dùng nút Chuyển học viên để lập hồ sơ.");
                }

                x.HoTen = k.HoTen;
                x.SDT = k.SDT;
                x.Email = string.IsNullOrWhiteSpace(k.Email) ? null : k.Email.Trim();
                x.MaNVPhuTrach = k.MaNVPhuTrach;
                x.TrangThai = k.TrangThai;
                x.LyDoTuChoi = k.TrangThai == TuChoi ? k.LyDoTuChoi.Trim() : null;

                // đồng bộ danh sách khóa quan tâm: bỏ khóa không còn chọn, thêm khóa mới với ngày hôm nay
                foreach (ChiTietKhoaQuanTam c in x.ChiTietKhoaQuanTams.Where(c => !k.MaKhoa.Contains(c.MaKhoaHoc)).ToList())
                    db.ChiTietKhoaQuanTams.Remove(c);
                foreach (string maKhoa in k.MaKhoa.Where(m => !x.ChiTietKhoaQuanTams.Any(c => c.MaKhoaHoc == m)).ToList())
                    db.ChiTietKhoaQuanTams.Add(new ChiTietKhoaQuanTam { MaKHTN = x.MaKHTN, MaKhoaHoc = maKhoa, NgayQuanTam = DateTime.Today });

                db.SaveChanges();
                gd.Commit();
                return x.MaKHTN;
            }
        }

        // ----- 10.3 Lập hoặc liên kết hồ sơ học viên khi khách đồng ý đăng ký -----
        public HocVien TimHocVienTheoSDT(string sdt)
        {
            using (var db = new QLTTEntities())
                return db.HocViens.FirstOrDefault(h => h.SDT == sdt);
        }

        public string ChuyenThanhHocVien(string maKHTN, HocVienMoi hv, string maHVCoSan)
        {
            if (maNV == null) throw new InvalidOperationException("Chỉ nhân viên mới lập được hồ sơ học viên.");
            using (var db = new QLTTEntities())
            using (var gd = db.Database.BeginTransaction())
            {
                KhachHangTiemNang k = db.KhachHangTiemNangs.Find(maKHTN);
                if (k == null) throw new InvalidOperationException("Không tìm thấy khách hàng " + maKHTN + ".");
                if (k.MaHV != null)
                    throw new InvalidOperationException("Khách đã được liên kết với hồ sơ học viên " + k.MaHV + ".");

                string maHV = maHVCoSan;
                if (maHV == null)
                {
                    string loi = KiemTraHocVien(hv);
                    if (loi != null) throw new InvalidOperationException(loi);
                    maHV = GiaoDien.MaKeTiep(db.HocViens.Select(h => h.MaHV).ToList(), "HV", 6);
                    db.HocViens.Add(new HocVien
                    {
                        MaHV = maHV,
                        HoTen = hv.HoTen.Trim(),
                        NgaySinh = hv.NgaySinh.Date,
                        GioiTinh = hv.GioiTinh,
                        SDT = hv.SDT.Trim(),
                        Email = hv.Email.Trim(),
                        DiaChi = TrongThanhNull(hv.DiaChi),
                        TrinhDoDauVao = TrongThanhNull(hv.TrinhDoDauVao),
                        MucTieuHoc = TrongThanhNull(hv.MucTieuHoc),
                        TenPH = TrongThanhNull(hv.TenPH),
                        SDTPH = TrongThanhNull(hv.SDTPH),
                        QuanHePH = TrongThanhNull(hv.QuanHePH),
                        TrangThaiHoSo = "Mới",
                        NgayLapHoSo = DateTime.Today,
                        MaNVLap = maNV
                    });
                }
                else if (db.KhachHangTiemNangs.Any(x => x.MaHV == maHV))
                    throw new InvalidOperationException("Hồ sơ " + maHV + " đã gắn với một khách hàng tiềm năng khác.");

                k.MaHV = maHV;
                k.TrangThai = DaDangKy;
                k.LyDoTuChoi = null;
                db.SaveChanges();
                gd.Commit();
                return maHV;
            }
        }

        private static string TrongThanhNull(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        public static bool DuoiMuoiTam(DateTime ngaySinh)
        {
            return ngaySinh.Date.AddYears(18) > DateTime.Today;
        }

        // các điều kiện giống ràng buộc CHECK của bảng HocVien
        private static string KiemTraHocVien(HocVienMoi hv)
        {
            if (string.IsNullOrWhiteSpace(hv.HoTen)) return "Nhập họ tên học viên.";
            if (!SDTHopLe(hv.SDT?.Trim())) return "Số điện thoại học viên gồm 10 chữ số, bắt đầu bằng 0.";
            if (!EmailHopLe(hv.Email?.Trim())) return "Hồ sơ học viên bắt buộc có email hợp lệ.";
            if (hv.NgaySinh.Date >= DateTime.Today) return "Ngày sinh phải trước ngày hôm nay.";
            if (DuoiMuoiTam(hv.NgaySinh) && (string.IsNullOrWhiteSpace(hv.TenPH)
                || !SDTHopLe(hv.SDTPH?.Trim()) || string.IsNullOrWhiteSpace(hv.QuanHePH)))
                return "Học viên dưới 18 tuổi: nhập đủ tên, SĐT (10 số) và quan hệ của phụ huynh.";
            return null;
        }

        // ----- 10.4 Gợi ý chọn khóa và lớp -----
        public List<LopGoiY> GoiYLop(List<string> maKhoa, bool chiLopConCho)
        {
            using (var db = new QLTTEntities())
            {
                IQueryable<LopHoc> q = db.LopHocs.Where(l => l.TrangThaiLop == "Đang tuyển sinh"
                                                          && l.KhoaHoc.TrangThaiTuyenSinh == "Đang tuyển sinh");
                if (maKhoa != null && maKhoa.Count > 0) q = q.Where(l => maKhoa.Contains(l.MaKhoaHoc));

                var ketQua = new List<LopGoiY>();
                foreach (LopHoc l in q.OrderBy(l => l.NgayKhaiGiang).ToList())
                {
                    int daGhiDanh = l.GhiDanhs.Count(g => !GhiDanhLoai.Contains(g.TrangThaiGhiDanh));
                    int conCho = l.SiSoDuocDuyet - daGhiDanh;
                    if (chiLopConCho && conCho <= 0) continue;
                    ketQua.Add(new LopGoiY
                    {
                        MaLop = l.MaLop,
                        KhoaHoc = l.KhoaHoc.TenKhoaHoc,
                        KhaiGiang = l.NgayKhaiGiang.ToString("dd/MM/yyyy"),
                        LichHoc = MoTaLich(l.BuoiHocs.ToList()),
                        GiaoVien = l.GiaoVien.HoTen,
                        HocPhi = l.HocPhiApDung.ToString("#,0").Replace(",", ".") + " đ",
                        ConCho = Math.Max(conCho, 0)
                    });
                }
                return ketQua;
            }
        }

        // "T2, T4 · 18:00-20:00" từ các buổi học của lớp
        private static string MoTaLich(List<BuoiHoc> buoi)
        {
            if (buoi.Count == 0) return "Chưa xếp lịch";
            string[] tenThu = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };
            var thu = buoi.Select(b => (int)b.NgayHoc.DayOfWeek).Distinct()
                .OrderBy(t => t == 0 ? 7 : t).Select(t => tenThu[t]);
            BuoiHoc dau = buoi.OrderBy(b => b.NgayHoc).First();
            return string.Join(", ", thu) + " · " + dau.GioBatDau.ToString(@"hh\:mm") + "-" + dau.GioKetThuc.ToString(@"hh\:mm");
        }

        // ----- 10.1 Báo cáo chuyển đổi tuyển sinh (Quản lý) -----
        // Ngày ghi nhận khách = ngày quan tâm sớm nhất trong ChiTietKhoaQuanTam
        public ThongKeTuyenSinh ThongKe(DateTime tuNgay, DateTime denNgay)
        {
            if (!XemDuocThongKe) throw new InvalidOperationException("Chỉ Quản lý được xem thống kê chuyển đổi.");
            if (tuNgay.Date > denNgay.Date) throw new InvalidOperationException("Từ ngày phải trước hoặc bằng Đến ngày.");
            DateTime den = denNgay.Date.AddDays(1);
            using (var db = new QLTTEntities())
            {
                var ds = db.KhachHangTiemNangs
                    .Select(k => new
                    {
                        k.TrangThai,
                        NhanVien = k.NhanVien.HoTen,
                        Khoa = k.ChiTietKhoaQuanTams.Select(c => c.KhoaHoc.TenKhoaHoc),
                        Ngay = k.ChiTietKhoaQuanTams.Min(c => (DateTime?)c.NgayQuanTam)
                    })
                    .Where(k => k.Ngay >= tuNgay.Date && k.Ngay < den)
                    .ToList();
                if (ds.Count == 0) throw new InvalidOperationException("Không có dữ liệu tuyển sinh trong khoảng thời gian đã chọn.");

                Func<int, int, string> tyLe = (dk, tong) => tong == 0 ? "-" : Math.Round(100.0 * dk / tong, 1) + "%";
                var tk = new ThongKeTuyenSinh
                {
                    Tong = ds.Count,
                    Moi = ds.Count(k => k.TrangThai == Moi),
                    DaTuVan = ds.Count(k => k.TrangThai == DaTuVan),
                    DaDangKy = ds.Count(k => k.TrangThai == DaDangKy),
                    TuChoi = ds.Count(k => k.TrangThai == TuChoi)
                };
                tk.TyLe = tyLe(tk.DaDangKy, tk.Tong);
                tk.TheoNhanVien = ds.GroupBy(k => k.NhanVien).Select(g => new DongThongKe
                {
                    Nhom = g.Key,
                    SoKhach = g.Count(),
                    DaDangKy = g.Count(k => k.TrangThai == DaDangKy),
                    TuChoi = g.Count(k => k.TrangThai == TuChoi),
                    TyLe = tyLe(g.Count(k => k.TrangThai == DaDangKy), g.Count())
                }).OrderByDescending(d => d.SoKhach).ToList();
                tk.TheoKhoa = ds.SelectMany(k => k.Khoa.Select(t => new { Khoa = t, k.TrangThai }))
                    .GroupBy(x => x.Khoa).Select(g => new DongThongKe
                    {
                        Nhom = g.Key,
                        SoKhach = g.Count(),
                        DaDangKy = g.Count(x => x.TrangThai == DaDangKy),
                        TuChoi = g.Count(x => x.TrangThai == TuChoi),
                        TyLe = tyLe(g.Count(x => x.TrangThai == DaDangKy), g.Count())
                    }).OrderByDescending(d => d.SoKhach).ToList();
                return tk;
            }
        }
    }
}
