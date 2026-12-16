using System;
using System.Collections.Generic;
using System.Linq;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Modules.HocTap
{
    // ===== Dữ liệu hiển thị (DTO) =====

    public class LopChon
    {
        public string MaLop { get; set; }
        public string MaKhoaHoc { get; set; }
        public string HienThi { get; set; }
        public override string ToString() { return HienThi; }
    }

    public class BuoiChon
    {
        public string MaBuoiHoc { get; set; }
        public string HienThi { get; set; }
        public override string ToString() { return HienThi; }
    }

    public class DongDiemDanh
    {
        public string MaGhiDanh { get; set; }
        public string MaHV { get; set; }
        public string HoTen { get; set; }
        public string TrangThai { get; set; }
        public string LyDoVang { get; set; }
        public string GhiChu { get; set; }
    }

    public class KetQuaTaiDiemDanh
    {
        public List<DongDiemDanh> Dong = new List<DongDiemDanh>();
        public bool DaDiemDanh;      // buổi đã có dữ liệu điểm danh
        public bool DuocLuu;         // người dùng hiện tại được lưu/sửa
        public string GhiChuQuyen;   // lý do không được sửa (nếu có)
        public string ThongTinBuoi;
    }

    public class DongChuyenCan
    {
        public string MaHV { get; set; }
        public string HoTen { get; set; }
        public int SoBuoi { get; set; }
        public int CoMat { get; set; }
        public int Vang { get; set; }
        public string TyLe { get; set; }
        public int VangLienTiep { get; set; }
        public string CanhBao { get; set; }
    }

    public class CotDiem
    {
        public string MaBaiKiemTra;
        public string Ten;
        public decimal ThangDiem;
        public decimal BuocDiem;
        public decimal TrongSo;
    }

    public class DongDiem
    {
        public string MaGhiDanh;
        public string MaHV;
        public string HoTen;
        public Dictionary<string, decimal?> Diem = new Dictionary<string, decimal?>();
        public decimal? TongKet;
        public string XepLoai;
    }

    public class BangDiem
    {
        public List<CotDiem> Cot = new List<CotDiem>();
        public List<DongDiem> Dong = new List<DongDiem>();
        public bool DaChot;
        public string TrangThai;
        public bool DuocNhapDiem;
        public bool DuocMoKhoa;
        public decimal NguongDat;
    }

    public class ThongTinNhanXet
    {
        public string MaGhiDanh;
        public string HocVien;
        public string KetQua;
        public string DiemManh;
        public string DiemYeu;
        public string MaKhoaHocDeXuat;
        public bool DuocNhanXet;
        public bool DuocDeXuat;
    }

    // ===== Nghiệp vụ Học tập: UC08 Theo dõi chuyên cần + UC09 Quản lý kết quả học tập =====
    public class HocTapService
    {
        public const string CoMat = "Có mặt";
        public const string DiTre = "Đi trễ";
        public const string VangCoPhep = "Vắng có phép";
        public const string VangKhongPhep = "Vắng không phép";
        public static readonly string[] CacTrangThai = { CoMat, DiTre, VangCoPhep, VangKhongPhep };

        // ghi danh ở các trạng thái này không có mặt trong lớp
        private static readonly string[] GhiDanhLoai = { "Chờ duyệt", "Từ chối", "Đã hủy" };

        private readonly string maTaiKhoan;
        private readonly string vaiTro;   // AD, QL, TV, KT, GV
        private readonly string maGV;     // chỉ có khi tài khoản là giáo viên

        public HocTapService(TaiKhoan tk)
        {
            maTaiKhoan = tk.MaTaiKhoan;
            vaiTro = tk.MaVaiTro;
            using (var db = new QLTTEntities())
            {
                GiaoVien gv = db.GiaoViens.FirstOrDefault(g => g.MaTaiKhoan == tk.MaTaiKhoan);
                maGV = gv?.MaGV;
            }
        }

        public bool LaGiaoVien => vaiTro == "GV";
        public bool LaQuanLy => vaiTro == "QL";
        public bool XemDuocDiemDanh => LaGiaoVien || LaQuanLy || vaiTro == "AD";
        public bool XemDuocKetQua => XemDuocDiemDanh || vaiTro == "TV";

        public static bool LaVang(string trangThai)
        {
            return trangThai == VangCoPhep || trangThai == VangKhongPhep;
        }

        private static bool GhiDanhHopLe(GhiDanh g)
        {
            return !GhiDanhLoai.Contains(g.TrangThaiGhiDanh);
        }

        // Giáo viên chỉ thấy lớp mình phụ trách hoặc có dạy buổi nào đó
        public List<LopChon> LayLop()
        {
            using (var db = new QLTTEntities())
            {
                IQueryable<LopHoc> q = db.LopHocs;
                if (LaGiaoVien)
                    q = q.Where(l => l.MaGVPhuTrach == maGV || l.BuoiHocs.Any(b => b.MaGV == maGV));
                return q.OrderByDescending(l => l.NgayKhaiGiang).ToList()
                    .Select(l => new LopChon
                    {
                        MaLop = l.MaLop,
                        MaKhoaHoc = l.MaKhoaHoc,
                        HienThi = l.MaLop + " - " + l.TenLop + " (" + l.TrangThaiLop + ")"
                    }).ToList();
            }
        }

        public List<BuoiChon> LayBuoi(string maLop)
        {
            using (var db = new QLTTEntities())
            {
                var buoi = db.BuoiHocs.Where(b => b.MaLop == maLop)
                    .OrderBy(b => b.NgayHoc).ThenBy(b => b.GioBatDau).ToList();
                return buoi.Select((b, i) => new BuoiChon
                {
                    MaBuoiHoc = b.MaBuoiHoc,
                    HienThi = string.Format("Buổi {0} · {1:dd/MM/yyyy} · {2:hh\\:mm}-{3:hh\\:mm} · {4}",
                        i + 1, b.NgayHoc, b.GioBatDau, b.GioKetThuc, b.TrangThaiBuoiHoc)
                }).ToList();
            }
        }

        // ----- 8.3 Điểm danh buổi học / 8.2 Sửa điểm danh -----
        public KetQuaTaiDiemDanh LayDiemDanh(string maBuoi)
        {
            var kq = new KetQuaTaiDiemDanh();
            using (var db = new QLTTEntities())
            {
                BuoiHoc buoi = db.BuoiHocs.Find(maBuoi);
                if (buoi == null) throw new InvalidOperationException("Không tìm thấy buổi học.");

                kq.ThongTinBuoi = string.Format("Phòng {0} · GV dạy: {1} · Trạng thái: {2}",
                    buoi.PhongHoc.TenPhong, buoi.GiaoVien.HoTen, buoi.TrangThaiBuoiHoc);

                var daCo = db.ChuyenCans.Where(c => c.MaBuoiHoc == maBuoi).ToList();
                kq.DaDiemDanh = daCo.Count > 0;

                var dsGhiDanh = db.GhiDanhs.Where(g => g.MaLop == buoi.MaLop).ToList()
                    .Where(GhiDanhHopLe).OrderBy(g => g.HocVien.HoTen).ToList();
                foreach (GhiDanh g in dsGhiDanh)
                {
                    ChuyenCan c = daCo.FirstOrDefault(x => x.MaGhiDanh == g.MaGhiDanh);
                    kq.Dong.Add(new DongDiemDanh
                    {
                        MaGhiDanh = g.MaGhiDanh,
                        MaHV = g.MaHV,
                        HoTen = g.HocVien.HoTen,
                        TrangThai = c?.TrangThaiDiemDanh ?? CoMat,   // mặc định Có mặt
                        LyDoVang = c?.LyDoVang,
                        GhiChu = c?.GhiChu
                    });
                }

                // kiểm tra quyền lưu
                if (buoi.TrangThaiBuoiHoc == "Đã hủy")
                    kq.GhiChuQuyen = "Buổi học đã bị hủy, không điểm danh được.";
                else if (kq.Dong.Count == 0)
                    kq.GhiChuQuyen = "Lớp chưa có học viên ghi danh hợp lệ.";
                else if (buoi.NgayHoc.Date > DateTime.Today)
                    kq.GhiChuQuyen = "Buổi học chưa diễn ra.";
                else if (LaQuanLy)
                    kq.DuocLuu = true;
                else if (LaGiaoVien)
                {
                    bool dayLop = buoi.MaGV == maGV || buoi.LopHoc.MaGVPhuTrach == maGV;
                    if (!dayLop)
                        kq.GhiChuQuyen = "Bạn không dạy buổi học này.";
                    else if (kq.DaDiemDanh && daCo.Min(c => c.ThoiDiemDiemDanh).AddHours(24) < DateTime.Now)
                        kq.GhiChuQuyen = "Đã quá 24 giờ kể từ lúc điểm danh. Liên hệ Quản lý để sửa.";
                    else
                        kq.DuocLuu = true;
                }
                else
                    kq.GhiChuQuyen = "Tài khoản của bạn chỉ được xem.";
            }
            return kq;
        }

        public void LuuDiemDanh(string maBuoi, List<DongDiemDanh> dong)
        {
            KetQuaTaiDiemDanh kiemTra = LayDiemDanh(maBuoi);
            if (!kiemTra.DuocLuu) throw new InvalidOperationException(kiemTra.GhiChuQuyen);

            foreach (DongDiemDanh d in dong)
            {
                if (!CacTrangThai.Contains(d.TrangThai))
                    throw new InvalidOperationException("Trạng thái điểm danh của " + d.HoTen + " không hợp lệ.");
                if (d.TrangThai == CoMat) d.LyDoVang = null;   // có mặt thì không cần lý do
            }

            using (var db = new QLTTEntities())
            using (var gd = db.Database.BeginTransaction())
            {
                List<string> maDaCo = db.ChuyenCans.Select(c => c.MaDiemDanh).ToList();
                foreach (DongDiemDanh d in dong)
                {
                    ChuyenCan c = db.ChuyenCans.FirstOrDefault(x => x.MaBuoiHoc == maBuoi && x.MaGhiDanh == d.MaGhiDanh);
                    if (c == null)
                    {
                        c = new ChuyenCan
                        {
                            MaDiemDanh = GiaoDien.MaKeTiep(maDaCo, "DD", 2),
                            MaBuoiHoc = maBuoi,
                            MaGhiDanh = d.MaGhiDanh,
                            ThoiDiemDiemDanh = DateTime.Now
                        };
                        maDaCo.Add(c.MaDiemDanh);
                        db.ChuyenCans.Add(c);
                    }
                    c.TrangThaiDiemDanh = d.TrangThai;
                    c.LyDoVang = string.IsNullOrWhiteSpace(d.LyDoVang) ? null : d.LyDoVang.Trim();
                    c.GhiChu = string.IsNullOrWhiteSpace(d.GhiChu) ? null : d.GhiChu.Trim();
                }

                // điểm danh xong thì buổi học được ghi nhận đã diễn ra
                BuoiHoc buoi = db.BuoiHocs.Find(maBuoi);
                buoi.TrangThaiBuoiHoc = "Đã diễn ra";
                if (buoi.ThoiDiemXacNhanDienRa == null) buoi.ThoiDiemXacNhanDienRa = DateTime.Now;

                db.SaveChanges();
                gd.Commit();
            }
        }

        // ----- 8.1 Cảnh báo chuyên cần -----
        public List<DongChuyenCan> TongHopChuyenCan(string maLop)
        {
            using (var db = new QLTTEntities())
            {
                var dsGhiDanh = db.GhiDanhs.Where(g => g.MaLop == maLop).ToList().Where(GhiDanhHopLe).ToList();
                var ketQua = new List<DongChuyenCan>();
                foreach (GhiDanh g in dsGhiDanh.OrderBy(x => x.HocVien.HoTen))
                {
                    // các lần điểm danh theo thứ tự ngày học
                    var ds = g.ChuyenCans.OrderBy(c => c.BuoiHoc.NgayHoc).ThenBy(c => c.BuoiHoc.GioBatDau)
                        .Select(c => c.TrangThaiDiemDanh).ToList();
                    int vang = ds.Count(LaVang);
                    int lienTiep = 0, dem = 0;
                    foreach (string t in ds)
                    {
                        dem = LaVang(t) ? dem + 1 : 0;
                        lienTiep = Math.Max(lienTiep, dem);
                    }

                    var dong = new DongChuyenCan
                    {
                        MaHV = g.MaHV,
                        HoTen = g.HocVien.HoTen,
                        SoBuoi = ds.Count,
                        CoMat = ds.Count - vang,
                        Vang = vang,
                        VangLienTiep = lienTiep,
                        TyLe = ds.Count == 0 ? "-" : Math.Round(100.0 * (ds.Count - vang) / ds.Count, 1) + "%"
                    };
                    var canhBao = new List<string>();
                    if (ds.Count > 0 && 100.0 * (ds.Count - vang) / ds.Count < 80)
                        canhBao.Add("Dưới 80%: không đủ điều kiện dự thi cuối khóa");
                    if (lienTiep >= 3)
                        canhBao.Add("Vắng " + lienTiep + " buổi liên tiếp");
                    dong.CanhBao = string.Join("; ", canhBao);
                    ketQua.Add(dong);
                }
                return ketQua;
            }
        }

        // ----- 9.3 Cập nhật điểm -----
        public BangDiem LayBangDiem(string maLop)
        {
            using (var db = new QLTTEntities())
            {
                LopHoc lop = db.LopHocs.Find(maLop);
                var bang = new BangDiem
                {
                    TrangThai = lop.TrangThaiBangDiem,
                    DaChot = lop.TrangThaiBangDiem == "Đã chốt",
                    NguongDat = lop.KhoaHoc.NguongDiemHoanThanh
                };
                bang.Cot = db.BaiKiemTras
                    .Where(b => b.MaKhoaHoc == lop.MaKhoaHoc && b.TrangThai == "Đang áp dụng")
                    .OrderBy(b => b.MaBaiKiemTra).ToList()
                    .Select(b => new CotDiem
                    {
                        MaBaiKiemTra = b.MaBaiKiemTra,
                        Ten = b.TenBaiKiemTra + " (" + b.TrongSo.ToString("0.#") + "%)",
                        ThangDiem = b.ThangDiemToiDa,
                        BuocDiem = b.BuocDiem,
                        TrongSo = b.TrongSo
                    }).ToList();

                var dsGhiDanh = db.GhiDanhs.Where(g => g.MaLop == maLop).ToList().Where(GhiDanhHopLe);
                foreach (GhiDanh g in dsGhiDanh.OrderBy(x => x.HocVien.HoTen))
                {
                    var dong = new DongDiem { MaGhiDanh = g.MaGhiDanh, MaHV = g.MaHV, HoTen = g.HocVien.HoTen };
                    foreach (CotDiem cot in bang.Cot)
                    {
                        DiemBaiKiemTra d = g.DiemBaiKiemTras.FirstOrDefault(x => x.MaBaiKiemTra == cot.MaBaiKiemTra);
                        dong.Diem[cot.MaBaiKiemTra] = d?.DiemSo;
                    }
                    KetQuaHocTap kq = g.KetQuaHocTaps.FirstOrDefault();
                    dong.TongKet = kq?.DiemTongKet;
                    dong.XepLoai = kq?.XepLoai;
                    bang.Dong.Add(dong);
                }

                bool laGVLop = LaGiaoVien && lop.MaGVPhuTrach == maGV;
                bang.DuocNhapDiem = laGVLop && !bang.DaChot;
                bang.DuocMoKhoa = LaQuanLy && bang.DaChot;
                return bang;
            }
        }

        // Kiểm tra một ô điểm: trả về thông báo lỗi, hoặc null nếu hợp lệ
        public static string KiemTraDiem(CotDiem cot, decimal diem)
        {
            if (diem < 0 || diem > cot.ThangDiem)
                return "Điểm phải từ 0 đến " + cot.ThangDiem.ToString("0.#");
            if (cot.BuocDiem > 0 && diem % cot.BuocDiem != 0)
                return "Điểm phải theo bước " + cot.BuocDiem.ToString("0.#");
            return null;
        }

        // Điểm tổng kết = tổng (điểm x trọng số), làm tròn 1 chữ số; null khi còn thiếu điểm
        public static decimal? TinhTongKet(List<CotDiem> cot, Dictionary<string, decimal?> diem)
        {
            if (cot.Count == 0 || cot.Any(c => diem[c.MaBaiKiemTra] == null)) return null;
            decimal tong = cot.Sum(c => diem[c.MaBaiKiemTra].Value * c.TrongSo / 100m);
            return Math.Round(tong, 1, MidpointRounding.AwayFromZero);
        }

        public void LuuDiem(string maLop, List<DongDiem> dong)
        {
            BangDiem bang = LayBangDiem(maLop);
            if (!bang.DuocNhapDiem)
                throw new InvalidOperationException(bang.DaChot
                    ? "Bảng điểm đã chốt. Liên hệ Quản lý để mở khóa."
                    : "Chỉ giáo viên phụ trách lớp được nhập điểm.");

            foreach (DongDiem d in dong)
                foreach (CotDiem cot in bang.Cot)
                {
                    decimal? diem = d.Diem[cot.MaBaiKiemTra];
                    string loi = diem == null ? null : KiemTraDiem(cot, diem.Value);
                    if (loi != null) throw new InvalidOperationException(d.HoTen + " - " + cot.Ten + ": " + loi);
                }

            using (var db = new QLTTEntities())
            using (var gd = db.Database.BeginTransaction())
            {
                List<string> maKQ = db.KetQuaHocTaps.Select(k => k.MaKetQua).ToList();
                foreach (DongDiem d in dong)
                {
                    foreach (CotDiem cot in bang.Cot)
                    {
                        decimal? diem = d.Diem[cot.MaBaiKiemTra];
                        DiemBaiKiemTra cu = db.DiemBaiKiemTras.Find(d.MaGhiDanh, cot.MaBaiKiemTra);
                        if (diem == null)
                        {
                            if (cu != null) db.DiemBaiKiemTras.Remove(cu);   // xóa ô điểm đã nhập
                            continue;
                        }
                        if (cu == null)
                        {
                            cu = new DiemBaiKiemTra { MaGhiDanh = d.MaGhiDanh, MaBaiKiemTra = cot.MaBaiKiemTra };
                            db.DiemBaiKiemTras.Add(cu);
                        }
                        if (cu.DiemSo != diem.Value || cu.MaNguoiNhap == null)
                        {
                            cu.DiemSo = diem.Value;
                            cu.MaNguoiNhap = maTaiKhoan;
                            cu.NgayNhap = DateTime.Today;
                        }
                    }

                    // đủ điểm thì cập nhật kết quả tổng kết và xếp loại
                    decimal? tongKet = TinhTongKet(bang.Cot, d.Diem);
                    KetQuaHocTap kq = db.KetQuaHocTaps.FirstOrDefault(k => k.MaGhiDanh == d.MaGhiDanh);
                    if (tongKet != null)
                    {
                        if (kq == null)
                        {
                            kq = new KetQuaHocTap { MaKetQua = GiaoDien.MaKeTiep(maKQ, "KQ", 2), MaGhiDanh = d.MaGhiDanh };
                            maKQ.Add(kq.MaKetQua);
                            db.KetQuaHocTaps.Add(kq);
                        }
                        kq.DiemTongKet = tongKet.Value;
                        kq.XepLoai = tongKet.Value >= bang.NguongDat ? "Đạt" : "Chưa đạt";
                        kq.NgayCapNhat = DateTime.Today;
                    }
                }
                db.SaveChanges();
                gd.Commit();
            }
        }

        // ----- 9.4 Chốt bảng điểm -----
        public void ChotBangDiem(string maLop)
        {
            BangDiem bang = LayBangDiem(maLop);
            if (!bang.DuocNhapDiem)
                throw new InvalidOperationException(bang.DaChot ? "Bảng điểm đã được chốt." : "Chỉ giáo viên phụ trách lớp được chốt bảng điểm.");
            if (bang.Dong.Count == 0)
                throw new InvalidOperationException("Lớp chưa có học viên.");

            var thieu = new List<string>();
            foreach (DongDiem d in bang.Dong)
                foreach (CotDiem cot in bang.Cot)
                    if (d.Diem[cot.MaBaiKiemTra] == null) thieu.Add(d.HoTen + " - " + cot.Ten);
            if (thieu.Count > 0)
                throw new InvalidOperationException("Chưa thể chốt. Còn thiếu điểm:\n" + string.Join("\n", thieu.Take(10))
                    + (thieu.Count > 10 ? "\n..." : ""));

            using (var db = new QLTTEntities())
            {
                LopHoc lop = db.LopHocs.Find(maLop);
                lop.TrangThaiBangDiem = "Đã chốt";
                lop.NgayChotDiem = DateTime.Today;
                db.SaveChanges();
            }
        }

        // ----- 9.1 Mở khóa bảng điểm (Quản lý) -----
        public void MoKhoaBangDiem(string maLop)
        {
            if (!LaQuanLy) throw new InvalidOperationException("Chỉ Quản lý được mở khóa bảng điểm.");
            using (var db = new QLTTEntities())
            {
                LopHoc lop = db.LopHocs.Find(maLop);
                if (lop.TrangThaiBangDiem != "Đã chốt")
                    throw new InvalidOperationException("Bảng điểm chưa được chốt.");
                lop.TrangThaiBangDiem = "Chưa chốt";
                lop.NgayChotDiem = null;
                db.SaveChanges();
            }
        }

        // ----- 9.5 Nhận xét học viên + 9.2 Đề xuất khóa học -----
        public ThongTinNhanXet LayNhanXet(string maGhiDanh)
        {
            using (var db = new QLTTEntities())
            {
                GhiDanh g = db.GhiDanhs.Find(maGhiDanh);
                KetQuaHocTap kq = g.KetQuaHocTaps.FirstOrDefault();
                if (kq == null)
                    throw new InvalidOperationException("Học viên chưa có kết quả học tập (cần nhập đủ điểm trước).");
                bool laGVLop = LaGiaoVien && g.LopHoc.MaGVPhuTrach == maGV;
                return new ThongTinNhanXet
                {
                    MaGhiDanh = maGhiDanh,
                    HocVien = g.MaHV + " - " + g.HocVien.HoTen + " · Lớp " + g.MaLop,
                    KetQua = "Điểm tổng kết: " + kq.DiemTongKet.ToString("0.#") + " · Xếp loại: " + kq.XepLoai,
                    DiemManh = kq.NhanXetDiemManh,
                    DiemYeu = kq.NhanXetDiemYeu,
                    MaKhoaHocDeXuat = kq.MaKhoaHocDeXuat,
                    DuocNhanXet = laGVLop,
                    DuocDeXuat = laGVLop || vaiTro == "TV"
                };
            }
        }

        public List<KhoaHoc> LayKhoaHoc()
        {
            using (var db = new QLTTEntities())
                return db.KhoaHocs.OrderBy(k => k.MaKhoaHoc).ToList();
        }

        public void LuuNhanXet(string maGhiDanh, string diemManh, string diemYeu, string maKhoaDeXuat)
        {
            ThongTinNhanXet tt = LayNhanXet(maGhiDanh);
            if (!tt.DuocNhanXet && !tt.DuocDeXuat)
                throw new InvalidOperationException("Bạn không có quyền nhận xét học viên này.");
            using (var db = new QLTTEntities())
            {
                KetQuaHocTap kq = db.KetQuaHocTaps.First(k => k.MaGhiDanh == maGhiDanh);
                if (tt.DuocNhanXet)
                {
                    kq.NhanXetDiemManh = string.IsNullOrWhiteSpace(diemManh) ? null : diemManh.Trim();
                    kq.NhanXetDiemYeu = string.IsNullOrWhiteSpace(diemYeu) ? null : diemYeu.Trim();
                }
                kq.MaKhoaHocDeXuat = string.IsNullOrEmpty(maKhoaDeXuat) ? null : maKhoaDeXuat;
                kq.NgayCapNhat = DateTime.Today;
                db.SaveChanges();
            }
        }
    }
}
