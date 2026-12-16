using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocVien.BLL;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    public partial class FrmCapNhatHocVien : Form
    {
        private readonly HocVienBLL bll = new HocVienBLL();
        private readonly HocVienDTO hocVienHienTai;
        private readonly string maNVLap;

        public FrmCapNhatHocVien() : this((string)null)
        {
        }

        public FrmCapNhatHocVien(string maNVLap)
        {
            this.maNVLap = maNVLap;
            InitializeComponent();
            cboGioiTinh.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.Enabled = false;
            dtpNgaySinh.Value = DateTime.Today.AddYears(-18);
        }

        public FrmCapNhatHocVien(HocVienDTO hv, string maNVLap = null) : this(maNVLap)
        {
            if (hv == null)
                return;

            hocVienHienTai = hv;
            lblTieuDe.Text = "Cập nhật hồ sơ • " + hv.MaHV;
            Text = "Cập nhật hồ sơ - " + hv.MaHV;
            cboTrangThai.Enabled = true;

            txtHoTen.Text = hv.HoTen;
            txtSDT.Text = hv.SDT;
            if (!string.IsNullOrEmpty(hv.GioiTinh) && cboGioiTinh.Items.Contains(hv.GioiTinh))
                cboGioiTinh.SelectedItem = hv.GioiTinh;
            dtpNgaySinh.Value = hv.NgaySinh;
            txtEmail.Text = hv.Email;
            txtDiaChi.Text = hv.DiaChi ?? "";
            if (!string.IsNullOrEmpty(hv.TrangThaiHoSo) && cboTrangThai.Items.Contains(hv.TrangThaiHoSo))
                cboTrangThai.SelectedItem = hv.TrangThaiHoSo;

            cboTrinhDo.Text = hv.TrinhDoDauVao ?? "";
            txtMucTieu.Text = hv.MucTieuHoc ?? "";

            txtTenPH.Text = hv.TenPH ?? "";
            txtSDTPH.Text = hv.SDTPH ?? "";
            if (!string.IsNullOrEmpty(hv.QuanHePH) && cboQuanHe.Items.Contains(hv.QuanHePH))
                cboQuanHe.SelectedItem = hv.QuanHePH;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblThongBao.Text = "";

            HocVienDTO duLieu = new HocVienDTO
            {
                MaHV = hocVienHienTai?.MaHV,
                HoTen = txtHoTen.Text,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = cboGioiTinh.SelectedItem?.ToString(),
                SDT = txtSDT.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                TrinhDoDauVao = cboTrinhDo.Text,
                MucTieuHoc = txtMucTieu.Text,
                TenPH = txtTenPH.Text,
                SDTPH = txtSDTPH.Text,
                QuanHePH = cboQuanHe.Text,
                TrangThaiHoSo = cboTrangThai.SelectedItem?.ToString() ?? "Mới",
                NgayLapHoSo = hocVienHienTai != null ? hocVienHienTai.NgayLapHoSo : DateTime.Today
            };

            btnLuu.Enabled = false;
            btnHuy.Enabled = false;

            try
            {
                if (hocVienHienTai == null)
                {
                    string maMoi = bll.ThemMoi(duLieu, maNVLap);
                    MessageBox.Show("Đã thêm học viên " + maMoi + ".", "Học viên");
                }
                else
                {
                    bll.CapNhat(duLieu);
                    MessageBox.Show("Đã cập nhật hồ sơ " + duLieu.MaHV + ".", "Học viên");
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                lblThongBao.Text = ex.Message;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                lblThongBao.Text = "Không thể lưu hồ sơ học viên. Vui lòng kiểm tra kết nối cơ sở dữ liệu.";
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLuu.Enabled = true;
                    btnHuy.Enabled = true;
                }
            }
        }
    }
}
