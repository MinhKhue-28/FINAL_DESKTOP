using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;

namespace FINAL_DESKTOP.Modules.TuyenSinh
{
    // Đặt using trong namespace để HocVien, GhiDanh... luôn là bảng trong EF,
    // không bị nhầm với thư mục Modules.HocVien, Modules.GhiDanh của các bạn khác.
    using FINAL_DESKTOP.Data.EntityFramework;

    // Màn hình Tuyển sinh (UC10, LINQ to Entities), gồm 3 tab:
    //   Khách hàng tiềm năng: 10.2 Thêm khách, 10.3 Sửa thông tin / trạng thái tư vấn, chuyển thành học viên
    //   Gợi ý lớp:            10.4 Gợi ý lớp đang tuyển sinh
    //   Thống kê:             10.1 Báo cáo chuyển đổi (chỉ Quản lý)
    // Mỗi chức năng tự mở QLTTEntities, truy vấn bằng from ... where ... select rồi hiện lên form.
    public partial class ucTuyenSinh : UserControl
    {
        string maTaiKhoan;
        string vaiTro;   // AD, QL, TV, KT, GV
        string maNV;     // mã nhân viên đang đăng nhập

        // Constructor rỗng để mở được trong Designer
        public ucTuyenSinh()
        {
            InitializeComponent();
        }

        // FrmMain gọi constructor này và truyền tài khoản đang đăng nhập
        public ucTuyenSinh(TaiKhoan taiKhoan) : this()
        {
            maTaiKhoan = taiKhoan.MaTaiKhoan;
            vaiTro = taiKhoan.MaVaiTro;

            QLTTEntities db = new QLTTEntities();
            maNV = (from n in db.NhanViens
                    where n.MaTaiKhoan == maTaiKhoan
                    select n.MaNV).FirstOrDefault();
        }

