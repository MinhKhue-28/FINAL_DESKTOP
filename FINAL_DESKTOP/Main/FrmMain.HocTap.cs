using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocTap;

namespace FINAL_DESKTOP.Main
{
    // Mở module Học tập trong vùng nội dung (tách file riêng để không sửa chung FrmMain.cs với các nhánh khác)
    public partial class FrmMain
    {
        private ucHocTap mdHocTap;

        private void HocTap_Click(object sender, EventArgs e)
        {
            if (taiKhoan == null) return;
            DongDoiMatKhau();
            pnlThongTin.Hide();
            if (mdHocTap == null || mdHocTap.IsDisposed)
            {
                mdHocTap = new ucHocTap(taiKhoan) { Dock = DockStyle.Fill };
                pnlNoiDung.Controls.Add(mdHocTap);
                // về Trang chủ hoặc mở Thông tin tài khoản thì ẩn module
                EventHandler an = (s, a) => mdHocTap.Hide();
                icoLogo.Click += an;
                lblLogo.Click += an;
                mnuThongTin.Click += an;
                mnuDoiMatKhau.Click += an;
            }
            mdHocTap.Show();
            mdHocTap.BringToFront();
        }
    }
}
