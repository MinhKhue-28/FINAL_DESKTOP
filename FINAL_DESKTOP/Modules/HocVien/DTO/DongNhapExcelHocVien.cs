
namespace FINAL_DESKTOP.Modules.HocVien.DTO
{
    // 1 dòng đọc từ file Excel khi nhập học viên: dòng số mấy, dữ liệu học viên, hợp lệ hay không và lý do
    public class DongNhapExcelHocVien
    {
        // Số dòng trong file Excel, để báo "dòng 5 bị lỗi..."
        public int SoDong { get; set; }
        public HocVienDTO HocVien { get; set; }
        public string NgaySinhHienThi { get; set; }
        // Dòng hợp lệ mới được nhập vào DB; KetQua ghi lý do lỗi hoặc kết quả nhập
        public bool HopLe { get; set; }
        public string KetQua { get; set; }
    }
}
