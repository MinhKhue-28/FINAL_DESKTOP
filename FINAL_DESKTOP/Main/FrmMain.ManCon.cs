using System;
using System.Windows.Forms;

namespace FINAL_DESKTOP.Main
{
    // Ghi danh, Nhân sự (Thư), Giảng dạy (Băng) và Báo cáo (Thịnh) được viết thành Form riêng.
    // File này đặt các Form đó vào vùng nội dung của Trang chủ, để không bật thành cửa sổ riêng.
    // Làm ở đây để không phải sửa code trong file của các bạn.
    public partial class FrmMain
    {
        // Form con đang nằm trong vùng nội dung
        private Form manCon;

        private void HienTrongTrangChu(Form form)
        {
            // Mỗi lần bấm menu thì tạo màn mới, nên dữ liệu luôn là mới nhất
            DongManCon(null, EventArgs.Empty);
            DongDoiMatKhau();
            pnlThongTin.Hide();

            // Màn của Thư có menu và thanh tiêu đề riêng, trùng với Trang chủ nên ẩn đi
            foreach (Control c in form.Controls)
                if (c.Name == "pnlMenu" || c.Name == "pnlTieuDe")
                    c.Hide();

            // Form muốn nằm trong Panel thì phải tắt TopLevel và bỏ viền cửa sổ
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.WindowState = FormWindowState.Normal;
            form.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(form);
            form.Show();
            form.BringToFront();
            manCon = form;
        }

        // Màn Giảng dạy đặt vị trí cố định nên bị dồn sang trái khi màn hình rộng.
        // Kéo giãn cả form theo chiều ngang cho vừa vùng nội dung, chỉ đổi vị trí và độ rộng, chiều cao giữ nguyên.
        private void DanTrai(Form form)
        {
            float tyLe = (float)pnlNoiDung.ClientSize.Width / form.ClientSize.Width;
            if (tyLe > 1)
                form.Scale(new System.Drawing.SizeF(tyLe, 1));

            // Các cột trong 3 bảng chia đều cho hết chiều ngang
            foreach (string ten in new[] { "dgvKhoaHoc", "dgvLop", "dgvLichHoc" })
                foreach (DataGridView bang in form.Controls.Find(ten, true))
                    bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Về Trang chủ hoặc mở Thông tin tài khoản thì đóng màn con (gắn sự kiện ở constructor)
        private void DongManCon(object sender, EventArgs e)
        {
            if (manCon != null)
                manCon.Close();
            manCon = null;
        }
    }
}
