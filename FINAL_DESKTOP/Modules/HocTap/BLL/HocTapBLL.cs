using System;
using System.Collections.Generic;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.HocTap.DAL;
using FINAL_DESKTOP.Modules.HocTap.DTO;

// BLL = tầng nghiệp vụ. Kiểm tra quyền, kiểm tra dữ liệu và tính toán theo UC08, UC09,
// hợp lệ thì mới gọi DAL để đọc / ghi CSDL. Vi phạm luật thì ném ArgumentException kèm câu thông báo,
// GUI bắt lỗi và hiện câu đó cho người dùng.
namespace FINAL_DESKTOP.Modules.HocTap.BLL
{
    public class HocTapBLL
    {
        // 4 trạng thái điểm danh (đúng ràng buộc CHECK của bảng ChuyenCan)
        public const string CoMat = "Có mặt";
        public const string DiTre = "Đi trễ";
        public const string VangCoPhep = "Vắng có phép";
        public const string VangKhongPhep = "Vắng không phép";

        HocTapDAL dal = new HocTapDAL();
        string maTaiKhoan;
        string vaiTro;   // AD, QL, TV, KT, GV
        string maGV;     // chỉ có khi tài khoản là giáo viên

        public HocTapBLL(TaiKhoan taiKhoan)
        {
            maTaiKhoan = taiKhoan.MaTaiKhoan;
            vaiTro = taiKhoan.MaVaiTro;
            maGV = dal.LayMaGV(taiKhoan.MaTaiKhoan);
        }

        // ===== Phân quyền =====
        public bool LaGiaoVien()
        {
            return vaiTro == "GV";
        }

        public bool LaQuanLy()
        {
            return vaiTro == "QL";
        }

        // Tab Điểm danh + Chuyên cần: Giáo viên, Quản lý, Admin
        public bool XemDuocDiemDanh()
        {
            return vaiTro == "GV" || vaiTro == "QL" || vaiTro == "AD";
        }

        // Tab Kết quả học tập: thêm Nhân viên tư vấn (để đề xuất khóa học tiếp theo)
        public bool XemDuocKetQua()
        {
            return XemDuocDiemDanh() || vaiTro == "TV";
        }

        // Giáo viên chỉ thấy lớp của mình, các vai trò khác thấy mọi lớp
        public List<MucChon> LayLop()
        {
            if (LaGiaoVien()) return dal.LayLop(maGV);
            return dal.LayLop(null);
        }

        public List<BuoiChon> LayBuoi(string maLop)
        {
            return dal.LayBuoi(maLop);
        }

        // Vắng có phép và vắng không phép đều tính là vắng; đi trễ vẫn tính là có mặt
        public bool LaVang(string trangThai)
        {
            return trangThai == VangCoPhep || trangThai == VangKhongPhep;
        }

        // ================= UC08 - 8.3 Điểm danh buổi học / 8.2 Sửa điểm danh =================

        public ThongTinBuoi LayThongTinBuoi(string maBuoi)
        {
            ThongTinBuoi buoi = dal.LayThongTinBuoi(maBuoi);
            if (buoi == null) throw new ArgumentException("Không tìm thấy buổi học.");
            return buoi;
        }

        public List<DongDiemDanh> LayDiemDanh(ThongTinBuoi buoi)
        {
            return dal.LayDiemDanh(buoi.MaBuoiHoc, buoi.MaLop);
        }

        public bool DaDiemDanh(string maBuoi)
        {
            return dal.LayThoiDiemDiemDanhDau(maBuoi) != null;
        }

