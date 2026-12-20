using System;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Modules.DangKy
{
    public partial class FrmDangKy : Form
    {
        public string TenDangNhapDaDangKy { get; private set; }

        public FrmDangKy()
        {
            InitializeComponent();
        }

        private void btnHienMatKhau_Click(object sender, EventArgs e)
        {
            ChuyenTrangThaiHienMatKhau(txtMatKhau, btnHienMatKhau);
        }

        private void btnHienXacNhan_Click(object sender, EventArgs e)
        {
            ChuyenTrangThaiHienMatKhau(txtXacNhanMatKhau, btnHienXacNhan);
        }

        private void ChuyenTrangThaiHienMatKhau(TextBox oNhap, Button nut)
        {
            oNhap.UseSystemPasswordChar = !oNhap.UseSystemPasswordChar;
            nut.Text = oNhap.UseSystemPasswordChar ? "Hiện" : "Ẩn";
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            lblThongBao.Text = "";

            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;
            string xacNhan = txtXacNhanMatKhau.Text;
            string hoTen = txtHoTen.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (!KiemTraDuLieu(tenDangNhap, matKhau, xacNhan, hoTen, sdt, email, out string loi, out Control oLoi))
            {
                HienLoi(loi, oLoi);
                return;
            }

            btnDangKy.Enabled = false;
            btnQuayLai.Enabled = false;
            bool thanhCong = false;

            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    var taiKhoanTrung = db.TaiKhoans
                        .Where(t => t.TenDangNhap == tenDangNhap || t.SDT == sdt || t.Email == email)
                        .Select(t => new { t.TenDangNhap, t.SDT, t.Email })
                        .FirstOrDefault();

                    if (taiKhoanTrung != null)
                    {
                        if (string.Equals(taiKhoanTrung.TenDangNhap, tenDangNhap, StringComparison.OrdinalIgnoreCase))
                        {
                            HienLoi("Tên đăng nhập đã tồn tại.", txtTenDangNhap);
                            return;
                        }
                        if (taiKhoanTrung.SDT == sdt)
                        {
                            HienLoi("Số điện thoại đã được sử dụng cho tài khoản khác.", txtSDT);
                            return;
                        }
                        HienLoi("Email đã được sử dụng cho tài khoản khác.", txtEmail);
                        return;
                    }

                    TaiKhoan taiKhoanMoi = new TaiKhoan
                    {
                        MaTaiKhoan = TaoMaTaiKhoanMoi(db),
                        MaVaiTro = null,
                        TenDangNhap = tenDangNhap,
                        MatKhauHash = MatKhau.BamMatKhau(matKhau),
                        HoTen = hoTen,
                        SDT = sdt,
                        Email = email,
                        TrangThai = "Chờ kích hoạt",
                        SoLanDangNhapSai = 0,
                        KhoaDen = null,
                        NgayKichHoat = null,
                        NgayTao = DateTime.Now
                    };

                    db.TaiKhoans.Add(taiKhoanMoi);
                    db.SaveChanges();
                    thanhCong = true;
                    TenDangNhapDaDangKy = tenDangNhap;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                HienLoi("Không thể đăng ký tài khoản. Vui lòng thử lại hoặc liên hệ quản trị viên.", null);
                return;
            }
            finally
            {
                if (!thanhCong)
                {
                    btnDangKy.Enabled = true;
                    btnQuayLai.Enabled = true;
                }
            }

            ChuyenSangTrangThaiThanhCong();
        }

        private string TaoMaTaiKhoanMoi(QLTTEntities db)
        {
            var danhSachMa = db.TaiKhoans
                .Where(t => t.MaTaiKhoan.StartsWith("TK"))
                .Select(t => t.MaTaiKhoan)
                .ToList();

            int soLonNhat = 0;
            foreach (string ma in danhSachMa)
            {
                if (ma.Length > 2 && int.TryParse(ma.Substring(2), out int so) && so > soLonNhat)
                    soLonNhat = so;
            }

            return "TK" + (soLonNhat + 1).ToString("D2");
        }

        private bool KiemTraDuLieu(
            string tenDangNhap,
            string matKhau,
            string xacNhan,
            string hoTen,
            string sdt,
            string email,
            out string loi,
            out Control oLoi)
        {
            if (tenDangNhap == "" || string.IsNullOrWhiteSpace(matKhau) || xacNhan == ""
                || hoTen == "" || sdt == "" || email == "")
            {
                loi = "Vui lòng nhập đầy đủ tất cả thông tin bắt buộc.";
                oLoi = TimONhapTrongDauTien();
                return false;
            }

            if (tenDangNhap.Any(char.IsWhiteSpace) || !tenDangNhap.All(c => c <= 127))
            {
                loi = "Tên đăng nhập không được chứa khoảng trắng hoặc ký tự có dấu.";
                oLoi = txtTenDangNhap;
                return false;
            }

            if (matKhau != xacNhan)
            {
                loi = "Mật khẩu xác nhận chưa khớp.";
                oLoi = txtXacNhanMatKhau;
                return false;
            }

            if (!Regex.IsMatch(sdt, @"^0\d{9}$"))
            {
                loi = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.";
                oLoi = txtSDT;
                return false;
            }

            if (!EmailHopLe(email))
            {
                loi = "Email không đúng định dạng.";
                oLoi = txtEmail;
                return false;
            }

            loi = "";
            oLoi = null;
            return true;
        }

        private Control TimONhapTrongDauTien()
        {
            if (txtTenDangNhap.Text.Trim() == "") return txtTenDangNhap;
            if (string.IsNullOrWhiteSpace(txtMatKhau.Text)) return txtMatKhau;
            if (txtXacNhanMatKhau.Text == "") return txtXacNhanMatKhau;
            if (txtHoTen.Text.Trim() == "") return txtHoTen;
            if (txtSDT.Text.Trim() == "") return txtSDT;
            return txtEmail;
        }

        private bool EmailHopLe(string email)
        {
            if (email.Any(char.IsWhiteSpace) || !email.All(c => c <= 127))
                return false;

            try
            {
                MailAddress diaChi = new MailAddress(email);
                return diaChi.Address == email && email.Contains(".");
            }
            catch
            {
                return false;
            }
        }

        private void HienLoi(string thongBao, Control oLoi)
        {
            lblThongBao.Text = thongBao;
            oLoi?.Focus();
        }

        private void ChuyenSangTrangThaiThanhCong()
        {
            TextBox[] danhSachONhap = { txtTenDangNhap, txtMatKhau, txtXacNhanMatKhau, txtHoTen, txtSDT, txtEmail };
            Color nenKhoa = Color.FromArgb(248, 250, 253);
            foreach (TextBox oNhap in danhSachONhap)
            {
                oNhap.ReadOnly = true;
                oNhap.BackColor = nenKhoa;
            }

            lblThongBao.Visible = false;
            pnlThanhCong.Visible = true;
            btnQuayLai.Visible = false;
            btnDangKy.Visible = false;
            btnVeDangNhap.Visible = true;
            this.AcceptButton = btnVeDangNhap;
            btnVeDangNhap.Focus();
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnVeDangNhap_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
