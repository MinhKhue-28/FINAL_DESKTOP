using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.TuyenSinh.BLL;
using FINAL_DESKTOP.Modules.TuyenSinh.DTO;

namespace FINAL_DESKTOP.Modules.TuyenSinh.GUI
{
    // Màn hình Tuyển sinh (UC10), gồm 3 tab:
    //   Khách hàng tiềm năng: 10.2 Thêm khách, 10.3 Sửa thông tin / trạng thái tư vấn, chuyển thành học viên
    //   Gợi ý lớp:            10.4 Gợi ý lớp đang tuyển sinh
    //   Thống kê:             10.1 Báo cáo chuyển đổi (chỉ Quản lý)
    // GUI chỉ lấy dữ liệu từ control, gọi BLL và hiện kết quả. Không truy vấn CSDL trực tiếp.
    public partial class ucTuyenSinh : UserControl
    {
        TuyenSinhBLL bll;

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
                tabTuyenSinh.Visible = false;
                MessageBox.Show("Bạn không có quyền sử dụng chức năng này.");
                return;
            }
            // Tab Thống kê chỉ dành cho Quản lý
            if (!bll.XemDuocThongKe())
                tabTuyenSinh.TabPages.Remove(tpThongKe);

            try
            {
                // ComboBox nhân viên phụ trách
                cboNhanVien.DisplayMember = "Ten";
                cboNhanVien.ValueMember = "Ma";
                cboNhanVien.DataSource = bll.LayNhanVienTuVan();

                // Danh sách khóa học: dùng cho ô Khóa quan tâm và tab Gợi ý lớp
                List<MucChon> dsKhoa = bll.LayKhoaHoc();
                foreach (MucChon k in dsKhoa)
                    clbKhoa.Items.Add(k);
                cboKhoaGoiY.Items.Add(new MucChon { Ma = "", Ten = "Tất cả khóa học" });
                foreach (MucChon k in dsKhoa)
                    cboKhoaGoiY.Items.Add(k);
                cboKhoaGoiY.SelectedIndex = 0;

                cboLocTrangThai.SelectedIndex = 0;
                dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);

                LamMoi();
                Load_Khach();
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // =====================================================================
        //                       TAB 1: KHÁCH HÀNG TIỀM NĂNG
        // =====================================================================