        // Trả về lý do KHÔNG được lưu điểm danh; trả về "" nghĩa là được lưu.
        public string LyDoKhongDuocDiemDanh(ThongTinBuoi buoi, int soHocVien)
        {
            if (buoi.TrangThai == "Đã hủy") return "Buổi học đã hủy.";
            if (soHocVien == 0) return "Lớp chưa có học viên.";
            if (buoi.NgayHoc.Date > DateTime.Today) return "Buổi học chưa diễn ra.";
            if (LaQuanLy()) return "";   // Quản lý được sửa bất cứ lúc nào

            if (LaGiaoVien())
            {
                // giáo viên phải là người dạy buổi này hoặc phụ trách lớp
                if (buoi.MaGVDay != maGV && buoi.MaGVPhuTrach != maGV)
                    return "Bạn không phụ trách buổi học này.";
                // giáo viên chỉ được sửa trong 24 giờ kể từ lần điểm danh đầu tiên
                DateTime? lanDau = dal.LayThoiDiemDiemDanhDau(buoi.MaBuoiHoc);
                if (lanDau != null && lanDau.Value.AddHours(24) < DateTime.Now)
                    return "Đã quá 24 giờ, chỉ Quản lý được sửa điểm danh.";
                return "";
            }
            return "Bạn chỉ được xem điểm danh.";
        }

        public void LuuDiemDanh(string maBuoi, List<DongDiemDanh> dsDong)
        {
            // B1. Kiểm tra lại quyền (không tin vào việc GUI đã khóa nút)
            ThongTinBuoi buoi = LayThongTinBuoi(maBuoi);
            string lyDo = LyDoKhongDuocDiemDanh(buoi, dsDong.Count);
            if (lyDo != "") throw new ArgumentException(lyDo);

            // B2. Kiểm tra và chuẩn hóa từng dòng
            foreach (DongDiemDanh d in dsDong)
            {
                if (d.TrangThai != CoMat && d.TrangThai != DiTre && d.TrangThai != VangCoPhep && d.TrangThai != VangKhongPhep)
                    throw new ArgumentException("Trạng thái điểm danh của " + d.HoTen + " không hợp lệ.");
                if (d.TrangThai == CoMat) d.LyDoVang = null;   // có mặt thì không cần lý do
                d.LyDoVang = TrongThanhNull(d.LyDoVang);
                d.GhiChu = TrongThanhNull(d.GhiChu);
            }

            // B3. Lưu (DAL đồng thời đổi buổi học sang "Đã diễn ra")
            dal.LuuDiemDanh(maBuoi, dsDong);
        }

        // ================= UC08 - 8.1 Theo dõi và cảnh báo chuyên cần =================
        // Cảnh báo khi: tỷ lệ có mặt dưới 80% (không đủ điều kiện dự thi) hoặc vắng từ 3 buổi liên tiếp
        public List<DongChuyenCan> TongHopChuyenCan(string maLop)
        {
            List<DongChuyenCan> ketQua = dal.LayHocVienCuaLop(maLop);
            foreach (DongChuyenCan dong in ketQua)
            {
                List<string> lichSu = dal.LayLichSuDiemDanh(dong.MaGhiDanh);

                // Đếm số buổi vắng và chuỗi vắng liên tiếp dài nhất
                int vang = 0;
                int chuoiHienTai = 0;
                int chuoiDaiNhat = 0;
                foreach (string trangThai in lichSu)
                {
                    if (LaVang(trangThai))
                    {
                        vang++;
                        chuoiHienTai++;
                        if (chuoiHienTai > chuoiDaiNhat) chuoiDaiNhat = chuoiHienTai;
                    }
                    else
                    {
                        chuoiHienTai = 0;   // có mặt thì chuỗi vắng bị ngắt
                    }
                }

                dong.SoBuoi = lichSu.Count;
                dong.Vang = vang;
                dong.CoMat = lichSu.Count - vang;
                dong.VangLienTiep = chuoiDaiNhat;
                dong.TyLe = "-";
                dong.CanhBao = "";

                if (lichSu.Count > 0)
                {
                    double tyLe = 100.0 * dong.CoMat / lichSu.Count;
                    dong.TyLe = Math.Round(tyLe, 1) + "%";
                    if (tyLe < 80)
                        dong.CanhBao = "Chuyên cần dưới 80%";
                }
                if (chuoiDaiNhat >= 3)
                {
                    if (dong.CanhBao != "") dong.CanhBao += ", ";
                    dong.CanhBao += "Vắng " + chuoiDaiNhat + " buổi liên tiếp";
                }
            }
            return ketQua;
        }

        // ================= UC09 - 9.3 Cập nhật điểm =================