        private void ucTuyenSinh_Load(object sender, EventArgs e)
        {
            if (maTaiKhoan == null) return;   // đang mở trong Designer

            // Phân quyền: chỉ Nhân viên tư vấn và Quản lý được dùng; tab Thống kê chỉ Quản lý
            if (vaiTro != "TV" && vaiTro != "QL")
            {
                tabTuyenSinh.Visible = false;
                MessageBox.Show("Bạn không có quyền sử dụng chức năng này.");
                return;
            }
            if (vaiTro != "QL")
                tabTuyenSinh.TabPages.Remove(tpThongKe);

            try
            {
                Load_NhanVien();
                Load_KhoaHoc();
                cboLocTrangThai.SelectedIndex = 0;
                dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
                LamMoi();
                Load_Khach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // Nhân viên tư vấn đang làm việc + nhân viên đang đăng nhập (để Quản lý cũng tự phụ trách được)
        private void Load_NhanVien()
        {
            QLTTEntities db = new QLTTEntities();
            var listnv = from n in db.NhanViens
                         where n.TrangThaiLamViec == "Đang làm việc"
                            && (n.TaiKhoan.MaVaiTro == "TV" || n.MaNV == maNV)
                         orderby n.MaNV
                         select new { n.MaNV, Ten = n.MaNV + " - " + n.HoTen };
            cboNhanVien.DisplayMember = "Ten";
            cboNhanVien.ValueMember = "MaNV";
            cboNhanVien.DataSource = listnv.ToList();
        }

        // Khóa học: hiện ở ô Khóa quan tâm và tab Gợi ý lớp, dạng "IEL-01 - IELTS Academic 5.5"
        private void Load_KhoaHoc()
        {
            QLTTEntities db = new QLTTEntities();
            var listkhoa = from k in db.KhoaHocs
                           orderby k.MaKhoaHoc
                           select k.MaKhoaHoc.Trim() + " - " + k.TenKhoaHoc;
            cboKhoaGoiY.Items.Add("Tất cả khóa học");
            foreach (string khoa in listkhoa.ToList())
            {
                clbKhoa.Items.Add(khoa);
                cboKhoaGoiY.Items.Add(khoa);
            }
            cboKhoaGoiY.SelectedIndex = 0;
        }

        // "IEL-01 - IELTS Academic 5.5" -> "IEL-01"
        private string LayMaKhoa(string mucKhoa)
        {
            return mucKhoa.Substring(0, mucKhoa.IndexOf(" - "));
        }

        // ===== Kiểm tra định dạng (FrmChuyenHocVien dùng chung) =====

        // SĐT hợp lệ: đúng 10 ký tự, toàn chữ số, bắt đầu bằng số 0
        public static bool SDTHopLe(string sdt)
        {
            if (sdt.Length != 10 || sdt[0] != '0') return false;
            foreach (char c in sdt)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        // Email hợp lệ (mức đơn giản): đúng một dấu @, có dấu chấm sau @, không có khoảng trắng
        public static bool EmailHopLe(string email)
        {
            int viTriA = email.IndexOf('@');
            return viTriA > 0 && viTriA == email.LastIndexOf('@')
                && email.LastIndexOf('.') > viTriA + 1
                && !email.EndsWith(".") && !email.Contains(" ");
        }

        // Sinh mã kế tiếp theo tiền tố. Ví dụ: KH39 -> KH40, HV000036 -> HV000037
        public static string TaoMaMoi(List<string> maDaCo, string tienTo, int soChuSo)
        {
            int lonNhat = 0;
            foreach (string ma in maDaCo)
            {
                int so;
                if (ma.StartsWith(tienTo) && int.TryParse(ma.Substring(tienTo.Length), out so) && so > lonNhat)
                    lonNhat = so;
            }
            return tienTo + (lonNhat + 1).ToString().PadLeft(soChuSo, '0');
        }

        // =====================================================================
        //                       TAB 1: KHÁCH HÀNG TIỀM NĂNG
        // =====================================================================

        // Ngày ghi nhận khách = ngày quan tâm sớm nhất (bảng không có cột ngày tạo)
        private DateTime? NgayGhiNhan(KhachHangTiemNang k)
        {
            DateTime? ngay = null;
            foreach (ChiTietKhoaQuanTam ct in k.ChiTietKhoaQuanTams)
            {
                if (ngay == null || ct.NgayQuanTam < ngay) ngay = ct.NgayQuanTam;
            }
            return ngay;
        }

        // Các khóa khách quan tâm, ví dụ "IEL-01, TOE-01"
        private string KhoaQuanTam(KhachHangTiemNang k)
        {
            List<string> dsMa = new List<string>();
            foreach (ChiTietKhoaQuanTam ct in k.ChiTietKhoaQuanTams)
                dsMa.Add(ct.MaKhoaHoc.Trim());
            return string.Join(", ", dsMa);
        }

        // Tải danh sách khách theo ô tìm kiếm và trạng thái đang lọc. Khách mới ghi nhận đứng trên.
        private void Load_Khach()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string trangThai = "";
            if (cboLocTrangThai.SelectedIndex > 0) trangThai = cboLocTrangThai.Text;

            QLTTEntities db = new QLTTEntities();
            List<KhachHangTiemNang> ds = (from k in db.KhachHangTiemNangs
                                          where (tuKhoa == "" || k.HoTen.Contains(tuKhoa) || k.SDT.Contains(tuKhoa) || k.MaKHTN == tuKhoa)
                                             && (trangThai == "" || k.TrangThai == trangThai)
                                          select k).ToList();
            var listkhach = from k in ds
                            orderby NgayGhiNhan(k) descending, k.MaKHTN descending
                            select new
                            {
                                k.MaKHTN,
                                k.HoTen,
                                k.SDT,
                                KhoaQuanTam = KhoaQuanTam(k),
                                NgayGhiNhan = NgayGhiNhan(k),
                                NhanVien = k.NhanVien.HoTen,
                                k.TrangThai,
                                k.MaHV
                            };
            dgvKhach.DataSource = listkhach.ToList();

            dgvKhach.Columns["MaKHTN"].HeaderText = "Mã KH";
            dgvKhach.Columns["HoTen"].HeaderText = "Họ tên";
            dgvKhach.Columns["SDT"].HeaderText = "SĐT";
            dgvKhach.Columns["KhoaQuanTam"].HeaderText = "Khóa quan tâm";
            dgvKhach.Columns["NgayGhiNhan"].HeaderText = "Ngày ghi nhận";
            dgvKhach.Columns["NgayGhiNhan"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvKhach.Columns["NhanVien"].HeaderText = "NV phụ trách";
            dgvKhach.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvKhach.Columns["MaHV"].HeaderText = "Mã HV";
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
            cboTrangThai.Text = "Mới";
            cboNhanVien.SelectedValue = maNV;   // mặc định người đang nhập phụ trách
            if (cboNhanVien.SelectedValue == null) cboNhanVien.SelectedIndex = -1;
            for (int i = 0; i < clbKhoa.Items.Count; i++)
                clbKhoa.SetItemChecked(i, false);
            txtHoTen.Focus();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        // Bấm vào một dòng: đổ thông tin khách lên các ô nhập
        private void dgvKhach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                string ma = dgvKhach.Rows[e.RowIndex].Cells["MaKHTN"].Value.ToString();
                QLTTEntities db = new QLTTEntities();
                KhachHangTiemNang k = db.KhachHangTiemNangs.Find(ma);

                txtMaKH.Text = k.MaKHTN;
                txtMaHV.Text = k.MaHV;
                txtHoTen.Text = k.HoTen;
                txtSDT.Text = k.SDT;
                txtEmail.Text = k.Email;
                txtLyDo.Text = k.LyDoTuChoi;
                cboTrangThai.Text = k.TrangThai;
                if (k.MaNVPhuTrach == null) cboNhanVien.SelectedIndex = -1;
                else cboNhanVien.SelectedValue = k.MaNVPhuTrach;

                // Tick các khóa khách đang quan tâm
                List<string> maKhoa = new List<string>();
                foreach (ChiTietKhoaQuanTam ct in k.ChiTietKhoaQuanTams)
                    maKhoa.Add(ct.MaKhoaHoc.Trim());   // Trim: cột mã kiểu char có khoảng trắng đệm
                for (int i = 0; i < clbKhoa.Items.Count; i++)
                    clbKhoa.SetItemChecked(i, maKhoa.Contains(LayMaKhoa(clbKhoa.Items[i].ToString())));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải khách hàng: " + ex.Message);
            }
        }

        // Chỉ khi chọn "Từ chối" mới cho nhập lý do
        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtLyDo.Enabled = (cboTrangThai.Text == "Từ chối");
        }

        // Kiểm tra các ô nhập trước khi Thêm / Sửa. Trả về câu báo lỗi, hoặc "" nếu hợp lệ.
        private string KiemTraKhach()
        {
            if (txtHoTen.Text.Trim() == "") return "Vui lòng nhập họ tên khách hàng.";
            if (!SDTHopLe(txtSDT.Text.Trim())) return "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.";
            if (txtEmail.Text.Trim() != "" && !EmailHopLe(txtEmail.Text.Trim())) return "Email không đúng định dạng.";
            if (clbKhoa.CheckedItems.Count == 0) return "Vui lòng chọn ít nhất một khóa học quan tâm.";
            if (cboNhanVien.SelectedValue == null) return "Vui lòng chọn nhân viên phụ trách.";
            if (cboTrangThai.Text == "Từ chối" && txtLyDo.Text.Trim() == "") return "Vui lòng nhập lý do từ chối.";
            return "";
        }

        // Trùng SĐT / email với khách khác chỉ cảnh báo, người dùng vẫn được chọn lưu tiếp
        private bool XacNhanTrung(string maBoQua)
        {
            string sdt = txtSDT.Text.Trim();
            string email = txtEmail.Text.Trim();
            QLTTEntities db = new QLTTEntities();
            var listtrung = from k in db.KhachHangTiemNangs
                            where k.MaKHTN != maBoQua
                               && (k.SDT == sdt || (email != "" && k.Email == email))
                            select k.MaKHTN + " - " + k.HoTen + " - " + k.SDT + " (" + k.TrangThai + ")";
            List<string> trung = listtrung.ToList();
            if (trung.Count == 0) return true;
            return GiaoDien.XacNhan("Số điện thoại hoặc email đã có ở khách:\n"
                + string.Join("\n", trung) + "\n\nBạn có chắc muốn lưu?");
        }

        // Chép các ô nhập vào bản ghi EF (dùng chung cho Thêm và Sửa)
        private void GanThongTin(KhachHangTiemNang k)
        {
            k.HoTen = txtHoTen.Text.Trim();
            k.SDT = txtSDT.Text.Trim();
            k.Email = txtEmail.Text.Trim();
            if (k.Email == "") k.Email = null;
            k.MaNVPhuTrach = cboNhanVien.SelectedValue.ToString();
            k.TrangThai = cboTrangThai.Text;
            k.LyDoTuChoi = null;   // chỉ khách Từ chối mới có lý do
            if (k.TrangThai == "Từ chối") k.LyDoTuChoi = txtLyDo.Text.Trim();
        }

        // Mỗi khóa quan tâm là một dòng ChiTietKhoaQuanTam, ngày quan tâm = hôm nay
        private void ThemKhoaQuanTam(QLTTEntities db, string maKHTN, string maKhoa)
        {
            ChiTietKhoaQuanTam ct = new ChiTietKhoaQuanTam();
            ct.MaKHTN = maKHTN;
            ct.MaKhoaHoc = maKhoa;
            ct.NgayQuanTam = DateTime.Today;
            db.ChiTietKhoaQuanTams.Add(ct);
        }

        // 10.2 Thêm khách mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            string loi = KiemTraKhach();
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }
            // "Đã đăng ký" chỉ có được qua nút Chuyển học viên (vì phải lập hồ sơ)
            if (cboTrangThai.Text == "Đã đăng ký")
            {
                MessageBox.Show("Khách hàng mới không thể chọn trạng thái Đã đăng ký.");
                return;
            }
            if (!XacNhanTrung("")) return;

