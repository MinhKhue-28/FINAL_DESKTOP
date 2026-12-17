using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.TuyenSinh.BLL;
using FINAL_DESKTOP.Modules.TuyenSinh.DTO;

namespace FINAL_DESKTOP.Modules.TuyenSinh.GUI
{
    // Màn hình chính module Tuyển sinh (UC10): danh sách khách hàng tiềm năng + các nút thao tác.
    // GUI chỉ lấy dữ liệu từ control, gọi BLL và hiện kết quả. Không truy vấn CSDL trực tiếp.
    public partial class ucTuyenSinh : UserControl
    {
        TuyenSinhBLL bll;
        bool dangTai = false;   // = true khi đang đổ dữ liệu vào control, để chặn sự kiện chạy thừa

        // Constructor rỗng để mở được trong Designer
        public ucTuyenSinh()
        {
            InitializeComponent();
        }

        // FrmMain gọi constructor này và truyền tài khoản đang đăng nhập
        public ucTuyenSinh(TaiKhoan taiKhoan) : this()
        {
            bll = new TuyenSinhBLL(taiKhoan);
        }

        private void ucTuyenSinh_Load(object sender, EventArgs e)
        {
            if (bll == null) return;   // đang mở trong Designer

            // Phân quyền: chỉ Nhân viên tư vấn và Quản lý được dùng
            if (!bll.DuocDung())
            {
                foreach (Control c in Controls)
                    c.Visible = (c == lblTieuDe);
                GiaoDien.BaoLoi("Bạn không có quyền sử dụng chức năng này.");
                return;
            }

            // Định dạng tiêu đề, nút và lưới
            GiaoDien.TieuDe(lblTieuDe);
            lblTong.ForeColor = GiaoDien.ChuPhu;
            GiaoDien.Luoi(dgvKhach);
            GiaoDien.NutChinh(btnTim);
            GiaoDien.NutChinh(btnThem);
            GiaoDien.NutPhu(btnThongKe);
            GiaoDien.NutPhu(btnGoiY);
            GiaoDien.NutPhu(btnCapNhat);
            GiaoDien.NutChinh(btnChuyenHV);
            btnThongKe.Visible = bll.XemDuocThongKe();   // nút báo cáo chỉ hiện với Quản lý

            // Tạo cột cho lưới: tên thuộc tính trong DongKhach -> tiêu đề cột
            GiaoDien.ThemCot(dgvKhach, "MaKHTN", "Mã", 60);
            GiaoDien.ThemCot(dgvKhach, "HoTen", "Họ tên", 165);
            GiaoDien.ThemCot(dgvKhach, "SDT", "SĐT", 105);
            GiaoDien.ThemCot(dgvKhach, "KhoaQuanTam", "Khóa quan tâm", 140);
            GiaoDien.ThemCot(dgvKhach, "NgayGhiNhan", "Ngày ghi nhận", 135).DefaultCellStyle.Format = "dd/MM/yyyy";
            GiaoDien.ThemCot(dgvKhach, "NhanVien", "NV phụ trách", 150);
            GiaoDien.ThemCot(dgvKhach, "TrangThai", "Trạng thái", 105);
            GiaoDien.ThemCot(dgvKhach, "MaHV", "Mã HV", 90).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // ComboBox lọc trạng thái
            dangTai = true;
            cboTrangThai.Items.Add("Tất cả trạng thái");
            cboTrangThai.Items.Add(TuyenSinhBLL.Moi);
            cboTrangThai.Items.Add(TuyenSinhBLL.DaTuVan);
            cboTrangThai.Items.Add(TuyenSinhBLL.TuChoi);
            cboTrangThai.Items.Add(TuyenSinhBLL.DaDangKy);
            cboTrangThai.SelectedIndex = 0;
            dangTai = false;

            TaiDanhSach("");
        }

        // Tải lại lưới theo ô tìm kiếm + trạng thái đang chọn; maCanChon = khách cần chọn lại sau khi tải
        private void TaiDanhSach(string maCanChon)
        {
            try
            {
                string trangThai = "";
                if (cboTrangThai.SelectedIndex > 0) trangThai = cboTrangThai.Text;

                List<DongKhach> ds = bll.TimKhach(txtTimKiem.Text, trangThai);
                dgvKhach.DataSource = ds;

                if (ds.Count == 0) lblTong.Text = "Không tìm thấy khách hàng phù hợp.";
                else lblTong.Text = "Hiển thị " + ds.Count + " khách hàng";

                // chọn lại khách vừa thêm / vừa sửa
                foreach (DataGridViewRow dong in dgvKhach.Rows)
                {
                    if (dong.Cells["MaKHTN"].Value.ToString() == maCanChon)
                        dgvKhach.CurrentCell = dong.Cells["HoTen"];
                }
                dgvKhach_SelectionChanged(null, null);
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // Khách đang được chọn trên lưới (null nếu chưa chọn)
        private DongKhach KhachDangChon()
        {
            if (dgvKhach.CurrentRow == null) return null;
            return (DongKhach)dgvKhach.CurrentRow.DataBoundItem;
        }

        // Nút Tìm và đổi ComboBox trạng thái đều gọi hàm này (Designer gắn sẵn cả hai)
        private void btnTim_Click(object sender, EventArgs e)
        {
            if (dangTai) return;
            TaiDanhSach("");
        }

        // Nhấn Enter trong ô tìm kiếm = bấm Tìm
        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSach("");
            }
        }

        // Bật / tắt nút theo khách đang chọn
        private void dgvKhach_SelectionChanged(object sender, EventArgs e)
        {
            DongKhach k = KhachDangChon();
            btnCapNhat.Enabled = (k != null);
            btnGoiY.Enabled = (k != null);
            // chỉ chuyển được khách chưa là học viên và không từ chối
            btnChuyenHV.Enabled = (k != null && k.MaHV == null && k.TrangThai != TuyenSinhBLL.TuChoi);
        }

        // 10.2 Thêm khách mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            FrmKhachHang f = new FrmKhachHang(bll, "");
            if (f.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(f.MaDaLuu);
        }

        // 10.3 Cập nhật thông tin / trạng thái tư vấn
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            DongKhach k = KhachDangChon();
            if (k == null) return;
            FrmKhachHang f = new FrmKhachHang(bll, k.MaKHTN);
            if (f.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(k.MaKHTN);
        }

        // Nhấp đúp một dòng = bấm Cập nhật
        private void dgvKhach_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnCapNhat_Click(sender, e);
        }

        // 10.3 Khách đồng ý đăng ký -> chuyển thành học viên
        private void btnChuyenHV_Click(object sender, EventArgs e)
        {
            DongKhach k = KhachDangChon();
            if (k == null) return;
            FrmChuyenHocVien f = new FrmChuyenHocVien(bll, k);
            if (f.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(k.MaKHTN);
        }

        // 10.4 Gợi ý lớp theo các khóa khách quan tâm
        private void btnGoiY_Click(object sender, EventArgs e)
        {
            DongKhach k = KhachDangChon();
            if (k == null) return;
            try
            {
                List<string> maKhoa = bll.LayKhach(k.MaKHTN).MaKhoa;
                FrmGoiYLop f = new FrmGoiYLop(bll, k.HoTen, maKhoa);
                f.ShowDialog(this);
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // 10.1 Báo cáo chuyển đổi (chỉ Quản lý thấy nút này)
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            FrmThongKeTuyenSinh f = new FrmThongKeTuyenSinh(bll);
            f.ShowDialog(this);
        }
    }
}
