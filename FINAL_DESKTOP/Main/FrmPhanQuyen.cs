using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Main
{
    // UC14 chỉ đổi vai trò, không thay đổi trạng thái tài khoản.
    internal sealed class FrmPhanQuyen : Form
    {
        private readonly string maAdmin;
        private readonly ComboBox taiKhoan = new ComboBox();
        private readonly ComboBox vaiTro = new ComboBox();
        private readonly Label hienTai = new Label { AutoSize = true };

        public FrmPhanQuyen(string maAdmin)
        {
            this.maAdmin = maAdmin;
            Text = "Phân quyền";
            Font = new Font("Segoe UI", 11);
            BackColor = Color.White;
            ClientSize = new Size(540, 340);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;

            var xanh = Color.FromArgb(33, 62, 115);
            var tieuDe = new Label { Text = "PHÂN QUYỀN TÀI KHOẢN", AutoSize = true,
                Font = new Font(Font, FontStyle.Bold), ForeColor = xanh, Left = 24, Top = 20 };
            var luu = new Button { Text = "Lưu thay đổi", BackColor = xanh, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Left = 351, Top = 280, Width = 160, Height = 40 };
            taiKhoan.DropDownStyle = vaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            taiKhoan.SetBounds(28, 91, 483, 32);
            hienTai.Location = new Point(24, 135);
            vaiTro.SetBounds(28, 200, 483, 32);
            Controls.AddRange(new Control[] { tieuDe, taiKhoan, hienTai, vaiTro, luu,
                new Label { Text = "Tài khoản đang hoạt động", AutoSize = true, Left = 24, Top = 61 },
                new Label { Text = "Vai trò mới", AutoSize = true, Left = 24, Top = 171 },
                new Label { Text = "Có hiệu lực từ lần đăng nhập tiếp theo.", AutoSize = true, Left = 24, Top = 243 } });
            Shown += (s, e) => TaiDanhSach();
            taiKhoan.SelectedIndexChanged += (s, e) =>
            {
                var tk = taiKhoan.SelectedItem as TaiKhoan;
                hienTai.Text = "Vai trò hiện tại: " + (tk?.VaiTro?.TenVaiTro ?? "Chưa phân quyền");
                vaiTro.SelectedIndex = -1;
            };
            luu.Click += Luu;
        }

        private void TaiDanhSach()
        {
            try
            {
                using (var db = new QLTTEntities())
                {
                    if (!db.TaiKhoans.Any(t => t.MaTaiKhoan == maAdmin &&
                        t.TrangThai == "Hoạt động" && t.MaVaiTro == "AD"))
                    {
                        MessageBox.Show("Bạn không có quyền truy cập chức năng này.");
                        Close();
                        return;
                    }

                    // Không để Admin tự mất quyền quản trị.
                    db.Configuration.LazyLoadingEnabled = false;
                    taiKhoan.DisplayMember = "TenDangNhap";
                    taiKhoan.DataSource = db.TaiKhoans.Include("VaiTro")
                        .Where(t => t.TrangThai == "Hoạt động" && t.MaTaiKhoan != maAdmin)
                        .OrderBy(t => t.TenDangNhap).ToList();
                    vaiTro.DisplayMember = "TenVaiTro";
                    vaiTro.ValueMember = "MaVaiTro";
                    string[] ma = { "AD", "QL", "TV", "GV", "KT" };
                    vaiTro.DataSource = db.VaiTroes.Where(v => ma.Contains(v.MaVaiTro))
                        .OrderBy(v => v.TenVaiTro).ToList();
                    vaiTro.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Không tải được danh sách tài khoản. Hãy kiểm tra kết nối SQL Server.");
                Close();
            }
        }

        private void Luu(object sender, EventArgs e)
        {
            var tk = taiKhoan.SelectedItem as TaiKhoan;
            string maMoi = vaiTro.SelectedValue as string;
            if (tk == null || maMoi == null || tk.MaVaiTro == maMoi)
            {
                MessageBox.Show("Hãy chọn tài khoản và một vai trò khác vai trò hiện tại.");
                return;
            }
            if (MessageBox.Show("Đổi vai trò của " + tk.TenDangNhap + " thành " + vaiTro.Text + "?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (var db = new QLTTEntities())
                {
                    // Kiểm tra lại cả hai tài khoản ngay lúc ghi để tránh lưu dữ liệu cũ.
                    int soDong = db.Database.ExecuteSqlCommand(@"
                        UPDATE dbo.TaiKhoan SET MaVaiTro = @p0
                        WHERE MaTaiKhoan = @p1 AND MaTaiKhoan <> @p2 AND TrangThai = N'Hoạt động'
                          AND ISNULL(MaVaiTro, '') = @p3
                          AND EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE MaTaiKhoan = @p2
                                      AND MaVaiTro = 'AD' AND TrangThai = N'Hoạt động')",
                        maMoi, tk.MaTaiKhoan, maAdmin, tk.MaVaiTro ?? "");
                    MessageBox.Show(soDong == 1 ? "Đã đổi vai trò. Tài khoản cần đăng nhập lại."
                        : "Quyền hoặc thông tin tài khoản đã thay đổi. Hãy kiểm tra lại.");
                }
                TaiDanhSach();
            }
            catch (Exception)
            {
                MessageBox.Show("Không lưu được vai trò. Hãy kiểm tra tài khoản và kết nối SQL Server.");
            }
        }
    }
}
