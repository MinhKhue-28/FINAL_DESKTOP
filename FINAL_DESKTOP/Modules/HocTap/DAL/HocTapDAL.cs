using System;
using System.Collections.Generic;
using System.Linq;
using FINAL_DESKTOP.Modules.HocTap.DTO;

// DAL = tầng truy cập dữ liệu. Chỉ đọc / ghi CSDL bằng Entity Framework (QLTTEntities),
// không kiểm tra quyền hay luật nghiệp vụ (BLL làm việc đó trước khi gọi xuống đây).
namespace FINAL_DESKTOP.Modules.HocTap.DAL
{
    // Đặt using ở trong namespace để tên lớp GhiDanh, HocVien... luôn hiểu là bảng trong EF,
    // không bị nhầm với thư mục (namespace) Modules.GhiDanh, Modules.HocVien của các bạn khác.
    using FINAL_DESKTOP.Data.EntityFramework;

    public class HocTapDAL
    {
        // Lấy mã giáo viên gắn với tài khoản (null nếu tài khoản không phải giáo viên)
        public string LayMaGV(string maTaiKhoan)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                GiaoVien gv = db.GiaoViens.FirstOrDefault(g => g.MaTaiKhoan == maTaiKhoan);
                if (gv == null) return null;
                return gv.MaGV;
            }
        }

        // Danh sách lớp. maGV = null: lấy mọi lớp; có maGV: chỉ lớp GV đó phụ trách hoặc có dạy buổi nào đó
        public List<MucChon> LayLop(string maGV)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                IQueryable<LopHoc> truyVan = db.LopHocs;
                if (maGV != null)
                    truyVan = truyVan.Where(l => l.MaGVPhuTrach == maGV || l.BuoiHocs.Any(b => b.MaGV == maGV));

                List<MucChon> ketQua = new List<MucChon>();
                foreach (LopHoc l in truyVan.OrderByDescending(l => l.NgayKhaiGiang).ToList())
                    ketQua.Add(new MucChon { Ma = l.MaLop, Ten = l.MaLop + " - " + l.TenLop + " (" + l.TrangThaiLop + ")" });
                return ketQua;
            }
        }

        // Các buổi học của lớp, theo thứ tự ngày học
        public List<BuoiChon> LayBuoi(string maLop)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<BuoiHoc> ds = db.BuoiHocs.Where(b => b.MaLop == maLop)
                    .OrderBy(b => b.NgayHoc).ThenBy(b => b.GioBatDau).ToList();

                List<BuoiChon> ketQua = new List<BuoiChon>();
                for (int i = 0; i < ds.Count; i++)
                {
                    BuoiHoc b = ds[i];
                    BuoiChon buoi = new BuoiChon();
                    buoi.MaBuoiHoc = b.MaBuoiHoc;
                    buoi.TrangThai = b.TrangThaiBuoiHoc;
                    buoi.HienThi = "Buổi " + (i + 1) + " · " + b.NgayHoc.ToString("dd/MM/yyyy") + " · "
                        + b.GioBatDau.ToString(@"hh\:mm") + "-" + b.GioKetThuc.ToString(@"hh\:mm") + " · " + b.TrangThaiBuoiHoc;
                    ketQua.Add(buoi);
                }
                return ketQua;
            }
        }

        public ThongTinBuoi LayThongTinBuoi(string maBuoi)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                BuoiHoc b = db.BuoiHocs.Find(maBuoi);
                if (b == null) return null;

                ThongTinBuoi tt = new ThongTinBuoi();
                tt.MaBuoiHoc = b.MaBuoiHoc;
                tt.MaLop = b.MaLop;
                tt.NgayHoc = b.NgayHoc;
                tt.TrangThai = b.TrangThaiBuoiHoc;
                tt.MaGVDay = b.MaGV;
                tt.MaGVPhuTrach = b.LopHoc.MaGVPhuTrach;
                tt.MoTa = "Phòng " + b.PhongHoc.TenPhong + " · GV dạy: " + b.GiaoVien.HoTen + " · Trạng thái: " + b.TrangThaiBuoiHoc;
                return tt;
            }
        }

        // Học viên đang học trong lớp: bỏ các ghi danh Chờ duyệt / Từ chối / Đã hủy
        private List<GhiDanh> LayGhiDanhHopLe(QLTTEntities db, string maLop)
        {
            return db.GhiDanhs
                .Where(g => g.MaLop == maLop
                         && g.TrangThaiGhiDanh != "Chờ duyệt"
                         && g.TrangThaiGhiDanh != "Từ chối"
                         && g.TrangThaiGhiDanh != "Đã hủy")
                .OrderBy(g => g.HocVien.HoTen).ToList();
        }

        // ===== Điểm danh =====

        // Danh sách điểm danh của một buổi: mỗi học viên một dòng.
        // Học viên chưa được điểm danh thì mặc định "Có mặt".
        public List<DongDiemDanh> LayDiemDanh(string maBuoi, string maLop)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<DongDiemDanh> ketQua = new List<DongDiemDanh>();
                foreach (GhiDanh g in LayGhiDanhHopLe(db, maLop))
                {
                    DongDiemDanh dong = new DongDiemDanh();
                    dong.MaGhiDanh = g.MaGhiDanh;
                    dong.MaHV = g.MaHV;
                    dong.HoTen = g.HocVien.HoTen;
                    dong.TrangThai = "Có mặt";

                    ChuyenCan cc = db.ChuyenCans.FirstOrDefault(c => c.MaBuoiHoc == maBuoi && c.MaGhiDanh == g.MaGhiDanh);
                    if (cc != null)   // đã điểm danh trước đó thì lấy lại kết quả cũ
                    {
                        dong.TrangThai = cc.TrangThaiDiemDanh;
                        dong.LyDoVang = cc.LyDoVang;
                        dong.GhiChu = cc.GhiChu;
                    }
                    ketQua.Add(dong);
                }
                return ketQua;
            }
        }

        // Thời điểm điểm danh lần đầu của buổi (null = buổi chưa được điểm danh)
        public DateTime? LayThoiDiemDiemDanhDau(string maBuoi)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<ChuyenCan> ds = db.ChuyenCans.Where(c => c.MaBuoiHoc == maBuoi).ToList();
                if (ds.Count == 0) return null;
                return ds.Min(c => c.ThoiDiemDiemDanh);
            }
        }

        // Lưu điểm danh cả buổi, rồi ghi nhận buổi học "Đã diễn ra"
        public void LuuDiemDanh(string maBuoi, List<DongDiemDanh> dsDong)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<string> maDaCo = db.ChuyenCans.Select(c => c.MaDiemDanh).ToList();
                foreach (DongDiemDanh d in dsDong)
                {
                    // đã có bản ghi thì sửa, chưa có thì thêm mới
                    ChuyenCan cc = db.ChuyenCans.FirstOrDefault(c => c.MaBuoiHoc == maBuoi && c.MaGhiDanh == d.MaGhiDanh);
                    if (cc == null)
                    {
                        cc = new ChuyenCan();
                        cc.MaDiemDanh = TaoMaMoi(maDaCo, "DD", 2);
                        maDaCo.Add(cc.MaDiemDanh);   // để mã của học viên sau không bị trùng
                        cc.MaBuoiHoc = maBuoi;
                        cc.MaGhiDanh = d.MaGhiDanh;
                        cc.ThoiDiemDiemDanh = DateTime.Now;
                        db.ChuyenCans.Add(cc);
                    }
                    cc.TrangThaiDiemDanh = d.TrangThai;
                    cc.LyDoVang = d.LyDoVang;
                    cc.GhiChu = d.GhiChu;
                }

                BuoiHoc buoi = db.BuoiHocs.Find(maBuoi);
                buoi.TrangThaiBuoiHoc = "Đã diễn ra";
                if (buoi.ThoiDiemXacNhanDienRa == null) buoi.ThoiDiemXacNhanDienRa = DateTime.Now;

                db.SaveChanges();   // một lần SaveChanges = một giao dịch: lưu hết hoặc không lưu gì
            }
        }

        // ===== Chuyên cần =====

        // Học viên đang học trong lớp (để tổng hợp chuyên cần)
        public List<DongChuyenCan> LayHocVienCuaLop(string maLop)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<DongChuyenCan> ketQua = new List<DongChuyenCan>();
                foreach (GhiDanh g in LayGhiDanhHopLe(db, maLop))
                    ketQua.Add(new DongChuyenCan { MaGhiDanh = g.MaGhiDanh, MaHV = g.MaHV, HoTen = g.HocVien.HoTen });
                return ketQua;
            }
        }

        // Các trạng thái điểm danh của một học viên, xếp theo ngày học (để đếm vắng liên tiếp)
        public List<string> LayLichSuDiemDanh(string maGhiDanh)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                return db.ChuyenCans.Where(c => c.MaGhiDanh == maGhiDanh)
                    .OrderBy(c => c.BuoiHoc.NgayHoc).ThenBy(c => c.BuoiHoc.GioBatDau)
                    .Select(c => c.TrangThaiDiemDanh).ToList();
            }
        }

        // ===== Bảng điểm =====

        public ThongTinLop LayThongTinLop(string maLop)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                LopHoc l = db.LopHocs.Find(maLop);
                if (l == null) return null;

                ThongTinLop tt = new ThongTinLop();
                tt.MaLop = l.MaLop;
                tt.MaKhoaHoc = l.MaKhoaHoc;
                tt.MaGVPhuTrach = l.MaGVPhuTrach;
                tt.TrangThaiBangDiem = l.TrangThaiBangDiem;
                tt.NguongDat = l.KhoaHoc.NguongDiemHoanThanh;
                return tt;
            }
        }

        // Các bài kiểm tra đang áp dụng của khóa học = các cột điểm
        public List<CotDiem> LayCotDiem(string maKhoaHoc)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<BaiKiemTra> ds = db.BaiKiemTras
                    .Where(b => b.MaKhoaHoc == maKhoaHoc && b.TrangThai == "Đang áp dụng")
                    .OrderBy(b => b.MaBaiKiemTra).ToList();

                List<CotDiem> ketQua = new List<CotDiem>();
                foreach (BaiKiemTra b in ds)
                {
                    CotDiem cot = new CotDiem();
                    cot.MaBaiKiemTra = b.MaBaiKiemTra;
                    cot.Ten = b.TenBaiKiemTra + " (" + b.TrongSo.ToString("0.#") + "%)";
                    cot.ThangDiem = b.ThangDiemToiDa;
                    cot.BuocDiem = b.BuocDiem;
                    cot.TrongSo = b.TrongSo;
                    ketQua.Add(cot);
                }
                return ketQua;
            }
        }

        // Mỗi học viên một dòng: điểm từng bài + tổng kết đã lưu
        public List<DongDiem> LayDongDiem(string maLop, List<CotDiem> dsCot)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<DongDiem> ketQua = new List<DongDiem>();
                foreach (GhiDanh g in LayGhiDanhHopLe(db, maLop))
                {
                    DongDiem dong = new DongDiem();
                    dong.MaGhiDanh = g.MaGhiDanh;
                    dong.MaHV = g.MaHV;
                    dong.HoTen = g.HocVien.HoTen;
                    dong.Diem = new decimal?[dsCot.Count];
                    for (int i = 0; i < dsCot.Count; i++)
                    {
                        DiemBaiKiemTra d = db.DiemBaiKiemTras.Find(g.MaGhiDanh, dsCot[i].MaBaiKiemTra);
                        if (d != null) dong.Diem[i] = d.DiemSo;
                    }

                    KetQuaHocTap kq = db.KetQuaHocTaps.FirstOrDefault(k => k.MaGhiDanh == g.MaGhiDanh);
                    if (kq != null)
                    {
                        dong.TongKet = kq.DiemTongKet;
                        dong.XepLoai = kq.XepLoai;
                    }
                    ketQua.Add(dong);
                }
                return ketQua;
            }
        }

        // Lưu cả bảng điểm. BLL đã kiểm tra điểm và tính sẵn TongKet / XepLoai trong từng dòng.
        public void LuuBangDiem(List<DongDiem> dsDong, List<CotDiem> dsCot, string maNguoiNhap)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<string> maKetQuaDaCo = db.KetQuaHocTaps.Select(k => k.MaKetQua).ToList();
                foreach (DongDiem dong in dsDong)
                {
                    // 1) Điểm từng bài kiểm tra
                    for (int i = 0; i < dsCot.Count; i++)
                    {
                        DiemBaiKiemTra d = db.DiemBaiKiemTras.Find(dong.MaGhiDanh, dsCot[i].MaBaiKiemTra);
                        if (dong.Diem[i] == null)
                        {
                            // ô bị xóa trống: xóa điểm đã lưu (nếu có)
                            if (d != null) db.DiemBaiKiemTras.Remove(d);
                            continue;
                        }
                        if (d == null)
                        {
                            d = new DiemBaiKiemTra();
                            d.MaGhiDanh = dong.MaGhiDanh;
                            d.MaBaiKiemTra = dsCot[i].MaBaiKiemTra;
                            db.DiemBaiKiemTras.Add(d);
                        }
                        if (d.DiemSo != dong.Diem[i].Value || d.MaNguoiNhap == null)   // chỉ ghi người nhập khi điểm thay đổi
                        {
                            d.DiemSo = dong.Diem[i].Value;
                            d.MaNguoiNhap = maNguoiNhap;
                            d.NgayNhap = DateTime.Today;
                        }
                    }

                    // 2) Kết quả tổng kết: chỉ lưu khi đã đủ điểm (TongKet khác null)
                    if (dong.TongKet != null)
                    {
                        KetQuaHocTap kq = db.KetQuaHocTaps.FirstOrDefault(k => k.MaGhiDanh == dong.MaGhiDanh);
                        if (kq == null)
                        {
                            kq = new KetQuaHocTap();
                            kq.MaKetQua = TaoMaMoi(maKetQuaDaCo, "KQ", 2);
                            maKetQuaDaCo.Add(kq.MaKetQua);
                            kq.MaGhiDanh = dong.MaGhiDanh;
                            db.KetQuaHocTaps.Add(kq);
                        }
                        kq.DiemTongKet = dong.TongKet.Value;
                        kq.XepLoai = dong.XepLoai;
                        kq.NgayCapNhat = DateTime.Today;
                    }
                }
                db.SaveChanges();
            }
        }

        // Chốt (trangThai = "Đã chốt") hoặc mở khóa (trangThai = "Chưa chốt") bảng điểm
        public void DoiTrangThaiBangDiem(string maLop, string trangThai)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                LopHoc l = db.LopHocs.Find(maLop);
                l.TrangThaiBangDiem = trangThai;
                if (trangThai == "Đã chốt") l.NgayChotDiem = DateTime.Today;
                else l.NgayChotDiem = null;
                db.SaveChanges();
            }
        }

        // ===== Nhận xét + đề xuất khóa học =====

        // null = học viên chưa có kết quả học tập
        public NhanXetDTO LayNhanXet(string maGhiDanh)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                GhiDanh g = db.GhiDanhs.Find(maGhiDanh);
                KetQuaHocTap kq = db.KetQuaHocTaps.FirstOrDefault(k => k.MaGhiDanh == maGhiDanh);
                if (g == null || kq == null) return null;

                NhanXetDTO nx = new NhanXetDTO();
                nx.MaGhiDanh = maGhiDanh;
                nx.HocVien = g.MaHV + " - " + g.HocVien.HoTen + " · Lớp " + g.MaLop;
                nx.KetQua = "Điểm tổng kết: " + kq.DiemTongKet.ToString("0.#") + " · Xếp loại: " + kq.XepLoai;
                nx.MaGVPhuTrach = g.LopHoc.MaGVPhuTrach;
                nx.DiemManh = kq.NhanXetDiemManh;
                nx.DiemYeu = kq.NhanXetDiemYeu;
                nx.MaKhoaHocDeXuat = kq.MaKhoaHocDeXuat;
                return nx;
            }
        }

        public List<MucChon> LayKhoaHoc()
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<MucChon> ketQua = new List<MucChon>();
                foreach (KhoaHoc k in db.KhoaHocs.OrderBy(k => k.MaKhoaHoc).ToList())
                    ketQua.Add(new MucChon { Ma = k.MaKhoaHoc.Trim(), Ten = k.MaKhoaHoc.Trim() + " - " + k.TenKhoaHoc });
                return ketQua;
            }
        }

        // suaNhanXet = false: chỉ lưu khóa đề xuất, giữ nguyên nhận xét (trường hợp nhân viên tư vấn)
        public void LuuNhanXet(string maGhiDanh, string diemManh, string diemYeu, string maKhoaDeXuat, bool suaNhanXet)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                KetQuaHocTap kq = db.KetQuaHocTaps.First(k => k.MaGhiDanh == maGhiDanh);
                if (suaNhanXet)
                {
                    kq.NhanXetDiemManh = diemManh;
                    kq.NhanXetDiemYeu = diemYeu;
                }
                kq.MaKhoaHocDeXuat = maKhoaDeXuat;
                kq.NgayCapNhat = DateTime.Today;
                db.SaveChanges();
            }
        }

        // Sinh mã kế tiếp theo tiền tố. Ví dụ: DD99 -> DD100, KQ13 -> KQ14
        private string TaoMaMoi(List<string> maDaCo, string tienTo, int soChuSo)
        {
            int lonNhat = 0;
            foreach (string ma in maDaCo)
            {
                int so;
                if (ma.StartsWith(tienTo) && int.TryParse(ma.Substring(tienTo.Length), out so) && so > lonNhat)
                    lonNhat = so;
            }
            return tienTo + (lonNhat + 1).ToString().PadLeft(soChuSo, '0');
        }
    }
}
