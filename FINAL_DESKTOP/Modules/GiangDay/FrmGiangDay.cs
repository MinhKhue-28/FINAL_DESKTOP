using System;
using FINAL_DESKTOP.Common;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Modules.GiangDay
{
    public partial class FrmGiangDay : Form
    {
        public FrmGiangDay()
        {
            InitializeComponent();
        }

        private readonly string vaiTro;

        public FrmGiangDay(string maVaiTro) : this()
        {
            vaiTro = maVaiTro;
            if (!PhanQuyen.DuocPhep(vaiTro, ChucNang.KhoaHoc))
                tabGiangDay.SelectedTab = tabLopHoc;

            tabGiangDay.Selecting += (s, e) =>
            {
                var muc = e.TabPage == tabKhoaHoc ? ChucNang.KhoaHoc :
                    e.TabPage == tabLopHoc ? ChucNang.LopHoc : ChucNang.LichHoc;
                e.Cancel = !PhanQuyen.KiemTra(vaiTro, muc);
            };
        }

        private void FrmGiangDay_Load(object sender, EventArgs e)
        {
            if (PhanQuyen.DuocPhep(vaiTro, ChucNang.KhoaHoc))
            {
                cboLoc.SelectedIndex = 0;
                LoadKhoaHoc();
            }
            TaiDuLieuLop();
            TaiDuLieuLich();
        }

        #region Khóa học
        private const string Ngung = "Ngưng tuyển sinh";
        // lưu mã gốc của dòng được chọn để sửa hoặc xóa đúng khóa
        private string maChon;

        private void LamMoiKhoaHoc() // xóa các ô nhập
        {
            maChon = null;
            dgvKhoaHoc.ClearSelection();
            txtMa.ReadOnly = false;
            txtMa.Clear();
            txtTen.Clear();
            txtTrinhDo.Clear();
            txtHocPhi.Clear();
            txtPhut.Clear();
            txtDauVao.Clear();
            txtDauRa.Clear();
            txtDiem.Clear();
            txtNguong.Clear();
            txtGiaoTrinh.Clear();
            nudBuoi.Value = nudSiSo.Value = 1;
            cboTrangThai.SelectedIndex = 0;
            btnTaoMoi.Enabled = true;
            btnSua.Enabled = btnXoa.Enabled = false;
            lblThongBao.Text = "";
            txtMa.Focus();
        }

        private void LoadKhoaHoc()
        {
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    string tim = txtTim.Text.Trim();
                    string loc = cboLoc.Text;
                    bool tatCa = cboLoc.SelectedIndex == 0;

                    // lấy mấy tt đã tạo cột
                    var ds = from kh in db.KhoaHocs
                             where (tim == "" || kh.MaKhoaHoc.Contains(tim) || kh.TenKhoaHoc.Contains(tim))
                                && (tatCa || kh.TrangThaiTuyenSinh == loc)
                             orderby kh.MaKhoaHoc
                             select new
                             {
                                 kh.MaKhoaHoc, kh.TenKhoaHoc, kh.TrinhDo, kh.SoBuoi,
                                 kh.SiSoToiDa, kh.HocPhiNiemYet, kh.TrangThaiTuyenSinh
                             };

                    dgvKhoaHoc.DataSource = ds.ToList();
                    LamMoiKhoaHoc();
                }
            }
            catch (Exception)
            {
                lblThongBao.Text = "Không tải được khóa học. Hãy kiểm tra kết nối QLTT.";
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiKhoaHoc();
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            cboLoc.SelectedIndex = 0;
            LoadKhoaHoc();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadKhoaHoc();
        }

        private void cboLoc_SelectionChangeCommitted(object sender, EventArgs e) // khi chọn lọc thì tự tải datagv 
        {
            LoadKhoaHoc();
        }

        // kiểm tra khi chọn dòng và ngay trước khi xóa vì liên kết có thể thay đổi
        private bool ChoXoa(KhoaHoc k)
        {
            int soLop = k.LopHocs.Count;
            if (soLop > 0)
            {
                lblThongBao.Text = "Khóa có " + soLop + " lớp liên kết, không thể xóa. ";
                if (k.TrangThaiTuyenSinh == Ngung)
                    lblThongBao.Text += "Đã ngưng tuyển sinh.";
                else
                    lblThongBao.Text += "Chọn “Ngưng tuyển sinh” rồi nhấn Sửa.";
                return false;
            }

            // Any() ktr xem có ít nhất một bản ghi đang tham chiếu đến khóa hay ko
            if (k.BaiKiemTras.Any() || k.ChiTietKhoaQuanTams.Any() || k.KetQuaHocTaps.Any())
            {
                lblThongBao.Text = "Không thể xóa vì khóa học còn dữ liệu liên kết.";
                return false;
            }
            lblThongBao.Text = "";
            return true;
        }

        private void dgvKhoaHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            // lấy mã từ bảng rồi dùng Find để đọc đầy đủ thông tin theo khóa chính
            string ma = dgvKhoaHoc.Rows[e.RowIndex].Cells["MaKhoaHoc"].Value.ToString();
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    KhoaHoc k = db.KhoaHocs.Find(ma);
                    if (k == null) { LamMoiKhoaHoc(); lblThongBao.Text = "Khóa không còn tồn tại. Hãy tải lại."; return; }
                    txtMa.Text = maChon = k.MaKhoaHoc;
                    txtMa.ReadOnly = true;
                    txtTen.Text = k.TenKhoaHoc;
                    txtTrinhDo.Text = k.TrinhDo;
                    txtHocPhi.Text = k.HocPhiNiemYet.ToString("N0").Replace(",", ".");
                    if (!cboTrangThai.Items.Contains(k.TrangThaiTuyenSinh)) cboTrangThai.Items.Add(k.TrangThaiTuyenSinh);
                    cboTrangThai.SelectedItem = k.TrangThaiTuyenSinh;
                    txtDauVao.Text = k.DauVaoKhuyenNghi;
                    txtDauRa.Text = k.MucTieuDauRa;
                    txtPhut.Text = k.SoPhutMoiBuoi.ToString();
                    nudBuoi.Value = k.SoBuoi;
                    nudSiSo.Value = k.SiSoToiDa;
                    txtDiem.Text = k.DiemMucTieu.ToString();
                    txtNguong.Text = k.NguongDiemHoanThanh.ToString();
                    txtGiaoTrinh.Text = k.MoTaGiaoTrinh;
                    btnTaoMoi.Enabled = false;
                    btnSua.Enabled = true;
                    btnXoa.Enabled = ChoXoa(k);
                }
            }
            catch (Exception) { LamMoiKhoaHoc(); lblThongBao.Text = "Không đọc được thông tin liên kết. Hãy tải lại."; }
        }

        // dùng chung khi tạo và sửa khóa học
        private bool DocThongTinKhoaHoc(KhoaHoc k)
        {
            if (txtMa.Text.Trim() == "" || txtTen.Text.Trim() == "" || txtTrinhDo.Text.Trim() == "")
            {
                lblThongBao.Text = "Nhập mã, tên và trình độ.";
                return false;
            }

            // chuyển dữ liệu từ TextBox sang số vì csdl  có ràng buộc
            int tien = Convert.ToInt32(txtHocPhi.Text.Replace(".", ""));
            int phut = Convert.ToInt32(txtPhut.Text);
            // nhận cả 5.5 và 5,5 theo dấu thập phân của máy
            string dau = System.Globalization.NumberFormatInfo.CurrentInfo.NumberDecimalSeparator;
            decimal diem = Convert.ToDecimal(txtDiem.Text.Replace(".", dau).Replace(",", dau));
            decimal nguong = Convert.ToDecimal(txtNguong.Text.Replace(".", dau).Replace(",", dau));

            k.TenKhoaHoc = txtTen.Text.Trim();
            k.TrinhDo = txtTrinhDo.Text.Trim();
            k.TrangThaiTuyenSinh = cboTrangThai.Text;
            k.HocPhiNiemYet = tien;
            k.SoBuoi = (int)nudBuoi.Value;
            k.SiSoToiDa = (int)nudSiSo.Value;
            k.SoPhutMoiBuoi = phut;
            k.DauVaoKhuyenNghi = txtDauVao.Text;
            k.MucTieuDauRa = txtDauRa.Text;
            k.DiemMucTieu = diem;
            k.NguongDiemHoanThanh = nguong;
            k.MoTaGiaoTrinh = txtGiaoTrinh.Text;
            return true;
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            KhoaHoc kh = new KhoaHoc();
            kh.MaKhoaHoc = txtMa.Text.Trim();
            try
            {
                if (!DocThongTinKhoaHoc(kh)) return;
                using (QLTTEntities db = new QLTTEntities())
                {
                    if (db.KhoaHocs.Find(kh.MaKhoaHoc) != null)
                    {
                        lblThongBao.Text = "Mã khóa học đã tồn tại.";
                        return;
                    }
                    db.KhoaHocs.Add(kh);
                    db.SaveChanges();
                }
                LamMoiKhoaHoc();
                MessageBox.Show("Đã tạo " + kh.MaKhoaHoc + ". Nhấn Tải lại để cập nhật danh sách.");
            }
            catch (Exception)
            {
                lblThongBao.Text = "Không tạo được khóa học. Kiểm tra dữ liệu và kết nối QLTT.";
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maChon == null) return;
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    KhoaHoc kh = db.KhoaHocs.Find(maChon);
                    if (kh == null)
                    {
                        lblThongBao.Text = "Khóa không còn tồn tại. Hãy tải lại.";
                        return;
                    }
                    if (!DocThongTinKhoaHoc(kh)) return;
                    db.SaveChanges();
                }
                LamMoiKhoaHoc();
                MessageBox.Show("Đã cập nhật khóa học. Nhấn Tải lại để cập nhật danh sách.");
            }
            catch (Exception)
            {
                lblThongBao.Text = "Không sửa được khóa học.";
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maChon == null || MessageBox.Show("Xóa khóa " + maChon + "?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    KhoaHoc k = db.KhoaHocs.Find(maChon);
                    if (k == null) { LoadKhoaHoc(); return; }
                    if (!ChoXoa(k)) { btnXoa.Enabled = false; return; }
                    db.KhoaHocs.Remove(k);
                    db.SaveChanges();
                }
                LoadKhoaHoc();
            }
            catch (Exception) { lblThongBao.Text = "Không xóa được. Hãy kiểm tra lại."; }
        }
        #endregion
        #region Lớp học
        private const string DangTuyen = "Đang tuyển sinh";
        private const string DaHuy = "Đã hủy";

        private void TaiDuLieuLop()
        {
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    var khoa = db.KhoaHocs.ToList();
                    cboKhoaLop.DataSource = khoa;
                    cboKhoaLop.DisplayMember = "TenKhoaHoc";
                    cboKhoaLop.ValueMember = "MaKhoaHoc";

                    cboGiaoVienLop.DataSource = db.GiaoViens.ToList();
                    cboGiaoVienLop.DisplayMember = "HoTen";
                    cboGiaoVienLop.ValueMember = "MaGV";

                    // tạo danh sách riêng cho ô lọc,thêm lựa chọn tất cả
                    var loc = khoa.ToList();
                    loc.Insert(0, new KhoaHoc { TenKhoaHoc = "Tất cả khóa học" });
                    cboLocKhoaLop.DataSource = loc;
                    cboLocKhoaLop.DisplayMember = "TenKhoaHoc";
                    cboLocKhoaLop.ValueMember = "MaKhoaHoc";
                }
                cboLocKhoaLop.SelectedIndex = 0;
                cboLocLop.SelectedIndex = 0;
                LoadLopHoc();
            }
            catch (Exception)
            {
                LamMoiLop();
                btnMoLop.Enabled = false;
                lblBaoLop.Text = "Không tải được khóa học và giáo viên. Hãy tải lại.";
            }
        }

        private void LamMoiLop()
        {
            dgvLop.ClearSelection();
            txtMaLop.ReadOnly = false;
            txtMaLop.Clear();
            txtTenLop.Clear();
            cboKhoaLop.Enabled = true; 
            cboKhoaLop.SelectedIndex = cboGiaoVienLop.SelectedIndex = -1;
            dtpKhaiGiang.Value = DateTime.Today;
            txtPhiLop.Clear();
            txtSiSoToiDaLop.Clear();
            txtSiSoDuyet.Text = "0";
            cboTrangThaiLop.SelectedItem = DangTuyen; // cho lớp mới sẽ luôn ở trạng thái Đang tuyển sinh
            cboTrangThaiLop.Enabled = false;
            txtLyDoHuy.Clear();
            txtLyDoHuy.Enabled = false;
            btnMoLop.Enabled = true;
            btnSuaLop.Enabled = false;
            lblBaoLop.Text = "";
        }

        private void LoadLopHoc()
        {
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    string tim = txtTimLop.Text.Trim();
                    string ma = "";
                    string tt = "";
                    if (cboLocKhoaLop.SelectedIndex > 0)
                        ma = cboLocKhoaLop.SelectedValue.ToString();
                    if (cboLocLop.SelectedIndex > 0)
                        tt = cboLocLop.Text;

                    var ds = (from l in db.LopHocs
                              where (tim == "" || l.MaLop.Contains(tim) || l.TenLop.Contains(tim))
                                 && (ma == "" || l.MaKhoaHoc == ma)
                                 && (tt == "" || l.TrangThaiLop == tt)
                              orderby l.NgayKhaiGiang descending, l.MaLop
                              select new
                              {
                                  l.MaLop, l.TenLop, l.KhoaHoc.TenKhoaHoc,
                                  l.NgayKhaiGiang, l.GiaoVien.HoTen,
                                  l.SiSoDuocDuyet, l.KhoaHoc.SiSoToiDa, l.TrangThaiLop
                              }).ToList();

                    // để sau khi lấy dữ liệu về, ghép sĩ số đã duyệt và tối đa thành dạng 3/6.
                    dgvLop.DataSource = (from l in ds
                                         select new
                                         {
                                             l.MaLop, l.TenLop, l.TenKhoaHoc, l.NgayKhaiGiang, l.HoTen,
                                             SiSo = l.SiSoDuocDuyet + "/" + l.SiSoToiDa,
                                             l.TrangThaiLop
                                         }).ToList();
                }
                LamMoiLop();
            }
            catch (Exception)
            {
                LamMoiLop();
                lblBaoLop.Text = "Không tải được danh sách lớp. Kiểm tra kết nối QLTT.";
            }
        }

        private void cboKhoaLop_SelectionChangeCommitted(object sender, EventArgs e) // lấy ttin từ bảng Khoa học, khi chọn khóa học thì tự lấy họcphi niêm yết và sĩ số tối đa
        {
            // selectedItem là đối tượng KhoaHoc đã gán vào datasource
            if (cboKhoaLop.SelectedIndex < 0) return;
            KhoaHoc kh = (KhoaHoc)cboKhoaLop.SelectedItem;
            txtPhiLop.Text = kh.HocPhiNiemYet.ToString("N0").Replace(",", ".");
            txtSiSoToiDaLop.Text = kh.SiSoToiDa.ToString();
            lblBaoLop.Text = "";
            if (kh.TrangThaiTuyenSinh != DangTuyen)
                lblBaoLop.Text = "Khóa này đã ngưng tuyển sinh.";
        }

        private void cboTrangThaiLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            // enabled để làm mờ ô để k cho phép nhập
            if (cboTrangThaiLop.Text == "Đã hủy")
                txtLyDoHuy.Enabled = true;
            else
                txtLyDoHuy.Enabled = false;
        }

        private void dgvLop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string ma = dgvLop.Rows[e.RowIndex].Cells["MaLop"].Value.ToString();
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    LopHoc lop = db.LopHocs.Find(ma);
                    if (lop == null) { LoadLopHoc(); return; }

                    txtMaLop.Text = lop.MaLop;
                    txtMaLop.ReadOnly = true;
                    txtTenLop.Text = lop.TenLop;
                    cboKhoaLop.SelectedValue = lop.MaKhoaHoc;
                    cboKhoaLop.Enabled = false; // ko đổi khóa của lớp đã mở
                    cboGiaoVienLop.SelectedValue = lop.MaGVPhuTrach;
                    dtpKhaiGiang.Value = lop.NgayKhaiGiang;
                    txtPhiLop.Text = lop.HocPhiApDung.ToString("N0").Replace(",", ".");
                    txtSiSoToiDaLop.Text = lop.KhoaHoc.SiSoToiDa.ToString();
                    txtSiSoDuyet.Text = lop.SiSoDuocDuyet.ToString();
                    cboTrangThaiLop.SelectedIndex = cboTrangThaiLop.Items.IndexOf(lop.TrangThaiLop);
                    txtLyDoHuy.Text = lop.LyDoHuy;
                    btnMoLop.Enabled = false;

                    btnSuaLop.Enabled = true;
                    cboTrangThaiLop.Enabled = true;
                    txtLyDoHuy.Enabled = cboTrangThaiLop.Text == DaHuy;
                    lblBaoLop.Text = "";
                    if (cboTrangThaiLop.SelectedIndex < 0)
                        lblBaoLop.Text = "Hãy chọn lại trạng thái lớp phù hợp.";
                }
            }
            catch (Exception)
            {
                LamMoiLop();
                lblBaoLop.Text = "Không đọc được thông tin lớp. Hãy tải lại.";
            }
        }

        // dùng chung cho khi mở và cập nhật lớp phải ktra lớp
        private bool KiemTraLop()
        {
            if (txtMaLop.Text.Trim() == "" || txtTenLop.Text.Trim() == "")
                lblBaoLop.Text = "Nhập mã lớp và tên lớp.";
            else if (cboKhoaLop.SelectedIndex < 0 || cboGiaoVienLop.SelectedIndex < 0)
                lblBaoLop.Text = "Chọn khóa học và giáo viên phụ trách.";
            else if (cboTrangThaiLop.SelectedIndex < 0)
                lblBaoLop.Text = "Chọn trạng thái lớp.";
            else if (cboTrangThaiLop.Text == DaHuy && txtLyDoHuy.Text.Trim() == "")
                lblBaoLop.Text = "Nhập lý do hủy lớp.";
            else
                return true;

            return false;
        }

        private void btnMoLop_Click(object sender, EventArgs e)
        {
            if (!KiemTraLop()) return;
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    string ma = txtMaLop.Text.Trim();
                    if (db.LopHocs.Find(ma) != null)
                    {
                        lblBaoLop.Text = "Mã lớp đã tồn tại.";
                        return;
                    }

                    KhoaHoc kh = db.KhoaHocs.Find(cboKhoaLop.SelectedValue);
                    if (kh == null || kh.TrangThaiTuyenSinh != DangTuyen)
                    {
                        lblBaoLop.Text = "Chọn khóa đang tuyển sinh.";
                        return;
                    }

                    GiaoVien gv = db.GiaoViens.Find(cboGiaoVienLop.SelectedValue);
                    if (gv == null || gv.TrangThaiGiangDay != "Đang giảng dạy")
                    {
                        lblBaoLop.Text = "Chọn giáo viên đang giảng dạy.";
                        return;
                    }

                    LopHoc lop = new LopHoc();
                    lop.MaLop = ma;
                    lop.TenLop = txtTenLop.Text.Trim();
                    lop.MaKhoaHoc = kh.MaKhoaHoc;
                    lop.MaGVPhuTrach = gv.MaGV;
                    lop.NgayKhaiGiang = dtpKhaiGiang.Value.Date;
                    // lưu học phí tại thời điểm mở lớp
                    lop.HocPhiApDung = kh.HocPhiNiemYet;
                    // sĩ số được duyệt = sĩ số tối đa của khóa, để Ghi danh biết lớp còn chỗ (để 0 thì database báo lỗi)
                    lop.SiSoDuocDuyet = kh.SiSoToiDa;
                    lop.TrangThaiLop = DangTuyen;
                    lop.TrangThaiBangDiem = "Chưa chốt";

                    db.LopHocs.Add(lop);
                    db.SaveChanges();
                }
                LamMoiLop();
                MessageBox.Show("Đã mở lớp. Nhấn Tải lại để cập nhật danh sách.");
            }
            catch (Exception) { lblBaoLop.Text = "Không mở được lớp. Kiểm tra dữ liệu và kết nối QLTT."; }
        }

        private void btnSuaLop_Click(object sender, EventArgs e)
        {
            if (!KiemTraLop()) return;
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    LopHoc lop = db.LopHocs.Find(txtMaLop.Text.Trim());
                    if (lop == null)
                    {
                        lblBaoLop.Text = "Lớp không còn tồn tại. Hãy tải lại.";
                        return;
                    }

                    GiaoVien gv = db.GiaoViens.Find(cboGiaoVienLop.SelectedValue);
                    if (gv.MaGV != lop.MaGVPhuTrach)
                    {
                        if (gv.TrangThaiGiangDay != "Đang giảng dạy")
                        {
                            lblBaoLop.Text = "Chọn giáo viên đang giảng dạy.";
                            return;
                        }
                    }

                    // ko mở tuyển sinh trở lại nếu khóa đã ngưng tuyển
                    if (lop.TrangThaiLop != DangTuyen && cboTrangThaiLop.Text == DangTuyen &&
                        lop.KhoaHoc.TrangThaiTuyenSinh == Ngung)
                    {
                        lblBaoLop.Text = "Khóa học đã ngưng tuyển sinh.";
                        return;
                    }

                    // khi sửa thì giữ nguyên mã lớp,makhoa,hphi, sĩ số đã duyệt
                    lop.TenLop = txtTenLop.Text.Trim();
                    lop.MaGVPhuTrach = gv.MaGV;
                    lop.NgayKhaiGiang = dtpKhaiGiang.Value.Date;
                    lop.TrangThaiLop = cboTrangThaiLop.Text;
                    if (lop.TrangThaiLop == DaHuy)
                        lop.LyDoHuy = txtLyDoHuy.Text.Trim();
                    else
                        lop.LyDoHuy = null;

                    db.SaveChanges();
                }
                LamMoiLop();
                MessageBox.Show("Đã cập nhật lớp. Nhấn Tải lại để xem thay đổi.");
            }
            catch (Exception) { lblBaoLop.Text = "Không cập nhật được lớp. Kiểm tra dữ liệu và kết nối QLTT."; }
        }

        private void btnMoiLop_Click(object sender, EventArgs e)
        {
            LamMoiLop();
        }

        private void btnTaiLop_Click(object sender, EventArgs e)
        {
            txtTimLop.Clear();
            TaiDuLieuLop();
        }

        private void btnTimLop_Click(object sender, EventArgs e)
        {
            LoadLopHoc();
        }
        #endregion
        #region Lịch học
        private const string ChuaDienRa = "Chưa diễn ra";
        private const string DaDienRa = "Đã diễn ra";

        private void TaiDuLieuLich()
        {
            LamMoiLich();
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    var lop = db.LopHocs.ToList();
                    var gv = db.GiaoViens.ToList();
                    var phong = db.PhongHocs.ToList();
                    cboLichLop.DataSource = lop;
                    cboLichLop.DisplayMember = "TenLop";
                    cboLichLop.ValueMember = "MaLop";
                    cboLichGV.DataSource = gv;
                    cboLichGV.DisplayMember = "HoTen";
                    cboLichGV.ValueMember = "MaGV";
                    cboLichPhong.DataSource = phong;
                    cboLichPhong.DisplayMember = "TenPhong";
                    cboLichPhong.ValueMember = "MaPhong";

                    var locLop = lop.ToList();
                    locLop.Insert(0, new LopHoc { TenLop = "Tất cả lớp" });
                    cboLichLocLop.DataSource = locLop;
                    cboLichLocLop.DisplayMember = "TenLop";
                    cboLichLocLop.ValueMember = "MaLop";

                    var locGV = gv.ToList();
                    locGV.Insert(0, new GiaoVien { HoTen = "Tất cả giáo viên" });
                    cboLichLocGV.DataSource = locGV;
                    cboLichLocGV.DisplayMember = "HoTen";
                    cboLichLocGV.ValueMember = "MaGV";

                    var locPhong = phong.ToList();
                    locPhong.Insert(0, new Data.EntityFramework.PhongHoc { TenPhong = "Tất cả phòng" });
                    cboLichLocPhong.DataSource = locPhong;
                    cboLichLocPhong.DisplayMember = "TenPhong";
                    cboLichLocPhong.ValueMember = "MaPhong";
                }
                cboLichLocLop.SelectedIndex = 0;
                cboLichLocGV.SelectedIndex = 0;
                cboLichLocPhong.SelectedIndex = 0;
                dtpLichTuNgay.Checked = dtpLichDenNgay.Checked = false;
                LoadLichHoc();
            }
            catch (Exception) { lblBaoLich.Text = "Không tải được dữ liệu lịch học. Hãy tải lại."; }
        }

        private void LamMoiLich()
        {
            dgvLichHoc.ClearSelection();
            txtMaBuoiLich.Clear();
            txtLyDoLich.Clear();
            txtTrangThaiLich.Clear();
            cboLichLop.Enabled = true;
            cboLichLop.SelectedIndex = cboLichGV.SelectedIndex = cboLichPhong.SelectedIndex = -1;
            dtpNgayLich.Value = DateTime.Today;
            dtpBatDauLich.Value = DateTime.Today.AddHours(18);
            dtpKetThucLich.Value = DateTime.Today.AddHours(20);
            nudSoBuoiLich.Enabled = true;
            nudSoBuoiLich.Value = 1;
            // bỏ chọn các thứ khi làm mới
            chkThu2.Checked = false;
            chkThu3.Checked = false;
            chkThu4.Checked = false;
            chkThu5.Checked = false;
            chkThu6.Checked = false;
            chkThu7.Checked = false;
            chkCN.Checked = false;
            chkThu2.Enabled = chkThu3.Enabled = chkThu4.Enabled = true;
            chkThu5.Enabled = chkThu6.Enabled = chkThu7.Enabled = chkCN.Enabled = true;
            btnXemTruocLich.Enabled = btnTaoLich.Enabled = true;
            btnDoiLich.Enabled = btnHuyLich.Enabled = false;
            lblBaoLich.Text = "";
        }

        private void LoadLichHoc()
        {
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    string lop = "", gv = "", phong = "";
                    if (cboLichLocLop.SelectedIndex > 0)
                        lop = cboLichLocLop.SelectedValue.ToString();
                    if (cboLichLocGV.SelectedIndex > 0)
                        gv = cboLichLocGV.SelectedValue.ToString();
                    if (cboLichLocPhong.SelectedIndex > 0)
                        phong = cboLichLocPhong.SelectedValue.ToString();

                    // bỏ tick ngày để xem tất cả ngày
                    bool coTu = dtpLichTuNgay.Checked, coDen = dtpLichDenNgay.Checked;
                    DateTime tu = dtpLichTuNgay.Value.Date, den = dtpLichDenNgay.Value.Date;
                    if (coTu && coDen && tu > den)
                    {
                        lblBaoLich.Text = "Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.";
                        return;
                    }

                    var ds = from b in db.BuoiHocs
                             where (lop == "" || b.MaLop == lop)
                                && (gv == "" || b.MaGV == gv)
                                && (phong == "" || b.MaPhong == phong)
                                && (!coTu || b.NgayHoc >= tu)
                                && (!coDen || b.NgayHoc <= den)
                             orderby b.NgayHoc, b.GioBatDau
                             select new
                             {
                                 b.MaBuoiHoc, b.NgayHoc, b.GioBatDau, b.GioKetThuc,
                                 b.LopHoc.TenLop, b.GiaoVien.HoTen, b.PhongHoc.TenPhong,
                                 b.TrangThaiBuoiHoc, b.MaBuoiHocGoc
                             };
                    dgvLichHoc.DataSource = ds.ToList();
                }
                LamMoiLich();
            }
            catch (Exception) { lblBaoLich.Text = "Không tải được lịch học."; }
        }

        private void cboLichLop_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboLichLop.SelectedIndex < 0) return;
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    LopHoc lop = db.LopHocs.Find(cboLichLop.SelectedValue);
                    cboLichGV.SelectedValue = lop.MaGVPhuTrach; // lấy giáo viên và ngày khai giảng của lớp vừa chọn
                    dtpNgayLich.Value = lop.NgayKhaiGiang;
                    // cộng số phút mỗi buổi của khóa vào giờ bắt đầu
                    dtpKetThucLich.Value = dtpBatDauLich.Value.AddMinutes(lop.KhoaHoc.SoPhutMoiBuoi);
                    // buổi đã hủy không tính vào số buổi đã xếp
                    int daXep = (from b in db.BuoiHocs
                                 where b.MaLop == lop.MaLop && b.TrangThaiBuoiHoc != DaHuy
                                 select b).Count();
                    int con = lop.KhoaHoc.SoBuoi - daXep;
                    if (con < 1) con = 1;
                    if (con > nudSoBuoiLich.Maximum) con = (int)nudSoBuoiLich.Maximum;
                    nudSoBuoiLich.Value = con;
                    lblBaoLich.Text = "Đã xếp " + daXep + "/" + lop.KhoaHoc.SoBuoi + " buổi.";
                }
            }
            catch (Exception) { lblBaoLich.Text = "Không đọc được thông tin lớp."; }
        }

        private void dgvLichHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string ma = Convert.ToString(dgvLichHoc.Rows[e.RowIndex].Cells["MaBuoiHoc"].Value);
            if (ma == "") return; // dòng xem trước chưa được lưu
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    BuoiHoc b = db.BuoiHocs.Find(ma);
                    if (b == null) return;
                    txtMaBuoiLich.Text = b.MaBuoiHoc;
                    cboLichLop.SelectedValue = b.MaLop;
                    cboLichLop.Enabled = false;
                    cboLichGV.SelectedValue = b.MaGV;
                    cboLichPhong.SelectedValue = b.MaPhong;
                    dtpNgayLich.Value = b.NgayHoc;
                    dtpBatDauLich.Value = DateTime.Today.Add(b.GioBatDau);
                    dtpKetThucLich.Value = DateTime.Today.Add(b.GioKetThuc);
                    txtTrangThaiLich.Text = b.TrangThaiBuoiHoc;
                    txtLyDoLich.Text = b.LyDoHuy;
                    if (txtLyDoLich.Text == "") txtLyDoLich.Text = b.GhiChu;
                    nudSoBuoiLich.Value = 1;
                    nudSoBuoiLich.Enabled = false;
                    // đổi một buổi cụ thể nên ko cần chọn thứ lặp lại
                    chkThu2.Enabled = chkThu3.Enabled = chkThu4.Enabled = false;
                    chkThu5.Enabled = chkThu6.Enabled = chkThu7.Enabled = chkCN.Enabled = false;
                    btnXemTruocLich.Enabled = btnTaoLich.Enabled = false;
                    btnDoiLich.Enabled = b.TrangThaiBuoiHoc != DaDienRa;
                    btnHuyLich.Enabled = b.TrangThaiBuoiHoc == ChuaDienRa;
                    lblBaoLich.Text = "";
                }
            }
            catch (Exception) { lblBaoLich.Text = "Không đọc được buổi học."; }
        }


        // hai ca trùng giờ nếu ca này bắt đầu trước khi ca kia end và ngc lại
        private bool TrungLich(QLTTEntities db, BuoiHoc b, string maBoQua)
        {
            // khi đổi lịch thì bỏ qua chính buổi đang đổi
            var trung = from x in db.BuoiHocs
                        where x.MaBuoiHoc != maBoQua && x.TrangThaiBuoiHoc != DaHuy
                           && x.NgayHoc == b.NgayHoc
                           && x.GioBatDau < b.GioKetThuc && x.GioKetThuc > b.GioBatDau
                           && (x.MaLop == b.MaLop || x.MaGV == b.MaGV || x.MaPhong == b.MaPhong)
                        select x;
            return trung.Any();
        }

        // lấy số lớn nhất trong các mã dạng B001, B002 rồi cộng 1
        private int SoBuoiTiepTheo(QLTTEntities db)
        {
            var dsMa = from b in db.BuoiHocs select b.MaBuoiHoc;
            int lonNhat = 0;
            foreach (string ma in dsMa)
            {
                int so;
                // bỏ chữ B ở đầu để đọc phần số
                if (ma.StartsWith("B") && int.TryParse(ma.Substring(1), out so) && so > lonNhat)
                    lonNhat = so;
            }
            return lonNhat + 1;
        }

        private bool KiemTraLich(QLTTEntities db)
        {
            if (cboLichLop.SelectedIndex < 0 || cboLichGV.SelectedIndex < 0 || cboLichPhong.SelectedIndex < 0)
            {
                lblBaoLich.Text = "Chọn lớp, giáo viên và phòng học.";
                return false;
            }
            if (dtpKetThucLich.Value.TimeOfDay <= dtpBatDauLich.Value.TimeOfDay)
            {
                lblBaoLich.Text = "Giờ kết thúc phải sau giờ bắt đầu.";
                return false;
            }
            LopHoc lop = db.LopHocs.Find(cboLichLop.SelectedValue);
            GiaoVien gv = db.GiaoViens.Find(cboLichGV.SelectedValue);
            Data.EntityFramework.PhongHoc phong = db.PhongHocs.Find(cboLichPhong.SelectedValue);
            if (lop.TrangThaiLop == DaHuy || lop.TrangThaiLop == "Đã kết thúc")
                lblBaoLich.Text = "Lớp đã hủy hoặc đã kết thúc.";
            else if (dtpNgayLich.Value.Date < lop.NgayKhaiGiang)
                lblBaoLich.Text = "Ngày học không được trước ngày khai giảng.";
            else if (gv.TrangThaiGiangDay != "Đang giảng dạy")
                lblBaoLich.Text = "Chọn giáo viên đang giảng dạy.";
            else if (phong.TrangThaiPhong != "Hoạt động")
                lblBaoLich.Text = "Chọn phòng đang hoạt động.";
            else if (phong.SucChua < lop.SiSoDuocDuyet || phong.SucChua < lop.KhoaHoc.SiSoToiDa)
                lblBaoLich.Text = "Phòng không đủ sức chứa.";
            else
                return true;

            return false;
        }

        // tạo danh sách tạm cho nút xem trước và nút tạo lịch
        private List<BuoiHoc> TaoLich(QLTTEntities db)
        {
            if (!KiemTraLich(db)) return null;
            LopHoc lop = db.LopHocs.Find(cboLichLop.SelectedValue);
            int soBuoi = (int)nudSoBuoiLich.Value;
            int daXep = (from b in db.BuoiHocs
                         where b.MaLop == lop.MaLop && b.TrangThaiBuoiHoc != DaHuy
                         select b).Count();
            if (daXep + soBuoi > lop.KhoaHoc.SoBuoi)
            {
                lblBaoLich.Text = "Số buổi vượt quá số buổi của khóa học.";
                return null;
            }

            // mỗi ô được tick sẽ thêm một thứ vào danh sách
            List<DayOfWeek> thu = new List<DayOfWeek>();
            if (chkThu2.Checked) thu.Add(DayOfWeek.Monday);
            if (chkThu3.Checked) thu.Add(DayOfWeek.Tuesday);
            if (chkThu4.Checked) thu.Add(DayOfWeek.Wednesday);
            if (chkThu5.Checked) thu.Add(DayOfWeek.Thursday);
            if (chkThu6.Checked) thu.Add(DayOfWeek.Friday);
            if (chkThu7.Checked) thu.Add(DayOfWeek.Saturday);
            if (chkCN.Checked) thu.Add(DayOfWeek.Sunday);
            if (soBuoi > 1 && thu.Count == 0)
            {
                lblBaoLich.Text = "Chọn thứ học để tạo nhiều buổi.";
                return null;
            }

            List<BuoiHoc> ds = new List<BuoiHoc>();
            DateTime ngay = dtpNgayLich.Value.Date;
            bool coTrung = false;

            // xét từng ngày từ ngày bắt đầu cho đến khi đủ số buổi
            while (ds.Count < soBuoi)
            {
                // nếu chỉ tạo một buổi thì lấy đúng ngày đã chọn
                if (soBuoi == 1 || thu.Contains(ngay.DayOfWeek))
                {
                    BuoiHoc buoi = new BuoiHoc();
                    buoi.NgayHoc = ngay;
                    buoi.MaLop = cboLichLop.SelectedValue.ToString();
                    buoi.MaGV = cboLichGV.SelectedValue.ToString();
                    buoi.MaPhong = cboLichPhong.SelectedValue.ToString();
                    buoi.GioBatDau = dtpBatDauLich.Value.TimeOfDay;
                    buoi.GioKetThuc = dtpKetThucLich.Value.TimeOfDay;
                    buoi.GhiChu = txtLyDoLich.Text.Trim();

                    // trạng thái này chỉ dùng để xem trước trên bảng
                    if (TrungLich(db, buoi, ""))
                    {
                        buoi.TrangThaiBuoiHoc = "Trùng lịch";
                        coTrung = true;
                    }
                    else
                        buoi.TrangThaiBuoiHoc = "Hợp lệ";
                    ds.Add(buoi);
                }
                ngay = ngay.AddDays(1);
            }

            var xem = from b in ds
                      select new
                      {
                          MaBuoiHoc = "", b.NgayHoc, b.GioBatDau, b.GioKetThuc,
                          TenLop = cboLichLop.Text, HoTen = cboLichGV.Text,
                          TenPhong = cboLichPhong.Text, b.TrangThaiBuoiHoc, b.MaBuoiHocGoc
                      };
            dgvLichHoc.DataSource = xem.ToList();
            dgvLichHoc.ClearSelection();
            if (coTrung)
            {
                lblBaoLich.Text = "Trùng lịch lớp, giáo viên hoặc phòng. Chưa lưu lịch.";
                return null;
            }
            return ds;
        }

        private void btnXemTruocLich_Click(object sender, EventArgs e)
        {
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    var ds = TaoLich(db);
                    if (ds != null)
                        lblBaoLich.Text = "Xem trước " + ds.Count + " buổi hợp lệ. Nhấn Tạo lịch để lưu.";
                }
            }
            catch (Exception) { lblBaoLich.Text = "Không xem trước được lịch."; }
        }

        private void btnTaoLich_Click(object sender, EventArgs e)
        {
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    var ds = TaoLich(db);
                    if (ds == null) return;

                    // lấy số đầu tiên một lần rồi tăng dần cho từng buổi
                    int so = SoBuoiTiepTheo(db);
                    foreach (BuoiHoc b in ds)
                    {
                        b.MaBuoiHoc = "B" + so.ToString("000");
                        b.TrangThaiBuoiHoc = ChuaDienRa;
                        db.BuoiHocs.Add(b);
                        so++;
                    }
                    db.SaveChanges();
                }
                LoadLichHoc();
                lblBaoLich.Text = "Đã tạo lịch học.";
            }
            catch (Exception) { lblBaoLich.Text = "Không tạo được lịch. Kiểm tra dữ liệu."; }
        }

        private void btnDoiLich_Click(object sender, EventArgs e)
        {
            if (txtMaBuoiLich.Text == "") return;
            if (txtLyDoLich.Text.Trim() == "")
            {
                lblBaoLich.Text = "Nhập lý do đổi buổi /xếp bù.";
                return;
            }
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    if (!KiemTraLich(db)) return;
                    BuoiHoc goc = db.BuoiHocs.Find(txtMaBuoiLich.Text);
                    if (goc == null || goc.TrangThaiBuoiHoc == DaDienRa)
                    {
                        lblBaoLich.Text = "Không đổi buổi đã diễn ra.";
                        return;
                    }
                    var thayThe = from b in db.BuoiHocs
                                  where b.MaBuoiHocGoc == goc.MaBuoiHoc
                                  select b;
                    if (thayThe.Any())
                    {
                        lblBaoLich.Text = "Buổi này đã có buổi thay thế. Hãy chọn buổi thay thế.";
                        return;
                    }

                    // buổi đã hủy không được tính vào số buổi, xếp bù chỉ khi lớp còn thiếu buổi
                    int daXep = (from b in db.BuoiHocs
                                 where b.MaLop == goc.MaLop && b.TrangThaiBuoiHoc != DaHuy
                                 select b).Count();
                    if (goc.TrangThaiBuoiHoc == DaHuy && daXep >= goc.LopHoc.KhoaHoc.SoBuoi)
                    {
                        lblBaoLich.Text = "Lớp đã đủ số buổi, không cần xếp bù thêm.";
                        return;
                    }
                    BuoiHoc bu = new BuoiHoc();
                    bu.NgayHoc = dtpNgayLich.Value.Date;
                    bu.MaLop = cboLichLop.SelectedValue.ToString();
                    bu.MaGV = cboLichGV.SelectedValue.ToString();
                    bu.MaPhong = cboLichPhong.SelectedValue.ToString();
                    bu.GioBatDau = dtpBatDauLich.Value.TimeOfDay;
                    bu.GioKetThuc = dtpKetThucLich.Value.TimeOfDay;
                    bu.TrangThaiBuoiHoc = ChuaDienRa;
                    if (goc.TrangThaiBuoiHoc == ChuaDienRa && goc.NgayHoc == bu.NgayHoc
                        && goc.GioBatDau == bu.GioBatDau && goc.GioKetThuc == bu.GioKetThuc
                        && goc.MaGV == bu.MaGV && goc.MaPhong == bu.MaPhong)
                    {
                        lblBaoLich.Text = "Hãy thay đổi ngày, giờ, giáo viên hoặc phòng.";
                        return;
                    }
                    if (TrungLich(db, bu, goc.MaBuoiHoc))
                    {
                        lblBaoLich.Text = "Trùng lịch lớp, giáo viên hoặc phòng.";
                        return;
                    }
                    // giữ buổi gốc để xem lại, buổi mới liên kết qua MaBuoiHocGoc
                    if (goc.TrangThaiBuoiHoc != DaHuy)
                    {
                        goc.TrangThaiBuoiHoc = DaHuy;
                        goc.LyDoHuy = txtLyDoLich.Text.Trim();
                    }
                    bu.MaBuoiHoc = "B" + SoBuoiTiepTheo(db).ToString("000");
                    bu.MaBuoiHocGoc = goc.MaBuoiHoc;
                    bu.GhiChu = txtLyDoLich.Text.Trim();
                    db.BuoiHocs.Add(bu);
                    db.SaveChanges();
                }
                LoadLichHoc();
                lblBaoLich.Text = "Đã đổi /xếp bù buổi học.";
            }
            catch (Exception) { lblBaoLich.Text = "Không đổi được lịch học."; }
        }

        private void btnHuyLich_Click(object sender, EventArgs e)
        {
            if (txtMaBuoiLich.Text == "") return;
            if (txtLyDoLich.Text.Trim() == "")
            {
                lblBaoLich.Text = "Nhập lý do hủy buổi.";
                return;
            }
            if (MessageBox.Show("Hủy buổi " + txtMaBuoiLich.Text + "?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (QLTTEntities db = new QLTTEntities())
                {
                    BuoiHoc b = db.BuoiHocs.Find(txtMaBuoiLich.Text);
                    if (b == null || b.TrangThaiBuoiHoc != ChuaDienRa)
                    {
                        lblBaoLich.Text = "Chỉ hủy được buổi chưa diễn ra.";
                        return;
                    }
                    b.TrangThaiBuoiHoc = DaHuy;
                    b.LyDoHuy = txtLyDoLich.Text.Trim();
                    db.SaveChanges();
                }
                LoadLichHoc();
                lblBaoLich.Text = "Đã hủy buổi học.";
            }
            catch (Exception) { lblBaoLich.Text = "Không hủy được buổi học."; }
        }

        private void btnMoiLich_Click(object sender, EventArgs e)
        {
            LoadLichHoc();
        }

        private void btnTaiLich_Click(object sender, EventArgs e)
        {
            TaiDuLieuLich();
        }

        private void btnTimLich_Click(object sender, EventArgs e)
        {
            LoadLichHoc();
        }

        #endregion

    }
}
