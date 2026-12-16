using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.TuyenSinh;

namespace FINAL_DESKTOP.Main
{
    // Mở module Tuyển sinh trong vùng nội dung (tách file riêng để không sửa chung FrmMain.cs với các nhánh khác)
    public partial class FrmMain
    {
        private ucTuyenSinh mdTuyenSinh;

        private void TuyenSinh_Click(object sender, EventArgs e)
        {
            if (taiKhoan == null) return;
            DongDoiMatKhau();
            pnlThongTin.Hide();
            if (mdTuyenSinh == null || mdTuyenSinh.IsDisposed)
            {
                mdTuyenSinh = new ucTuyenSinh(taiKhoan) { Dock = DockStyle.Fill };
                pnlNoiDung.Controls.Add(mdTuyenSinh);
                // về Trang chủ hoặc mở Thông tin tài khoản thì ẩn module
                EventHandler an = (s, a) => mdTuyenSinh.Hide();
                icoLogo.Click += an;
                lblLogo.Click += an;
                mnuThongTin.Click += an;
                mnuDoiMatKhau.Click += an;
            }
            mdTuyenSinh.Show();
            mdTuyenSinh.BringToFront();
        }
    }
}
