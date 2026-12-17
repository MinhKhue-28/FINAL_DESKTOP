using System;
using System.Collections.Generic;
using System.Linq;
using FINAL_DESKTOP.Modules.TuyenSinh.DTO;

// DAL = tầng truy cập dữ liệu. Chỉ đọc / ghi CSDL bằng Entity Framework (QLTTEntities),
// không kiểm tra luật nghiệp vụ (việc đó do BLL làm trước khi gọi xuống đây).
namespace FINAL_DESKTOP.Modules.TuyenSinh.DAL
{
    // Đặt using ở trong namespace để tên lớp HocVien, GhiDanh... luôn hiểu là bảng trong EF,
    // không bị nhầm với thư mục (namespace) Modules.HocVien, Modules.GhiDanh của các bạn khác.
    using FINAL_DESKTOP.Data.EntityFramework;

    public class TuyenSinhDAL
    {
        // Lấy mã nhân viên gắn với tài khoản đang đăng nhập (null nếu không phải nhân viên)
        public string LayMaNV(string maTaiKhoan)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                NhanVien nv = db.NhanViens.FirstOrDefault(n => n.MaTaiKhoan == maTaiKhoan);
                if (nv == null) return null;
                return nv.MaNV;
            }
        }

        // ===== Danh sách khách hàng tiềm năng (tìm theo từ khóa và lọc theo trạng thái) =====
        public List<DongKhach> LayDanhSachKhach(string tuKhoa, string trangThai)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                // Include: lấy kèm nhân viên và các khóa quan tâm trong cùng một lần truy vấn
                IQueryable<KhachHangTiemNang> truyVan = db.KhachHangTiemNangs
                    .Include("NhanVien").Include("ChiTietKhoaQuanTams.KhoaHoc");

                if (tuKhoa != "")
                    truyVan = truyVan.Where(k => k.HoTen.Contains(tuKhoa) || k.SDT.Contains(tuKhoa) || k.MaKHTN == tuKhoa);
                if (trangThai != "")
                    truyVan = truyVan.Where(k => k.TrangThai == trangThai);

                List<DongKhach> ketQua = new List<DongKhach>();
                foreach (KhachHangTiemNang k in truyVan.ToList())
                {
                    DongKhach dong = new DongKhach();
                    dong.MaKHTN = k.MaKHTN;
                    dong.HoTen = k.HoTen;
                    dong.SDT = k.SDT;
                    dong.Email = k.Email;
                    dong.TrangThai = k.TrangThai;
                    dong.MaHV = k.MaHV;
                    dong.NhanVien = k.NhanVien.HoTen;
                    dong.TenKhoa = new List<string>();

                    List<string> maKhoa = new List<string>();
                    foreach (ChiTietKhoaQuanTam ct in k.ChiTietKhoaQuanTams)
                    {
                        maKhoa.Add(ct.MaKhoaHoc.Trim());
                        dong.TenKhoa.Add(ct.KhoaHoc.TenKhoaHoc);
                        // ngày ghi nhận khách = ngày quan tâm sớm nhất
                        if (dong.NgayGhiNhan == null || ct.NgayQuanTam < dong.NgayGhiNhan)
                            dong.NgayGhiNhan = ct.NgayQuanTam;
                    }
                    dong.KhoaQuanTam = string.Join(", ", maKhoa);
                    ketQua.Add(dong);
                }

                // khách mới ghi nhận đứng trên
                return ketQua.OrderByDescending(d => d.NgayGhiNhan).ThenByDescending(d => d.MaKHTN).ToList();
            }
        }

        // Lấy đầy đủ thông tin một khách để mở form Cập nhật
        public KhachDTO LayKhach(string maKHTN)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                KhachHangTiemNang k = db.KhachHangTiemNangs.Find(maKHTN);
                if (k == null) return null;

                KhachDTO khach = new KhachDTO();
                khach.MaKHTN = k.MaKHTN;
                khach.HoTen = k.HoTen;
                khach.SDT = k.SDT;
                khach.Email = k.Email;
                khach.MaNVPhuTrach = k.MaNVPhuTrach;
                khach.TrangThai = k.TrangThai;
                khach.LyDoTuChoi = k.LyDoTuChoi;
                khach.MaHV = k.MaHV;
                foreach (ChiTietKhoaQuanTam ct in k.ChiTietKhoaQuanTams)
                    khach.MaKhoa.Add(ct.MaKhoaHoc.Trim());   // Trim: cột mã kiểu char có khoảng trắng đệm
                return khach;
            }
        }

        // Nhân viên tư vấn đang làm việc + nhân viên đang đăng nhập (để Quản lý cũng tự phụ trách được)
        public List<MucChon> LayNhanVienTuVan(string maNVHienTai)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<NhanVien> ds = db.NhanViens
                    .Where(n => n.TrangThaiLamViec == "Đang làm việc"
                             && (n.TaiKhoan.MaVaiTro == "TV" || n.MaNV == maNVHienTai))
                    .OrderBy(n => n.MaNV).ToList();

                List<MucChon> ketQua = new List<MucChon>();
                foreach (NhanVien n in ds)
                    ketQua.Add(new MucChon { Ma = n.MaNV, Ten = n.MaNV + " - " + n.HoTen });
                return ketQua;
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

        // Tìm khách KHÁC (bỏ qua maBoQua) có cùng SĐT hoặc cùng email
        public List<string> TimKhachTrung(string sdt, string email, string maBoQua)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<KhachHangTiemNang> ds = db.KhachHangTiemNangs
                    .Where(k => k.MaKHTN != maBoQua && (k.SDT == sdt || (email != "" && k.Email == email)))
                    .ToList();

                List<string> ketQua = new List<string>();
                foreach (KhachHangTiemNang k in ds)
                    ketQua.Add(k.MaKHTN + " - " + k.HoTen + " - " + k.SDT + " (" + k.TrangThai + ")");
                return ketQua;
            }
        }

        // ===== Thêm khách mới, trả về mã vừa tạo =====
        public string ThemKhach(KhachDTO khach)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                KhachHangTiemNang k = new KhachHangTiemNang();
                k.MaKHTN = TaoMaMoi(db.KhachHangTiemNangs.Select(x => x.MaKHTN).ToList(), "KH", 2);
                GanThongTin(k, khach);
                db.KhachHangTiemNangs.Add(k);

                // mỗi khóa quan tâm là một dòng ChiTietKhoaQuanTam, ngày quan tâm = hôm nay
                foreach (string maKhoa in khach.MaKhoa)
                    db.ChiTietKhoaQuanTams.Add(new ChiTietKhoaQuanTam { MaKHTN = k.MaKHTN, MaKhoaHoc = maKhoa, NgayQuanTam = DateTime.Today });

                db.SaveChanges();   // một lần SaveChanges = một giao dịch: lưu hết hoặc không lưu gì
                return k.MaKHTN;
            }
        }

        // ===== Sửa khách (cập nhật thông tin + trạng thái tư vấn) =====
        public void SuaKhach(KhachDTO khach)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                KhachHangTiemNang k = db.KhachHangTiemNangs.Find(khach.MaKHTN);
                GanThongTin(k, khach);

                // Bỏ những khóa không còn được chọn
                List<ChiTietKhoaQuanTam> cu = k.ChiTietKhoaQuanTams.ToList();
                foreach (ChiTietKhoaQuanTam ct in cu)
                {
                    if (!khach.MaKhoa.Contains(ct.MaKhoaHoc.Trim()))
                        db.ChiTietKhoaQuanTams.Remove(ct);
                }
                // Thêm những khóa mới được chọn (khóa đã có thì giữ nguyên ngày quan tâm cũ)
                foreach (string maKhoa in khach.MaKhoa)
                {
                    bool daCo = cu.Any(ct => ct.MaKhoaHoc.Trim() == maKhoa);
                    if (!daCo)
                        db.ChiTietKhoaQuanTams.Add(new ChiTietKhoaQuanTam { MaKHTN = k.MaKHTN, MaKhoaHoc = maKhoa, NgayQuanTam = DateTime.Today });
                }

                db.SaveChanges();
            }
        }

        // Chép các ô trên form vào bản ghi EF (dùng chung cho Thêm và Sửa)
        private void GanThongTin(KhachHangTiemNang k, KhachDTO khach)
        {
            k.HoTen = khach.HoTen;
            k.SDT = khach.SDT;
            k.Email = khach.Email;
            k.MaNVPhuTrach = khach.MaNVPhuTrach;
            k.TrangThai = khach.TrangThai;
            k.LyDoTuChoi = khach.LyDoTuChoi;
        }

        // ===== Chuyển khách thành học viên =====

        // Hồ sơ học viên đã có cùng số điện thoại (null nếu chưa có)
        public MucChon TimHocVienTheoSDT(string sdt)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                HocVien hv = db.HocViens.FirstOrDefault(h => h.SDT == sdt);
                if (hv == null) return null;
                return new MucChon { Ma = hv.MaHV, Ten = hv.HoTen };
            }
        }

        // Hồ sơ học viên này đã gắn với một khách hàng tiềm năng nào chưa
        public bool HoSoDaGanKhach(string maHV)
        {
            using (QLTTEntities db = new QLTTEntities())
                return db.KhachHangTiemNangs.Any(k => k.MaHV == maHV);
        }

        // Tạo hồ sơ học viên mới và đổi khách sang "Đã đăng ký" (cùng một lần SaveChanges)
        public string TaoHocVienTuKhach(string maKHTN, HocVienMoiDTO hv, string maNVLap)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                HocVien moi = new HocVien();
                moi.MaHV = TaoMaMoi(db.HocViens.Select(h => h.MaHV).ToList(), "HV", 6);
                moi.HoTen = hv.HoTen;
                moi.NgaySinh = hv.NgaySinh;
                moi.GioiTinh = hv.GioiTinh;
                moi.SDT = hv.SDT;
                moi.Email = hv.Email;
                moi.DiaChi = hv.DiaChi;
                moi.TrinhDoDauVao = hv.TrinhDoDauVao;
                moi.MucTieuHoc = hv.MucTieuHoc;
                moi.TenPH = hv.TenPH;
                moi.SDTPH = hv.SDTPH;
                moi.QuanHePH = hv.QuanHePH;
                moi.TrangThaiHoSo = "Mới";
                moi.NgayLapHoSo = DateTime.Today;
                moi.MaNVLap = maNVLap;
                db.HocViens.Add(moi);

                KhachHangTiemNang k = db.KhachHangTiemNangs.Find(maKHTN);
                k.MaHV = moi.MaHV;
                k.TrangThai = "Đã đăng ký";
                k.LyDoTuChoi = null;

                db.SaveChanges();
                return moi.MaHV;
            }
        }

        // Gắn khách với hồ sơ học viên đã có sẵn
        public void LienKetHocVien(string maKHTN, string maHV)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                KhachHangTiemNang k = db.KhachHangTiemNangs.Find(maKHTN);
                k.MaHV = maHV;
                k.TrangThai = "Đã đăng ký";
                k.LyDoTuChoi = null;
                db.SaveChanges();
            }
        }

        // ===== Gợi ý lớp: các lớp đang tuyển sinh của những khóa được chọn =====
        // maKhoa rỗng = lấy tất cả khóa
        public List<LopGoiY> LayLopDangTuyenSinh(List<string> maKhoa)
        {
            using (QLTTEntities db = new QLTTEntities())
            {
                List<LopHoc> dsLop = db.LopHocs
                    .Where(l => l.TrangThaiLop == "Đang tuyển sinh" && l.KhoaHoc.TrangThaiTuyenSinh == "Đang tuyển sinh")
                    .OrderBy(l => l.NgayKhaiGiang).ToList();

                List<LopGoiY> ketQua = new List<LopGoiY>();
                foreach (LopHoc l in dsLop)
                {
                    if (maKhoa.Count > 0 && !maKhoa.Contains(l.MaKhoaHoc.Trim())) continue;

                    // Số học viên đang chiếm chỗ: bỏ các ghi danh Chờ duyệt / Từ chối / Đã hủy.
                    // Sức chứa lấy từ KhoaHoc.SiSoToiDa (LopHoc.SiSoDuocDuyet là số học viên đã duyệt, không phải sức chứa).
                    int daGhiDanh = l.GhiDanhs.Count(g => g.TrangThaiGhiDanh != "Chờ duyệt"
                                                       && g.TrangThaiGhiDanh != "Từ chối"
                                                       && g.TrangThaiGhiDanh != "Đã hủy");
                    LopGoiY lop = new LopGoiY();
                    lop.MaLop = l.MaLop;
                    lop.KhoaHoc = l.KhoaHoc.TenKhoaHoc;
                    lop.KhaiGiang = l.NgayKhaiGiang;
                    lop.LichHoc = MoTaLichHoc(l.BuoiHocs.OrderBy(b => b.NgayHoc).ToList());
                    lop.GiaoVien = l.GiaoVien.HoTen;
                    lop.HocPhi = l.HocPhiApDung;
                    lop.ConCho = l.KhoaHoc.SiSoToiDa - daGhiDanh;
                    if (lop.ConCho < 0) lop.ConCho = 0;
                    ketQua.Add(lop);
                }
                return ketQua;
            }
        }

        // Ví dụ kết quả: "T2, T4 (18:00-20:00)"
        private string MoTaLichHoc(List<BuoiHoc> buoi)
        {
            if (buoi.Count == 0) return "Chưa xếp lịch";
            string[] tenThu = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };   // DayOfWeek: 0 = Chủ nhật
            List<string> cacThu = new List<string>();
            foreach (BuoiHoc b in buoi)
            {
                string thu = tenThu[(int)b.NgayHoc.DayOfWeek];
                if (!cacThu.Contains(thu)) cacThu.Add(thu);
            }
            return string.Join(", ", cacThu) + " ("
                + buoi[0].GioBatDau.ToString(@"hh\:mm") + "-" + buoi[0].GioKetThuc.ToString(@"hh\:mm") + ")";
        }

        // Sinh mã kế tiếp theo tiền tố. Ví dụ: KH39 -> KH40, HV000036 -> HV000037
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
