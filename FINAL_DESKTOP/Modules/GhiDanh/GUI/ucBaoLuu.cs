using System;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;
using GhiDanhEF = FINAL_DESKTOP.Data.EntityFramework.GhiDanh;

namespace FINAL_DESKTOP.Modules.GhiDanh.GUI
{
    // Màn hình 3: Bảo lưu ghi danh
    //   - Bảo lưu    : TrangThaiGhiDanh = "Bảo lưu", NgayKetThucHoc = ngày bảo lưu
    //   - Hủy bảo lưu: trả lại trạng thái cũ, NgayKetThucHoc = null
    public partial class ucBaoLuu : UserControl
    {
        public ucBaoLuu()
        {
            InitializeComponent();
            // In đậm tiêu đề cột 
            dgBaoLuu.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgBaoLuu.AutoGenerateColumns = false;   // chỉ hiện các cột đã tạo sẵn
        }

        // Mở từ màn hình Danh sách, mang theo ghi danh đang chọn
        public ucBaoLuu(string maGhiDanh) : this()
        {
            txtMaGhiDanh.Text = maGhiDanh;
        }

        // Mở màn hình là hiện ngay danh sách bảo lưu; mở từ Danh sách thì hiện thêm thông tin ghi danh đã chọn
        private void ucBaoLuu_Load(object sender, EventArgs e)
        {
            Load_BaoLuu();
            if (txtMaGhiDanh.Text != "")
                Load_ThongTin();
        }

        // ---------------- Tính số buổi và giá trị bảo lưu ----------------

        // Số buổi đã diễn ra từ ngày bắt đầu học đến ngày bảo lưu
        private int SoBuoiDaHoc(GhiDanhEF gd, DateTime ngayBaoLuu)
        {
            return gd.LopHoc.BuoiHocs.Count(b => b.TrangThaiBuoiHoc == "Đã diễn ra"
                                              && (gd.NgayBatDauHoc == null || b.NgayHoc >= gd.NgayBatDauHoc)
                                              && b.NgayHoc <= ngayBaoLuu);
        }

        // Giá trị bảo lưu = đã thu x số buổi còn lại / tổng số buổi
        private int GiaTriBaoLuu(GhiDanhEF gd, DateTime ngayBaoLuu)
        {
            int tongBuoi = gd.LopHoc.KhoaHoc.SoBuoi;
            int conLai = Math.Max(0, tongBuoi - SoBuoiDaHoc(gd, ngayBaoLuu));
            return tongBuoi > 0 ? frmGhiDanh.DaThuCuaGhiDanh(gd) * conLai / tongBuoi : 0;
        }

        // ---------------- Lấy dữ liệu ----------------

        // Danh sách các ghi danh đang bảo lưu
        private void Load_BaoLuu()
        {
            QLTTEntities db = new QLTTEntities();
            var listGhiDanh = (from g in db.GhiDanhs
                               where g.TrangThaiGhiDanh == "Bảo lưu"
                               orderby g.NgayKetThucHoc descending
                               select g).ToList();
            var listBaoLuu = from g in listGhiDanh
                             select new
                             {
                                 g.MaGhiDanh,
                                 g.HocVien.HoTen,
                                 g.LopHoc.TenLop,
                                 g.NgayBatDauHoc,
                                 NgayBaoLuu = g.NgayKetThucHoc,
                                 DaThu = frmGhiDanh.DaThuCuaGhiDanh(g),
                                 GiaTriBaoLuu = GiaTriBaoLuu(g, g.NgayKetThucHoc ?? DateTime.Today),
                                 g.TrangThaiGhiDanh
                             };
            dgBaoLuu.DataSource = listBaoLuu.ToList();
        }

        private void btnXemDanhSach_Click(object sender, EventArgs e)
        {
            Load_BaoLuu();
        }

        // Điền thông tin của ghi danh có mã trong txtMaGhiDanh
        private void Load_ThongTin()
        {
            QLTTEntities db = new QLTTEntities();
            GhiDanhEF gd = db.GhiDanhs.Find(txtMaGhiDanh.Text.Trim());
            if (gd == null)
            {
                XoaThongTin();
                return;
            }

            // Đang bảo lưu thì tính theo ngày đã bảo lưu, chưa thì theo ngày đang chọn
            DateTime ngayBaoLuu = dtpNgayBaoLuu.Value.Date;
            if (gd.TrangThaiGhiDanh == "Bảo lưu" && gd.NgayKetThucHoc != null)
                ngayBaoLuu = gd.NgayKetThucHoc.Value;

            txtHocVien.Text = gd.HocVien.HoTen;
            txtLop.Text = gd.LopHoc.TenLop;
            txtNgayBatDauHoc.Text = gd.NgayBatDauHoc != null ? gd.NgayBatDauHoc.Value.ToString("dd/MM/yyyy") : "";
            txtHocPhiPhaiThu.Text = gd.HocPhiPhaiThu.ToString("N0");
            txtDaThu.Text = frmGhiDanh.DaThuCuaGhiDanh(gd).ToString("N0");
            txtSoBuoi.Text = SoBuoiDaHoc(gd, ngayBaoLuu) + " / " + gd.LopHoc.KhoaHoc.SoBuoi;
            txtGiaTriBaoLuu.Text = GiaTriBaoLuu(gd, ngayBaoLuu).ToString("N0");
            txtTrangThaiGhiDanh.Text = gd.TrangThaiGhiDanh;
        }

