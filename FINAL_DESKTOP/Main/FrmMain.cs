using System;
using System.Linq;
using System.Security.Cryptography;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.HocVien.GUI;
using FINAL_DESKTOP.Modules.PhongHoc.GUI;
using System.Windows.Forms;

namespace FINAL_DESKTOP.Main
{
    public partial class FrmMain : Form
    {
        private TaiKhoan taiKhoan;
        private UcHocVien ucHocVien;
        private UcPhongHoc ucPhongHoc;

        public FrmMain()
        {
            InitializeComponent();
            pnlTaiKhoan.Enabled = false;
        }

        public FrmMain(TaiKhoan tk) : this()
        {
            taiKhoan = tk;
            pnlTaiKhoan.Enabled = true;
            lblTen.Text = tk.HoTen;
            lblVaiTro.Text = tk.VaiTro.TenVaiTro;
            DienThongTin();
        }

        private void TaiKhoan_Click(object sender, EventArgs e)
        {
            cmsTaiKhoan.Show(pnlTaiKhoan, 0, pnlTaiKhoan.Height);
        }

        private void TrangChu_Click(object sender, EventArgs e)
        {
            ucHocVien?.Hide();
            ucPhongHoc?.Hide();
            DongDoiMatKhau();
            pnlThongTin.Hide();
        }

        private void HocVien_Click(object sender, EventArgs e)
        {
            DongDoiMatKhau();
            pnlThongTin.Hide();
            if (ucHocVien == null)
            {
                string maNVLap = taiKhoan?.NhanViens.FirstOrDefault()?.MaNV;
                ucHocVien = new UcHocVien(maNVLap) { Dock = DockStyle.Fill };
                pnlNoiDung.Controls.Add(ucHocVien);
            }
            ucHocVien.Show();
            ucHocVien.BringToFront();
        }

        private void PhongHoc_Click(object sender, EventArgs e)
        {
            DongDoiMatKhau();
            pnlThongTin.Hide();
            if (ucPhongHoc == null)
            {
                ucPhongHoc = new UcPhongHoc(taiKhoan) { Dock = DockStyle.Fill };
                pnlNoiDung.Controls.Add(ucPhongHoc);
            }
            ucPhongHoc.Show();
            ucPhongHoc.BringToFront();
        }

        private void DongDoiMatKhau()
        {
            pnlNoiDung.AutoScrollPosition = System.Drawing.Point.Empty;
            pnlDoiMatKhau.Hide();
            txtCu.Clear();
            txtMoi.Clear();
            txtNhapLai.Clear();
            lblLoi.Text = "";
        }

        private void ThongTin_Click(object sender, EventArgs e)
        {
            ucHocVien?.Hide();
            ucPhongHoc?.Hide();
            DongDoiMatKhau();
            pnlThongTin.Show();
        }

        // lấy mã theo hồ sơ liên kết với tk
        private void DienThongTin()
        {
            lblHoTen.Text = taiKhoan.HoTen;
            NhanVien nv = taiKhoan.NhanViens.FirstOrDefault();
            GiaoVien gv = taiKhoan.GiaoViens.FirstOrDefault();
            if (gv != null && (taiKhoan.MaVaiTro == "GV" || nv == null))
            {
                lblMuc0.Text = "Mã giáo viên";
                lblMa.Text = gv.MaGV;
            }
            else if (nv != null)
            {
                lblMuc0.Text = "Mã nhân viên";
                lblMa.Text = nv.MaNV;
            }
            else
            {
                lblMuc0.Text = "Mã tài khoản";
                lblMa.Text = taiKhoan.MaTaiKhoan;
            }
            lblChucVu.Text = lblVaiTro.Text;
            lblSDT.Text = taiKhoan.SDT;
            lblEmail.Text = taiKhoan.Email;
            lblTrangThai.Text = taiKhoan.TrangThai;
            if (taiKhoan.TrangThai == "Hoạt động")
                lblTrangThai.Text = "Đang hoạt động";
        }

        private void DoiMatKhau_Click(object sender, EventArgs e)
        {
            ucHocVien?.Hide();
            ucPhongHoc?.Hide();
            pnlThongTin.Show();
            pnlDoiMatKhau.Show();
            pnlNoiDung.ScrollControlIntoView(pnlDoiMatKhau);
            txtCu.Focus();
        }

        private void Luu_Click(object sender, EventArgs e)
        {
            if (txtCu.Text == "" || string.IsNullOrWhiteSpace(txtMoi.Text) || txtNhapLai.Text == "")
            {
                lblLoi.Text = "Vui lòng nhập đủ ba ô mật khẩu.";
                return;
            }
            if (txtMoi.Text != txtNhapLai.Text)
            {
                lblLoi.Text = "Mật khẩu nhập lại chưa khớp.";
                return;
            }
            if (txtCu.Text == txtMoi.Text)
            {
                lblLoi.Text = "Mật khẩu mới phải khác mật khẩu hiện tại.";
                return;
            }

            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    TaiKhoan tk = db.TaiKhoans.Find(taiKhoan.MaTaiKhoan);
                    if (tk == null || tk.TrangThai != "Hoạt động" || tk.KhoaDen > DateTime.Now)
                    {
                        lblLoi.Text = "Tài khoản hiện không thể đổi mật khẩu.";
                        return;
                    }
                    if (!MatKhau.KiemTraMatKhau(txtCu.Text, tk.MatKhauHash))
                    {
                        lblLoi.Text = "Mật khẩu hiện tại chưa đúng.";
                        return;
                    }
                    tk.MatKhauHash = BamMatKhau(txtMoi.Text);
                    db.SaveChanges();
                }
                DongDoiMatKhau();
                MessageBox.Show("Đã đổi mật khẩu.", "Tài khoản");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                lblLoi.Text = "Không thể lưu mật khẩu. Vui lòng thử lại.";
            }
        }

        // băm mk mới
        private string BamMatKhau(string matKhau)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var bam = new Rfc2898DeriveBytes(matKhau, salt, 600000, HashAlgorithmName.SHA256))
            {
                return "PBKDF2-SHA256$600000$" + Convert.ToBase64String(salt)
                    + "$" + Convert.ToBase64String(bam.GetBytes(32));
            }
        }

        private void DangXuat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
