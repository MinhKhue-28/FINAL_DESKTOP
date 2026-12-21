using FINAL_DESKTOP.Modules.NhanSu.Data;   // Lớp NhanSuDataContext, GiaoVien, NhanVien (LINQ to SQL - NhanSu.dbml)
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FINAL_DESKTOP.Modules.NhanSu
{
    public partial class frmNhanSu : Form
    {
        public frmNhanSu()
        {
            InitializeComponent();
            // Định dạng 2 bảng 
            DinhDangBang(dgGiaoVien);
            DinhDangBang(dgNhanVien);
        }

        // Định dạng bảng DataGridView
        private void DinhDangBang(DataGridView dg)
        {
            dg.BackgroundColor = Color.White;
            dg.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dg.DefaultCellStyle.ForeColor = Color.Black;
            dg.EnableHeadersVisualStyles = false;
            dg.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dg.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(234, 240, 252);
            dg.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(33, 62, 115);
            dg.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(234, 240, 252);
            dg.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 62, 115);
        }

        private void frmNhanSu_Load(object sender, EventArgs e)
        {
            
        }

        // =====================================================================
        //                          QUẢN LÝ GIÁO VIÊN
        // =====================================================================

        // Load_GiaoVien 
        private void Load_GiaoVien()
        {
            NhanSuDataContext db = new NhanSuDataContext();
            var listgiaovien = from giaovien in db.GiaoViens
                               select new
                               {
                                   giaovien.MaGV,
                                   giaovien.HoTen,
                                   giaovien.SDT,
                                   giaovien.Email,
                                   giaovien.DiaChi,
                                   giaovien.TrinhDoChuyenMon,
                                   giaovien.SoNamKinhNghiem,
                                   giaovien.TrangThaiGiangDay
                               };
            dgGiaoVien.DataSource = listgiaovien;
        }

        // Kiểm tra dữ liệu nhập trước khi Thêm / Sửa
        private bool KiemTra_GiaoVien()
        {
            if (txtMaGV.Text.Trim() == "" || txtHoTen.Text.Trim() == "" || txtSDT.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập Mã GV, Họ tên và Số điện thoại!");
                return false;
            }
            if (txtSoNamKN.Text.Trim() == "")
                txtSoNamKN.Text = "0";
            int soNam;
            if (!int.TryParse(txtSoNamKN.Text.Trim(), out soNam))
            {
                MessageBox.Show("Số năm kinh nghiệm phải là số nguyên!");
                return false;
            }
            if (txtTrangThai.Text.Trim() == "")
                txtTrangThai.Text = "Đang giảng dạy";
            return true;
        }

        // Thêm GV
        private void btnThemGV_Click(object sender, EventArgs e)
        {
            if (!KiemTra_GiaoVien()) return;
            try
            {
                NhanSuDataContext db = new NhanSuDataContext();
                GiaoVien gv = new GiaoVien();
                gv.MaGV = txtMaGV.Text.Trim();
                gv.HoTen = txtHoTen.Text.Trim();
                gv.SDT = txtSDT.Text.Trim();
                gv.Email = txtEmail.Text.Trim();
                gv.DiaChi = txtDiaChi.Text.Trim();
                gv.TrinhDoChuyenMon = txtTrinhDo.Text.Trim();
                gv.SoNamKinhNghiem = Convert.ToInt32(txtSoNamKN.Text);
                gv.TrangThaiGiangDay = txtTrangThai.Text.Trim();
                db.GiaoViens.InsertOnSubmit(gv);
                db.SubmitChanges();

                MessageBox.Show("Thêm giáo viên thành công!");
                if (dgGiaoVien.DataSource != null) Load_GiaoVien();   // chỉ làm mới nếu bảng đang hiện
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm giáo viên: " + ex.Message);
            }
        }

        // Sửa GV
        // KHÔNG gán lại MaGV vì MaGV là khóa chính (LINQ to SQL không cho sửa khóa chính).
        private void btnSuaGV_Click(object sender, EventArgs e)
        {
            if (!KiemTra_GiaoVien()) return;
            try
            {
                NhanSuDataContext db = new NhanSuDataContext();
                GiaoVien gv = (from giaovien in db.GiaoViens
                               where giaovien.MaGV == txtMaGV.Text.Trim()
                               select giaovien).Single<GiaoVien>();
                gv.HoTen = txtHoTen.Text.Trim();
                gv.SDT = txtSDT.Text.Trim();
                gv.Email = txtEmail.Text.Trim();
                gv.DiaChi = txtDiaChi.Text.Trim();
                gv.TrinhDoChuyenMon = txtTrinhDo.Text.Trim();
                gv.SoNamKinhNghiem = Convert.ToInt32(txtSoNamKN.Text);
                gv.TrangThaiGiangDay = txtTrangThai.Text.Trim();
                db.SubmitChanges();

                MessageBox.Show("Sửa giáo viên thành công!");
                if (dgGiaoVien.DataSource != null) Load_GiaoVien();   // chỉ làm mới nếu bảng đang hiện
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa giáo viên: " + ex.Message);
            }
        }

        // Xóa GV
        private void btnXoaGV_Click(object sender, EventArgs e)
        {
            if (txtMaGV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn giáo viên cần xóa!");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa giáo viên " + txtMaGV.Text + "?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.No) return;
            try
            {
                NhanSuDataContext db = new NhanSuDataContext();
                GiaoVien gv = (from giaovien in db.GiaoViens
                               where giaovien.MaGV == txtMaGV.Text.Trim()
                               select giaovien).Single<GiaoVien>();
                db.GiaoViens.DeleteOnSubmit(gv);
                db.SubmitChanges();

                MessageBox.Show("Xóa giáo viên thành công!");
                if (dgGiaoVien.DataSource != null) Load_GiaoVien();   // chỉ làm mới nếu bảng đang hiện
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa giáo viên: " + ex.Message);
            }
        }

        // Tìm kiếm theo Mã GV hoặc Họ tên
        private void btnTimGV_Click(object sender, EventArgs e)
        {
            NhanSuDataContext db = new NhanSuDataContext();
            string tukhoa = txtTimKiemGV.Text.Trim();
            var listgiaovien = from giaovien in db.GiaoViens
                               where giaovien.MaGV.Contains(tukhoa) || giaovien.HoTen.Contains(tukhoa)
                               select new
                               {
                                   giaovien.MaGV,
                                   giaovien.HoTen,
                                   giaovien.SDT,
                                   giaovien.Email,
                                   giaovien.DiaChi,
                                   giaovien.TrinhDoChuyenMon,
                                   giaovien.SoNamKinhNghiem,
                                   giaovien.TrangThaiGiangDay
                               };
            dgGiaoVien.DataSource = listgiaovien;
        }

        // Nhấn nút Xem Danh Sách GV để tải danh sách giáo viên
        private void btnXemDanhSachGV_Click(object sender, EventArgs e)
        {
            txtTimKiemGV.Clear();
            try
            {
                Load_GiaoVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách giáo viên: " + ex.Message);
            }
        }

        // Làm Mới GV
        private void btnLamMoiGV_Click(object sender, EventArgs e)
        {
            //xóa trắng các ô nhập để nhập giáo viên mới
            txtMaGV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtTrinhDo.Clear();
            txtSoNamKN.Clear();
            txtTrangThai.Clear();
            txtTimKiemGV.Clear();
            txtMaGV.Focus();      // đưa con trỏ về ô Mã GV
        }

        // Click vào 1 dòng trên lưới -> đổ dữ liệu lên các TextBox
        private void dgGiaoVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgGiaoVien.Rows[e.RowIndex];
            txtMaGV.Text = Convert.ToString(row.Cells["MaGV"].Value);
            txtHoTen.Text = Convert.ToString(row.Cells["HoTen"].Value);
            txtSDT.Text = Convert.ToString(row.Cells["SDT"].Value);
            txtEmail.Text = Convert.ToString(row.Cells["Email"].Value);
            txtDiaChi.Text = Convert.ToString(row.Cells["DiaChi"].Value);
            txtTrinhDo.Text = Convert.ToString(row.Cells["TrinhDoChuyenMon"].Value);
            txtSoNamKN.Text = Convert.ToString(row.Cells["SoNamKinhNghiem"].Value);
            txtTrangThai.Text = Convert.ToString(row.Cells["TrangThaiGiangDay"].Value);
        }

        // =====================================================================
        //                          QUẢN LÝ NHÂN VIÊN
        // =====================================================================

        private void Load_NhanVien()
        {
            NhanSuDataContext db = new NhanSuDataContext();
            var listnhanvien = from nhanvien in db.NhanViens
                               select new
                               {
                                   nhanvien.MaNV,
                                   nhanvien.HoTen,
                                   nhanvien.SDT,
                                   nhanvien.Email,
                                   nhanvien.DiaChi,
                                   nhanvien.TrangThaiLamViec
                               };
            dgNhanVien.DataSource = listnhanvien;
        }

        // Kiểm tra dữ liệu nhập trước khi Thêm / Sửa
        private bool KiemTra_NhanVien()
        {
            if (txtMaNV.Text.Trim() == "" || txtHoTenNV.Text.Trim() == "" || txtSDTNV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập Mã NV, Họ tên và Số điện thoại!");
                return false;
            }
            if (txtTrangThaiNV.Text.Trim() == "")
                txtTrangThaiNV.Text = "Đang làm việc";
            return true;
        }

        // Thêm NV
        private void btnThemNV_Click(object sender, EventArgs e)
        {
            if (!KiemTra_NhanVien()) return;
            try
            {
                NhanSuDataContext db = new NhanSuDataContext();
                NhanVien nv = new NhanVien();
                nv.MaNV = txtMaNV.Text.Trim();
                nv.HoTen = txtHoTenNV.Text.Trim();
                nv.SDT = txtSDTNV.Text.Trim();
                nv.Email = txtEmailNV.Text.Trim();
                nv.DiaChi = txtDiaChiNV.Text.Trim();
                nv.TrangThaiLamViec = txtTrangThaiNV.Text.Trim();
                db.NhanViens.InsertOnSubmit(nv);
                db.SubmitChanges();

                MessageBox.Show("Thêm nhân viên thành công!");
                if (dgNhanVien.DataSource != null) Load_NhanVien();   // chỉ làm mới nếu bảng đang hiện
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm nhân viên: " + ex.Message);
            }
        }

        // Sửa NV
        private void btnSuaNV_Click(object sender, EventArgs e)
        {
            if (!KiemTra_NhanVien()) return;
            try
            {
                NhanSuDataContext db = new NhanSuDataContext();
                NhanVien nv = (from nhanvien in db.NhanViens
                               where nhanvien.MaNV == txtMaNV.Text.Trim()
                               select nhanvien).Single<NhanVien>();
                nv.HoTen = txtHoTenNV.Text.Trim();
                nv.SDT = txtSDTNV.Text.Trim();
                nv.Email = txtEmailNV.Text.Trim();
                nv.DiaChi = txtDiaChiNV.Text.Trim();
                nv.TrangThaiLamViec = txtTrangThaiNV.Text.Trim();
                db.SubmitChanges();

                MessageBox.Show("Sửa nhân viên thành công!");
                if (dgNhanVien.DataSource != null) Load_NhanVien();   // chỉ làm mới nếu bảng đang hiện
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa nhân viên: " + ex.Message);
            }
        }

        // Xóa NV 
        private void btnXoaNV_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên " + txtMaNV.Text + "?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.No) return;
            try
            {
                NhanSuDataContext db = new NhanSuDataContext();
                NhanVien nv = (from nhanvien in db.NhanViens
                               where nhanvien.MaNV == txtMaNV.Text.Trim()
                               select nhanvien).Single<NhanVien>();
                db.NhanViens.DeleteOnSubmit(nv);
                db.SubmitChanges();

                MessageBox.Show("Xóa nhân viên thành công!");
                if (dgNhanVien.DataSource != null) Load_NhanVien();   // chỉ làm mới nếu bảng đang hiện
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa nhân viên: " + ex.Message);
            }
        }

        // Tìm kiếm theo Mã NV hoặc Họ tên
        private void btnTimKiemNV_Click(object sender, EventArgs e)
        {
            NhanSuDataContext db = new NhanSuDataContext();
            string tukhoa = txtTimKiemNV.Text.Trim();
            var listnhanvien = from nhanvien in db.NhanViens
                               where nhanvien.MaNV.Contains(tukhoa) || nhanvien.HoTen.Contains(tukhoa)
                               select new
                               {
                                   nhanvien.MaNV,
                                   nhanvien.HoTen,
                                   nhanvien.SDT,
                                   nhanvien.Email,
                                   nhanvien.DiaChi,
                                   nhanvien.TrangThaiLamViec
                               };
            dgNhanVien.DataSource = listnhanvien;
        }
        // Nhấn nút Xem Danh Sách NV để tải danh sách nhân viên
        private void btnXemDanhSachNV_Click(object sender, EventArgs e)
        {
            txtTimKiemNV.Clear();
            try
            {
                Load_NhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message);
            }
        }

        // Làm Mới NV
        private void btnLamMoiNV_Click(object sender, EventArgs e)
        {
            //xóa trắng các ô nhập để nhập nhân viên mới
            txtMaNV.Clear();
            txtHoTenNV.Clear();
            txtSDTNV.Clear();
            txtEmailNV.Clear();
            txtDiaChiNV.Clear();
            txtTrangThaiNV.Clear();
            txtTimKiemNV.Clear();
            txtMaNV.Focus();      // đưa con trỏ về ô Mã NV
        }

        // Click vào 1 dòng trên lưới -> đổ dữ liệu lên các TextBox
        private void dgNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgNhanVien.Rows[e.RowIndex];
            txtMaNV.Text = Convert.ToString(row.Cells["MaNV"].Value);
            txtHoTenNV.Text = Convert.ToString(row.Cells["HoTen"].Value);
            txtSDTNV.Text = Convert.ToString(row.Cells["SDT"].Value);
            txtEmailNV.Text = Convert.ToString(row.Cells["Email"].Value);
            txtDiaChiNV.Text = Convert.ToString(row.Cells["DiaChi"].Value);
            txtTrangThaiNV.Text = Convert.ToString(row.Cells["TrangThaiLamViec"].Value);
        }
    }
}
