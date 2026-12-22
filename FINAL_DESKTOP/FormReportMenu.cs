using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;   // dùng bộ database chung của nhóm thay cho Model1 riêng

namespace FINAL_DESKTOP
{
    public partial class FormReportMenu : Form
    {
        
        // Sửa các chuỗi này cho đúng với giá trị nhóm lưu trong database
        private const string TuChoi = "Từ chối";
        private const string ChoDuyet = "Chờ duyệt";
        private const string ChuaHoanThanh = "Chưa hoàn thành";
        private const string DaDienRa = "Đã diễn ra";
        private const string CoMat = "Có mặt";
        private const string DiTre = "Đi trễ";

        public FormReportMenu()
        {
            InitializeComponent();
            Load += UcBaoCao_Load;
        }

        // Tài khoản đang đăng nhập, FrmMain truyền qua để R05 biết vai trò
        private TaiKhoan taiKhoan;

        public FormReportMenu(TaiKhoan tk) : this()
        {
            taiKhoan = tk;
        }

        private void UcBaoCao_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            using (var db = new QLTTEntities())
            {
                var khoa = db.KhoaHocs.OrderBy(k => k.TenKhoaHoc)
                             .Select(k => new { k.MaKhoaHoc, k.TenKhoaHoc }).ToList();
                cboKhoa.DisplayMember = "TenKhoaHoc";
                cboKhoa.ValueMember = "MaKhoaHoc";
                cboKhoa.DataSource = khoa;
            }
            chartHocVien.Series["Nghỉ"].LegendText = "Chưa hoàn thành";
            cboKhoa.SelectedIndexChanged += (s, a) => NapLop();
            NapLop();
            NapBieuDo();
        }

        private void NapLop()
        {
            string maKhoa = cboKhoa.SelectedValue as string;
            using (var db = new QLTTEntities())
            {
                var lop = db.LopHocs.Where(l => l.MaKhoaHoc == maKhoa).OrderBy(l => l.TenLop)
                            .Select(l => new { l.MaLop, l.TenLop }).ToList();
                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "MaLop";
                cboLop.DataSource = lop;
            }
        }

        private void NapBieuDo()
        {
            var tu = new DateTime(dtpTu.Value.Year, dtpTu.Value.Month, 1);
            var den = new DateTime(dtpDen.Value.Year, dtpDen.Value.Month, 1);
            if (tu > den)
            {
                MessageBox.Show("Tháng bắt đầu phải trước tháng kết thúc.");
                return;
            }
            string maKhoa = cboKhoa.SelectedValue as string;
            string maLop = cboLop.SelectedValue as string;

            using (var db = new QLTTEntities())
            {
                NapHocVien(db, maKhoa, tu, den);
                NapLapDay(db, maKhoa);
                NapKetQua(db, maLop);
                NapChuyenCan(db, maLop);
            }
            chartKetQua.Titles[0].Text = "Kết quả học tập lớp " + cboLop.Text + " (số HV)";
            chartChuyenCan.Titles[0].Text = "Chuyên cần lớp " + cboLop.Text + " (ngưỡng 80%)";
        }

        private void NapHocVien(QLTTEntities db, string maKhoa, DateTime tu, DateTime den)
        {
            foreach (var s in chartHocVien.Series) s.Points.Clear();
            var ds = db.GhiDanhs.Where(g => g.LopHoc.MaKhoaHoc == maKhoa
                        && g.TrangThaiDuyet != TuChoi && g.TrangThaiDuyet != ChoDuyet);

            for (var dau = tu; dau <= den; dau = dau.AddMonths(1))
            {
                var sau = dau.AddMonths(1);
                string thang = dau.ToString("MM'/'yyyy");

                int moi = ds.Count(g => g.NgayGhiDanh >= dau && g.NgayGhiDanh < sau);
                int dangHoc = ds.Where(g => (DateTime?)g.NgayBatDauHoc < sau
                                && ((DateTime?)g.NgayKetThucHoc == null || (DateTime?)g.NgayKetThucHoc >= dau))
                                .Select(g => g.MaHV).Distinct().Count();
                int nghi = ds.Count(g => g.TrangThaiGhiDanh == ChuaHoanThanh
                                && (DateTime?)g.NgayKetThucHoc >= dau && (DateTime?)g.NgayKetThucHoc < sau);

                chartHocVien.Series["Mới"].Points.AddXY(thang, moi);
                chartHocVien.Series["Đang học"].Points.AddXY(thang, dangHoc);
                chartHocVien.Series["Nghỉ"].Points.AddXY(thang, nghi);
            }
        }

