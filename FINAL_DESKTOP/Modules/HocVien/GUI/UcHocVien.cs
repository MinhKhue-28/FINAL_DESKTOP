using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocVien.BLL;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    // Màn Quản lý học viên (Khuê), gắn vào form chính qua nút Học viên
    // Làm theo 3 lớp: GUI (file này) gọi HocVienBLL, BLL gọi HocVienDAL, DAL dùng ADO.NET đọc ghi bảng HocVien
    public partial class UcHocVien : UserControl
    {
        private readonly HocVienBLL bll = new HocVienBLL();
        // Mã nhân viên đang đăng nhập, dùng làm người lập hồ sơ khi thêm học viên
        private readonly string maNVLap;

        // Constructor rỗng để mở được trong Designer
        public UcHocVien() : this(null)
        {
        }

        // FrmMain truyền mã nhân viên vào. Lọc trạng thái mặc định "Tất cả", đổi lọc hoặc Enter ở ô tìm là tải lại
        public UcHocVien(string maNVLap)
        {
            this.maNVLap = maNVLap;
            InitializeComponent();
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            Load += UcHocVien_Load;
        }

        // Mở màn là tải danh sách ngay (trừ lúc đang mở trong Designer)
        private void UcHocVien_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            NapDanhSach();
        }

        // Tải danh sách học viên theo ô tìm và trạng thái đang chọn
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

        // Đổ danh sách lên lưới, mỗi dòng giữ cả học viên trong Tag để lúc bấm Xem/Sửa/Xóa lấy ra dùng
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

        // Lấy học viên của dòng đang chọn, chưa chọn thì trả null
        private HocVienDTO LayHocVienDangChon()
        {
            if (dgvHocVien.CurrentRow == null)
                return null;
            return dgvHocVien.CurrentRow.Tag as HocVienDTO;
        }

        // ---------------- Tìm và lọc ----------------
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

        // ---------------- Thêm, xem, sửa, xóa ----------------
        // Nút Thêm: mở form thêm, lưu xong thì tải lại danh sách
        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FrmCapNhatHocVien f = new FrmCapNhatHocVien(maNVLap))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    NapDanhSach();
            }
        }

        // Nút Xem hồ sơ hoặc nhấp đúp vào dòng đều mở form chi tiết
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

        // Nút Cập nhật: mở form sửa với học viên đang chọn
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

        // Nút Xóa: hỏi lại trước khi xóa. Học viên đã có dữ liệu liên kết (vd đã ghi danh) thì DAL báo không xóa được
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

        // ---------------- Excel ----------------
        // Nút Nhập Excel: mở form nhập, nhập xong thì tải lại danh sách
        private void btnNhapExcel_Click(object sender, EventArgs e)
        {
            using (FrmNhapExcelHocVien f = new FrmNhapExcelHocVien(maNVLap))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    NapDanhSach();
            }
        }

        // Nút Xuất Excel: lấy sẵn 2 danh sách (theo bộ lọc đang chọn và toàn bộ) để form xuất cho chọn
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
