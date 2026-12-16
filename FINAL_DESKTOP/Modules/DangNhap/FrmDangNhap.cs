using System;
using System.Linq;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.DangKy;
using System.Windows.Forms;

namespace FINAL_DESKTOP.Modules.DangNhap
{
    public partial class FrmDangNhap : Form
    {
        const int SoLanToiDa = 5;
        const int PhutKhoa = 15;
        DateTime khoaDen;

        public FrmDangNhap()
        {
            InitializeComponent();
        }


        // ẩn hiện mk
        private void btnHien_Click(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !txtMatKhau.UseSystemPasswordChar;
            btnHien.Text = txtMatKhau.UseSystemPasswordChar ? "Hiện" : "Ẩn";
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            Hide();
            using (FrmDangKy f = new FrmDangKy())
            {
                if (f.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(f.TenDangNhapDaDangKy))
                    txtTenDangNhap.Text = f.TenDangNhapDaDangKy;
            }
            Show();
            txtTenDangNhap.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string ten = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (ten == "" || matKhau == "")
            {
                lblThongBao.Text = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return;
            }

            btnDangNhap.Enabled = false;
            txtMatKhau.Clear();
            txtMatKhau.UseSystemPasswordChar = true;
            btnHien.Text = "Hiện";

            lblThongBao.Text = "";

            TaiKhoan nguoiDung;
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    // tìm tài khoản theo tên
                    TaiKhoan tk = db.TaiKhoans.Include("VaiTro")
                        .Include("NhanViens").Include("GiaoViens")
                        .FirstOrDefault(t => t.TenDangNhap == ten);
                    if (tk == null)
                    {
                        HienLoi("Đăng nhập không thành công.\r\nVui lòng kiểm tra thông tin và thử lại.");
                        return;
                    }

                    // kiểm tra thời gian khóa
                    if (tk.KhoaDen > DateTime.Now)
                    {
                        KhoaTamThoi(tk.KhoaDen.Value);
                        return;
                    }

                    // hết thời gian khóa thì bắt đầu đếm lại
                    if (tk.KhoaDen != null)
                    {
                        tk.KhoaDen = null;
                        tk.SoLanDangNhapSai = 0;
                    }

                    // Ktra mk, nếu sai thì tăng số lần sai trong sql
                    if (!MatKhau.KiemTraMatKhau(matKhau, tk.MatKhauHash))
                    {
                        tk.SoLanDangNhapSai++;
                        bool biKhoa = tk.SoLanDangNhapSai >= SoLanToiDa;
                        if (biKhoa)
                            tk.KhoaDen = DateTime.Now.AddMinutes(PhutKhoa);

                        db.SaveChanges();
                        if (biKhoa)
                            KhoaTamThoi(tk.KhoaDen.Value);
                        else
                            HienLoi("Đăng nhập không thành công.\r\nVui lòng kiểm tra thông tin và thử lại.");
                        return;
                    }

                    // nếu đúng thì ktra trạng thái
                    if (tk.TrangThai != "Hoạt động")
                    {
                        HienLoi("Tài khoản " + tk.TrangThai.ToLower() + ".");
                        return;
                    }

                    // Đăng nhập đc thì xóa số lần sai
                    tk.SoLanDangNhapSai = 0;
                    tk.KhoaDen = null;
                    db.SaveChanges();
                    lblThongBao.Text = "";
                    nguoiDung = tk;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                HienLoi("Không thể kiểm tra tài khoản. Vui lòng liên hệ quản trị viên.");
                return;
            }
            finally
            {
                if (!tmrKhoa.Enabled)
                    btnDangNhap.Enabled = true;
            }
            Hide();
            using (FINAL_DESKTOP.Main.FrmMain f = new FINAL_DESKTOP.Main.FrmMain(nguoiDung))
                f.ShowDialog();
            Show();
            txtTenDangNhap.Focus();
        }

        private void HienLoi(string thongBao)
        {
            lblThongBao.Text = thongBao;
            txtMatKhau.Focus();
        }

        private void KhoaTamThoi(DateTime thoiDiemMoKhoa)
        {
            khoaDen = thoiDiemMoKhoa;
            int phutConLai = (int)Math.Ceiling((khoaDen - DateTime.Now).TotalMinutes);
            lblThongBao.Text = "Tài khoản bị tạm khóa.\r\nVui lòng thử lại sau " + phutConLai + " phút.";

            btnDangKy.Enabled = false;
            btnDangNhap.Enabled = false;
            txtMatKhau.Enabled = false;
            btnHien.Enabled = false;
            tmrKhoa.Start();
        }

        // Mỗi giây kiểm tra một lần xem còn khóa ko
        private void tmrKhoa_Tick(object sender, EventArgs e)
        {
            if (DateTime.Now < khoaDen)
                return;

            tmrKhoa.Stop();
            btnDangKy.Enabled = true;
            btnDangNhap.Enabled = true;
            txtMatKhau.Enabled = true;
            btnHien.Enabled = true;
            lblThongBao.Text = "";
            txtMatKhau.Focus();
        }

    }
}