        private void NapLapDay(QLTTEntities db, string maKhoa)
        {
            var ds = db.LopHocs.Where(l => l.MaKhoaHoc == maKhoa).OrderBy(l => l.TenLop)
                .Select(l => new
                {
                    l.TenLop,
                    SiSo = (int?)l.SiSoDuocDuyet,
                    SoHV = l.GhiDanhs.Count(g => g.TrangThaiDuyet != TuChoi
                             && g.TrangThaiDuyet != ChoDuyet)
                }).ToList();

            chartLapDay.Series[0].Points.Clear();
            foreach (var l in ds)
                chartLapDay.Series[0].Points.AddXY(l.TenLop,
                    l.SiSo > 0 ? Math.Round(l.SoHV * 100.0 / l.SiSo.Value) : 0);
        }

        private void NapKetQua(QLTTEntities db, string maLop)
        {
            var ds = db.GhiDanhs.Where(g => g.MaLop == maLop && g.TrangThaiDuyet != TuChoi
                        && g.TrangThaiDuyet != ChoDuyet)
                .Select(g => new
                {
                    Diem = g.KetQuaHocTaps.Select(k => (decimal?)k.DiemTongKet).FirstOrDefault(),
                    Nguong = (decimal?)g.LopHoc.KhoaHoc.NguongDiemHoanThanh
                }).ToList();

            chartKetQua.Series[0].Points.DataBindXY(
                new[] { "Đạt", "Chưa đạt", "Chưa có điểm" },
                new[] { ds.Count(x => x.Diem >= x.Nguong), ds.Count(x => x.Diem < x.Nguong),
                        ds.Count(x => x.Diem == null || x.Nguong == null) });
        }

        private void NapChuyenCan(QLTTEntities db, string maLop)
        {
            var ds = db.GhiDanhs.Where(g => g.MaLop == maLop && g.TrangThaiDuyet != TuChoi
                        && g.TrangThaiDuyet != ChoDuyet)
                .Select(g => new
                {
                    g.HocVien.HoTen,
                    Tong = g.ChuyenCans.Count(c => c.BuoiHoc.TrangThaiBuoiHoc == DaDienRa),
                    Di = g.ChuyenCans.Count(c => c.BuoiHoc.TrangThaiBuoiHoc == DaDienRa
                             && (c.TrangThaiDiemDanh == CoMat || c.TrangThaiDiemDanh == DiTre))
                }).ToList();

            chartChuyenCan.Series[0].Points.Clear();
            chartChuyenCan.ChartAreas[0].AxisX.Interval = 1;
            foreach (var x in ds.Where(x => x.Tong > 0))
                chartChuyenCan.Series[0].Points.AddXY(x.HoTen, Math.Round(x.Di * 100.0 / x.Tong));
        }

        private void btnLoc_Click(object sender, EventArgs e) { NapBieuDo(); }

        // Bảng học viên: R01 (Khuê)
        private void btnBangHocVien_Click(object sender, EventArgs e)
        {
            var bang = new FINAL_DESKTOP.Modules.BaoCao.R01_HocVienTheoThang.UcBaoCaoHocVienTheoThang();
            bang.QuayLai += (s, a) => bang.FindForm().Close();   // nút "← Quay lại" có sẵn trong R01
            MoBang(bang, "Học viên theo tháng");
        }

        // Bảng sĩ số lớp: R02 (Thịnh)
        private void btnBangSiSo_Click(object sender, EventArgs e)
        {
            using (var form = new FrmR02_SiSoVaLapDayLop())
                form.ShowDialog(this);
        }

        // Bảng kết quả: R04 (Băng)
        private void btnBangKetQua_Click(object sender, EventArgs e)
        {
            using (var form = new FINAL_DESKTOP.Modules.BaoCao.R04_KetQuaHocTap.frmRP04KetQuaHocTap())
                form.ShowDialog(this);
        }

        // Bảng chuyên cần: R05 (Nam)
        private void btnBangChuyenCan_Click(object sender, EventArgs e)
        {
            if (taiKhoan == null) return;
            MoBang(new FINAL_DESKTOP.Modules.BaoCao.R05_ChuyenCanVaCanhBao.ucR05ChuyenCan(taiKhoan), "Chuyên cần và cảnh báo");
        }

        // R01 và R05 là UserControl nên đặt vào 1 cửa sổ rồi mở lên
        private void MoBang(UserControl bang, string tieuDe)
        {
            using (var form = new Form())
            {
                form.Text = tieuDe;
                form.ClientSize = new Size(1250, 800);
                form.StartPosition = FormStartPosition.CenterParent;
                bang.Dock = DockStyle.Fill;
                form.Controls.Add(bang);
                form.ShowDialog(this);
            }
        }

        
    }
}

