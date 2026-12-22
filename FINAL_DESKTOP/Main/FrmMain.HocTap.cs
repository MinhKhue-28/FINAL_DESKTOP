using System;
using FINAL_DESKTOP.Common;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocTap;

namespace FINAL_DESKTOP.Main
{
    // Mở module Học tập trong vùng nội dung của FrmMain.
    // Tách file riêng (partial class) để không sửa chung FrmMain.cs với nhánh của bạn khác.
    public partial class FrmMain
    {
        ucHocTap mdHocTap;

        // Designer gắn sự kiện Click của nút Học tập vào hàm này
        private void HocTap_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.KiemTra(taiKhoan?.MaVaiTro, ChucNang.KetQua)) return;
            DongDoiMatKhau();
            pnlThongTin.Hide();

            // Lần đầu bấm thì tạo module và thêm vào panel nội dung; các lần sau chỉ hiện lại
            if (mdHocTap == null || mdHocTap.IsDisposed)
            {
                mdHocTap = new ucHocTap(taiKhoan);
                mdHocTap.Dock = DockStyle.Fill;
                pnlNoiDung.Controls.Add(mdHocTap);

                // Về Trang chủ hoặc mở Thông tin tài khoản thì ẩn module
                icoLogo.Click += AnHocTap;
                lblLogo.Click += AnHocTap;
                mnuThongTin.Click += AnHocTap;
                mnuDoiMatKhau.Click += AnHocTap;
            }
            mdHocTap.Show();
            mdHocTap.BringToFront();
        }

        private void AnHocTap(object sender, EventArgs e)
        {
            mdHocTap.Hide();
        }
    }
}
