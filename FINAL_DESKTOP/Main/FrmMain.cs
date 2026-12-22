using System;
using System.Linq;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.HocVien.GUI;
using FINAL_DESKTOP.Modules.PhongHoc.GUI;
using System.Windows.Forms;

namespace FINAL_DESKTOP.Main
{
    // Form chính sau khi đăng nhập: thanh menu bên trái, nội dung ở pnlNoiDung, góc trên có thông tin tài khoản
    // Mỗi module là 1 UserControl, bấm nút menu nào thì tạo (lần đầu) rồi hiện UserControl đó lên
    // Các module khác gắn nút ở file riêng: FrmMain.HocTap.cs, FrmMain.TuyenSinh.cs
    public partial class FrmMain : Form
    {
        // Tài khoản đang đăng nhập, FrmDangNhap truyền qua
        private TaiKhoan taiKhoan;
        // Giữ lại UserControl đã mở để lần sau bấm lại khỏi tạo mới
        private UcHocVien ucHocVien;
        private UcPhongHoc ucPhongHoc;

        // Constructor rỗng để mở được trong Designer, chưa có tài khoản nên khóa ô tài khoản
        public FrmMain()
        {
            InitializeComponent();
            pnlTaiKhoan.Enabled = false;
            btnGiangDay.Click += GiangDay_Click;
            icoGiangDay.Click += GiangDay_Click;
            btnGhiDanh.Click += GhiDanh_Click;
            icoGhiDanh.Click += GhiDanh_Click;
            btnNhanSu.Click += NhanSu_Click;
            icoNhanSu.Click += NhanSu_Click;
            btnBaoCao.Click += BaoCao_Click;
            icoBaoCao.Click += BaoCao_Click;
            // Về Trang chủ, xem Thông tin, Đổi mật khẩu thì đóng màn con đang mở
            icoLogo.Click += DongManCon;
            lblLogo.Click += DongManCon;
            mnuThongTin.Click += DongManCon;
            mnuDoiMatKhau.Click += DongManCon;
            // Thanh menu đổi chiều cao (phóng to, thu nhỏ) thì chia lại khoảng cách các nút
            pnlDanhMuc.Resize += CanDeuMenu;
        }

        // Chia đều 8 nút theo chiều cao thanh menu: mỗi nút 1 ô bằng nhau, nút và hình nằm giữa ô
        private void CanDeuMenu(object sender, EventArgs e)
        {
            Button[] nut = { btnGhiDanh, btnHocTap, btnNhanSu, btnTuyenSinh, btnPhongHoc, btnHocVien, btnGiangDay, btnBaoCao };
            PictureBox[] hinh = { icoGhiDanh, icoHocTap, icoNhanSu, icoTuyenSinh, icoPhongHoc, icoHocVien, icoGiangDay, icoBaoCao };

            // Cửa sổ quá thấp thì giữ ô bằng chiều cao nút để các nút không đè nhau, phần dư thì cuộn
            int cao = Math.Max(pnlDanhMuc.Height / nut.Length, nut[0].Height);
            pnlDanhMuc.AutoScroll = false;   // tắt cuộn trong lúc xếp, xong bật lại
            for (int i = 0; i < nut.Length; i++)
            {
                nut[i].Top = i * cao + (cao - nut[i].Height) / 2;
                hinh[i].Top = i * cao + (cao - hinh[i].Height) / 2;
            }
            pnlDanhMuc.AutoScroll = true;
        }

        // FrmDangNhap gọi constructor này: hiện tên, vai trò và điền sẵn thông tin tài khoản
        public FrmMain(TaiKhoan tk) : this()
        {
            taiKhoan = tk;
            pnlTaiKhoan.Enabled = true;
            lblTen.Text = tk.HoTen;
            lblVaiTro.Text = tk.VaiTro.TenVaiTro;
            DienThongTin();
        }

        // Mở màn Giảng dạy (Băng): khóa học, lớp, lịch học. Hiện trong vùng nội dung (FrmMain.ManCon.cs)
        private void GiangDay_Click(object sender, EventArgs e)
        {
            Form form = new FINAL_DESKTOP.Modules.GiangDay.FrmGiangDay();
            DanTrai(form);
            HienTrongTrangChu(form);
        }

        // Mở màn Ghi danh (Thư): ghi danh, học phí, thanh toán. Truyền tài khoản để ghi người lập, người thu
        private void GhiDanh_Click(object sender, EventArgs e)
        {
            if (taiKhoan == null) return;
            HienTrongTrangChu(new FINAL_DESKTOP.Modules.GhiDanh.frmGhiDanh(taiKhoan));
        }

        // Mở màn Nhân sự (Thư): giáo viên và nhân viên
        private void NhanSu_Click(object sender, EventArgs e)
        {
            HienTrongTrangChu(new FINAL_DESKTOP.Modules.NhanSu.frmNhanSu());
        }

        // Mở trang Báo cáo (Thịnh) trong vùng nội dung: biểu đồ chung, trong đó có nút mở từng bảng R01, R02, R04, R05
        private void BaoCao_Click(object sender, EventArgs e)
        {
            if (taiKhoan == null) return;
            HienTrongTrangChu(new FormReportMenu(taiKhoan));
        }

        // Bấm vào ô tài khoản thì xổ menu (Thông tin, Đổi mật khẩu) ngay bên dưới
        private void TaiKhoan_Click(object sender, EventArgs e)
        {
            cmsTaiKhoan.Show(pnlTaiKhoan, 0, pnlTaiKhoan.Height);
        }

        // Về trang chủ: ẩn hết các màn đang mở
        private void TrangChu_Click(object sender, EventArgs e)
        {
            ucHocVien?.Hide();
            ucPhongHoc?.Hide();
            DongDoiMatKhau();
            pnlThongTin.Hide();
        }

        // Mở màn Học viên (Khuê). Truyền mã nhân viên đang đăng nhập để ghi người lập hồ sơ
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

        // Mở màn Phòng học (Khuê). Truyền tài khoản để phân quyền trong màn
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

        // Đóng khung đổi mật khẩu và xóa trắng 3 ô, để lần sau mở ra không còn mật khẩu cũ
        private void DongDoiMatKhau()
        {
            pnlNoiDung.AutoScrollPosition = System.Drawing.Point.Empty;
            pnlDoiMatKhau.Hide();
            txtCu.Clear();
            txtMoi.Clear();
            txtNhapLai.Clear();
            lblLoi.Text = "";
        }

        // Xem thông tin tài khoản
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

        // Mở khung đổi mật khẩu ngay dưới phần thông tin rồi cuộn tới đó
        private void DoiMatKhau_Click(object sender, EventArgs e)
        {
            ucHocVien?.Hide();
            ucPhongHoc?.Hide();
            pnlThongTin.Show();
            pnlDoiMatKhau.Show();
            pnlNoiDung.ScrollControlIntoView(pnlDoiMatKhau);
            txtCu.Focus();
        }

        // Lưu mật khẩu mới: kiểm tra 3 ô, kiểm tra mật khẩu cũ đúng chưa rồi mới băm mật khẩu mới và lưu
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
                // Đọc lại tài khoản trong DB để chắc tài khoản còn hoạt động, chưa bị khóa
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
                    tk.MatKhauHash = MatKhau.BamMatKhau(txtMoi.Text);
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

        // Đăng xuất: đóng form chính, quay về màn Đăng nhập
        private void DangXuat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
