using System;
using System.Collections.Generic;

// DTO = các lớp chỉ chứa dữ liệu, dùng để truyền dữ liệu giữa GUI <-> BLL <-> DAL.
// Không có xử lý nghiệp vụ trong file này.
namespace FINAL_DESKTOP.Modules.HocTap.DTO
{
    // Một mục trong ComboBox: Ma là giá trị, Ten là chữ hiển thị
    public class MucChon
    {
        public string Ma { get; set; }
        public string Ten { get; set; }

        public override string ToString()
        {
            return Ten;
        }
    }

    // Một buổi học trong ComboBox chọn buổi
    public class BuoiChon
    {
        public string MaBuoiHoc { get; set; }
        public string TrangThai { get; set; }   // Chưa diễn ra / Đã diễn ra / Đã hủy
        public string HienThi { get; set; }     // "Buổi 3 - 04/08/2026 (18:00-20:00) - Đã diễn ra"

        public override string ToString()
        {
            return HienThi;
        }
    }

    // Thông tin một buổi học, dùng để kiểm tra quyền điểm danh
    public class ThongTinBuoi
    {
        public string MaBuoiHoc { get; set; }
        public string MaLop { get; set; }
        public DateTime NgayHoc { get; set; }
        public string TrangThai { get; set; }
        public string MaGVDay { get; set; }         // giáo viên dạy buổi này (có thể là GV dạy thay)
        public string MaGVPhuTrach { get; set; }    // giáo viên phụ trách lớp
        public string Phong { get; set; }           // tên phòng học
        public string GiaoVien { get; set; }        // họ tên giáo viên dạy buổi này
    }

    // Một dòng trong lưới điểm danh
    public class DongDiemDanh
    {
        public string MaGhiDanh { get; set; }
        public string MaHV { get; set; }
        public string HoTen { get; set; }
        public string TrangThai { get; set; }   // Có mặt / Đi trễ / Vắng có phép / Vắng không phép
        public string LyDoVang { get; set; }
        public string GhiChu { get; set; }
    }

    // Một dòng trong lưới theo dõi chuyên cần
    public class DongChuyenCan
    {
        public string MaGhiDanh { get; set; }
        public string MaHV { get; set; }
        public string HoTen { get; set; }
        public int SoBuoi { get; set; }          // số buổi đã điểm danh
        public int CoMat { get; set; }           // có mặt + đi trễ
        public int Vang { get; set; }            // vắng có phép + vắng không phép
        public string TyLe { get; set; }         // tỷ lệ có mặt, ví dụ "66.7%"
        public int VangLienTiep { get; set; }    // số buổi vắng liên tiếp dài nhất
        public string CanhBao { get; set; }      // rỗng = không cần cảnh báo
    }

    // Thông tin lớp dùng cho bảng điểm
    public class ThongTinLop
    {
        public string MaLop { get; set; }
        public string MaKhoaHoc { get; set; }
        public string MaGVPhuTrach { get; set; }
        public string TrangThaiBangDiem { get; set; }   // Chưa chốt / Đã chốt
        public decimal NguongDat { get; set; }          // điểm tổng kết tối thiểu để Đạt
    }

    // Một bài kiểm tra của khóa học = một cột điểm trên lưới
    public class CotDiem
    {
        public string MaBaiKiemTra { get; set; }
        public string Ten { get; set; }          // "Giữa khóa (40%)"
        public decimal ThangDiem { get; set; }   // điểm tối đa, ví dụ 10
        public decimal BuocDiem { get; set; }    // ví dụ 0.5 thì chỉ nhập được 6, 6.5, 7...
        public decimal TrongSo { get; set; }     // phần trăm, ví dụ 40
    }

    // Một học viên trong bảng điểm
    public class DongDiem
    {
        public string MaGhiDanh { get; set; }
        public string MaHV { get; set; }
        public string HoTen { get; set; }
        // Diem[i] là điểm của bài kiểm tra thứ i (cùng thứ tự với danh sách CotDiem).
        // decimal? nghĩa là được phép để trống (null) khi chưa nhập điểm.
        public decimal?[] Diem { get; set; }
        public decimal? TongKet { get; set; }
        public string XepLoai { get; set; }
        public string ChuyenCan { get; set; }   // tỷ lệ chuyên cần, ví dụ "75%"
    }

    // Cả bảng điểm của một lớp: thông tin lớp + các cột + các dòng
    public class BangDiemDTO
    {
        public ThongTinLop Lop { get; set; }
        public List<CotDiem> Cot { get; set; }
        public List<DongDiem> Dong { get; set; }
    }

    // Thông tin hiện trên form Nhận xét học viên
    public class NhanXetDTO
    {
        public string MaGhiDanh { get; set; }
        public string HocVien { get; set; }        // "HV000014 - Đoàn Thiên Ý (lớp L04)"
        public string KetQua { get; set; }         // "5.9 - Đạt" (điểm tổng kết - xếp loại)
        public string MaGVPhuTrach { get; set; }
        public string DiemManh { get; set; }
        public string DiemYeu { get; set; }
        public string MaKhoaHocDeXuat { get; set; }
    }
}