        // Tải danh sách khách theo ô tìm kiếm và trạng thái đang lọc
        private void Load_Khach()
        {
            string trangThai = "";
            if (cboLocTrangThai.SelectedIndex > 0) trangThai = cboLocTrangThai.Text;

            dgvKhach.DataSource = bll.TimKhach(txtTimKiem.Text, trangThai);

            // Đặt tiêu đề cột theo tên thuộc tính trong DongKhach
            dgvKhach.Columns["MaKHTN"].HeaderText = "Mã KH";
            dgvKhach.Columns["HoTen"].HeaderText = "Họ tên";
            dgvKhach.Columns["SDT"].HeaderText = "SĐT";
            dgvKhach.Columns["KhoaQuanTam"].HeaderText = "Khóa quan tâm";
            dgvKhach.Columns["NgayGhiNhan"].HeaderText = "Ngày ghi nhận";
            dgvKhach.Columns["NgayGhiNhan"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvKhach.Columns["NhanVien"].HeaderText = "NV phụ trách";
            dgvKhach.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvKhach.Columns["MaHV"].HeaderText = "Mã HV";
            dgvKhach.Columns["Email"].Visible = false;
            if (dgvKhach.Columns.Contains("TenKhoa")) dgvKhach.Columns["TenKhoa"].Visible = false;
        }

        // Xóa trắng các ô nhập để thêm khách mới
        private void LamMoi()
        {
            txtMaKH.Text = "";
            txtMaHV.Text = "";
            txtHoTen.Text = "";
            txtSDT.Text = "";
            txtEmail.Text = "";
            txtLyDo.Text = "";
            cboTrangThai.Text = TuyenSinhBLL.Moi;
            cboNhanVien.SelectedValue = bll.MaNVHienTai();   // mặc định người đang nhập phụ trách
            if (cboNhanVien.SelectedValue == null) cboNhanVien.SelectedIndex = -1;
            for (int i = 0; i < clbKhoa.Items.Count; i++)
                clbKhoa.SetItemChecked(i, false);
            txtHoTen.Focus();
        }

        // Đọc dữ liệu trên các ô nhập vào KhachDTO để gửi xuống BLL
        private KhachDTO DocThongTin()
        {
            KhachDTO khach = new KhachDTO();
            khach.MaKHTN = txtMaKH.Text;
            khach.HoTen = txtHoTen.Text;
            khach.SDT = txtSDT.Text;
            khach.Email = txtEmail.Text;
            khach.TrangThai = cboTrangThai.Text;
            khach.LyDoTuChoi = txtLyDo.Text;
            if (cboNhanVien.SelectedValue != null) khach.MaNVPhuTrach = cboNhanVien.SelectedValue.ToString();
            if (txtMaHV.Text != "") khach.MaHV = txtMaHV.Text;
            foreach (MucChon k in clbKhoa.CheckedItems)
                khach.MaKhoa.Add(k.Ma);
            return khach;
        }

        // Trùng SĐT / email chỉ cảnh báo, người dùng vẫn được chọn lưu tiếp
        private bool XacNhanTrung(KhachDTO khach)
        {
            List<string> trung = bll.TimTrung(khach.SDT, khach.Email, khach.MaKHTN);
            if (trung.Count == 0) return true;
            return GiaoDien.XacNhan("Số điện thoại hoặc email đã có ở khách:\n"
                + string.Join("\n", trung) + "\n\nBạn có chắc muốn lưu?");
        }

        // Bấm vào một dòng: đổ thông tin khách lên các ô nhập
        private void dgvKhach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                string ma = dgvKhach.Rows[e.RowIndex].Cells["MaKHTN"].Value.ToString();
                KhachDTO khach = bll.LayKhach(ma);

                txtMaKH.Text = khach.MaKHTN;
                txtMaHV.Text = khach.MaHV;
                txtHoTen.Text = khach.HoTen;
                txtSDT.Text = khach.SDT;
                txtEmail.Text = khach.Email;
                txtLyDo.Text = khach.LyDoTuChoi;
                cboTrangThai.Text = khach.TrangThai;
                if (khach.MaNVPhuTrach == null) cboNhanVien.SelectedValue = "";
                else cboNhanVien.SelectedValue = khach.MaNVPhuTrach;
                for (int i = 0; i < clbKhoa.Items.Count; i++)
                {
                    MucChon k = (MucChon)clbKhoa.Items[i];
                    clbKhoa.SetItemChecked(i, khach.MaKhoa.Contains(k.Ma));
                }
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // Chỉ khi chọn "Từ chối" mới cho nhập lý do
        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtLyDo.Enabled = (cboTrangThai.Text == TuyenSinhBLL.TuChoi);
        }

        // 10.2 Thêm khách mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                KhachDTO khach = DocThongTin();
                khach.MaKHTN = "";   // thêm mới: mã do DAL tự tạo
                khach.MaHV = null;
                if (!XacNhanTrung(khach)) return;

