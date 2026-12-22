using System;
using System.Windows.Forms;

namespace FINAL_DESKTOP.Main
{
    // Màn Ghi danh và Nhân sự (Thư) là cửa sổ riêng, có menu trái giống Trang chủ nhưng nút chưa gắn chức năng.
    // File này nối menu đó: bấm nút nào thì đóng cửa sổ đang mở rồi bấm giúp nút cùng tên ở Trang chủ.
    // Làm ở đây để không phải sửa code trong file của Thư.
    public partial class FrmMain
    {
        private void MoManCoMenu(Form form)
        {
            // Hiện đúng tên và vai trò người đang đăng nhập thay cho chữ mẫu
            foreach (Control c in form.Controls.Find("lblTen", true))
                c.Text = lblTen.Text;
            foreach (Control c in form.Controls.Find("lblVaiTro", true))
                c.Text = lblVaiTro.Text;

            // Các nút ở Trang chủ, bên cửa sổ con đặt tên y hệt
            Control[] dsNut =
            {
                btnGhiDanh, icoGhiDanh, btnHocTap, icoHocTap, btnNhanSu, icoNhanSu,
                btnTuyenSinh, icoTuyenSinh, btnPhongHoc, icoPhongHoc, btnHocVien, icoHocVien,
                btnGiangDay, icoGiangDay, btnBaoCao, icoBaoCao, btnDangXuat, icoDangXuat,
                icoLogo, lblLogo, icoNguoi, lblTen, lblVaiTro, icoMo
            };

            Control nutDaBam = null;
            foreach (Control nut in dsNut)
                foreach (Control nutCon in form.Controls.Find(nut.Name, true))
                    nutCon.Click += delegate
                    {
                        nutDaBam = nut;
                        form.Close();
                    };

            form.ShowDialog(this);

            // Đóng xong mới mở màn tiếp theo. Bấm X hoặc không chọn gì thì ở lại Trang chủ
            if (nutDaBam != null)
                BeginInvoke(new Action(delegate { InvokeOnClick(nutDaBam, EventArgs.Empty); }));
        }
    }
}
