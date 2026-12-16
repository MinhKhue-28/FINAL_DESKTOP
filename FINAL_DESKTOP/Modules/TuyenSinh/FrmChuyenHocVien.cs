using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Modules.TuyenSinh
{
    // 10.3: khách đồng ý đăng ký -> lập hồ sơ học viên mới (hoặc liên kết hồ sơ đã có cùng SĐT)
    public partial class FrmChuyenHocVien : Form
    {
        private readonly TuyenSinhService dv;
        private readonly DongKhach khach;
        private HocVien hoSoCu;   // hồ sơ học viên đã có cùng số điện thoại (nếu có)

        public FrmChuyenHocVien()
        {
            InitializeComponent();
        }

        public FrmChuyenHocVien(TuyenSinhService dv, DongKhach khach) : this()
        {
            this.dv = dv;
            this.khach = khach;
        }

        private void FrmChuyenHocVien_Load(object sender, EventArgs e)
        {
            if (dv == null) return;
            GiaoDien.NutChinh(btnTao);
            GiaoDien.NutPhu(btnHuy);

            lblKhach.Text = "Khách " + khach.MaKHTN + " · Khóa quan tâm: " + khach.KhoaQuanTam;
            txtHoTen.Text = khach.HoTen;   // điền sẵn từ thông tin khách
            txtSDT.Text = khach.SDT;
            txtEmail.Text = khach.Email;
            dtpNgaySinh.MaxDate = DateTime.Today.AddDays(-1);
            dtpNgaySinh.Value = DateTime.Today.AddYears(-18);

            try
            {
                hoSoCu = dv.TimHocVienTheoSDT(khach.SDT);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
            if (hoSoCu != null)
            {
                chkLienKet.Text = "Đã có hồ sơ " + hoSoCu.MaHV + " - " + hoSoCu.HoTen + " cùng SĐT. Liên kết hồ sơ này";
                chkLienKet.Visible = true;
                chkLienKet.Checked = true;
            }
            dtpNgaySinh_ValueChanged(null, EventArgs.Empty);
        }

        private void chkLienKet_CheckedChanged(object sender, EventArgs e)
        {
            bool nhapMoi = !chkLienKet.Checked;
            foreach (Control c in Controls)
                if (c != lblKhach && c != chkLienKet && c != btnTao && c != btnHuy) c.Enabled = nhapMoi;
            btnTao.Text = nhapMoi ? "Tạo hồ sơ" : "Liên kết";
            if (nhapMoi) dtpNgaySinh_ValueChanged(null, EventArgs.Empty);
        }

        // chỉ mở nhóm Phụ huynh khi học viên dưới 18 tuổi
        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {
            grpPhuHuynh.Enabled = !chkLienKet.Checked && TuyenSinhService.DuoiMuoiTam(dtpNgaySinh.Value);
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            var hv = new HocVienMoi
            {
                HoTen = txtHoTen.Text,
                SDT = txtSDT.Text,
                Email = txtEmail.Text,
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = rdoNu.Checked ? "Nữ" : "Nam",
                DiaChi = txtDiaChi.Text,
                TrinhDoDauVao = txtTrinhDo.Text,
                MucTieuHoc = txtMucTieu.Text
            };
            if (grpPhuHuynh.Enabled)
            {
                hv.TenPH = txtTenPH.Text;
                hv.SDTPH = txtSDTPH.Text;
                hv.QuanHePH = txtQuanHePH.Text;
            }
            try
            {
                string maHV = dv.ChuyenThanhHocVien(khach.MaKHTN, hv, chkLienKet.Checked ? hoSoCu.MaHV : null);
                GiaoDien.ThongBao("Đã chuyển khách " + khach.HoTen + " thành học viên " + maHV
                    + ".\nTrạng thái tư vấn: Đã đăng ký.");
                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException ex) { GiaoDien.BaoLoi(ex.Message); }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                GiaoDien.BaoLoi("Không lập được hồ sơ học viên.\n" + ex.GetBaseException().Message);
            }
        }
    }
}
