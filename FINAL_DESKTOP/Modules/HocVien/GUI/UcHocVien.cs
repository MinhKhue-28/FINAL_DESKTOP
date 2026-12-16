using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocVien.BLL;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    public partial class UcHocVien : UserControl
    {
        private readonly HocVienBLL bll = new HocVienBLL();
        private readonly string maNVLap;

        public UcHocVien() : this(null)
        {
        }

        public UcHocVien(string maNVLap)
        {
            this.maNVLap = maNVLap;
            InitializeComponent();
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            Load += UcHocVien_Load;
        }

        private void UcHocVien_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            NapDanhSach();
        }

        private void NapDanhSach()
        {
            try
            {
                string trangThai = cboTrangThai.SelectedItem?.ToString() ?? "Tất cả trạng thái";
                List<HocVienDTO> danhSach = bll.LayDanhSach(txtTimKiem.Text, trangThai);
                HienThiDanhSach(danhSach);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                dgvHocVien.Rows.Clear();
                lblTongSo.Text = "Không thể tải dữ liệu học viên.";
                MessageBox.Show("Không thể kết nối cơ sở dữ liệu để tải danh sách học viên.", "Học viên");
            }
        }

        private void HienThiDanhSach(List<HocVienDTO> nguon)
        {
            dgvHocVien.Rows.Clear();
            foreach (HocVienDTO hv in nguon)
            {
                int dong = dgvHocVien.Rows.Add(hv.MaHV, hv.HoTen, hv.SDT, hv.TrangThaiHoSo);
                dgvHocVien.Rows[dong].Tag = hv;
            }
            lblTongSo.Text = "Hiển thị " + dgvHocVien.Rows.Count + " hồ sơ học viên";
        }

        private HocVienDTO LayHocVienDangChon()
        {
            if (dgvHocVien.CurrentRow == null)
                return null;
            return dgvHocVien.CurrentRow.Tag as HocVienDTO;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            NapDanhSach();
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
                NapDanhSach();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                NapDanhSach();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FrmCapNhatHocVien f = new FrmCapNhatHocVien(maNVLap))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    NapDanhSach();
            }
        }

        private void btnXemHoSo_Click(object sender, EventArgs e)
        {
            MoXemHoSo();
        }

        private void dgvHocVien_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                MoXemHoSo();
        }

        private void MoXemHoSo()
        {
            HocVienDTO hv = LayHocVienDangChon();
            if (hv == null)
            {
                MessageBox.Show("Vui lòng chọn một học viên trong danh sách.", "Học viên");
                return;
            }

            using (FrmChiTietHocVien f = new FrmChiTietHocVien(hv))
            {
                f.ShowDialog(this);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            HocVienDTO hv = LayHocVienDangChon();
            if (hv == null)
            {
                MessageBox.Show("Vui lòng chọn một học viên để cập nhật.", "Học viên");
                return;
            }

            using (FrmCapNhatHocVien f = new FrmCapNhatHocVien(hv, maNVLap))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    NapDanhSach();
            }
        }

        private void btnXoaHoSo_Click(object sender, EventArgs e)
        {
            HocVienDTO hv = LayHocVienDangChon();
            if (hv == null)
            {
                MessageBox.Show("Vui lòng chọn một học viên để xóa.", "Học viên");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc muốn xóa hồ sơ học viên " + hv.MaHV + " - " + hv.HoTen + "?",
                "Xác nhận xóa hồ sơ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                bll.Xoa(hv.MaHV);
                NapDanhSach();
                MessageBox.Show("Đã xóa hồ sơ " + hv.MaHV + ".", "Học viên");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("Không thể xóa hồ sơ học viên. Vui lòng thử lại.", "Học viên");
            }
        }

        private void btnNhapExcel_Click(object sender, EventArgs e)
        {
            using (FrmNhapExcelHocVien f = new FrmNhapExcelHocVien(maNVLap))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    NapDanhSach();
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                string trangThaiLoc = cboTrangThai.SelectedItem?.ToString() ?? "Tất cả trạng thái";
                List<HocVienDTO> theoBoLoc = bll.LayDanhSach(txtTimKiem.Text, trangThaiLoc);
                List<HocVienDTO> tatCa = bll.LayDanhSach("", "Tất cả trạng thái");

                using (FrmXuatExcelHocVien f = new FrmXuatExcelHocVien(theoBoLoc, tatCa, trangThaiLoc))
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("Không thể tải danh sách để xuất Excel.", "Học viên");
            }
        }
    }
}
