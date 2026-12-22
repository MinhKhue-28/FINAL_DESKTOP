using System.Windows.Forms;

namespace FINAL_DESKTOP.Common
{
    // Tên chức năng theo thứ tự UC01 đến UC14.
    public enum ChucNang
    {
        HocVien = 1, KhoaHoc, LopHoc, LichHoc, GhiDanh, NhanSu, PhongHoc,
        ChuyenCan, KetQua, TuyenSinh, BaoCao, DangNhap, DangKy, PhanQuyen
    }

    public static class PhanQuyen
    {
        public static bool DuocPhep(string vaiTro, ChucNang muc)
        {
            switch (muc)
            {
                case ChucNang.DangNhap:
                case ChucNang.DangKy:
                    return true;
                case ChucNang.HocVien:
                case ChucNang.GhiDanh:
                case ChucNang.TuyenSinh:
                    return vaiTro == "QL" || vaiTro == "TV";
                case ChucNang.KhoaHoc:
                case ChucNang.BaoCao:
                    return vaiTro == "QL";
                case ChucNang.LopHoc:
                case ChucNang.LichHoc:
                case ChucNang.KetQua:
                    return vaiTro == "QL" || vaiTro == "TV" || vaiTro == "GV";
                case ChucNang.NhanSu:
                case ChucNang.ChuyenCan:
                    return vaiTro == "QL" || vaiTro == "GV";
                case ChucNang.PhongHoc:
                    return vaiTro == "KT";
                case ChucNang.PhanQuyen:
                    return vaiTro == "AD";
                default:
                    return false;
            }
        }

        // Kiểm tra trước khi mở màn hình để không tải dữ liệu ngoài quyền.
        public static bool KiemTra(string vaiTro, ChucNang muc)
        {
            if (DuocPhep(vaiTro, muc)) return true;
            MessageBox.Show("Bạn không có quyền truy cập chức năng này.",
                "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}
