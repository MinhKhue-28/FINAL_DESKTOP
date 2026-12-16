using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;

namespace FINAL_DESKTOP.Modules.TuyenSinh
{
    // 10.2 Ghi nhận khách hàng tiềm năng (thêm) + 10.3 Theo dõi tư vấn (cập nhật trạng thái)
    public partial class FrmKhachHang : Form
    {
        private readonly TuyenSinhService dv;
        private readonly string maKHTN;    // null = thêm mới
        private KhachChiTiet khach;

        public string MaDaLuu { get; private set; }

        public FrmKhachHang()
        {
            InitializeComponent();
        }

        public FrmKhachHang(TuyenSinhService dv, string maKHTN) : this()
        {
            this.dv = dv;
            this.maKHTN = maKHTN;
        }

        private void FrmKhachHang_Load(object sender, EventArgs e)
        {
            if (dv == null) return;
            GiaoDien.NutChinh(btnLuu);
            GiaoDien.NutPhu(btnHuy);
            try
            {
                List<MucChon> khoa = dv.LayKhoaHoc();
                foreach (MucChon k in khoa) clbKhoa.Items.Add(k);
                cboNhanVien.DisplayMember = "Ten";
                cboNhanVien.ValueMember = "Ma";

                khach = maKHTN == null
                    ? new KhachChiTiet { TrangThai = TuyenSinhService.Moi, MaNVPhuTrach = dv.MaNVHienTai }
                    : dv.LayKhach(maKHTN);

                // danh sách NV: nhân viên tư vấn đang làm + người đang phụ trách (có thể đã nghỉ)
                List<MucChon> nv = dv.LayNhanVienTuVan();
                if (khach.MaNVPhuTrach != null && nv.All(n => n.Ma != khach.MaNVPhuTrach))
                    nv.Add(new MucChon { Ma = khach.MaNVPhuTrach, Ten = khach.MaNVPhuTrach + " (đã nghỉ)" });
                cboNhanVien.DataSource = nv;

                // Đã đăng ký chỉ đạt được qua nút Chuyển học viên
                if (khach.TrangThai == TuyenSinhService.DaDangKy)
                    cboTrangThai.Items.Add(TuyenSinhService.DaDangKy);
                else
                    cboTrangThai.Items.AddRange(new object[] { TuyenSinhService.Moi, TuyenSinhService.DaTuVan, TuyenSinhService.TuChoi });

                Text = maKHTN == null ? "Thêm khách hàng tiềm năng" : "Cập nhật khách hàng " + maKHTN;
                txtHoTen.Text = khach.HoTen;
                txtSDT.Text = khach.SDT;
                txtEmail.Text = khach.Email;
                for (int i = 0; i < khoa.Count; i++)
                    clbKhoa.SetItemChecked(i, khach.MaKhoa.Contains(khoa[i].Ma));
                if (khach.MaNVPhuTrach != null) cboNhanVien.SelectedValue = khach.MaNVPhuTrach;
                else cboNhanVien.SelectedIndex = -1;
                cboTrangThai.SelectedItem = khach.TrangThai;
                txtLyDo.Text = khach.LyDoTuChoi;
                cboTrangThai.Enabled = khach.MaHV == null;
                if (khach.MaHV != null) lblTrung.Text = "Đã chuyển thành học viên " + khach.MaHV + ".";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                GiaoDien.BaoLoi("Không tải được dữ liệu khách hàng.\n" + ex.GetBaseException().Message);
                Close();
            }
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool tuChoi = (cboTrangThai.SelectedItem as string) == TuyenSinhService.TuChoi;
            lblLyDo.Enabled = txtLyDo.Enabled = tuChoi;
        }

        // cảnh báo khi số điện thoại / email đã có trong danh sách khách
        private void KiemTraTrung(object sender, EventArgs e)
        {
            if (dv == null || khach?.MaHV != null) return;
            string sdt = txtSDT.Text.Trim();
            if (sdt != "" && !TuyenSinhService.SDTHopLe(sdt))
            {
                lblTrung.Text = "Số điện thoại gồm 10 chữ số và bắt đầu bằng 0.";
                return;
            }
            try
            {
                List<string> trung = dv.TimTrung(sdt, txtEmail.Text, maKHTN);
                lblTrung.Text = trung.Count == 0 ? "" : "Trùng thông tin với: " + string.Join("; ", trung);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            khach.HoTen = txtHoTen.Text;
            khach.SDT = txtSDT.Text;
            khach.Email = txtEmail.Text;
            khach.MaKhoa = clbKhoa.CheckedItems.Cast<MucChon>().Select(k => k.Ma).ToList();
            khach.MaNVPhuTrach = cboNhanVien.SelectedValue as string;
            khach.TrangThai = cboTrangThai.SelectedItem as string;
            khach.LyDoTuChoi = txtLyDo.Text;
            try
            {
                List<string> trung = dv.TimTrung(khach.SDT?.Trim(), khach.Email, maKHTN);
                if (trung.Count > 0 && !GiaoDien.XacNhan("Đã có khách trùng số điện thoại hoặc email:\n"
                        + string.Join("\n", trung) + "\n\nVẫn lưu khách này?"))
                    return;
                MaDaLuu = dv.LuuKhach(khach);
                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException ex) { GiaoDien.BaoLoi(ex.Message); }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                GiaoDien.BaoLoi("Không lưu được khách hàng.\n" + ex.GetBaseException().Message);
            }
        }
    }
}
