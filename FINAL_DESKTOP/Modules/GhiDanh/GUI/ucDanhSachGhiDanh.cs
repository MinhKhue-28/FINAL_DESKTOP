using System;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;
using GhiDanhEF = FINAL_DESKTOP.Data.EntityFramework.GhiDanh;

namespace FINAL_DESKTOP.Modules.GhiDanh.GUI
{
    // Màn hình 1: Danh sách ghi danh (Thêm / Sửa / Xóa ghi danh)
    public partial class ucDanhSachGhiDanh : UserControl
    {
        private string maGhiDanhDangChon = "";   // ghi danh đang chọn trên bảng
        private int hocPhiGoc = 0;               // học phí gốc của lớp đang chọn

        public ucDanhSachGhiDanh()
        {
            InitializeComponent();
            // In đậm tiêu đề cột 
            dgGhiDanh.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgGhiDanh.AutoGenerateColumns = false;   // chỉ hiện các cột đã tạo sẵn
        }

        private void ucDanhSachGhiDanh_Load(object sender, EventArgs e)
        {
            Load_Lop();
        }

        // ---------------- Lấy dữ liệu  ----------------

        // Đổ danh sách lớp vào cboLop, kèm số chỗ còn trống
        private void Load_Lop()
        {
            QLTTEntities db = new QLTTEntities();
            var listLop = from l in db.LopHocs
                          where l.TrangThaiLop == "Đang tuyển sinh" || l.TrangThaiLop == "Đang học"
                          select new
                          {
                              l.MaLop,
                              l.TenLop,
                              l.SiSoDuocDuyet,
                              DaGhiDanh = l.GhiDanhs.Count(g => g.TrangThaiDuyet != "Từ chối")
                          };
            cboLop.DataSource = listLop.ToList()
                .Select(l => new
                {
                    l.MaLop,
                    TenHienThi = l.TenLop + " (còn " + Math.Max(0, l.SiSoDuocDuyet - l.DaGhiDanh) + " chỗ)"
                })
                .ToList();
            cboLop.DisplayMember = "TenHienThi";
            cboLop.ValueMember = "MaLop";
            cboLop.SelectedIndex = -1;
        }

        // Đổ danh sách ghi danh vào dgGhiDanh
        private void Load_GhiDanh()
        {
            QLTTEntities db = new QLTTEntities();
            var listGhiDanh = from g in db.GhiDanhs
                              orderby g.NgayGhiDanh descending
                              select new
                              {
                                  g.MaGhiDanh,
                                  g.HocVien.HoTen,
                                  g.LopHoc.TenLop,
                                  g.NgayGhiDanh,
                                  g.HocPhiPhaiThu,
                                  g.TongTienGiam,
                                  g.TrangThaiGhiDanh
                              };
            dgGhiDanh.DataSource = listGhiDanh.ToList();
        }

        private void btnXemDanhSach_Click(object sender, EventArgs e)
        {
            Load_GhiDanh();
        }

        // ---------------- Tự điền thông tin khi nhập / chọn ----------------

        // Nhập xong mã học viên thì hiện họ tên, số điện thoại
        private void txtMaHocVien_Leave(object sender, EventArgs e)
        {
            QLTTEntities db = new QLTTEntities();
            Data.EntityFramework.HocVien hv = db.HocViens.Find(txtMaHocVien.Text.Trim());
            if (hv != null)
            {
                txtHoTen.Text = hv.HoTen;
                txtSoDienThoai.Text = hv.SDT;
            }
            else
            {
                txtHoTen.Text = "";
                txtSoDienThoai.Text = "";
            }
        }

        // Chọn lớp thì lấy học phí áp dụng của lớp
        private void cboLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            hocPhiGoc = 0;
            if (cboLop.SelectedValue is string)
            {
                QLTTEntities db = new QLTTEntities();
                LopHoc lop = db.LopHocs.Find(cboLop.SelectedValue.ToString());
                if (lop != null)
                    hocPhiGoc = lop.HocPhiApDung;
            }
            txtHocPhiGoc.Text = hocPhiGoc.ToString("N0");
            TinhHocPhiPhaiThu();
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            TinhHocPhiPhaiThu();
        }

