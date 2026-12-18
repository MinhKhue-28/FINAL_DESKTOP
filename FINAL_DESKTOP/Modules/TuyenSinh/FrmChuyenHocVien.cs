using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;

namespace FINAL_DESKTOP.Modules.TuyenSinh
{
    // Đặt using trong namespace để HocVien luôn là bảng trong EF
    using FINAL_DESKTOP.Data.EntityFramework;

    // 10.3 Khách đồng ý đăng ký -> lập hồ sơ học viên mới,
    // hoặc liên kết với hồ sơ đã có nếu trùng số điện thoại.
    public partial class FrmChuyenHocVien : Form
    {
        string maKHTN;   // khách đang chuyển
        string maNV;     // nhân viên lập hồ sơ (người đang đăng nhập)
        string maHVCu;   // hồ sơ học viên đã có cùng SĐT (null nếu chưa có)

        public FrmChuyenHocVien()
        {
            InitializeComponent();
        }

        public FrmChuyenHocVien(string maKHTN, string maNV) : this()
        {
            this.maKHTN = maKHTN;
            this.maNV = maNV;
        }

        private void FrmChuyenHocVien_Load(object sender, EventArgs e)
        {
            if (maKHTN == null) return;   // đang mở trong Designer
            GiaoDien.NutChinh(btnTao);
            GiaoDien.NutPhu(btnHuy);

            try
            {
                // Điền sẵn thông tin từ khách hàng tiềm năng
                QLTTEntities db = new QLTTEntities();
                KhachHangTiemNang k = db.KhachHangTiemNangs.Find(maKHTN);
                List<string> dsKhoa = new List<string>();
                foreach (ChiTietKhoaQuanTam ct in k.ChiTietKhoaQuanTams)
                    dsKhoa.Add(ct.MaKhoaHoc.Trim());
                lblKhach.Text = "Khách hàng: " + k.MaKHTN + " - " + k.HoTen + " (quan tâm " + string.Join(", ", dsKhoa) + ")";
                txtHoTen.Text = k.HoTen;
                txtSDT.Text = k.SDT;
                txtEmail.Text = k.Email;
                dtpNgaySinh.MaxDate = DateTime.Today.AddDays(-1);
                dtpNgaySinh.Value = DateTime.Today.AddYears(-18);

                // Đã có hồ sơ cùng SĐT thì gợi ý liên kết, tránh tạo trùng học viên
                HocVien hvCu = (from h in db.HocViens
                                where h.SDT == k.SDT
                                select h).FirstOrDefault();
                if (hvCu != null)
                {
                    maHVCu = hvCu.MaHV;
                    chkLienKet.Text = "Dùng hồ sơ đã có cùng SĐT: " + hvCu.MaHV + " - " + hvCu.HoTen;
                    chkLienKet.Visible = true;
                    chkLienKet.Checked = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải khách hàng: " + ex.Message);
            }
            dtpNgaySinh_ValueChanged(null, null);
        }

        // Dưới 18 tuổi thì hồ sơ phải có thông tin phụ huynh
        private bool DuoiMuoiTam(DateTime ngaySinh)
        {
            return ngaySinh.Date.AddYears(18) > DateTime.Today;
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
            grpPhuHuynh.Enabled = !chkLienKet.Checked && DuoiMuoiTam(dtpNgaySinh.Value);
        }

        // Ô trống thì lưu NULL vào CSDL
        private string TrongThanhNull(string s)
        {
            if (s.Trim() == "") return null;
            return s.Trim();
        }

        // Kiểm tra các ô nhập hồ sơ mới (giống ràng buộc CHECK của bảng HocVien). "" = hợp lệ.
        private string KiemTraHoSo()
        {
            if (txtHoTen.Text.Trim() == "") return "Vui lòng nhập họ tên học viên.";
            if (!ucTuyenSinh.SDTHopLe(txtSDT.Text.Trim())) return "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.";
            if (!ucTuyenSinh.EmailHopLe(txtEmail.Text.Trim())) return "Email không đúng định dạng.";
            if (dtpNgaySinh.Value.Date >= DateTime.Today) return "Ngày sinh phải nhỏ hơn ngày hiện tại.";
            if (DuoiMuoiTam(dtpNgaySinh.Value))
            {
                if (txtTenPH.Text.Trim() == "" || !ucTuyenSinh.SDTHopLe(txtSDTPH.Text.Trim()) || txtQuanHePH.Text.Trim() == "")
                    return "Dưới 18 tuổi bắt buộc đủ thông tin phụ huynh.";
            }
            return "";
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            try
            {
                QLTTEntities db = new QLTTEntities();
                KhachHangTiemNang k = db.KhachHangTiemNangs.Find(maKHTN);

                // B1. Kiểm tra: phải là nhân viên, và khách chưa gắn hồ sơ nào
                if (maNV == null)
                {
                    MessageBox.Show("Bạn không có quyền lập hồ sơ học viên.");
                    return;
                }
                if (k.MaHV != null)
                {
                    MessageBox.Show("Khách hàng đã có hồ sơ học viên " + k.MaHV + ".");
                    return;
                }

                string maHV;
                if (chkLienKet.Checked)
                {
                    // Cách 2: liên kết hồ sơ đã có (hồ sơ đó chưa gắn với khách nào khác)
                    int soKhach = (from x in db.KhachHangTiemNangs where x.MaHV == maHVCu select x).Count();
                    if (soKhach > 0)
                    {
                        MessageBox.Show("Hồ sơ học viên " + maHVCu + " đã gắn với khách hàng khác.");
                        return;
                    }
                    maHV = maHVCu;
                }
                else
                {
                    // Cách 1: tạo hồ sơ học viên mới từ các ô nhập
                    string loi = KiemTraHoSo();
                    if (loi != "")
                    {
                        MessageBox.Show(loi);
                        return;
                    }
                    HocVien hv = new HocVien();
                    List<string> maDaCo = (from h in db.HocViens select h.MaHV).ToList();
                    hv.MaHV = ucTuyenSinh.TaoMaMoi(maDaCo, "HV", 6);
                    hv.HoTen = txtHoTen.Text.Trim();
                    hv.NgaySinh = dtpNgaySinh.Value.Date;
                    if (rdoNu.Checked) hv.GioiTinh = "Nữ";
                    else hv.GioiTinh = "Nam";
                    hv.SDT = txtSDT.Text.Trim();
                    hv.Email = txtEmail.Text.Trim();
                    hv.DiaChi = TrongThanhNull(txtDiaChi.Text);
                    hv.TrinhDoDauVao = TrongThanhNull(txtTrinhDo.Text);
                    hv.MucTieuHoc = TrongThanhNull(txtMucTieu.Text);
                    if (grpPhuHuynh.Enabled)   // chỉ lưu thông tin phụ huynh khi dưới 18 tuổi
                    {
                        hv.TenPH = TrongThanhNull(txtTenPH.Text);
                        hv.SDTPH = TrongThanhNull(txtSDTPH.Text);
                        hv.QuanHePH = TrongThanhNull(txtQuanHePH.Text);
                    }
                    hv.TrangThaiHoSo = "Mới";
                    hv.NgayLapHoSo = DateTime.Today;
                    hv.MaNVLap = maNV;
                    db.HocViens.Add(hv);
                    maHV = hv.MaHV;
                }

                // B2. Khách chuyển sang "Đã đăng ký", lưu cùng một lần SaveChanges
                k.MaHV = maHV;
                k.TrangThai = "Đã đăng ký";
                k.LyDoTuChoi = null;
                db.SaveChanges();

                if (chkLienKet.Checked) MessageBox.Show("Liên kết hồ sơ học viên " + maHV + " thành công!");
                else MessageBox.Show("Tạo hồ sơ học viên " + maHV + " thành công!");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lập hồ sơ học viên: " + ex.Message);
            }
        }
    }
}
