using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Modules.GhiDanh
{
    // Report phiếu thu học phí (làm theo slide Chương 7 - WinForm Report)
    // Cách mở: new frmPhieuThu("PT043").ShowDialog();  hoặc truyền số biên lai "BL-2026-043"
    public partial class frmPhieuThu : Form
    {
        private string maPhieu = "";      // mã phiếu thu hoặc số biên lai cần xem
        private string soDangXem = "";    // số biên lai của phiếu đang hiện trên report

        public frmPhieuThu()
        {
            InitializeComponent();
        }

        public frmPhieuThu(string maPhieuThu) : this()
        {
            maPhieu = maPhieuThu;
        }

        private void frmPhieuThu_Load(object sender, EventArgs e)
        {
            this.reportViewer1.Visible = false;
            if (maPhieu != "")
            {
                txtSoBienLai.Text = maPhieu;
                XemPhieu();
            }
        }

        private void btnXemPhieu_Click(object sender, EventArgs e)
        {
            XemPhieu();
        }

        // ---------------- Set nguồn dữ liệu cho Report & gán Report vào ReportViewer ----------------

        private void XemPhieu()
        {
            string so = txtSoBienLai.Text.Trim();
            if (so == "")
            {
                MessageBox.Show("Vui lòng nhập số biên lai.", "Thông báo");
                txtSoBienLai.Focus();
                return;
            }

            QLTTEntities db = new QLTTEntities();
            var listPhieu = (from p in db.PhieuThus
                             where p.SoBienLai == so || p.MaPhieuThu == so
                             select p).ToList();
            if (listPhieu.Count == 0)
            {
                this.reportViewer1.Visible = false;
                lblDaIn.Text = "";
                soDangXem = "";
                MessageBox.Show("Không tìm thấy phiếu thu " + so + ".", "Thông báo");
                return;
            }

            var query = (from p in listPhieu
                         select new
                         {
                             SoBienLai = p.SoBienLai,
                             NgayThu = p.NgayThu,
                             MaHV = p.DotDongHocPhi.GhiDanh.MaHV,
                             HoTen = p.DotDongHocPhi.GhiDanh.HocVien.HoTen,
                             MaGhiDanh = p.DotDongHocPhi.MaGhiDanh,
                             MaLop = p.DotDongHocPhi.GhiDanh.MaLop,
                             TenLop = p.DotDongHocPhi.GhiDanh.LopHoc.TenLop,
                             TenKhoaHoc = p.DotDongHocPhi.GhiDanh.LopHoc.KhoaHoc.TenKhoaHoc,
                             DotDong = "Đợt " + p.DotDongHocPhi.SoThuTuDot + " – hạn nộp "
                                       + p.DotDongHocPhi.HanDong.ToString("dd/MM/yyyy"),
                             SoTien = p.SoTien,
                             BangChu = DocSoTien(p.SoTien),
                             PhuongThucThanhToan = p.PhuongThucThanhToan,
                             MaGiaoDich = p.MaGiaoDich,
                             GhiChu = p.GhiChu,
                             NhanVienThu = p.NhanVien != null ? p.NhanVien.HoTen : p.MaNVThu
                         }).ToList();

            this.reportViewer1.Visible = true;
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "FINAL_DESKTOP.Modules.GhiDanh.PhieuThu.rptPhieuThu.rdlc";
            this.reportViewer1.LocalReport.DataSources.Clear();
            this.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetPhieuThu", query));
            this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);   // xem như trang in
            this.reportViewer1.ZoomMode = ZoomMode.Percent;
            this.reportViewer1.ZoomPercent = 100;
            this.reportViewer1.RefreshReport();

            soDangXem = listPhieu[0].SoBienLai;
            HienTrangThaiIn(listPhieu[0]);
        }

        // Kiểm tra đã có phiếu trên report chưa
        private bool DaCoPhieu()
        {
            if (soDangXem == "")
            {
                MessageBox.Show("Vui lòng nhập số biên lai và bấm Xem phiếu trước.", "Thông báo");
                return false;
            }
            return true;
        }

        // ---------------- In ----------------

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (!DaCoPhieu())
                return;
            if (this.reportViewer1.PrintDialog() == DialogResult.OK)
                GhiNhanDaIn();
        }

        // ---------------- Xuất PDF ----------------

        private void btnXuatPDF_Click(object sender, EventArgs e)
        {
            if (!DaCoPhieu())
                return;

            SaveFileDialog luu = new SaveFileDialog();
            luu.Filter = "File PDF (*.pdf)|*.pdf";
            luu.FileName = soDangXem + ".pdf";
            if (luu.ShowDialog() != DialogResult.OK)
                return;

            byte[] pdf = this.reportViewer1.LocalReport.Render("PDF");
            System.IO.File.WriteAllBytes(luu.FileName, pdf);
            MessageBox.Show("Đã xuất phiếu thu ra file:\n" + luu.FileName, "Thông báo");
        }

        // Dòng trạng thái dưới cùng: phiếu đã in chưa
        private void HienTrangThaiIn(PhieuThu pt)
        {
            lblDaIn.Text = pt.DaIn && pt.ThoiDiemIn.HasValue
                ? "Đã in lúc " + pt.ThoiDiemIn.Value.ToString("dd/MM/yyyy HH:mm")
                : "Phiếu chưa được in";
        }

        // Bấm biểu tượng máy in trên thanh công cụ của ReportViewer cũng ghi nhận đã in
        private void reportViewer1_PrintingBegin(object sender, ReportPrintEventArgs e)
        {
            GhiNhanDaIn();
        }

        // Ghi nhận phiếu đã in (DaIn, ThoiDiemIn)
        private void GhiNhanDaIn()
        {
            QLTTEntities db = new QLTTEntities();
            PhieuThu pt = (from p in db.PhieuThus
                           where p.SoBienLai == soDangXem
                           select p).FirstOrDefault();
            if (pt == null)
                return;
            pt.DaIn = true;
            pt.ThoiDiemIn = DateTime.Now;
            db.SaveChanges();
            HienTrangThaiIn(pt);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ---------------- Đọc số tiền thành chữ ----------------

        private static readonly string[] chuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        private static readonly string[] donVi = { "", " nghìn", " triệu", " tỷ" };

        // Đọc 3 chữ số; docDu = true khi phía trước còn nhóm lớn hơn (đọc cả "không trăm" và "lẻ")
        private static string DocBaSo(int n, bool docDu)
        {
            int tram = n / 100, chuc = n / 10 % 10, dv = n % 10;
            string kq = "";
            if (docDu || tram > 0)
                kq = chuSo[tram] + " trăm";

            if (chuc == 0)
            {
                if (dv > 0)
                    kq += (kq != "" ? " lẻ " : "") + chuSo[dv];
            }
            else if (chuc == 1)
            {
                kq += (kq != "" ? " " : "") + "mười";
                if (dv == 5) kq += " lăm";
                else if (dv > 0) kq += " " + chuSo[dv];
            }
            else
            {
                kq += (kq != "" ? " " : "") + chuSo[chuc] + " mươi";
                if (dv == 1) kq += " mốt";
                else if (dv == 5) kq += " lăm";
                else if (dv > 0) kq += " " + chuSo[dv];
            }
            return kq;
        }

        public static string DocSoTien(int soTien)
        {
            if (soTien == 0)
                return "Không đồng";

            // Tách thành các nhóm 3 chữ số: nhom[0] = hàng đơn vị, nhom[1] = nghìn, ...
            int[] nhom = new int[4];
            int so = Math.Abs(soTien), soNhom = 0;
            while (so > 0)
            {
                nhom[soNhom++] = so % 1000;
                so /= 1000;
            }

            string kq = "";
            for (int i = soNhom - 1; i >= 0; i--)
            {
                if (nhom[i] == 0)
                    continue;
                kq += (kq != "" ? " " : "") + DocBaSo(nhom[i], i < soNhom - 1) + donVi[i];
            }
            if (soTien < 0)
                kq = "âm " + kq;
            return char.ToUpper(kq[0]) + kq.Substring(1) + " đồng";
        }
    }
}
