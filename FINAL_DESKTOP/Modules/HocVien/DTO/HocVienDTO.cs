using System;

namespace FINAL_DESKTOP.Modules.HocVien.DTO
{
    // Gói thông tin 1 học viên để chuyền qua lại giữa GUI, BLL và DAL (các cột giống bảng HocVien)
    public class HocVienDTO
    {
        public string MaHV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string TrinhDoDauVao { get; set; }
        public string MucTieuHoc { get; set; }
        // Thông tin phụ huynh (có thể để trống nếu học viên đã đủ tuổi)
        public string TenPH { get; set; }
        public string SDTPH { get; set; }
        public string QuanHePH { get; set; }
        public string TrangThaiHoSo { get; set; }
        public DateTime NgayLapHoSo { get; set; }
        // Mã nhân viên đã lập hồ sơ
        public string MaNVLap { get; set; }
    }
}
