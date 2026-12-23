using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using VietQRHelper;   // NuGet: VietQRHelper
using FINAL_DESKTOP.Data.EntityFramework;   // dùng bộ database chung của nhóm thay cho Model1 riêng

namespace FINAL_DESKTOP.Modules.GhiDanh.ThanhToan.VietQR
{
    // Một form, hai trạng thái: chờ thanh toán / đã thanh toán
    public partial class FrmThanhToan : Form
    {
        // Tài khoản nhận tiền của trung tâm
        private const string TenNganHang = "Vietcombank";             // TODO: khớp với BankKey trong TaoQR()
        private const string SoTaiKhoan = "0000000000";               // TODO: số tài khoản thật
        private const string TenChuTaiKhoan = "TRUNG TAM TIENG ANH ABC";
        private const int ThoiGianQR = 15 * 60;                       // 15 phút

        // Giá trị lưu vào PhieuThu (LoaiPhieu và PhuongThuc phải đúng với CHECK của database)
        private const string LoaiThuHocPhi = "Thu học phí";
        private const string ChuyenKhoan = "Chuyển khoản";
        private const string TrangThaiPhieuMoi = "Hợp lệ";            // giá trị nhóm đang dùng, bên Ghi danh chỉ cộng phiếu "Hợp lệ"

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly Timer _timer = new Timer { Interval = 1000 };
        private int _conLai = ThoiGianQR;
        private string _noiDung;

        // Tự điền trước khi ShowDialog(). Không điền thì hiện dữ liệu mẫu giống thiết kế. Phần này khi nối vào form ghi danh nên cập nhật lại để gán biến vào nha da tui không đọc được biến bên phần của Thư

        public long SoTien { get; set; } = 900000;
        public string NoiDung { get; set; } = "HP GD000021 DOT1 HV000021";
        public string ThongTinHocVien { get; set; } = "Học viên: HV000021  ·  Phạm Thu Hà  ·  Lớp L05  ·  Đợt 1";

        // Chỉ cần khi lưu phiếu thu. Để trống thì bấm "Đã nhận tiền" sẽ KHÔNG lưu database.
        public string MaDotDong { get; set; }
        public string MaNVThu { get; set; }

        public bool DaThanhToan { get; private set; }    // form gọi đọc sau khi form đóng
        public string MaPhieuThu { get; private set; }   // phiếu thu vừa lưu (null nếu không lưu)

        public FrmThanhToan()
        {
            InitializeComponent();
            Load += FrmThanhToan_Load;
            FormClosed += (s, e) => _timer.Dispose();
        }

        private void FrmThanhToan_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            HienThongTin();

            SendMessage(txtMaGD.Handle, 0x1501, (IntPtr)1, "Nhập sau khi kiểm tra tài khoản");  // chữ mờ gợi ý
            // Logo được nhúng vào ứng dụng cùng với form VietQR.
            var logoNganHang = DocAnh("logo_vcb_vuong.jpg");
            picNapas.Image = DocAnh("logo_napas.png");
            picLogoNganHang.Image = logoNganHang;
            try { picQR.Image = GanLogoVaoQR(TaoQR(SoTien, _noiDung), logoNganHang); }
            catch (Exception ex) { MessageBox.Show("Không tạo được mã QR: " + ex.Message); }

            CapNhatDongHo();
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void HienThongTin()
        {
            _noiDung = NoiDung;
            lblNganHang.Text = TenNganHang;
            lblChuTK.Text = TenChuTaiKhoan;
            lblSoTK.Text = SoTaiKhoan;
            lblSoTien.Text = SoTien.ToString("N0") + " đ";
            lblNoiDung.Text = NoiDung;
            lblHocVien.Text = ThongTinHocVien;
        }

        private static Image DocAnh(string tenFile)
        {
            using (var stream = typeof(FrmThanhToan).Assembly.GetManifestResourceStream(typeof(FrmThanhToan), tenFile))
            {
                if (stream == null) return null;
                using (var img = Image.FromStream(stream)) return new Bitmap(img);
            }
        }

        // Vẽ logo nhỏ vào giữa mã QR (khoảng 1/5 bề rộng, để app ngân hàng vẫn quét được)
        private static Image GanLogoVaoQR(Image qr, Image logo)
        {
            if (logo == null) return qr;
            var bmp = new Bitmap(qr);
            int c = bmp.Width / 5;
            var r = new Rectangle((bmp.Width - c) / 2, (bmp.Height - c) / 2, c, c);
            using (var g = Graphics.FromImage(bmp))
            {
                g.FillRectangle(Brushes.White, r);
                g.DrawImage(logo, Rectangle.Inflate(r, -4, -4));
            }
            return bmp;
        }

