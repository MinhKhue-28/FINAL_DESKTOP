using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Modules.TuyenSinh.BLL;
using FINAL_DESKTOP.Modules.TuyenSinh.DTO;

namespace FINAL_DESKTOP.Modules.TuyenSinh.GUI
{
    // 10.3 Khách đồng ý đăng ký -> lập hồ sơ học viên mới,
    // hoặc liên kết với hồ sơ đã có nếu trùng số điện thoại.
    public partial class FrmChuyenHocVien : Form
    {
        TuyenSinhBLL bll;
        DongKhach khach;
        MucChon hoSoCu;   // hồ sơ học viên đã có cùng SĐT (null nếu chưa có)

        public FrmChuyenHocVien()
        {
            InitializeComponent();
        }

        public FrmChuyenHocVien(TuyenSinhBLL bll, DongKhach khach) : this()
        {
            this.bll = bll;
            this.khach = khach;
        }

        private void FrmChuyenHocVien_Load(object sender, EventArgs e)
        {
            if (bll == null) return;   // đang mở trong Designer
            GiaoDien.NutChinh(btnTao);
            GiaoDien.NutPhu(btnHuy);

            // Điền sẵn thông tin từ khách hàng tiềm năng
            lblKhach.Text = "Khách " + khach.MaKHTN + " · Khóa quan tâm: " + khach.KhoaQuanTam;
            txtHoTen.Text = khach.HoTen;
            txtSDT.Text = khach.SDT;
            txtEmail.Text = khach.Email;
            dtpNgaySinh.MaxDate = DateTime.Today.AddDays(-1);
            dtpNgaySinh.Value = DateTime.Today.AddYears(-18);

            // Đã có hồ sơ cùng SĐT thì gợi ý liên kết, tránh tạo trùng học viên
            try
            {
                hoSoCu = bll.TimHocVienTheoSDT(khach.SDT);
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
            if (hoSoCu != null)
            {
                chkLienKet.Text = "Đã có hồ sơ " + hoSoCu.Ma + " - " + hoSoCu.Ten + " cùng SĐT. Liên kết hồ sơ này";
                chkLienKet.Visible = true;
                chkLienKet.Checked = true;
            }
            dtpNgaySinh_ValueChanged(null, null);
        }

        // Tick "Liên kết" thì khóa các ô nhập; bỏ tick thì mở ra để nhập hồ sơ mới
        private void chkLienKet_CheckedChanged(object sender, EventArgs e)
        {
            bool nhapMoi = !chkLienKet.Checked;
            foreach (Control c in Controls)
            {
                if (c != lblKhach && c != chkLienKet && c != btnTao && c != btnHuy)
                    c.Enabled = nhapMoi;
            }
            if (nhapMoi) btnTao.Text = "Tạo hồ sơ";
            else btnTao.Text = "Liên kết";
            dtpNgaySinh_ValueChanged(null, null);
        }

        // Chỉ mở nhóm Phụ huynh khi học viên dưới 18 tuổi
        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {
            grpPhuHuynh.Enabled = !chkLienKet.Checked && bll.DuoiMuoiTam(dtpNgaySinh.Value);
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            try
            {
                string maHV;
                if (chkLienKet.Checked)
                {
                    // Cách 2: liên kết hồ sơ đã có
                    bll.LienKetHocVien(khach.MaKHTN, hoSoCu.Ma);
                    maHV = hoSoCu.Ma;
                }
                else
                {
                    // Cách 1: đọc form vào DTO rồi tạo hồ sơ mới
                    HocVienMoiDTO hv = new HocVienMoiDTO();
                    hv.HoTen = txtHoTen.Text;
                    hv.SDT = txtSDT.Text;
                    hv.Email = txtEmail.Text;
                    hv.NgaySinh = dtpNgaySinh.Value;
                    if (rdoNu.Checked) hv.GioiTinh = "Nữ";
                    else hv.GioiTinh = "Nam";
                    hv.DiaChi = txtDiaChi.Text;
                    hv.TrinhDoDauVao = txtTrinhDo.Text;
                    hv.MucTieuHoc = txtMucTieu.Text;
                    if (grpPhuHuynh.Enabled)   // chỉ lấy thông tin phụ huynh khi dưới 18 tuổi
                    {
                        hv.TenPH = txtTenPH.Text;
                        hv.SDTPH = txtSDTPH.Text;
                        hv.QuanHePH = txtQuanHePH.Text;
                    }
                    maHV = bll.TaoHocVienMoi(khach.MaKHTN, hv);
                }

                GiaoDien.ThongBao("Đã chuyển khách " + khach.HoTen + " thành học viên " + maHV
                    + ".\nTrạng thái tư vấn: Đã đăng ký.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }
    }
}
