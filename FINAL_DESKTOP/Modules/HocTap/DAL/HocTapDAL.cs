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
                GiaoVien gv = (from g in db.GiaoViens
                               where g.MaTaiKhoan == maTaiKhoan
                               select g).FirstOrDefault();
                if (gv == null) return null;
                return gv.MaGV;
            }
        }

        // Danh sách lớp. maGV = null: lấy mọi lớp; có maGV: chỉ lớp GV đó phụ trách hoặc có dạy buổi nào đó
        public List<MucChon> LayLop(string maGV)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<LopHoc> ds;
                if (maGV == null)
                {
                    ds = (from l in db.LopHocs
                          orderby l.NgayKhaiGiang descending
                          select l).ToList();
                }
                else
                {
                    // lớp GV phụ trách, hoặc lớp có buổi GV đó dạy thay
                    ds = (from l in db.LopHocs
                          where l.MaGVPhuTrach == maGV
                             || (from b in l.BuoiHocs where b.MaGV == maGV select b).Count() > 0
                          orderby l.NgayKhaiGiang descending
                          select l).ToList();
                }

                List<MucChon> ketQua = new List<MucChon>();
                foreach (LopHoc l in ds)
                {
                    MucChon lop = new MucChon();
                    lop.Ma = l.MaLop;
                    lop.Ten = l.MaLop + " - " + l.TenLop + " (" + l.TrangThaiLop + ")";
                    ketQua.Add(lop);
                }
                return ketQua;
            }
        }

        // Các buổi học của lớp, theo thứ tự ngày học
        public List<BuoiChon> LayBuoi(string maLop)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<BuoiHoc> ds = (from b in db.BuoiHocs
                                    where b.MaLop == maLop
                                    orderby b.NgayHoc, b.GioBatDau
                                    select b).ToList();

                List<BuoiChon> ketQua = new List<BuoiChon>();
                for (int i = 0; i < ds.Count; i++)
                {
                    BuoiHoc b = ds[i];
                    BuoiChon buoi = new BuoiChon();
                    buoi.MaBuoiHoc = b.MaBuoiHoc;
                    buoi.TrangThai = b.TrangThaiBuoiHoc;
                    buoi.HienThi = "Buổi " + (i + 1) + " - " + b.NgayHoc.ToString("dd/MM/yyyy") + " ("
                        + b.GioBatDau.ToString(@"hh\:mm") + "-" + b.GioKetThuc.ToString(@"hh\:mm") + ") - " + b.TrangThaiBuoiHoc;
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
                tt.Phong = b.PhongHoc.TenPhong;
                tt.GiaoVien = b.GiaoVien.HoTen;
                return tt;
            }
        }

        // Học viên đang học trong lớp: bỏ các ghi danh Chờ duyệt / Từ chối / Đã hủy
        private List<GhiDanh> LayGhiDanhHopLe(QLTTEntities db, string maLop)
        {
            return (from g in db.GhiDanhs
                    where g.MaLop == maLop
                       && g.TrangThaiGhiDanh != "Chờ duyệt"
                       && g.TrangThaiGhiDanh != "Từ chối"
                       && g.TrangThaiGhiDanh != "Đã hủy"
                    orderby g.HocVien.HoTen
                    select g).ToList();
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

                    ChuyenCan cc = (from c in db.ChuyenCans
                                    where c.MaBuoiHoc == maBuoi && c.MaGhiDanh == g.MaGhiDanh
                                    select c).FirstOrDefault();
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
                List<DateTime> ds = (from c in db.ChuyenCans
                                     where c.MaBuoiHoc == maBuoi
                                     orderby c.ThoiDiemDiemDanh
                                     select c.ThoiDiemDiemDanh).ToList();
                if (ds.Count == 0) return null;
                return ds[0];   // đã xếp tăng dần nên phần tử đầu là lần sớm nhất
            }
        }

        // Lưu điểm danh cả buổi, rồi ghi nhận buổi học "Đã diễn ra"
        public void LuuDiemDanh(string maBuoi, List<DongDiemDanh> dsDong)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<string> maDaCo = (from c in db.ChuyenCans select c.MaDiemDanh).ToList();
                foreach (DongDiemDanh d in dsDong)
                {
                    // đã có bản ghi thì sửa, chưa có thì thêm mới
                    ChuyenCan cc = (from c in db.ChuyenCans
                                    where c.MaBuoiHoc == maBuoi && c.MaGhiDanh == d.MaGhiDanh
                                    select c).FirstOrDefault();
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
                {
                    DongChuyenCan dong = new DongChuyenCan();
                    dong.MaGhiDanh = g.MaGhiDanh;
                    dong.MaHV = g.MaHV;
                    dong.HoTen = g.HocVien.HoTen;
                    ketQua.Add(dong);
                }
                return ketQua;
            }
        }

        // Các trạng thái điểm danh của một học viên, xếp theo ngày học (để đếm vắng liên tiếp)
        public List<string> LayLichSuDiemDanh(string maGhiDanh)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                return (from c in db.ChuyenCans
                        where c.MaGhiDanh == maGhiDanh
                        orderby c.BuoiHoc.NgayHoc, c.BuoiHoc.GioBatDau
                        select c.TrangThaiDiemDanh).ToList();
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
                List<BaiKiemTra> ds = (from b in db.BaiKiemTras
                                       where b.MaKhoaHoc == maKhoaHoc && b.TrangThai == "Đang áp dụng"
                                       orderby b.MaBaiKiemTra
                                       select b).ToList();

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

        // Mỗi học viên một dòng: điểm từng bài (tổng kết do BLL tính)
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
                List<string> maKetQuaDaCo = (from k in db.KetQuaHocTaps select k.MaKetQua).ToList();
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
                        KetQuaHocTap kq = LayKetQua(db, dong.MaGhiDanh);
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
                KetQuaHocTap kq = LayKetQua(db, maGhiDanh);
                if (g == null || kq == null) return null;

                NhanXetDTO nx = new NhanXetDTO();
                nx.MaGhiDanh = maGhiDanh;
                nx.HocVien = g.MaHV + " - " + g.HocVien.HoTen + " (lớp " + g.MaLop + ")";
                nx.KetQua = kq.DiemTongKet.ToString("0.#") + " - " + kq.XepLoai;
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
                List<KhoaHoc> ds = (from k in db.KhoaHocs orderby k.MaKhoaHoc select k).ToList();
                foreach (KhoaHoc k in ds)
                {
                    MucChon khoa = new MucChon();
                    khoa.Ma = k.MaKhoaHoc.Trim();
                    khoa.Ten = k.MaKhoaHoc.Trim() + " - " + k.TenKhoaHoc;
                    ketQua.Add(khoa);
                }
                return ketQua;
            }
        }

        // suaNhanXet = false: chỉ lưu khóa đề xuất, giữ nguyên nhận xét (trường hợp nhân viên tư vấn)
        public void LuuNhanXet(string maGhiDanh, string diemManh, string diemYeu, string maKhoaDeXuat, bool suaNhanXet)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                KetQuaHocTap kq = LayKetQua(db, maGhiDanh);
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

        // Kết quả học tập của một ghi danh (null = chưa có)
        private KetQuaHocTap LayKetQua(QLTTEntities db, string maGhiDanh)
        {
            return (from k in db.KetQuaHocTaps
                    where k.MaGhiDanh == maGhiDanh
                    select k).FirstOrDefault();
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