        // Học phí phải thu = học phí gốc - tiền giảm
        private void TinhHocPhiPhaiThu()
        {
            int phanTram;
            if (!int.TryParse(txtGiamGia.Text.Trim(), out phanTram) || phanTram < 0 || phanTram > 100)
                phanTram = 0;
            int tienGiam = hocPhiGoc * phanTram / 100;
            txtHocPhiPhaiThu.Text = (hocPhiGoc - tienGiam).ToString("N0");
        }

        // Không cho gõ chữ vào ô Lớp, chỉ được chọn trong danh sách
        private void cboLop_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        // Bấm 1 dòng trên bảng thì đưa thông tin lên các ô
        private void dgGhiDanh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            maGhiDanhDangChon = dgGhiDanh.Rows[e.RowIndex].Cells["colMaGhiDanh"].Value.ToString();

            QLTTEntities db = new QLTTEntities();
            GhiDanhEF gd = db.GhiDanhs.Find(maGhiDanhDangChon);
            txtMaHocVien.Text = gd.MaHV;
            txtHoTen.Text = gd.HocVien.HoTen;
            txtSoDienThoai.Text = gd.HocVien.SDT;
            cboLop.SelectedValue = gd.MaLop;
            dtpNgayGhiDanh.Value = gd.NgayGhiDanh;
            if (gd.NgayBatDauHoc != null)
            {
                dtpNgayBatDauHoc.Value = gd.NgayBatDauHoc.Value;
                dtpNgayBatDauHoc.Checked = true;
            }
            else
                dtpNgayBatDauHoc.Checked = false;
            hocPhiGoc = gd.HocPhiGoc;
            txtHocPhiGoc.Text = gd.HocPhiGoc.ToString("N0");
            txtGiamGia.Text = (gd.TongTienGiam * 100 / gd.HocPhiGoc).ToString();
            txtHocPhiPhaiThu.Text = gd.HocPhiPhaiThu.ToString("N0");
        }

        // ---------------- Kiểm tra dữ liệu nhập ----------------

        private bool KiemTraNhap(out int phanTram)
        {
            phanTram = 0;
            if (((frmGhiDanh)FindForm()).MaNV == null)
            {
                MessageBox.Show("Bạn cần đăng nhập bằng tài khoản nhân viên để ghi danh.", "Thông báo");
                return false;
            }
            if (txtHoTen.Text == "")
            {
                MessageBox.Show("Mã học viên không tồn tại.", "Thông báo");
                txtMaHocVien.Focus();
                return false;
            }
            if (!(cboLop.SelectedValue is string))
            {
                MessageBox.Show("Vui lòng chọn lớp.", "Thông báo");
                cboLop.Focus();
                return false;
            }
            if (!int.TryParse(txtGiamGia.Text.Trim(), out phanTram) || phanTram < 0 || phanTram > 100)
            {
                MessageBox.Show("Giảm giá phải là số nguyên từ 0 đến 100.", "Thông báo");
                txtGiamGia.Focus();
                return false;
            }
            if (dtpNgayBatDauHoc.Checked && dtpNgayBatDauHoc.Value.Date < dtpNgayGhiDanh.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu học không được trước ngày ghi danh.", "Thông báo");
                return false;
            }
            return true;
        }

        // Giảm quá 20% thì phải chờ quản lý duyệt
        private void DatTrangThai(GhiDanhEF gd, int phanTram)
        {
            if (phanTram > 20)
            {
                gd.TrangThaiDuyet = "Chờ duyệt";
                gd.TrangThaiGhiDanh = "Chờ duyệt";
            }
            else
            {
                gd.TrangThaiDuyet = "Không cần duyệt";
                gd.TrangThaiGhiDanh = "Đã ghi danh";
            }
        }

        // Tạo đợt đóng 1 = toàn bộ học phí phải thu, hạn = ngày ghi danh
        private void TaoDotDong(QLTTEntities db, GhiDanhEF gd)
        {
            if (gd.HocPhiPhaiThu <= 0)
                return;
            DotDongHocPhi dot = new DotDongHocPhi();
            dot.MaDotDong = "D" + (db.DotDongHocPhis.Select(d => d.MaDotDong).ToList()
                                     .Select(m => int.Parse(m.Substring(1))).DefaultIfEmpty(0).Max() + 1);
            dot.MaGhiDanh = gd.MaGhiDanh;
            dot.SoThuTuDot = 1;
            dot.HanDong = gd.NgayGhiDanh;
            dot.SoTienPhaiDong = gd.HocPhiPhaiThu;
            db.DotDongHocPhis.Add(dot);
        }

        // ---------------- Thêm ----------------

        private void btnThemGhiDanh_Click(object sender, EventArgs e)
        {
            int phanTram;
            if (!KiemTraNhap(out phanTram))
                return;

            QLTTEntities db = new QLTTEntities();
            string maHV = txtMaHocVien.Text.Trim();
            string maLop = cboLop.SelectedValue.ToString();

            // 1 học viên chỉ ghi danh 1 lần vào 1 lớp
            if (db.GhiDanhs.Any(g => g.MaHV == maHV && g.MaLop == maLop))
            {
                MessageBox.Show("Học viên này đã ghi danh vào lớp này rồi.", "Thông báo");
                return;
            }
            // Lớp phải còn chỗ
            LopHoc lop = db.LopHocs.Find(maLop);
            if (lop.GhiDanhs.Count(g => g.TrangThaiDuyet != "Từ chối") >= lop.SiSoDuocDuyet)
            {
                MessageBox.Show("Lớp này đã đủ sĩ số.", "Thông báo");
                return;
            }

            GhiDanhEF gd = new GhiDanhEF();
            gd.MaGhiDanh = "GD" + (db.GhiDanhs.Select(g => g.MaGhiDanh).ToList()
                                     .Select(m => int.Parse(m.Substring(2))).DefaultIfEmpty(0).Max() + 1);
            gd.MaHV = maHV;
            gd.MaLop = maLop;
            gd.NgayGhiDanh = dtpNgayGhiDanh.Value.Date;
            gd.MaNVLap = ((frmGhiDanh)FindForm()).MaNV;
            gd.HocPhiGoc = lop.HocPhiApDung;
            gd.TongTienGiam = gd.HocPhiGoc * phanTram / 100;
            gd.HocPhiPhaiThu = gd.HocPhiGoc - gd.TongTienGiam;
            if (dtpNgayBatDauHoc.Checked)
                gd.NgayBatDauHoc = dtpNgayBatDauHoc.Value.Date;
            DatTrangThai(gd, phanTram);

            db.GhiDanhs.Add(gd);        
            TaoDotDong(db, gd);
            db.SaveChanges();

            MessageBox.Show("Đã thêm ghi danh " + gd.MaGhiDanh + ".", "Thông báo");
            if (dgGhiDanh.DataSource != null) Load_GhiDanh();   // chỉ làm mới nếu bảng đang hiện
            Load_Lop();
            LamMoi();
        }

        // ---------------- Sửa ----------------

        private void btnSuaGhiDanh_Click(object sender, EventArgs e)
        {
            if (maGhiDanhDangChon == "")
            {
                MessageBox.Show("Vui lòng chọn ghi danh cần sửa trên bảng.", "Thông báo");
                return;
            }
            int phanTram;
            if (!KiemTraNhap(out phanTram))
                return;

            QLTTEntities db = new QLTTEntities();
            GhiDanhEF gd = (from g in db.GhiDanhs
                            where g.MaGhiDanh == maGhiDanhDangChon
                            select g).Single<GhiDanhEF>();

            string maHV = txtMaHocVien.Text.Trim();
            string maLop = cboLop.SelectedValue.ToString();
            LopHoc lop = db.LopHocs.Find(maLop);

            // Đổi học viên / lớp thì kiểm tra trùng và còn chỗ như khi thêm
            if (maHV != gd.MaHV || maLop != gd.MaLop)
            {
                if (db.GhiDanhs.Any(g => g.MaHV == maHV && g.MaLop == maLop && g.MaGhiDanh != gd.MaGhiDanh))
                {
                    MessageBox.Show("Học viên này đã ghi danh vào lớp này rồi.", "Thông báo");
                    return;
                }
                if (maLop != gd.MaLop && lop.GhiDanhs.Count(g => g.TrangThaiDuyet != "Từ chối") >= lop.SiSoDuocDuyet)
                {
                    MessageBox.Show("Lớp này đã đủ sĩ số.", "Thông báo");
                    return;
                }
            }

            int tongTienGiam = lop.HocPhiApDung * phanTram / 100;
            int hocPhiPhaiThuMoi = lop.HocPhiApDung - tongTienGiam;
            bool doiHocPhi = hocPhiPhaiThuMoi != gd.HocPhiPhaiThu;
            bool daCoPhieuThu = gd.DotDongHocPhis.Any(d => d.PhieuThus.Any());

            if (doiHocPhi && daCoPhieuThu)
            {
                MessageBox.Show("Ghi danh đã có phiếu thu nên không thể đổi lớp hoặc giảm giá.", "Thông báo");
                return;
            }
            if (doiHocPhi && (gd.TrangThaiDuyet == "Đã duyệt" || gd.TrangThaiDuyet == "Từ chối"))
            {
                MessageBox.Show("Ghi danh đã được duyệt / từ chối nên không thể đổi giảm giá.", "Thông báo");
                return;
            }

            gd.MaHV = maHV;
            gd.MaLop = maLop;
            gd.NgayGhiDanh = dtpNgayGhiDanh.Value.Date;
            if (dtpNgayBatDauHoc.Checked)
                gd.NgayBatDauHoc = dtpNgayBatDauHoc.Value.Date;
            else
                gd.NgayBatDauHoc = null;

            if (doiHocPhi)
            {
                gd.HocPhiGoc = lop.HocPhiApDung;
                gd.TongTienGiam = tongTienGiam;
                gd.HocPhiPhaiThu = hocPhiPhaiThuMoi;
                DatTrangThai(gd, phanTram);
                // chưa thu tiền nên tạo lại đợt đóng theo học phí mới
                db.DotDongHocPhis.RemoveRange(gd.DotDongHocPhis.ToList());
                TaoDotDong(db, gd);
            }

            db.SaveChanges();

            MessageBox.Show("Đã sửa ghi danh " + gd.MaGhiDanh + ".", "Thông báo");
            if (dgGhiDanh.DataSource != null) Load_GhiDanh();   // chỉ làm mới nếu bảng đang hiện
            Load_Lop();
            LamMoi();
        }

        // ---------------- Xóa ----------------

        private void btnXoaGhiDanh_Click(object sender, EventArgs e)
        {
            if (maGhiDanhDangChon == "")
            {
                MessageBox.Show("Vui lòng chọn ghi danh cần xóa trên bảng.", "Thông báo");
                return;
            }

            QLTTEntities db = new QLTTEntities();
            GhiDanhEF gd = (from g in db.GhiDanhs
                            where g.MaGhiDanh == maGhiDanhDangChon
                            select g).Single<GhiDanhEF>();

            if (gd.DotDongHocPhis.Any(d => d.PhieuThus.Any()) || gd.ChuyenCans.Any()
                || gd.DiemBaiKiemTras.Any() || gd.KetQuaHocTaps.Any() || gd.ChungNhans.Any())
            {
                MessageBox.Show("Ghi danh đã có phiếu thu hoặc dữ liệu học tập nên không thể xóa.", "Thông báo");
                return;
            }
            if (MessageBox.Show("Xóa ghi danh " + gd.MaGhiDanh + "?", "Xác nhận",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            db.DotDongHocPhis.RemoveRange(gd.DotDongHocPhis.ToList());
            db.GhiDanhs.Remove(gd);    
            db.SaveChanges();

            MessageBox.Show("Đã xóa ghi danh.", "Thông báo");
            if (dgGhiDanh.DataSource != null) Load_GhiDanh();   // chỉ làm mới nếu bảng đang hiện
            Load_Lop();
            LamMoi();
        }

        // ---------------- Làm mới  ----------------

        private void LamMoi()
        {
            maGhiDanhDangChon = "";
            hocPhiGoc = 0;
            txtMaHocVien.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            cboLop.SelectedIndex = -1;
            dtpNgayGhiDanh.Value = DateTime.Today;
            dtpNgayBatDauHoc.Value = DateTime.Today;
            dtpNgayBatDauHoc.Checked = false;
            txtHocPhiGoc.Clear();
            txtGiamGia.Text = "0";
            txtHocPhiPhaiThu.Clear();
            txtMaHocVien.Focus();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        // ---------------- Chuyển màn hình ----------------

        private void btnTheoDoiHocPhi_Click(object sender, EventArgs e)
        {
            ((frmGhiDanh)FindForm()).HienManHinh(new ucTheoDoiHocPhi());
        }

        private void btnBaoLuu_Click(object sender, EventArgs e)
        {
            // mang theo ghi danh đang chọn (nếu có) sang màn hình Bảo lưu
            ((frmGhiDanh)FindForm()).HienManHinh(new ucBaoLuu(maGhiDanhDangChon));
        }
    }
}
