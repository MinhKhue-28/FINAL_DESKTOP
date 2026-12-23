using System;
using FINAL_DESKTOP.Modules.GhiDanh.ThanhToan.VietQR;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;
using GhiDanhEF = FINAL_DESKTOP.Data.EntityFramework.GhiDanh;

namespace FINAL_DESKTOP.Modules.GhiDanh.GUI
{
    // Màn hình 4: Thanh toán học phí 
    public partial class ucThanhToan : UserControl
    {
        // Màu chung của nhóm
        private readonly Color mauNavy = Color.FromArgb(33, 62, 115);

        private string maGhiDanh = "";   // ghi danh đang thu tiền
        private int tiLeDaThu = 0;       // % đã thu, dùng để vẽ thanh tiến độ

        public ucThanhToan()
        {
            InitializeComponent();
            // In đậm tiêu đề cột 
            dgLichSu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgLichSu.AutoGenerateColumns = false;   // chỉ hiện các cột đã tạo sẵn
        }

        // Mở từ màn hình Theo dõi học phí
        public ucThanhToan(string maGD) : this()
        {
            maGhiDanh = maGD;
        }

        private void ucThanhToan_Load(object sender, EventArgs e)
        {
            Load_ThongTin();
        }

        // ---------------- Lấy dữ liệu ----------------

        private void Load_ThongTin()
        {
            QLTTEntities db = new QLTTEntities();
            GhiDanhEF gd = db.GhiDanhs.Find(maGhiDanh);
            if (gd == null)
                return;

            // Thông tin ghi danh
            txtMaGhiDanh.Text = gd.MaGhiDanh;
            txtHocVien.Text = gd.HocVien.HoTen;
            txtLop.Text = gd.LopHoc.TenLop;

            // Tóm tắt học phí
            int daThu = frmGhiDanh.DaThuCuaGhiDanh(gd);
            txtHocPhiPhaiThu.Text = gd.HocPhiPhaiThu.ToString("N0");
            txtDaThu.Text = daThu.ToString("N0");
            txtConLai.Text = (gd.HocPhiPhaiThu - daThu).ToString("N0");
            tiLeDaThu = gd.HocPhiPhaiThu > 0 ? Math.Min(100, daThu * 100 / gd.HocPhiPhaiThu) : 100;
            lblPhanTram.Text = "Đã thu " + tiLeDaThu + "%";
            VeThanhTienDo();

            // Các đợt chưa đóng đủ
            var listDot = from d in gd.DotDongHocPhis
                          let conLai = d.SoTienPhaiDong - frmGhiDanh.DaThuCuaDot(d)
                          where conLai > 0
                          orderby d.SoThuTuDot
                          select new
                          {
                              d.MaDotDong,
                              TenHienThi = "Đợt " + d.SoThuTuDot + " - hạn " + d.HanDong.ToString("dd/MM/yyyy")
                                         + " (còn " + conLai.ToString("N0") + ")"
                          };
            cboDotDong.DataSource = listDot.ToList();
            cboDotDong.DisplayMember = "TenHienThi";
            cboDotDong.ValueMember = "MaDotDong";

            // Lịch sử phiếu thu
            var listPhieu = from d in gd.DotDongHocPhis
                            from p in d.PhieuThus
                            orderby p.NgayThu descending, p.MaPhieuThu descending
                            select new
                            {
                                p.SoBienLai,
                                p.NgayThu,
                                d.SoThuTuDot,
                                p.SoTien,
                                p.PhuongThucThanhToan,
                                p.TrangThaiPhieu
                            };
            dgLichSu.DataSource = listPhieu.ToList();
        }

        // Thanh tiến độ: phần navy rộng theo % đã thu
        private void VeThanhTienDo()
        {
            pnlTienDoDaThu.Width = pnlTienDo.Width * tiLeDaThu / 100;
        }

        // Khi thay đổi kích thước vùng tiến độ thì vẽ lại thanh tiến độ
        private void pnlTienDo_Resize(object sender, EventArgs e)
        {
            VeThanhTienDo();
        }

