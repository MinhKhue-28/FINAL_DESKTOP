using System;
using System.Collections.Generic;

// DTO = các lớp chỉ chứa dữ liệu, dùng để truyền dữ liệu giữa GUI <-> BLL <-> DAL.
// Không có xử lý nghiệp vụ trong file này.
namespace FINAL_DESKTOP.Modules.TuyenSinh.DTO
{
    // Một dòng trong lưới danh sách khách hàng tiềm năng (màn hình chính)
    public class DongKhach
    {
        public string MaKHTN { get; set; }
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string KhoaQuanTam { get; set; }      // ví dụ "IEL-01, TOE-01"
        public DateTime? NgayGhiNhan { get; set; }   // ngày quan tâm sớm nhất (DB không có cột ngày tạo)
        public string NhanVien { get; set; }         // họ tên nhân viên phụ trách
        public string TrangThai { get; set; }
        public string MaHV { get; set; }             // có giá trị khi khách đã thành học viên

        // Tên các khóa quan tâm, dùng cho thống kê theo khóa (không hiện lên lưới)
        public List<string> TenKhoa { get; set; }
    }

    // Thông tin một khách khi Thêm / Cập nhật (form FrmKhachHang)
    public class KhachDTO
    {
        public string MaKHTN { get; set; }           // rỗng = khách mới
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string MaNVPhuTrach { get; set; }
        public string TrangThai { get; set; }
        public string LyDoTuChoi { get; set; }
        public string MaHV { get; set; }
        public List<string> MaKhoa { get; set; }     // các mã khóa học khách quan tâm

        public KhachDTO()
        {
            MaKhoa = new List<string>();
        }
    }

    // Một mục để đổ vào ComboBox / CheckedListBox: Ma là giá trị, Ten là chữ hiển thị
    public class MucChon
    {
        public string Ma { get; set; }
        public string Ten { get; set; }

        public override string ToString()
        {
            return Ten;
        }
    }

    // Hồ sơ học viên mới lập từ khách hàng tiềm năng
    public class HocVienMoiDTO
    {
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string TrinhDoDauVao { get; set; }
        public string MucTieuHoc { get; set; }
        public string TenPH { get; set; }
        public string SDTPH { get; set; }
        public string QuanHePH { get; set; }
    }

    // Một lớp gợi ý cho khách
    public class LopGoiY
    {
        public string MaLop { get; set; }
        public string KhoaHoc { get; set; }
        public DateTime KhaiGiang { get; set; }
        public string LichHoc { get; set; }
        public string GiaoVien { get; set; }
        public decimal HocPhi { get; set; }
        public int ConCho { get; set; }
    }

    // Một dòng thống kê: theo nhân viên hoặc theo khóa học
    public class DongThongKe
    {
        public string Nhom { get; set; }       // tên nhân viên hoặc tên khóa học
        public int SoKhach { get; set; }
        public int DaDangKy { get; set; }
        public int TuChoi { get; set; }
        public string TyLe { get; set; }       // tỷ lệ chuyển đổi = Đã đăng ký / Số khách
    }

    // Kết quả báo cáo chuyển đổi tuyển sinh
    public class ThongKeTuyenSinh
    {
        public int Tong { get; set; }
        public int Moi { get; set; }
        public int DaTuVan { get; set; }
        public int DaDangKy { get; set; }
        public int TuChoi { get; set; }
        public string TyLe { get; set; }
        public List<DongThongKe> TheoNhanVien { get; set; }
        public List<DongThongKe> TheoKhoa { get; set; }
    }
}