        private static Image TaoQR(long soTien, string noiDung)
        {
            var qr = QRPay.InitVietQR(
                bankBin: BankApp.BanksObject[BankKey.VIETCOMBANK].bin,
                bankNumber: SoTaiKhoan,
                amount: soTien.ToString(),
                purpose: noiDung);
            return QRCodeHelper.TaoVietQRCodeImage(qr.Build());
        }

        // ----- Đếm ngược -----
        private void Timer_Tick(object sender, EventArgs e)
        {
            _conLai--;
            CapNhatDongHo();
            if (_conLai <= 0)
            {
                _timer.Stop();
                MessageBox.Show("Mã QR đã hết hạn, vui lòng tạo lại.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void CapNhatDongHo()
        {
            lblHetHan.Text = $"Mã hết hạn sau {_conLai / 60:00}:{_conLai % 60:00}";
        }

        // ----- Nút -----
        private void btnDaNhanTien_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaGD.Text))
            {
                MessageBox.Show("Nhập mã giao dịch ngân hàng sau khi kiểm tra tài khoản.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaGD.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(MaDotDong) || string.IsNullOrWhiteSpace(MaNVThu))
            {
                MessageBox.Show("Thiếu mã đợt đóng hoặc nhân viên thu. Vui lòng kiểm tra lại.");
                return;
            }
            if (!LuuPhieuThu()) return;

            _timer.Stop();
            DaThanhToan = true;
            MessageBox.Show("Thanh toán thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            ChuyenSangDaThanhToan();
        }

        private bool LuuPhieuThu()
        {
            try
            {
                using (var db = new QLTTEntities())
                {
                    // Mã phiếu dạng PT001 giống dữ liệu có sẵn, để lần lưu sau không bị trùng mã
                    string cuoi = db.PhieuThus.Where(x => x.MaPhieuThu.StartsWith("PT"))
                                    .OrderByDescending(x => x.MaPhieuThu)
                                    .Select(x => x.MaPhieuThu).FirstOrDefault();
                    int so = 0;
                    if (cuoi != null) int.TryParse(cuoi.Substring(2), out so);

                    var phieu = new FINAL_DESKTOP.Data.EntityFramework.PhieuThu
                    {
                        MaPhieuThu = "PT" + (so + 1).ToString("000"),
                        SoBienLai = "BL" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        MaDotDong = MaDotDong,
                        NgayThu = DateTime.Today,
                        SoTien = (int)SoTien,
                        PhuongThucThanhToan = ChuyenKhoan,
                        MaGiaoDich = txtMaGD.Text.Trim(),
                        MaNVThu = MaNVThu,
                        TrangThaiPhieu = TrangThaiPhieuMoi,
                        DaIn = false,
                        LoaiPhieu = LoaiThuHocPhi
                    };
                    db.PhieuThus.Add(phieu);
                    db.SaveChanges();
                    MaPhieuThu = phieu.MaPhieuThu;
                }
                return true;
            }
            catch (Exception ex)
            {
                var goc = ex;
                while (goc.InnerException != null) goc = goc.InnerException;
                MessageBox.Show("Không lưu được phiếu thu: " + goc.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Trạng thái "đã thanh toán": ẩn Huỷ + Phương Thức Khác, hiện Xuất Hoá Đơn
        private void ChuyenSangDaThanhToan()
        {
            lblHetHan.Visible = false;
            btnDaThanhToan.Visible = true;

            txtMaGD.ReadOnly = true;
            btnDaNhanTien.Enabled = false;

            btnHuy.Visible = false;
            btnPhuongThucKhac.Visible = false;
            btnXuatHoaDon.Visible = true;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            _timer.Stop();
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnPhuongThucKhac_Click(object sender, EventArgs e) { /* TODO */ }
        private void btnDaThanhToan_Click(object sender, EventArgs e) { }
        private void btnXuatHoaDon_Click(object sender, EventArgs e)
        {
            // Đóng cửa sổ QR và yêu cầu màn thanh toán mở phiếu vừa lưu.
            if (DaThanhToan && !string.IsNullOrWhiteSpace(MaPhieuThu))
                DialogResult = DialogResult.OK;
        }
    }
}