        // Số tiền còn lại của đợt đang chọn
        private int ConLaiCuaDot(QLTTEntities db)
        {
            DotDongHocPhi dot = db.DotDongHocPhis.Find(cboDotDong.SelectedValue.ToString());
            return dot.SoTienPhaiDong - frmGhiDanh.DaThuCuaDot(dot);
        }

        // ---------------- Các nút bấm ----------------
        // Hiện tiền cần thu vào txtSoTien 
        private void btnThuDu_Click(object sender, EventArgs e)
        {
            if (!(cboDotDong.SelectedValue is string))
                return;
            QLTTEntities db = new QLTTEntities();
            txtSoTien.Text = ConLaiCuaDot(db).ToString();
        }
 
        // Chuyển khoản: mở form VietQR (Thịnh), form đó tự lưu phiếu thu khi bấm "Đã nhận tiền"
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (!(cboDotDong.SelectedValue is string))
            {
                MessageBox.Show("Không còn đợt nào cần đóng.", "Thông báo");
                return;
            }
            // Phiếu thu phải có mã nhân viên thu
            string maNV = ((frmGhiDanh)FindForm()).MaNV;
            if (maNV == null)
            {
                MessageBox.Show("Bạn cần đăng nhập bằng tài khoản nhân viên để thu học phí.", "Thông báo");
                return;
            }

            QLTTEntities db = new QLTTEntities();
            int soTien;
            if (!int.TryParse(txtSoTien.Text.Trim(), out soTien) || soTien <= 0 || soTien > ConLaiCuaDot(db))
            {
                MessageBox.Show("Số tiền phải lớn hơn 0 và không quá số còn lại của đợt.", "Thông báo");
                txtSoTien.Focus();
                return;
            }
            if (!rdoChuyenKhoan.Checked)
            {
                MessageBox.Show("Hiện chỉ thu được bằng Chuyển khoản (VietQR).", "Thông báo");
                return;
            }

            DotDongHocPhi dot = db.DotDongHocPhis.Find(cboDotDong.SelectedValue.ToString());
            GhiDanhEF gd = dot.GhiDanh;
            using (FrmThanhToan form = new FrmThanhToan())
            {
                // Truyền thông tin qua các thuộc tính Thịnh đã chừa sẵn
                form.SoTien = soTien;
                form.MaDotDong = dot.MaDotDong;
                form.MaNVThu = maNV;
                form.NoiDung = "HP " + gd.MaGhiDanh + " DOT" + dot.SoThuTuDot + " " + gd.MaHV;
                form.ThongTinHocVien = "Học viên: " + gd.MaHV + "  ·  " + gd.HocVien.HoTen
                                     + "  ·  Lớp " + gd.MaLop + "  ·  Đợt " + dot.SoThuTuDot;
                bool xuatHoaDon = form.ShowDialog(this) == DialogResult.OK;
                if (!form.DaThanhToan || string.IsNullOrWhiteSpace(form.MaPhieuThu))
                    return;

                // Hai cách yêu cầu biên lai cùng mở một phiếu duy nhất.
                bool inBienLai = xuatHoaDon || chkInBienLai.Checked;
                LamMoi();
                Load_ThongTin();
                if (inBienLai)
                    using (frmPhieuThu phieu = new frmPhieuThu(form.MaPhieuThu))
                        phieu.ShowDialog(this);
            }
        }

        // ---------------- Hủy = làm mới các ô nhập ----------------

        private void LamMoi()
        {
            txtSoTien.Clear();
            dtpNgayThu.Value = DateTime.Today;
            rdoTienMat.Checked = true;
            txtMaGiaoDich.Clear();
            txtGhiChu.Clear();
            chkInBienLai.Checked = true;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        // Không cho gõ chữ vào ô Đợt đóng, chỉ được chọn trong danh sách
        private void cboDotDong_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        // Nút phương thức đang chọn: nền navy chữ trắng; nút còn lại: nền trắng chữ navy
        private void rdoPhuongThuc_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdo = (RadioButton)sender;
            rdo.ForeColor = rdo.Checked ? Color.White : mauNavy;
        }

        // ---------------- Chuyển màn hình ----------------

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            ((frmGhiDanh)FindForm()).HienManHinh(new ucTheoDoiHocPhi());
        }
    }
}