        // Xóa hết thông tin trên các ô
        private void XoaThongTin()
        {
            txtHocVien.Clear();
            txtLop.Clear();
            txtNgayBatDauHoc.Clear();
            txtHocPhiPhaiThu.Clear();
            txtDaThu.Clear();
            txtSoBuoi.Clear();
            txtGiaTriBaoLuu.Clear();
            txtTrangThaiGhiDanh.Clear();
        }

        private void txtMaGhiDanh_Leave(object sender, EventArgs e)
        {
            Load_ThongTin();
        }

        // Đổi ngày bảo lưu thì tính lại số buổi và giá trị bảo lưu
        private void dtpNgayBaoLuu_ValueChanged(object sender, EventArgs e)
        {
            if (txtMaGhiDanh.Text.Trim() != "")
                Load_ThongTin();
        }

        // Bấm 1 dòng trên bảng thì đưa thông tin lên các ô
        private void dgBaoLuu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            txtMaGhiDanh.Text = dgBaoLuu.Rows[e.RowIndex].Cells["colMaGhiDanh"].Value.ToString();
            Load_ThongTin();
        }

        // ---------------- Bảo lưu ----------------

        private void btnBaoLuu_Click(object sender, EventArgs e)
        {
            QLTTEntities db = new QLTTEntities();
            if (db.GhiDanhs.Find(txtMaGhiDanh.Text.Trim()) == null)
            {
                MessageBox.Show("Mã ghi danh không tồn tại.", "Thông báo");
                txtMaGhiDanh.Focus();
                return;
            }
            GhiDanhEF gd = (from g in db.GhiDanhs
                            where g.MaGhiDanh == txtMaGhiDanh.Text.Trim()
                            select g).Single<GhiDanhEF>();

            if (gd.TrangThaiGhiDanh != "Đã ghi danh" && gd.TrangThaiGhiDanh != "Đang học")
            {
                MessageBox.Show("Chỉ bảo lưu được ghi danh đang ở trạng thái \"Đã ghi danh\" hoặc \"Đang học\".", "Thông báo");
                return;
            }
            DateTime ngayBaoLuu = dtpNgayBaoLuu.Value.Date;
            if (gd.NgayBatDauHoc != null && ngayBaoLuu < gd.NgayBatDauHoc.Value)
            {
                MessageBox.Show("Ngày bảo lưu không được trước ngày bắt đầu học.", "Thông báo");
                return;
            }
            if (MessageBox.Show("Bảo lưu ghi danh " + gd.MaGhiDanh + " với giá trị "
                    + GiaTriBaoLuu(gd, ngayBaoLuu).ToString("N0") + " đồng?", "Xác nhận",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            gd.TrangThaiGhiDanh = "Bảo lưu";
            gd.NgayKetThucHoc = ngayBaoLuu;
            db.SaveChanges();

            MessageBox.Show("Đã bảo lưu ghi danh " + gd.MaGhiDanh + ".", "Thông báo");
            Load_BaoLuu();
            Load_ThongTin();
        }

        // ---------------- Hủy bảo lưu  ----------------

        private void btnHuyBaoLuu_Click(object sender, EventArgs e)
        {
            QLTTEntities db = new QLTTEntities();
            if (db.GhiDanhs.Find(txtMaGhiDanh.Text.Trim()) == null)
            {
                MessageBox.Show("Mã ghi danh không tồn tại.", "Thông báo");
                txtMaGhiDanh.Focus();
                return;
            }
            GhiDanhEF gd = (from g in db.GhiDanhs
                            where g.MaGhiDanh == txtMaGhiDanh.Text.Trim()
                            select g).Single<GhiDanhEF>();

            if (gd.TrangThaiGhiDanh != "Bảo lưu")
            {
                MessageBox.Show("Ghi danh này không ở trạng thái bảo lưu.", "Thông báo");
                return;
            }

            gd.TrangThaiGhiDanh = gd.NgayBatDauHoc != null ? "Đang học" : "Đã ghi danh";
            gd.NgayKetThucHoc = null;
            db.SaveChanges();

            MessageBox.Show("Đã hủy bảo lưu ghi danh " + gd.MaGhiDanh + ".", "Thông báo");
            Load_BaoLuu();
            Load_ThongTin();
        }

        // ---------------- Chuyển màn hình ----------------

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            ((frmGhiDanh)FindForm()).HienManHinh(new ucDanhSachGhiDanh());
        }
    }
}