            try
            {
                QLTTEntities db = new QLTTEntities();
                KhachHangTiemNang k = new KhachHangTiemNang();
                List<string> maDaCo = (from x in db.KhachHangTiemNangs select x.MaKHTN).ToList();
                k.MaKHTN = TaoMaMoi(maDaCo, "KH", 2);
                GanThongTin(k);
                db.KhachHangTiemNangs.Add(k);
                foreach (object muc in clbKhoa.CheckedItems)
                    ThemKhoaQuanTam(db, k.MaKHTN, LayMaKhoa(muc.ToString()));
                db.SaveChanges();   // một lần SaveChanges: lưu hết hoặc không lưu gì

                MessageBox.Show("Thêm khách hàng thành công!");
                Load_Khach();
                txtMaKH.Text = k.MaKHTN;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm khách hàng: " + ex.Message);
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
            string loi = KiemTraKhach();
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }

            try
            {
                QLTTEntities db = new QLTTEntities();
                KhachHangTiemNang k = db.KhachHangTiemNangs.Find(txtMaKH.Text);

                // Luật trạng thái "Đã đăng ký"
                if (k.MaHV != null && cboTrangThai.Text != "Đã đăng ký")
                {
                    MessageBox.Show("Khách hàng đã là học viên " + k.MaHV + ", không thể đổi trạng thái.");
                    return;
                }
                if (k.MaHV == null && cboTrangThai.Text == "Đã đăng ký")
                {
                    MessageBox.Show("Vui lòng dùng chức năng Chuyển học viên để chuyển sang Đã đăng ký.");
                    return;
                }
                if (!XacNhanTrung(k.MaKHTN)) return;

                GanThongTin(k);

                // Các khóa đang được tick
                List<string> maKhoaMoi = new List<string>();
                foreach (object muc in clbKhoa.CheckedItems)
                    maKhoaMoi.Add(LayMaKhoa(muc.ToString()));

                // Bỏ những khóa không còn được chọn
                List<string> maKhoaCu = new List<string>();
                foreach (ChiTietKhoaQuanTam ct in k.ChiTietKhoaQuanTams.ToList())
                {
                    maKhoaCu.Add(ct.MaKhoaHoc.Trim());
                    if (!maKhoaMoi.Contains(ct.MaKhoaHoc.Trim()))
                        db.ChiTietKhoaQuanTams.Remove(ct);
                }
                // Thêm những khóa mới được chọn (khóa đã có thì giữ nguyên ngày quan tâm cũ)
                foreach (string maKhoa in maKhoaMoi)
                {
                    if (!maKhoaCu.Contains(maKhoa))
                        ThemKhoaQuanTam(db, k.MaKHTN, maKhoa);
                }

                db.SaveChanges();
                MessageBox.Show("Sửa khách hàng thành công!");
                Load_Khach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa khách hàng: " + ex.Message);
            }
        }

