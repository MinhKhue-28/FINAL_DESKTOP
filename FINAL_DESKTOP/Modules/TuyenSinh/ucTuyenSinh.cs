using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Modules.TuyenSinh
{
    // Module Tuyển sinh (UC10): danh sách khách hàng tiềm năng và các thao tác tư vấn
    public partial class ucTuyenSinh : UserControl
    {
        private readonly TuyenSinhService dv;
        private const string TatCa = "(Tất cả)";

        public ucTuyenSinh()
        {
            InitializeComponent();
        }

        public ucTuyenSinh(TaiKhoan tk) : this()
        {
            dv = new TuyenSinhService(tk);
        }

        private void ucTuyenSinh_Load(object sender, EventArgs e)
        {
            if (dv == null) return;   // đang mở trong Designer
            if (!dv.DuocDung)
            {
                foreach (Control c in Controls) c.Visible = c == lblTieuDe;
                GiaoDien.BaoLoi("Chỉ Nhân viên tư vấn và Quản lý được dùng chức năng Tuyển sinh.");
                return;
            }

            GiaoDien.Luoi(dgvKhach);
            GiaoDien.NutPhu(btnTim);
            GiaoDien.NutChinh(btnThem);
            GiaoDien.NutPhu(btnThongKe);
            GiaoDien.NutPhu(btnGoiY);
            GiaoDien.NutPhu(btnCapNhat);
            GiaoDien.NutChinh(btnChuyenHV);
            btnThongKe.Visible = dv.XemDuocThongKe;

            dgvKhach.AutoGenerateColumns = false;
            GiaoDien.CotChu(dgvKhach, "MaKHTN", "Mã", 60);
            GiaoDien.CotChu(dgvKhach, "HoTen", "Họ tên", 170);
            GiaoDien.CotChu(dgvKhach, "SDT", "SĐT", 105);
            GiaoDien.CotChu(dgvKhach, "KhoaQuanTam", "Khóa quan tâm", 150);
            GiaoDien.CotChu(dgvKhach, "NgayGhiNhan", "Ngày ghi nhận", 115);
            GiaoDien.CotChu(dgvKhach, "NhanVien", "NV phụ trách", 150);
            GiaoDien.CotChu(dgvKhach, "TrangThai", "Trạng thái", 105);
            GiaoDien.CotChu(dgvKhach, "MaHV", "Mã HV", 90).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            cboTrangThai.SelectedIndexChanged -= btnTim_Click;
            cboTrangThai.Items.Add(TatCa);
            cboTrangThai.Items.AddRange(TuyenSinhService.CacTrangThai);
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.SelectedIndexChanged += btnTim_Click;
            TaiDanhSach(null);
        }

        private void TaiDanhSach(string chonMa)
        {
            try
            {
                string tt = cboTrangThai.SelectedItem as string;
                List<DongKhach> ds = dv.TimKhach(txtTimKiem.Text, tt == TatCa ? null : tt);
                dgvKhach.DataSource = ds;
                lblTong.Text = ds.Count == 0 ? "Không tìm thấy khách hàng phù hợp." : ds.Count + " khách hàng";
                foreach (DataGridViewRow r in dgvKhach.Rows)
                    if ((string)r.Cells["MaKHTN"].Value == chonMa)
                    {
                        r.Selected = true;
                        dgvKhach.CurrentCell = r.Cells["HoTen"];
                    }
                dgvKhach_SelectionChanged(null, EventArgs.Empty);
            }
            catch (Exception ex) { BaoLoiCSDL(ex); }
        }

        private void BaoLoiCSDL(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            GiaoDien.BaoLoi(ex is InvalidOperationException ? ex.Message
                : "Không thể làm việc với cơ sở dữ liệu. Vui lòng thử lại.\n" + ex.GetBaseException().Message);
        }

        private DongKhach KhachDangChon => dgvKhach.CurrentRow?.DataBoundItem as DongKhach;

        private void btnTim_Click(object sender, EventArgs e) { TaiDanhSach(KhachDangChon?.MaKHTN); }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            TaiDanhSach(null);
        }

        // khách đã là học viên thì không chuyển lại được
        private void dgvKhach_SelectionChanged(object sender, EventArgs e)
        {
            DongKhach k = KhachDangChon;
            btnCapNhat.Enabled = btnGoiY.Enabled = k != null;
            btnChuyenHV.Enabled = k != null && k.MaHV == null && k.TrangThai != TuyenSinhService.TuChoi;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (var f = new FrmKhachHang(dv, null))
                if (f.ShowDialog(this) == DialogResult.OK) TaiDanhSach(f.MaDaLuu);
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            DongKhach k = KhachDangChon;
            if (k == null) return;
            using (var f = new FrmKhachHang(dv, k.MaKHTN))
                if (f.ShowDialog(this) == DialogResult.OK) TaiDanhSach(k.MaKHTN);
        }

        private void dgvKhach_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnCapNhat_Click(sender, e);
        }

        private void btnChuyenHV_Click(object sender, EventArgs e)
        {
            DongKhach k = KhachDangChon;
            if (k == null) return;
            using (var f = new FrmChuyenHocVien(dv, k))
                if (f.ShowDialog(this) == DialogResult.OK) TaiDanhSach(k.MaKHTN);
        }

        private void btnGoiY_Click(object sender, EventArgs e)
        {
            DongKhach k = KhachDangChon;
            if (k == null) return;
            try
            {
                List<string> khoa = dv.LayKhach(k.MaKHTN).MaKhoa;
                using (var f = new FrmGoiYLop(dv, k.HoTen, khoa)) f.ShowDialog(this);
            }
            catch (Exception ex) { BaoLoiCSDL(ex); }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            using (var f = new FrmThongKeTuyenSinh(dv)) f.ShowDialog(this);
        }
    }
}
