using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using FINAL_DESKTOP.Modules.HocVien.DAL;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.BLL
{
    // Tầng xử lý nghiệp vụ của Học viên: chuẩn hóa và kiểm tra dữ liệu trước khi gọi DAL lưu xuống DB
    public class HocVienBLL
    {
        private readonly HocVienDAL dal = new HocVienDAL();

        // Tên các cột trong file Excel mẫu để nhập học viên
        private static readonly string[] CotTepMau =
        {
            "Họ tên",
            "Ngày sinh",
            "Giới tính",
            "SĐT",
            "Email",
            "Địa chỉ",
            "Trình độ đầu vào",
            "Mục tiêu học",
            "Họ tên phụ huynh",
            "SĐT phụ huynh",
            "Quan hệ phụ huynh"
        };

        // Tên các cột khi xuất danh sách học viên ra Excel
        private static readonly string[] CotXuatExcel =
        {
            "Mã HV",
            "Họ tên",
            "Ngày sinh",
            "Giới tính",
            "SĐT",
            "Email",
            "Địa chỉ",
            "Trình độ đầu vào",
            "Mục tiêu học",
            "Họ tên phụ huynh",
            "SĐT phụ huynh",
            "Quan hệ phụ huynh",
            "Trạng thái hồ sơ",
            "Ngày lập hồ sơ"
        };

        // Lấy danh sách theo từ khóa (mã, tên, SĐT) và trạng thái hồ sơ
        public List<HocVienDTO> LayDanhSach(string tuKhoa, string trangThaiHoSo)
        {
            return dal.LayDanhSach(tuKhoa, trangThaiHoSo);
        }

        // Thêm học viên: chuẩn hóa, kiểm tra hợp lệ, sai thì báo lỗi, đúng thì lưu và trả về mã mới
        public string ThemMoi(HocVienDTO hv, string maNVLap)
        {
            ChuanHoa(hv);
            DateTime ngayThamChieu = hv.NgayLapHoSo == default(DateTime) ? DateTime.Today : hv.NgayLapHoSo;
            if (!KiemTraHopLe(hv, ngayThamChieu, out string loi))
                throw new InvalidOperationException(loi);

            return dal.ThemMoi(hv, maNVLap);
        }

        // Sửa hồ sơ: kiểm tra giống lúc thêm, ngày sinh so với ngày lập hồ sơ cũ
        public void CapNhat(HocVienDTO hv)
        {
            ChuanHoa(hv);
            DateTime ngayThamChieu = hv.NgayLapHoSo == default(DateTime) ? DateTime.Today : hv.NgayLapHoSo;
            if (!KiemTraHopLe(hv, ngayThamChieu, out string loi))
                throw new InvalidOperationException(loi);

            dal.CapNhat(hv);
        }

        // Xóa hồ sơ
        public void Xoa(string maHV)
        {
            dal.Xoa(maHV);
        }

        // Nhập Excel: chỉ lấy các dòng hợp lệ để lưu, trả về số học viên đã nhập
        public int NhapDanhSachHopLe(List<DongNhapExcelHocVien> danhSach, string maNVLap)
        {
            List<HocVienDTO> hopLe = danhSach
                .Where(d => d.HopLe && d.HocVien != null)
                .Select(d => d.HocVien)
                .ToList();

            return dal.ThemNhieu(hopLe, maNVLap);
        }

        // Tạo file Excel mẫu có sẵn 2 dòng ví dụ (1 người có điền phụ huynh, 1 người để trống phụ huynh) để người dùng điền theo
        public void TaoTepMau(string duongDan)
        {
            List<string[]> mau = new List<string[]>
            {
                new[]
                {
                    "Nguyễn Thu Hà",
                    "20/08/2008",
                    "Nữ",
                    "0900000003",
                    "thuha@example.com",
                    "Bình Thạnh, TP.HCM",
                    "A1",
                    "VSTEP B1",
                    "Trần Văn An",
                    "0912345678",
                    "Cha"
                },
                new[]
                {
                    "Lê Minh Quân",
                    "11/12/2004",
                    "Nam",
                    "0900000004",
                    "minhquan@example.com",
                    "Phú Nhuận, TP.HCM",
                    "475",
                    "TOEIC L&R 550",
                    "",
                    "",
                    ""
                }
            };

            ExcelHocVienHelper.GhiBang(duongDan, "MauNhapHocVien", CotTepMau, mau);
        }

        // Xuất danh sách học viên ra file Excel, mỗi học viên 1 dòng
        public void XuatRaExcel(string duongDan, List<HocVienDTO> danhSach)
        {
            List<string[]> dongXuat = new List<string[]>(danhSach.Count);
            foreach (HocVienDTO hv in danhSach)
            {
                dongXuat.Add(new[]
                {
                    hv.MaHV ?? "",
                    hv.HoTen ?? "",
                    hv.NgaySinh.ToString("dd/MM/yyyy"),
                    hv.GioiTinh ?? "",
                    hv.SDT ?? "",
                    hv.Email ?? "",
                    hv.DiaChi ?? "",
                    hv.TrinhDoDauVao ?? "",
                    hv.MucTieuHoc ?? "",
                    hv.TenPH ?? "",
                    hv.SDTPH ?? "",
                    hv.QuanHePH ?? "",
                    hv.TrangThaiHoSo ?? "",
                    hv.NgayLapHoSo.ToString("dd/MM/yyyy")
                });
            }

            ExcelHocVienHelper.GhiBang(duongDan, "DanhSachHocVien", CotXuatExcel, dongXuat);
        }

        // Đọc file Excel và kiểm tra từng dòng để hiện bản xem trước. Chưa lưu gì xuống DB ở bước này
        public List<DongNhapExcelHocVien> DocVaKiemTraExcel(string duongDan)
        {
            List<string[]> tatCaDong = ExcelHocVienHelper.DocBang(duongDan);
            List<DongNhapExcelHocVien> ketQua = new List<DongNhapExcelHocVien>();
            if (tatCaDong.Count == 0)
                return ketQua;

            // Dòng đầu là tiêu đề thì dò cột theo tên, không có tiêu đề thì đọc theo thứ tự cột của file mẫu
            Dictionary<string, int> banDoCot = XacDinhCotTheoTieuDe(tatCaDong[0], out bool dongDauLaTieuDe);
            int batDau = dongDauLaTieuDe ? 1 : 0;

            // Lấy hết SĐT đã có trong DB và SĐT đã gặp trong file để dò trùng
            HashSet<string> sdtDaCoTrongDB = dal.LayTapSoDienThoai();
            HashSet<string> sdtTrongTep = new HashSet<string>();

            for (int i = batDau; i < tatCaDong.Count; i++)
            {
                string[] row = tatCaDong[i];
                int soDongExcel = i + 1;

                string hoTen = LayO(row, banDoCot, "hoten", 0);
                string ngaySinhRaw = LayO(row, banDoCot, "ngaysinh", 1);
                string gioiTinh = LayO(row, banDoCot, "gioitinh", 2);
                string sdt = ChuanHoaSDT(LayO(row, banDoCot, "sdt", 3));
                string email = LayO(row, banDoCot, "email", 4);
                string diaChi = LayO(row, banDoCot, "diachi", 5);
                string trinhDo = LayO(row, banDoCot, "trinhdodauvao", 6);
                string mucTieu = LayO(row, banDoCot, "muctieuhoc", 7);
                string tenPH = LayO(row, banDoCot, "tenph", 8);
                string sdtPH = ChuanHoaSDT(LayO(row, banDoCot, "sdtph", 9));
                string quanHePH = LayO(row, banDoCot, "quanheph", 10);

                // Đọc ngày sinh, rồi gom 1 dòng thành 1 học viên
                bool ngaySinhHopLe = ThuPhanTichNgay(ngaySinhRaw, out DateTime ngaySinh);

                HocVienDTO hv = new HocVienDTO
                {
                    HoTen = hoTen,
                    NgaySinh = ngaySinhHopLe ? ngaySinh : DateTime.Today,
                    GioiTinh = string.IsNullOrWhiteSpace(gioiTinh) ? null : gioiTinh.Trim(),
                    SDT = sdt,
                    Email = email,
                    DiaChi = diaChi,
                    TrinhDoDauVao = trinhDo,
                    MucTieuHoc = mucTieu,
                    TenPH = tenPH,
                    SDTPH = sdtPH,
                    QuanHePH = quanHePH,
                    TrangThaiHoSo = "Mới",
                    NgayLapHoSo = DateTime.Today
                };
                ChuanHoa(hv);

                // Xét theo thứ tự: sai ngày sinh, sai dữ liệu, trùng SĐT trong DB, trùng SĐT trong file
                bool hopLe;
                string ketQuaDong;
                if (!ngaySinhHopLe)
                {
                    hopLe = false;
                    ketQuaDong = "Không hợp lệ (Sai định dạng ngày sinh)";
                }
                else if (!KiemTraHopLe(hv, DateTime.Today, out string loi))
                {
                    hopLe = false;
                    ketQuaDong = "Không hợp lệ (" + loi + ")";
                }
                else if (sdtDaCoTrongDB.Contains(hv.SDT))
                {
                    hopLe = false;
                    ketQuaDong = "Không hợp lệ (Trùng SĐT với hồ sơ đã có)";
                }
                else if (!sdtTrongTep.Add(hv.SDT))
                {
                    hopLe = false;
                    ketQuaDong = "Không hợp lệ (Trùng SĐT trong tệp)";
                }
                else
                {
                    hopLe = true;
                    ketQuaDong = "Hợp lệ";
                }

                ketQua.Add(new DongNhapExcelHocVien
                {
                    SoDong = soDongExcel,
                    HocVien = hv,
                    NgaySinhHienThi = ngaySinhHopLe ? ngaySinh.ToString("dd/MM/yyyy") : ngaySinhRaw,
                    HopLe = hopLe,
                    KetQua = ketQuaDong
                });
            }

            return ketQua;
        }

        // Luật kiểm tra 1 học viên, dùng chung cho Thêm, Sửa và Nhập Excel
        public bool KiemTraHopLe(HocVienDTO hv, DateTime ngayLapThamChieu, out string loi)
        {
            if (hv == null || string.IsNullOrWhiteSpace(hv.HoTen) || string.IsNullOrWhiteSpace(hv.SDT) || string.IsNullOrWhiteSpace(hv.Email))
            {
                loi = "Thiếu Họ tên, SĐT hoặc Email.";
                return false;
            }

            // Không cho vượt độ dài tối đa của từng cột trong DB
            var gioiHan = new[]
            {
                new { GiaTri = hv.HoTen, ToiDa = 100, Ten = "Họ tên" },
                new { GiaTri = hv.Email, ToiDa = 120, Ten = "Email" },
                new { GiaTri = hv.GioiTinh, ToiDa = 10, Ten = "Giới tính" },
                new { GiaTri = hv.DiaChi, ToiDa = 200, Ten = "Địa chỉ" },
                new { GiaTri = hv.TrinhDoDauVao, ToiDa = 50, Ten = "Trình độ đầu vào" },
                new { GiaTri = hv.MucTieuHoc, ToiDa = 150, Ten = "Mục tiêu học" },
                new { GiaTri = hv.TenPH, ToiDa = 100, Ten = "Tên phụ huynh" },
                new { GiaTri = hv.QuanHePH, ToiDa = 30, Ten = "Quan hệ phụ huynh" }
            };
            foreach (var cot in gioiHan)
            {
                if (cot.GiaTri != null && cot.GiaTri.Length > cot.ToiDa)
                {
                    loi = cot.Ten + " không được vượt quá " + cot.ToiDa + " ký tự.";
                    return false;
                }
            }

            if (!Regex.IsMatch(hv.SDT, @"^0[0-9]{9}$"))
            {
                loi = "SĐT phải gồm 10 chữ số và bắt đầu bằng số 0.";
                return false;
            }

            if (!EmailHopLe(hv.Email))
            {
                loi = "Email không đúng định dạng.";
                return false;
            }

            DateTime ngaySinh = hv.NgaySinh.Date;
            if (ngaySinh < new DateTime(1900, 1, 1) || ngaySinh >= ngayLapThamChieu.Date)
            {
                loi = "Ngày sinh phải nhỏ hơn ngày lập hồ sơ.";
                return false;
            }

            // Dưới 18 tuổi bắt buộc có đủ tên, SĐT và quan hệ của phụ huynh
            bool duoi18Tuoi = ngaySinh.AddYears(18) > ngayLapThamChieu.Date;
            if (duoi18Tuoi && (string.IsNullOrWhiteSpace(hv.TenPH) || string.IsNullOrWhiteSpace(hv.SDTPH) || string.IsNullOrWhiteSpace(hv.QuanHePH)))
            {
                loi = "Dưới 18 tuổi bắt buộc đủ thông tin phụ huynh.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(hv.SDTPH) && !Regex.IsMatch(hv.SDTPH, @"^0[0-9]{9}$"))
            {
                loi = "SĐT phụ huynh phải gồm 10 chữ số và bắt đầu bằng số 0.";
                return false;
            }

            loi = "";
            return true;
        }

        // Bỏ khoảng trắng thừa; ô không bắt buộc mà để trống thì lưu null
        private void ChuanHoa(HocVienDTO hv)
        {
            if (hv == null) return;
            hv.HoTen = (hv.HoTen ?? "").Trim();
            hv.SDT = (hv.SDT ?? "").Trim();
            hv.Email = (hv.Email ?? "").Trim();
            hv.GioiTinh = NullNeuTrong(hv.GioiTinh);
            hv.DiaChi = NullNeuTrong(hv.DiaChi);
            hv.TrinhDoDauVao = NullNeuTrong(hv.TrinhDoDauVao);
            hv.MucTieuHoc = NullNeuTrong(hv.MucTieuHoc);
            hv.TenPH = NullNeuTrong(hv.TenPH);
            hv.SDTPH = NullNeuTrong(hv.SDTPH);
            hv.QuanHePH = NullNeuTrong(hv.QuanHePH);
        }

        private string NullNeuTrong(string giaTri)
        {
            string s = (giaTri ?? "").Trim();
            return s == "" ? null : s;
        }

        // Email hợp lệ: không dấu, không khoảng trắng, đúng dạng ten@mien và có dấu chấm
        private bool EmailHopLe(string email)
        {
            if (email.Any(char.IsWhiteSpace) || !email.All(c => c <= 127))
                return false;
            try
            {
                MailAddress addr = new MailAddress(email);
                return addr.Address == email && email.Contains(".");
            }
            catch
            {
                return false;
            }
        }

        // SĐT trong Excel hay bị mất số 0 đầu hoặc có dấu cách, chấm, gạch: bỏ đi rồi thêm lại số 0
        private string ChuanHoaSDT(string raw)
        {
            string s = (raw ?? "").Trim().Replace(" ", "").Replace(".", "").Replace("-", "");
            if (Regex.IsMatch(s, @"^[0-9]{9}$"))
                s = "0" + s;
            return s;
        }

        // Đọc ngày sinh từ Excel: thử nhiều kiểu gõ ngày, kiểu số ngày của Excel, cuối cùng là kiểu ngày Việt Nam
        private bool ThuPhanTichNgay(string raw, out DateTime ketQua)
        {
            string s = (raw ?? "").Trim();
            if (s == "")
            {
                ketQua = default(DateTime);
                return false;
            }

            string[] dinhDang = { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "d-M-yyyy", "MM/dd/yyyy" };
            if (DateTime.TryParseExact(s, dinhDang, CultureInfo.InvariantCulture, DateTimeStyles.None, out ketQua))
                return true;

            if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out double oaDate) && oaDate > 1000 && oaDate < 100000)
            {
                ketQua = DateTime.FromOADate(oaDate).Date;
                return true;
            }

            return DateTime.TryParse(s, CultureInfo.GetCultureInfo("vi-VN"), DateTimeStyles.None, out ketQua);
        }

        // Dò cột theo tiêu đề (bỏ dấu, viết thường), để cột trong file có đổi thứ tự vẫn đọc đúng
        private Dictionary<string, int> XacDinhCotTheoTieuDe(string[] dongDau, out bool laTieuDe)
        {
            Dictionary<string, int> map = new Dictionary<string, int>();
            for (int c = 0; c < dongDau.Length; c++)
            {
                string key = ChuanHoaTieuDe(dongDau[c]);
                if (key.Contains("hoten") && !key.Contains("phuhuynh")) map["hoten"] = c;
                else if (key.Contains("ngaysinh")) map["ngaysinh"] = c;
                else if (key.Contains("gioitinh")) map["gioitinh"] = c;
                else if (key == "sdt" || key == "sodienthoai") map["sdt"] = c;
                else if (key == "email") map["email"] = c;
                else if (key.Contains("diachi")) map["diachi"] = c;
                else if (key.Contains("trinhdo") || key.Contains("dauvao")) map["trinhdodauvao"] = c;
                else if (key.Contains("muctieu")) map["muctieuhoc"] = c;
                else if (key.Contains("tenph") || (key.Contains("hoten") && key.Contains("phuhuynh"))) map["tenph"] = c;
                else if (key.Contains("sdtph") || (key.Contains("sdt") && key.Contains("phuhuynh"))) map["sdtph"] = c;
                else if (key.Contains("quanhe")) map["quanheph"] = c;
            }

            laTieuDe = map.ContainsKey("hoten") || map.ContainsKey("sdt") || map.ContainsKey("ngaysinh");
            return map;
        }

        // Lấy giá trị 1 ô theo cột đã dò được, không dò được thì lấy theo vị trí mặc định
        private string LayO(string[] row, Dictionary<string, int> map, string key, int viTriMacDinh)
        {
            int idx = map.TryGetValue(key, out int found) ? found : viTriMacDinh;
            return idx >= 0 && idx < row.Length ? (row[idx] ?? "").Trim() : "";
        }

        // Đổi tiêu đề về dạng không dấu, viết thường, bỏ khoảng trắng, vd "Họ tên" thành "hoten"
        private string ChuanHoaTieuDe(string s)
        {
            string lower = (s ?? "").Trim().ToLowerInvariant();
            string formD = lower.Normalize(System.Text.NormalizationForm.FormD);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (char ch in formD)
            {
                UnicodeCategory cat = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (cat != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(ch))
                    sb.Append(ch == 'đ' ? 'd' : ch);
            }
            return sb.ToString();
        }
    }
}