        // 10.3 Khách đồng ý đăng ký -> lập hồ sơ học viên (mở form nhập hồ sơ)
        private void btnChuyenHV_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text == "")
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trong danh sách.");
                return;
            }
            if (txtMaHV.Text != "")
            {
                MessageBox.Show("Khách hàng đã có hồ sơ học viên " + txtMaHV.Text + ".");
                return;
            }
            FrmChuyenHocVien f = new FrmChuyenHocVien(txtMaKH.Text, maNV);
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
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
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
        //                       TAB 2: GỢI Ý LỚP (10.4)
        // =====================================================================

        // Khi mở tab Gợi ý lớp: nếu đang chọn khách thì chọn sẵn khóa đầu tiên khách quan tâm
        private void tabTuyenSinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabTuyenSinh.SelectedTab != tpGoiY) return;
            if (clbKhoa.CheckedItems.Count > 0)
                cboKhoaGoiY.SelectedItem = clbKhoa.CheckedItems[0];
            btnXemLop_Click(sender, e);
        }

        // Số chỗ còn trống = sĩ số tối đa của khóa - số học viên đang chiếm chỗ
        // (bỏ các ghi danh Chờ duyệt / Từ chối / Đã hủy; LopHoc.SiSoDuocDuyet không phải sức chứa)
        private int ConCho(LopHoc l)
        {
            int daGhiDanh = (from g in l.GhiDanhs
                             where g.TrangThaiGhiDanh != "Chờ duyệt"
                                && g.TrangThaiGhiDanh != "Từ chối"
                                && g.TrangThaiGhiDanh != "Đã hủy"
                             select g).Count();
            int conCho = l.KhoaHoc.SiSoToiDa - daGhiDanh;
            if (conCho < 0) conCho = 0;
            return conCho;
        }

        // Ví dụ kết quả: "T2, T4 (18:00-20:00)"
        private string LichHoc(LopHoc l)
        {
            List<BuoiHoc> buoi = (from b in l.BuoiHocs orderby b.NgayHoc select b).ToList();
            if (buoi.Count == 0) return "Chưa xếp lịch";
            string[] tenThu = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };   // DayOfWeek: 0 = Chủ nhật
            List<string> cacThu = new List<string>();
            foreach (BuoiHoc b in buoi)
            {
                string thu = tenThu[(int)b.NgayHoc.DayOfWeek];
                if (!cacThu.Contains(thu)) cacThu.Add(thu);
            }
            return string.Join(", ", cacThu) + " ("
                + buoi[0].GioBatDau.ToString(@"hh\:mm") + "-" + buoi[0].GioKetThuc.ToString(@"hh\:mm") + ")";
        }

        // Các lớp đang tuyển sinh của khóa đang chọn (hoặc tất cả khóa)
        private void btnXemLop_Click(object sender, EventArgs e)
        {
            try
            {
                string maKhoa = "";   // rỗng = tất cả khóa
                if (cboKhoaGoiY.SelectedIndex > 0) maKhoa = LayMaKhoa(cboKhoaGoiY.Text);

                QLTTEntities db = new QLTTEntities();
                List<LopHoc> ds = (from l in db.LopHocs
                                   where l.TrangThaiLop == "Đang tuyển sinh"
                                      && l.KhoaHoc.TrangThaiTuyenSinh == "Đang tuyển sinh"
                                      && (maKhoa == "" || l.MaKhoaHoc == maKhoa)
                                   orderby l.NgayKhaiGiang
                                   select l).ToList();
                var listlop = from l in ds
                              where !chkConCho.Checked || ConCho(l) > 0
                              select new
                              {
                                  l.MaLop,
                                  KhoaHoc = l.KhoaHoc.TenKhoaHoc,
                                  KhaiGiang = l.NgayKhaiGiang,
                                  LichHoc = LichHoc(l),
                                  GiaoVien = l.GiaoVien.HoTen,
                                  HocPhi = l.HocPhiApDung,
                                  ConCho = ConCho(l)
                              };
                dgvLop.DataSource = listlop.ToList();

                dgvLop.Columns["MaLop"].HeaderText = "Lớp";
                dgvLop.Columns["KhoaHoc"].HeaderText = "Khóa học";
                dgvLop.Columns["KhoaHoc"].FillWeight = 150;
                dgvLop.Columns["KhaiGiang"].HeaderText = "Khai giảng";
                dgvLop.Columns["KhaiGiang"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvLop.Columns["LichHoc"].HeaderText = "Lịch học";
                dgvLop.Columns["GiaoVien"].HeaderText = "Giáo viên";
                dgvLop.Columns["HocPhi"].HeaderText = "Học phí";
                dgvLop.Columns["HocPhi"].DefaultCellStyle.Format = "#,0 đ";
                dgvLop.Columns["HocPhi"].DefaultCellStyle.FormatProvider = new CultureInfo("vi-VN");   // 1.800.000 đ
                dgvLop.Columns["ConCho"].HeaderText = "Còn chỗ";

                if (dgvLop.Rows.Count == 0) MessageBox.Show("Không có lớp phù hợp.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gợi ý lớp: " + ex.Message);
            }
        }

        // =====================================================================
        //                       TAB 3: THỐNG KÊ (10.1, chỉ Quản lý)
        // Tỷ lệ chuyển đổi = số khách Đã đăng ký / tổng số khách được ghi nhận trong khoảng ngày
        // =====================================================================

        private string TinhTyLe(int daDangKy, int tong)
        {
            if (tong == 0) return "-";
            return Math.Round(100.0 * daDangKy / tong, 1) + "%";
        }

        private void btnXemTK_Click(object sender, EventArgs e)
        {
            if (vaiTro != "QL")
            {
                MessageBox.Show("Bạn không có quyền xem báo cáo này.");
                return;
            }
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            if (tuNgay > denNgay)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày.");
                return;
            }

            try
            {
                // B1. Khách có ngày ghi nhận trong khoảng [tuNgay, denNgay], mới nhất đứng trên
                QLTTEntities db = new QLTTEntities();
                List<KhachHangTiemNang> tatCa = (from k in db.KhachHangTiemNangs select k).ToList();
                List<KhachHangTiemNang> ds = (from k in tatCa
                                              where NgayGhiNhan(k) != null
                                                 && NgayGhiNhan(k).Value.Date >= tuNgay
                                                 && NgayGhiNhan(k).Value.Date <= denNgay
                                              orderby NgayGhiNhan(k) descending, k.MaKHTN descending
                                              select k).ToList();
                if (ds.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu tuyển sinh trong khoảng thời gian đã chọn.");
                    return;
                }

                // B2. Đếm tổng và theo từng trạng thái
                int daDangKy = (from k in ds where k.TrangThai == "Đã đăng ký" select k).Count();
                txtTong.Text = ds.Count.ToString();
                txtMoi.Text = (from k in ds where k.TrangThai == "Mới" select k).Count().ToString();
                txtDaTuVan.Text = (from k in ds where k.TrangThai == "Đã tư vấn" select k).Count().ToString();
                txtDaDangKy.Text = daDangKy.ToString();
                txtTuChoi.Text = (from k in ds where k.TrangThai == "Từ chối" select k).Count().ToString();
                txtTyLe.Text = TinhTyLe(daDangKy, ds.Count);

                // B3. Theo nhân viên phụ trách (group by = gom các khách cùng nhân viên)
                var theoNV = from k in ds
                             group k by k.NhanVien.HoTen into nhom
                             select new
                             {
                                 Nhom = nhom.Key,
                                 SoKhach = nhom.Count(),
                                 DaDangKy = (from x in nhom where x.TrangThai == "Đã đăng ký" select x).Count(),
                                 TuChoi = (from x in nhom where x.TrangThai == "Từ chối" select x).Count(),
                                 TyLe = TinhTyLe((from x in nhom where x.TrangThai == "Đã đăng ký" select x).Count(), nhom.Count())
                             };
                dgvTheoNV.DataSource = theoNV.ToList();
                DatTieuDeThongKe(dgvTheoNV, "Nhân viên");

                // B4. Theo khóa học: một khách quan tâm nhiều khóa thì tính cho từng khóa
                var theoKhoa = from k in ds
                               from ct in k.ChiTietKhoaQuanTams
                               group k by ct.KhoaHoc.TenKhoaHoc into nhom
                               select new
                               {
                                   Nhom = nhom.Key,
                                   SoKhach = nhom.Count(),
                                   DaDangKy = (from x in nhom where x.TrangThai == "Đã đăng ký" select x).Count(),
                                   TuChoi = (from x in nhom where x.TrangThai == "Từ chối" select x).Count(),
                                   TyLe = TinhTyLe((from x in nhom where x.TrangThai == "Đã đăng ký" select x).Count(), nhom.Count())
                               };
                dgvTheoKhoa.DataSource = theoKhoa.ToList();
                DatTieuDeThongKe(dgvTheoKhoa, "Khóa học");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message);
            }
        }

        // Hai lưới thống kê có cùng các cột nên đặt tiêu đề giống nhau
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
