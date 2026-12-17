using System;
using System.Collections.Generic;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.TuyenSinh.DAL;
using FINAL_DESKTOP.Modules.TuyenSinh.DTO;

// BLL = tầng nghiệp vụ. Kiểm tra quyền, kiểm tra dữ liệu nhập và các luật của UC10,
// hợp lệ thì mới gọi DAL để đọc / ghi CSDL. Vi phạm luật thì ném ArgumentException kèm câu thông báo,
// GUI bắt lỗi và hiện câu đó cho người dùng.
namespace FINAL_DESKTOP.Modules.TuyenSinh.BLL
{
    public class TuyenSinhBLL
    {
        // 4 trạng thái tư vấn của khách hàng tiềm năng
        public const string Moi = "Mới";
        public const string DaTuVan = "Đã tư vấn";
        public const string TuChoi = "Từ chối";
        public const string DaDangKy = "Đã đăng ký";

        TuyenSinhDAL dal = new TuyenSinhDAL();
        string vaiTro;   // AD, QL, TV, KT, GV
        string maNV;     // mã nhân viên đang đăng nhập

        public TuyenSinhBLL(TaiKhoan taiKhoan)
        {
            vaiTro = taiKhoan.MaVaiTro;
            maNV = dal.LayMaNV(taiKhoan.MaTaiKhoan);
        }

        // ===== Phân quyền =====
        // Nhân viên tư vấn (TV) và Quản lý (QL) được dùng chức năng Tuyển sinh
        public bool DuocDung()
        {
            return vaiTro == "TV" || vaiTro == "QL";
        }

        // 10.1 Báo cáo chuyển đổi: chỉ Quản lý
        public bool XemDuocThongKe()
        {
            return vaiTro == "QL";
        }

        public string MaNVHienTai()
        {
            return maNV;
        }

        // ===== Đọc dữ liệu (chuyển thẳng xuống DAL) =====
        public List<DongKhach> TimKhach(string tuKhoa, string trangThai)
        {
            return dal.LayDanhSachKhach(tuKhoa.Trim(), trangThai);
        }

        public KhachDTO LayKhach(string maKHTN)
        {
            KhachDTO khach = dal.LayKhach(maKHTN);
            if (khach == null) throw new ArgumentException("Không tìm thấy khách hàng " + maKHTN + ".");
            return khach;
        }

        public List<MucChon> LayNhanVienTuVan()
        {
            return dal.LayNhanVienTuVan(maNV);
        }

        public List<MucChon> LayKhoaHoc()
        {
            return dal.LayKhoaHoc();
        }

        public List<string> TimTrung(string sdt, string email, string maBoQua)
        {
            return dal.TimKhachTrung(sdt.Trim(), email.Trim(), maBoQua);
        }

        // ===== Kiểm tra định dạng =====