        public BangDiemDTO LayBangDiem(string maLop)
        {
            BangDiemDTO bang = new BangDiemDTO();
            bang.Lop = dal.LayThongTinLop(maLop);
            if (bang.Lop == null) throw new ArgumentException("Không tìm thấy lớp " + maLop + ".");
            bang.Cot = dal.LayCotDiem(bang.Lop.MaKhoaHoc);
            bang.Dong = dal.LayDongDiem(maLop, bang.Cot);

            // Tính sẵn tổng kết, xếp loại, chuyên cần cho từng học viên để GUI chỉ việc hiện lên
            List<DongChuyenCan> dsChuyenCan = TongHopChuyenCan(maLop);
            foreach (DongDiem dong in bang.Dong)
            {
                dong.TongKet = TinhTongKet(bang.Cot, dong.Diem);
                dong.XepLoai = XepLoai(dong.TongKet, bang.Lop.NguongDat);
                foreach (DongChuyenCan cc in dsChuyenCan)
                {
                    if (cc.MaGhiDanh == dong.MaGhiDanh) dong.ChuyenCan = cc.TyLe;
                }
            }
            return bang;
        }

        public bool DaChot(BangDiemDTO bang)
        {
            return bang.Lop.TrangThaiBangDiem == "Đã chốt";
        }

        // Chỉ giáo viên phụ trách lớp được nhập điểm, và bảng điểm chưa chốt
        public bool DuocNhapDiem(BangDiemDTO bang)
        {
            return LaGiaoVien() && bang.Lop.MaGVPhuTrach == maGV && !DaChot(bang);
        }

        // Chỉ Quản lý được mở khóa, và bảng điểm đang chốt
        public bool DuocMoKhoa(BangDiemDTO bang)
        {
            return LaQuanLy() && DaChot(bang);
        }

        // Kiểm tra một ô điểm. Trả về câu báo lỗi, hoặc "" nếu điểm hợp lệ.
        public string KiemTraDiem(CotDiem cot, decimal diem)
        {
            if (diem < 0 || diem > cot.ThangDiem)
                return "Điểm phải từ 0 đến " + cot.ThangDiem.ToString("0.#");
            if (cot.BuocDiem > 0 && diem % cot.BuocDiem != 0)   // % là phép chia lấy dư
                return "Điểm không hợp lệ (bước điểm là " + cot.BuocDiem.ToString("0.#") + ")";
            return "";
        }

        // Điểm tổng kết = tổng (điểm bài x trọng số %), làm tròn 1 chữ số thập phân.
        // Còn thiếu điểm bài nào thì chưa tính được -> trả về null.
        public decimal? TinhTongKet(List<CotDiem> dsCot, decimal?[] diem)
        {
            if (dsCot.Count == 0) return null;
            decimal tong = 0;
            for (int i = 0; i < dsCot.Count; i++)
            {
                if (diem[i] == null) return null;
                tong += diem[i].Value * dsCot[i].TrongSo / 100;
            }
            return Math.Round(tong, 1, MidpointRounding.AwayFromZero);   // 5.25 -> 5.3 (làm tròn kiểu thông thường)
        }

        public string XepLoai(decimal? tongKet, decimal nguongDat)
        {
            if (tongKet == null) return "Chưa đủ điểm";
            if (tongKet.Value >= nguongDat) return "Đạt";
            return "Chưa đạt";
        }

        public void LuuDiem(BangDiemDTO bang)
        {
            // B1. Kiểm tra quyền trên dữ liệu mới nhất trong CSDL
            BangDiemDTO moiNhat = LayBangDiem(bang.Lop.MaLop);
            if (DaChot(moiNhat))
                throw new ArgumentException("Bảng điểm đã chốt, không thể sửa điểm.");
            if (!DuocNhapDiem(moiNhat))
                throw new ArgumentException("Bạn không có quyền nhập điểm lớp này.");

            // B2. Kiểm tra từng ô điểm, rồi tính tổng kết + xếp loại cho từng học viên
            foreach (DongDiem dong in bang.Dong)
            {
                for (int i = 0; i < bang.Cot.Count; i++)
                {
                    if (dong.Diem[i] == null) continue;   // ô trống được phép (chưa nhập)
                    string loi = KiemTraDiem(bang.Cot[i], dong.Diem[i].Value);
                    if (loi != "") throw new ArgumentException(dong.HoTen + " - " + bang.Cot[i].Ten + ": " + loi);
                }
                dong.TongKet = TinhTongKet(bang.Cot, dong.Diem);
                dong.XepLoai = XepLoai(dong.TongKet, bang.Lop.NguongDat);
            }

            // B3. Lưu
            dal.LuuBangDiem(bang.Dong, bang.Cot, maTaiKhoan);
        }