                string ma = bll.LuuKhach(khach);   // BLL kiểm tra luật, sai sẽ ném lỗi xuống catch
                MessageBox.Show("Thêm khách hàng thành công!");
                Load_Khach();
                txtMaKH.Text = ma;
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // 10.3 Sửa thông tin / trạng thái tư vấn của khách đang chọn
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text == "")
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trong danh sách.");
                return;
            }
            try
            {
                KhachDTO khach = DocThongTin();
                if (!XacNhanTrung(khach)) return;

                bll.LuuKhach(khach);
                MessageBox.Show("Sửa khách hàng thành công!");
                Load_Khach();
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        // 10.3 Khách đồng ý đăng ký -> lập hồ sơ học viên (mở form nhập hồ sơ)
        private void btnChuyenHV_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text == "" || dgvKhach.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trong danh sách.");
                return;
            }
            DongKhach k = (DongKhach)dgvKhach.CurrentRow.DataBoundItem;
            if (k.MaHV != null)
            {
                MessageBox.Show("Khách hàng đã có hồ sơ học viên " + k.MaHV + ".");
                return;
            }
            FrmChuyenHocVien f = new FrmChuyenHocVien(bll, k);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                Load_Khach();
                LamMoi();
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                Load_Khach();
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // Nhấn Enter trong ô tìm kiếm = bấm Tìm
        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTim_Click(sender, e);
            }
        }

        // =====================================================================
        //                       TAB 2: GỢI Ý LỚP
        // =====================================================================

        // Khi mở tab Gợi ý lớp: nếu đang chọn khách thì chọn sẵn khóa đầu tiên khách quan tâm
        private void tabTuyenSinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabTuyenSinh.SelectedTab != tpGoiY) return;
            if (clbKhoa.CheckedItems.Count > 0)
                cboKhoaGoiY.SelectedItem = clbKhoa.CheckedItems[0];
            btnXemLop_Click(sender, e);
        }

        // 10.4 Gợi ý lớp đang tuyển sinh theo khóa học
        private void btnXemLop_Click(object sender, EventArgs e)
        {
            try
            {
                List<string> maKhoa = new List<string>();
                MucChon khoa = (MucChon)cboKhoaGoiY.SelectedItem;
                if (khoa.Ma == "")
                {
                    foreach (MucChon k in clbKhoa.Items) maKhoa.Add(k.Ma);   // tất cả khóa
                }
                else
                {
                    maKhoa.Add(khoa.Ma);
                }

                dgvLop.DataSource = bll.GoiYLop(maKhoa, chkConCho.Checked);
                dgvLop.Columns["MaLop"].HeaderText = "Lớp";
                dgvLop.Columns["KhoaHoc"].HeaderText = "Khóa học";
                dgvLop.Columns["KhaiGiang"].HeaderText = "Khai giảng";
                dgvLop.Columns["KhaiGiang"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvLop.Columns["LichHoc"].HeaderText = "Lịch học";
                dgvLop.Columns["GiaoVien"].HeaderText = "Giáo viên";
                dgvLop.Columns["HocPhi"].HeaderText = "Học phí";
                dgvLop.Columns["HocPhi"].DefaultCellStyle.Format = "#,0 đ";
                dgvLop.Columns["HocPhi"].DefaultCellStyle.FormatProvider = new CultureInfo("vi-VN");   // 1.800.000 đ
                dgvLop.Columns["ConCho"].HeaderText = "Còn chỗ";
            dgvLop.Columns["KhoaHoc"].FillWeight = 150;

                if (dgvLop.Rows.Count == 0) MessageBox.Show("Không có lớp phù hợp.");
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // =====================================================================
        //                       TAB 3: THỐNG KÊ (Quản lý)
        // =====================================================================

        // 10.1 Báo cáo chuyển đổi trong khoảng thời gian
        private void btnXemTK_Click(object sender, EventArgs e)
        {
            try
            {
                ThongKeTuyenSinh tk = bll.ThongKe(dtpTuNgay.Value.Date, dtpDenNgay.Value.Date);
                txtTong.Text = tk.Tong.ToString();
                txtMoi.Text = tk.Moi.ToString();
                txtDaTuVan.Text = tk.DaTuVan.ToString();
                txtDaDangKy.Text = tk.DaDangKy.ToString();
                txtTuChoi.Text = tk.TuChoi.ToString();
                txtTyLe.Text = tk.TyLe;

                dgvTheoNV.DataSource = tk.TheoNhanVien;
                DatTieuDeThongKe(dgvTheoNV, "Nhân viên");
                dgvTheoKhoa.DataSource = tk.TheoKhoa;
                DatTieuDeThongKe(dgvTheoKhoa, "Khóa học");
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // Hai lưới thống kê dùng chung DongThongKe nên đặt tiêu đề giống nhau
        private void DatTieuDeThongKe(DataGridView dgv, string tenNhom)
        {
            dgv.Columns["Nhom"].HeaderText = tenNhom;
            dgv.Columns["Nhom"].FillWeight = 170;   // cột tên rộng hơn các cột số
            dgv.Columns["SoKhach"].HeaderText = "Số khách";
            dgv.Columns["DaDangKy"].HeaderText = "Đã đăng ký";
            dgv.Columns["TuChoi"].HeaderText = "Từ chối";
            dgv.Columns["TyLe"].HeaderText = "Tỷ lệ";
        }
    }
}