        // SĐT hợp lệ: đúng 10 ký tự, toàn chữ số, bắt đầu bằng số 0
        public bool SDTHopLe(string sdt)
        {
            if (sdt.Length != 10 || sdt[0] != '0') return false;
            foreach (char c in sdt)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        // Email hợp lệ (mức đơn giản): có @, có dấu chấm sau @, không có khoảng trắng
        public bool EmailHopLe(string email)
        {
            int viTriA = email.IndexOf('@');
            return viTriA > 0 && email.LastIndexOf('.') > viTriA + 1
                && !email.EndsWith(".") && !email.Contains(" ");
        }

        // ===== 10.2 Ghi nhận khách hàng tiềm năng + 10.3 Cập nhật tình trạng tư vấn =====
        // Trả về mã khách vừa lưu
        public string LuuKhach(KhachDTO khach)
        {
            // B1. Chuẩn hóa: bỏ khoảng trắng thừa, ô trống lưu là null
            khach.HoTen = khach.HoTen.Trim();
            khach.SDT = khach.SDT.Trim();
            khach.Email = khach.Email.Trim();
            if (khach.Email == "") khach.Email = null;
            if (khach.TrangThai == TuChoi) khach.LyDoTuChoi = khach.LyDoTuChoi.Trim();
            else khach.LyDoTuChoi = null;   // chỉ khách Từ chối mới có lý do

            // B2. Kiểm tra dữ liệu nhập
            if (khach.HoTen == "")
                throw new ArgumentException("Vui lòng nhập họ tên khách hàng.");
            if (!SDTHopLe(khach.SDT))
                throw new ArgumentException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.");
            if (khach.Email != null && !EmailHopLe(khach.Email))
                throw new ArgumentException("Email không đúng định dạng.");
            if (khach.MaKhoa.Count == 0)
                throw new ArgumentException("Vui lòng chọn ít nhất một khóa học quan tâm.");
            if (string.IsNullOrEmpty(khach.MaNVPhuTrach))
                throw new ArgumentException("Vui lòng chọn nhân viên phụ trách.");
            if (khach.TrangThai == TuChoi && khach.LyDoTuChoi == "")
                throw new ArgumentException("Vui lòng nhập lý do từ chối.");

            // B3. Luật trạng thái "Đã đăng ký": chỉ có được qua nút Chuyển học viên (vì phải lập hồ sơ)
            if (string.IsNullOrEmpty(khach.MaKHTN))
            {
                if (khach.TrangThai == DaDangKy)
                    throw new ArgumentException("Khách hàng mới không thể chọn trạng thái Đã đăng ký.");
                return dal.ThemKhach(khach);
            }

            KhachDTO cu = LayKhach(khach.MaKHTN);
            if (cu.MaHV != null && khach.TrangThai != DaDangKy)
                throw new ArgumentException("Khách hàng đã là học viên " + cu.MaHV + ", không thể đổi trạng thái.");
            if (cu.MaHV == null && khach.TrangThai == DaDangKy)
                throw new ArgumentException("Vui lòng dùng chức năng Chuyển học viên để chuyển sang Đã đăng ký.");
            dal.SuaKhach(khach);
            return khach.MaKHTN;
        }

        // ===== 10.3 (tiếp) Khách đồng ý đăng ký -> lập hồ sơ học viên =====

        public MucChon TimHocVienTheoSDT(string sdt)
        {
            return dal.TimHocVienTheoSDT(sdt.Trim());
        }

        // Dưới 18 tuổi thì hồ sơ phải có thông tin phụ huynh
        public bool DuoiMuoiTam(DateTime ngaySinh)
        {
            return ngaySinh.Date.AddYears(18) > DateTime.Today;
        }

        // Kiểm tra khách trước khi chuyển: phải còn tồn tại và chưa gắn hồ sơ nào
        private void KiemTraKhachTruocKhiChuyen(string maKHTN)
        {
            if (maNV == null)
                throw new ArgumentException("Bạn không có quyền lập hồ sơ học viên.");
            KhachDTO khach = LayKhach(maKHTN);
            if (khach.MaHV != null)
                throw new ArgumentException("Khách hàng đã có hồ sơ học viên " + khach.MaHV + ".");
        }

        // Cách 1: tạo hồ sơ học viên mới. Trả về mã học viên mới.
        public string TaoHocVienMoi(string maKHTN, HocVienMoiDTO hv)
        {
            KiemTraKhachTruocKhiChuyen(maKHTN);

            // Chuẩn hóa
            hv.HoTen = hv.HoTen.Trim();
            hv.SDT = hv.SDT.Trim();
            hv.Email = hv.Email.Trim();
            hv.DiaChi = TrongThanhNull(hv.DiaChi);
            hv.TrinhDoDauVao = TrongThanhNull(hv.TrinhDoDauVao);
            hv.MucTieuHoc = TrongThanhNull(hv.MucTieuHoc);
            hv.TenPH = TrongThanhNull(hv.TenPH);
            hv.SDTPH = TrongThanhNull(hv.SDTPH);
            hv.QuanHePH = TrongThanhNull(hv.QuanHePH);

            // Kiểm tra (giống ràng buộc CHECK của bảng HocVien)
            if (hv.HoTen == "")
                throw new ArgumentException("Vui lòng nhập họ tên học viên.");
            if (!SDTHopLe(hv.SDT))
                throw new ArgumentException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.");
            if (!EmailHopLe(hv.Email))
                throw new ArgumentException("Email không đúng định dạng.");
            if (hv.NgaySinh.Date >= DateTime.Today)
                throw new ArgumentException("Ngày sinh phải nhỏ hơn ngày hiện tại.");
            if (DuoiMuoiTam(hv.NgaySinh))
            {
                if (hv.TenPH == null || hv.SDTPH == null || !SDTHopLe(hv.SDTPH) || hv.QuanHePH == null)
                    throw new ArgumentException("Dưới 18 tuổi bắt buộc đủ thông tin phụ huynh.");
            }
            hv.NgaySinh = hv.NgaySinh.Date;

            return dal.TaoHocVienTuKhach(maKHTN, hv, maNV);
        }

        // Cách 2: liên kết với hồ sơ học viên đã có (cùng SĐT)
        public void LienKetHocVien(string maKHTN, string maHV)
        {
            KiemTraKhachTruocKhiChuyen(maKHTN);
            if (dal.HoSoDaGanKhach(maHV))
                throw new ArgumentException("Hồ sơ học viên " + maHV + " đã gắn với khách hàng khác.");
            dal.LienKetHocVien(maKHTN, maHV);
        }

        private string TrongThanhNull(string s)
        {
            if (s == null || s.Trim() == "") return null;
            return s.Trim();
        }

        // ===== 10.4 Gợi ý lớp phù hợp =====
        public List<LopGoiY> GoiYLop(List<string> maKhoa, bool chiLopConCho)
        {
            List<LopGoiY> dsLop = dal.LayLopDangTuyenSinh(maKhoa);
            if (!chiLopConCho) return dsLop;

            List<LopGoiY> conCho = new List<LopGoiY>();
            foreach (LopGoiY lop in dsLop)
            {
                if (lop.ConCho > 0) conCho.Add(lop);
            }
            return conCho;
        }

        // ===== 10.1 Báo cáo chuyển đổi tuyển sinh (chỉ Quản lý) =====
        // Tỷ lệ chuyển đổi = số khách Đã đăng ký / tổng số khách được ghi nhận trong khoảng ngày
        public ThongKeTuyenSinh ThongKe(DateTime tuNgay, DateTime denNgay)
        {
            if (!XemDuocThongKe())
                throw new ArgumentException("Bạn không có quyền xem báo cáo này.");
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Từ ngày không được lớn hơn Đến ngày.");

            // B1. Lọc khách có ngày ghi nhận trong khoảng [tuNgay, denNgay]
            List<DongKhach> dsKhach = new List<DongKhach>();
            foreach (DongKhach k in dal.LayDanhSachKhach("", ""))
            {
                if (k.NgayGhiNhan != null && k.NgayGhiNhan.Value.Date >= tuNgay.Date && k.NgayGhiNhan.Value.Date <= denNgay.Date)
                    dsKhach.Add(k);
            }
            if (dsKhach.Count == 0)
                throw new ArgumentException("Không có dữ liệu tuyển sinh trong khoảng thời gian đã chọn.");

            // B2. Đếm tổng và theo từng trạng thái; đồng thời cộng dồn theo nhân viên và theo khóa
            ThongKeTuyenSinh tk = new ThongKeTuyenSinh();
            tk.TheoNhanVien = new List<DongThongKe>();
            tk.TheoKhoa = new List<DongThongKe>();
            foreach (DongKhach k in dsKhach)
            {
                tk.Tong++;
                if (k.TrangThai == Moi) tk.Moi++;
                if (k.TrangThai == DaTuVan) tk.DaTuVan++;
                if (k.TrangThai == DaDangKy) tk.DaDangKy++;
                if (k.TrangThai == TuChoi) tk.TuChoi++;

                CongVaoNhom(tk.TheoNhanVien, k.NhanVien, k.TrangThai);
                foreach (string tenKhoa in k.TenKhoa)   // một khách quan tâm nhiều khóa thì tính cho từng khóa
                    CongVaoNhom(tk.TheoKhoa, tenKhoa, k.TrangThai);
            }

            // B3. Tính tỷ lệ chuyển đổi
            tk.TyLe = TinhTyLe(tk.DaDangKy, tk.Tong);
            foreach (DongThongKe d in tk.TheoNhanVien) d.TyLe = TinhTyLe(d.DaDangKy, d.SoKhach);
            foreach (DongThongKe d in tk.TheoKhoa) d.TyLe = TinhTyLe(d.DaDangKy, d.SoKhach);
            return tk;
        }

        // Tìm dòng của nhóm (nhân viên / khóa) trong danh sách, chưa có thì thêm mới, rồi cộng 1 khách
        private void CongVaoNhom(List<DongThongKe> ds, string tenNhom, string trangThai)
        {
            DongThongKe dong = null;
            foreach (DongThongKe d in ds)
            {
                if (d.Nhom == tenNhom) dong = d;
            }
            if (dong == null)
            {
                dong = new DongThongKe();
                dong.Nhom = tenNhom;
                ds.Add(dong);
            }
            dong.SoKhach++;
            if (trangThai == DaDangKy) dong.DaDangKy++;
            if (trangThai == TuChoi) dong.TuChoi++;
        }

        private string TinhTyLe(int daDangKy, int tong)
        {
            if (tong == 0) return "-";
            return Math.Round(100.0 * daDangKy / tong, 1) + "%";
        }
    }
}
