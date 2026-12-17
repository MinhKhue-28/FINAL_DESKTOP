using System;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.GhiDanh.GUI;
// Trong namespace FINAL_DESKTOP.Modules.GhiDanh, chữ "GhiDanh" bị hiểu là namespace,
// nên đặt tên khác cho bảng GhiDanh của Entity Framework
using GhiDanhEF = FINAL_DESKTOP.Data.EntityFramework.GhiDanh;

namespace FINAL_DESKTOP.Modules.GhiDanh
{
    public partial class frmGhiDanh : Form
    {
        // Mã nhân viên đang đăng nhập (dùng cho GhiDanh.MaNVLap và PhieuThu.MaNVThu)
        public string MaNV;

        public frmGhiDanh()
        {
            InitializeComponent();
            HienManHinh(new ucDanhSachGhiDanh());   // mở form thì hiện màn hình Danh sách ghi danh
        }

        // Mở form từ màn hình đăng nhập: new frmGhiDanh(taiKhoan)
        public frmGhiDanh(TaiKhoan tk) : this()
        {
            NhanVien nv = tk.NhanViens.FirstOrDefault();
            if (nv != null)
                MaNV = nv.MaNV;
        }

        // Đổi màn hình trong vùng trắng bên phải (pnlNoiDung).
        // Các UserControl gọi: ((frmGhiDanh)FindForm()).HienManHinh(new ucXxx());
        public void HienManHinh(UserControl uc)
        {
            pnlNoiDung.Controls.Clear();   // bỏ màn hình cũ
            uc.Dock = DockStyle.Fill;      // lấp đầy vùng bên phải
            pnlNoiDung.Controls.Add(uc);
        }

        // ---------------- Hàm dùng chung cho các màn hình ----------------

        // Số tiền 1 phiếu thu được cộng (+) hay trừ (-) vào "đã thu"
        // Thu học phí, Điều chỉnh tăng: cộng | Điều chỉnh giảm, Hủy: trừ
        public static int TienCuaPhieu(PhieuThu pt)
        {
            if (pt.TrangThaiPhieu != "Hợp lệ")
                return 0;
            if (pt.LoaiPhieu == "Điều chỉnh giảm" || pt.LoaiPhieu == "Hủy")
                return -pt.SoTien;
            return pt.SoTien;
        }

        // Đã thu của 1 đợt đóng
        public static int DaThuCuaDot(DotDongHocPhi dot)
        {
            return dot.PhieuThus.Sum(pt => TienCuaPhieu(pt));
        }

        // Đã thu của 1 ghi danh (cộng tất cả các đợt)
        public static int DaThuCuaGhiDanh(GhiDanhEF gd)
        {
            return gd.DotDongHocPhis.Sum(dot => DaThuCuaDot(dot));
        }

    }
}