        // ================= UC09 - 9.4 Chốt bảng điểm =================
        public void ChotBangDiem(string maLop)
        {
            BangDiemDTO bang = LayBangDiem(maLop);
            if (DaChot(bang)) throw new ArgumentException("Bảng điểm đã được chốt.");
            if (!DuocNhapDiem(bang)) throw new ArgumentException("Bạn không có quyền chốt bảng điểm lớp này.");
            if (bang.Dong.Count == 0) throw new ArgumentException("Lớp chưa có học viên.");

            // Phải đủ điểm tất cả học viên, tất cả bài kiểm tra mới chốt được
            List<string> thieu = new List<string>();
            foreach (DongDiem dong in bang.Dong)
            {
                for (int i = 0; i < bang.Cot.Count; i++)
                {
                    if (dong.Diem[i] == null) thieu.Add(dong.HoTen + " - " + bang.Cot[i].Ten);
                }
            }
            if (thieu.Count > 0)
            {
                string danhSach = string.Join("\n", thieu.GetRange(0, Math.Min(10, thieu.Count)));   // hiện tối đa 10 dòng
                if (thieu.Count > 10) danhSach += "\n...";
                throw new ArgumentException("Chưa nhập đủ điểm, không thể chốt bảng điểm:\n" + danhSach);
            }

            dal.DoiTrangThaiBangDiem(maLop, "Đã chốt");
        }

        // ================= UC09 - 9.1 Mở khóa bảng điểm (Quản lý) =================
        public void MoKhoaBangDiem(string maLop)
        {
            if (!LaQuanLy()) throw new ArgumentException("Bạn không có quyền mở khóa bảng điểm.");
            BangDiemDTO bang = LayBangDiem(maLop);
            if (!DaChot(bang)) throw new ArgumentException("Bảng điểm chưa được chốt.");
            dal.DoiTrangThaiBangDiem(maLop, "Chưa chốt");
        }

        // ================= UC09 - 9.5 Nhận xét học viên + 9.2 Đề xuất khóa học =================

        public NhanXetDTO LayNhanXet(string maGhiDanh)
        {
            NhanXetDTO nx = dal.LayNhanXet(maGhiDanh);
            if (nx == null)
                throw new ArgumentException("Học viên chưa có kết quả học tập.");
            return nx;
        }

        // Nhận xét điểm mạnh / yếu: giáo viên phụ trách lớp
        public bool DuocNhanXet(NhanXetDTO nx)
        {
            return LaGiaoVien() && nx.MaGVPhuTrach == maGV;
        }

        // Đề xuất khóa học tiếp theo: giáo viên phụ trách lớp hoặc nhân viên tư vấn
        public bool DuocDeXuat(NhanXetDTO nx)
        {
            return DuocNhanXet(nx) || vaiTro == "TV";
        }

        public List<MucChon> LayKhoaHoc()
        {
            return dal.LayKhoaHoc();
        }

        public void LuuNhanXet(string maGhiDanh, string diemManh, string diemYeu, string maKhoaDeXuat)
        {
            NhanXetDTO nx = LayNhanXet(maGhiDanh);
            if (!DuocDeXuat(nx))
                throw new ArgumentException("Bạn không có quyền nhận xét học viên này.");
            dal.LuuNhanXet(maGhiDanh, TrongThanhNull(diemManh), TrongThanhNull(diemYeu),
                TrongThanhNull(maKhoaDeXuat), DuocNhanXet(nx));
        }

        // Chuỗi rỗng / toàn khoảng trắng thì lưu NULL vào CSDL
        private string TrongThanhNull(string s)
        {
            if (s == null || s.Trim() == "") return null;
            return s.Trim();
        }
    }
}
