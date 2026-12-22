using System;
using FINAL_DESKTOP.Common;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.TuyenSinh;

namespace FINAL_DESKTOP.Main
{
    // Mở module Tuyển sinh trong vùng nội dung của FrmMain.
    // Tách file riêng (partial class) để không sửa chung FrmMain.cs với nhánh của bạn khác.
    public partial class FrmMain
    {
        ucTuyenSinh mdTuyenSinh;

        // Designer gắn sự kiện Click của nút Tuyển sinh vào hàm này
        private void TuyenSinh_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.KiemTra(taiKhoan?.MaVaiTro, ChucNang.TuyenSinh)) return;
            DongDoiMatKhau();
            pnlThongTin.Hide();

            // Lần đầu bấm thì tạo module và thêm vào panel nội dung; các lần sau chỉ hiện lại
            if (mdTuyenSinh == null || mdTuyenSinh.IsDisposed)
            {
                mdTuyenSinh = new ucTuyenSinh(taiKhoan);
                mdTuyenSinh.Dock = DockStyle.Fill;
                pnlNoiDung.Controls.Add(mdTuyenSinh);

                // Về Trang chủ hoặc mở Thông tin tài khoản thì ẩn module
                icoLogo.Click += AnTuyenSinh;
                lblLogo.Click += AnTuyenSinh;
                mnuThongTin.Click += AnTuyenSinh;
                mnuDoiMatKhau.Click += AnTuyenSinh;
            }
            mdTuyenSinh.Show();
            mdTuyenSinh.BringToFront();
        }

        private void AnTuyenSinh(object sender, EventArgs e)
        {
            mdTuyenSinh.Hide();
        }
    }
}
