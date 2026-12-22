using System;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Modules.GhiDanh.GUI
{
    // Màn hình 2: Theo dõi học phí (phải thu / đã thu / còn lại / hạn nộp)
    public partial class ucTheoDoiHocPhi : UserControl
    {
        public ucTheoDoiHocPhi()
        {
            InitializeComponent();
            // In đậm tiêu đề cột 
            dgHocPhi.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgHocPhi.AutoGenerateColumns = false;   // chỉ hiện các cột đã tạo sẵn
        }

        // Mở màn hình là hiện ngay danh sách 
        private void ucTheoDoiHocPhi_Load(object sender, EventArgs e)
        {
            Load_HocPhi("");
        }

        // ---------------- Lấy dữ liệu  ----------------

        // tuKhoa = "" thì lấy tất cả; ngược lại tìm theo mã GD, mã HV hoặc họ tên
        private void Load_HocPhi(string tuKhoa)
        {
            QLTTEntities db = new QLTTEntities();
            var listGhiDanh = (from g in db.GhiDanhs.Include("DotDongHocPhis.PhieuThus")
                               where g.TrangThaiDuyet != "Từ chối"
                                  && (tuKhoa == ""
                                      || g.MaGhiDanh.Contains(tuKhoa)
                                      || g.MaHV.Contains(tuKhoa)
                                      || g.HocVien.HoTen.Contains(tuKhoa))
                               orderby g.NgayGhiDanh descending
                               select g).ToList();

            // Tính đã thu / còn lại / hạn nộp cho từng ghi danh
            var listHocPhi = from g in listGhiDanh
                             let daThu = frmGhiDanh.DaThuCuaGhiDanh(g)
                             let conLai = g.HocPhiPhaiThu - daThu
                             // hạn nộp = hạn của đợt sớm nhất chưa đóng đủ
                             let hanNop = g.DotDongHocPhis
                                           .Where(d => frmGhiDanh.DaThuCuaDot(d) < d.SoTienPhaiDong)
                                           .OrderBy(d => d.HanDong)
                                           .Select(d => (DateTime?)d.HanDong)
                                           .FirstOrDefault()
                             select new
                             {
                                 g.MaGhiDanh,
                                 g.HocVien.HoTen,
                                 g.LopHoc.TenLop,
                                 PhaiThu = g.HocPhiPhaiThu,
                                 DaThu = daThu,
                                 ConLai = conLai,
                                 HanNop = hanNop,
                                 TinhTrang = g.TrangThaiDuyet == "Chờ duyệt" ? "Chờ duyệt giảm giá"
                                           : conLai <= 0 ? "Đã đóng đủ"
                                           : (hanNop != null && hanNop < DateTime.Today ? "Quá hạn" : "Còn nợ")
                             };
            dgHocPhi.DataSource = listHocPhi.ToList();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            Load_HocPhi(txtTimKiem.Text.Trim());
        }

        private void btnXemDanhSach_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            Load_HocPhi("");
        }

        // ---------------- Chuyển màn hình ----------------
        
        private void btnThuHocPhi_Click(object sender, EventArgs e)
        {
            if (dgHocPhi.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn ghi danh cần thu học phí trên bảng.", "Thông báo");
                return;
            }
            if (dgHocPhi.CurrentRow.Cells["colTinhTrang"].Value.ToString() == "Chờ duyệt giảm giá")
            {
                MessageBox.Show("Ghi danh đang chờ quản lý duyệt giảm giá, chưa thu học phí được.", "Thông báo");
                return;
            }
            if (Convert.ToInt32(dgHocPhi.CurrentRow.Cells["colConLai"].Value) <= 0)
            {
                MessageBox.Show("Ghi danh này đã đóng đủ học phí.", "Thông báo");
                return;
            }
            string maGhiDanh = dgHocPhi.CurrentRow.Cells["colMaGhiDanh"].Value.ToString();
            ((frmGhiDanh)FindForm()).HienManHinh(new ucThanhToan(maGhiDanh));
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            ((frmGhiDanh)FindForm()).HienManHinh(new ucDanhSachGhiDanh());
        }
    }
}
