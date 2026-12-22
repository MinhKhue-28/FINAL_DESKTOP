using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;
using Microsoft.Reporting.WinForms;

namespace FINAL_DESKTOP.Modules.BaoCao.R01_HocVienTheoThang
{
    // Báo cáo R01 (Khuê): số học viên mới, đang học và nghỉ học theo từng tháng
    // Mẫu báo cáo ở R01_HocVienTheoThang.rdlc, ReportViewer (viewer) kéo sẵn trong Designer
    public sealed partial class UcBaoCaoHocVienTheoThang : UserControl
    {
        private static readonly CultureInfo VanHoa = CultureInfo.GetCultureInfo("vi-VN");
        // Các điều kiện đã thêm ở phần Lọc nâng cao
        private readonly List<DieuKien> dieuKiens = new List<DieuKien>();
        // true khi báo cáo đã hiện xong
        private bool coKetQua;

        // Các ô, nút nằm trong Designer, xếp giống R02 và R05. Mặc định xem 3 tháng gần nhất
        public UcBaoCaoHocVienTheoThang()
        {
            InitializeComponent();
            cboCot.SelectedIndex = 0;
            cboToanTu.SelectedIndex = 0;
            tuThang.Value = DateTime.Today.AddMonths(-2);
            denThang.Value = DateTime.Today;
            tuThang.ValueChanged += ThayDoiBoLoc;
            denThang.ValueChanged += ThayDoiBoLoc;

            // Báo cáo vẽ xong mà không lỗi thì ghi nhận đã có kết quả
            viewer.RenderingComplete += (s, e) =>
            {
                if (!viewer.Visible) return;
                coKetQua = e.Exception == null;
                if (e.Exception != null)
                    trangThai.Text = "Không thể hiển thị báo cáo. Vui lòng thử lại.";
            };
        }

        // Đổi tháng hoặc điều kiện lọc thì ẩn báo cáo cũ, bấm Xem lại cho đúng số liệu
        private void ThayDoiBoLoc(object sender, EventArgs e)
        {
            coKetQua = false;
            viewer.Visible = false;
            trangThai.Text = "";
        }

        // between cần 2 giá trị nên mới hiện ô thứ hai
        private void cboToanTu_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtGiaTri2.Visible = cboToanTu.Text == "between";
        }

        // Thêm 1 điều kiện: cột, toán tử, giá trị, nối với điều kiện trước bằng VÀ/HOẶC
        // Câu truy vấn hiện ra bên cạnh nút, ví dụ: (Học viên mới >= 3) and (Nghỉ trong tháng = 0)
        private void btnThemDK_Click(object sender, EventArgs e)
        {
            int so1, so2 = 0;
            bool trongKhoang = cboToanTu.Text == "between";
            if (!DocSo(txtGiaTri.Text, out so1) || (trongKhoang && !DocSo(txtGiaTri2.Text, out so2)))
            {
                BaoLoi("Giá trị phải là số nguyên từ 0 trở lên.");
                return;
            }
            if (trongKhoang && so1 > so2)
            {
                BaoLoi("Giá trị đầu không được lớn hơn giá trị sau.");
                return;
            }

            if (dieuKiens.Count > 0)
                lblCauTruyVan.Text += rdoHoac.Checked ? " or " : " and ";
            lblCauTruyVan.Text += "(" + cboCot.Text + " " + cboToanTu.Text + " " + so1 + (trongKhoang ? " and " + so2 : "") + ")";
            dieuKiens.Add(new DieuKien
            {
                Hoac = rdoHoac.Checked, Cot = cboCot.SelectedIndex, ToanTu = cboToanTu.Text,
                GiaTri = so1, GiaTriDen = so2
            });
            txtGiaTri.Clear();
            txtGiaTri2.Clear();
            ThayDoiBoLoc(sender, e);
        }

        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            dieuKiens.Clear();
            lblCauTruyVan.Text = "";
            cboCot.SelectedIndex = 0;
            cboToanTu.SelectedIndex = 0;
            rdoVa.Checked = true;
            txtGiaTri.Clear();
            txtGiaTri2.Clear();
            ThayDoiBoLoc(sender, e);
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            XemBaoCao();
        }

        // Nút Xem: kiểm tra khoảng tháng, tính số liệu từng tháng, lọc theo điều kiện, thêm dòng tổng rồi đổ vào báo cáo
        private void XemBaoCao()
        {
            ThucHien(() =>
            {
                DateTime tu = DauThang(tuThang.Value);
                DateTime den = DauThang(denThang.Value);
                if (tu > den)
                    throw new InvalidOperationException("Từ tháng phải nhỏ hơn hoặc bằng Đến tháng.");
                if (den.Year == 9999 && den.Month == 12)
                    throw new InvalidOperationException("Đến tháng vượt ngoài khoảng có thể tính báo cáo.");
                if (txtGiaTri.Text.Trim() != "")
                    throw new InvalidOperationException("Bạn chưa bấm Thêm điều kiện cho giá trị vừa nhập.");

                coKetQua = false;
                viewer.Visible = false;
                trangThai.Text = "Đang tải báo cáo…";
                // Tính số liệu tất cả các tháng rồi giữ lại tháng thỏa bộ lọc
                List<DongR01> cacThang = TongHop(tu, den);
                List<DongR01> ketQua = cacThang.Where(KhopDieuKien).ToList();
                if (ketQua.Count == 0)
                {
                    viewer.Visible = false;
                    trangThai.Text = "Không có tháng thỏa bộ lọc.";
                    return;
                }

                // Cộng số mới và số nghỉ. Số đang học lấy ở cuối tháng cuối cùng sau lọc.
                int soThang = ketQua.Count;
                DongR01 cuoi = ketQua[soThang - 1];
                ketQua.Add(new DongR01
                {
                    Thang = dieuKiens.Count == 0 ? "Cả kỳ" : "Kết quả lọc",
                    HocVienMoi = ketQua.Sum(d => d.HocVienMoi),
                    DangHoc = cuoi.DangHoc,
                    NghiHoc = ketQua.Sum(d => d.NghiHoc),
                    LaTong = true
                });

                // Đổ danh sách vào báo cáo RDLC (nguồn dữ liệu tên BaoCaoR01) và hiện lên
                viewer.Reset();
                viewer.ProcessingMode = ProcessingMode.Local;
                viewer.ShowToolBar = true;
                viewer.ZoomMode = ZoomMode.PageWidth;   // phóng vừa khung
                viewer.LocalReport.ReportEmbeddedResource = "FINAL_DESKTOP.Modules.BaoCao.R01_HocVienTheoThang.R01_HocVienTheoThang.rdlc";
                viewer.LocalReport.DataSources.Add(new ReportDataSource("BaoCaoR01", ketQua));
                viewer.Visible = true;
                viewer.RefreshReport();
                trangThai.Text = "";
            });
        }

        // Tính số liệu từng tháng trong khoảng đã chọn
        //   Học viên mới: số hồ sơ lập trong tháng
        //   Đang học: học viên có ghi danh đã duyệt, đã bắt đầu học và chưa kết thúc tính tới cuối tháng
        //   Nghỉ học: học viên có ghi danh "Đã nghỉ" với ngày kết thúc rơi vào tháng đó
        private static List<DongR01> TongHop(DateTime tu, DateTime den)
        {
            DateTime het = den.AddMonths(1);
            using (var db = new QLTTEntities())
            {
                var lapHoSo = db.HocViens.AsNoTracking()
                    .Where(h => h.NgayLapHoSo >= tu && h.NgayLapHoSo < het)
                    .GroupBy(h => new { Nam = h.NgayLapHoSo.Year, Thang = h.NgayLapHoSo.Month })
                    .Select(g => new { g.Key.Nam, g.Key.Thang, So = g.Count() }).ToList();
                // Chỉ tính ghi danh đã duyệt hoặc không cần duyệt
                var ghiDanhHopLe = db.GhiDanhs.AsNoTracking()
                    .Where(g => g.TrangThaiDuyet == "Đã duyệt" || g.TrangThaiDuyet == "Không cần duyệt");
                var lopDaBatDau = ghiDanhHopLe
                    .Where(g => g.NgayBatDauHoc.HasValue && g.NgayBatDauHoc.Value < het &&
                        (!g.NgayKetThucHoc.HasValue || g.NgayKetThucHoc.Value >= tu) &&
                        (g.TrangThaiGhiDanh == "Đang học" || g.TrangThaiGhiDanh == "Hoàn thành" ||
                         g.TrangThaiGhiDanh == "Chưa hoàn thành" || g.TrangThaiGhiDanh == "Đã nghỉ"))
                    .Select(g => new { g.MaHV, g.NgayBatDauHoc, g.NgayKetThucHoc }).ToList();
                var ngayNghi = ghiDanhHopLe
                    .Where(g => g.TrangThaiGhiDanh == "Đã nghỉ" && g.NgayKetThucHoc.HasValue &&
                        g.NgayKetThucHoc.Value >= tu && g.NgayKetThucHoc.Value < het)
                    .Select(g => new { g.MaHV, Ngay = g.NgayKetThucHoc.Value }).ToList();

                // Dùng Distinct để tránh đếm trùng học viên học nhiều lớp.
                var bang = new List<DongR01>();
                for (DateTime thang = tu; thang <= den; thang = thang.AddMonths(1))
                {
                    DateTime thangSau = thang.AddMonths(1);
                    bang.Add(new DongR01
                    {
                        Thang = thang.ToString("MM/yyyy", VanHoa),
                        HocVienMoi = lapHoSo.Where(x => x.Nam == thang.Year && x.Thang == thang.Month)
                            .Select(x => x.So).FirstOrDefault(),
                        DangHoc = lopDaBatDau.Where(x => x.NgayBatDauHoc.Value < thangSau &&
                                (!x.NgayKetThucHoc.HasValue || x.NgayKetThucHoc.Value >= thangSau))
                            .Select(x => x.MaHV).Distinct().Count(),
                        NghiHoc = ngayNghi.Where(x => x.Ngay >= thang && x.Ngay < thangSau)
                            .Select(x => x.MaHV).Distinct().Count()
                    });
                }
                return bang;
            }
        }

        // VÀ được tính trước HOẶC, như khi kết hợp điều kiện SQL.
        // Ví dụ: A VÀ B HOẶC C nghĩa là (A và B) hoặc C
        private bool KhopDieuKien(DongR01 dong)
        {
            bool nhomVa = true;
            for (int i = 0; i < dieuKiens.Count; i++)
            {
                DieuKien dk = dieuKiens[i];
                if (i > 0 && dk.Hoac)
                {
                    if (nhomVa) return true;
                    nhomVa = true;
                }
                nhomVa = nhomVa && dk.Khop(dong);
            }
            return nhomVa;
        }

        // Chạy 1 việc, lỗi thì báo bằng hộp thoại thay vì làm văng app
        private void ThucHien(Action action)
        {
            try { action(); }
            catch (Exception ex)
            {
                if (!coKetQua)
                    trangThai.Text = "Chưa tải được báo cáo. Kiểm tra điều kiện và bấm Xem lại.";
                BaoLoi(ex.GetBaseException().Message);
            }
        }

        private void BaoLoi(string noiDung)
        {
            MessageBox.Show(this, noiDung, "Báo cáo R01", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Đọc số nguyên không âm
        private static bool DocSo(string chu, out int so)
        {
            return int.TryParse(chu.Trim(), out so) && so >= 0;
        }

        private static DateTime DauThang(DateTime d) => new DateTime(d.Year, d.Month, 1);

        // 1 điều kiện lọc. Khop kiểm tra 1 tháng có thỏa điều kiện này không
        private sealed class DieuKien
        {
            public bool Hoac;          // true: nối với điều kiện trước bằng HOẶC
            public int Cot;            // 0: học viên mới, 1: đang học, 2: nghỉ
            public string ToanTu;
            public int GiaTri, GiaTriDen;

            public bool Khop(DongR01 dong)
            {
                int so = Cot == 0 ? dong.HocVienMoi : (Cot == 1 ? dong.DangHoc : dong.NghiHoc);
                switch (ToanTu)
                {
                    case "=": return so == GiaTri;
                    case ">": return so > GiaTri;
                    case ">=": return so >= GiaTri;
                    case "<": return so < GiaTri;
                    case "<=": return so <= GiaTri;
                    case "between": return so >= GiaTri && so <= GiaTriDen;
                    default: throw new InvalidOperationException("Toán tử lọc chưa hợp lệ.");
                }
            }
        }

        // 1 dòng trong báo cáo: tháng và 3 chỉ tiêu. LaTong = true là dòng tổng ở cuối
        public sealed class DongR01
        {
            public string Thang { get; set; }
            public int HocVienMoi { get; set; }
            public int DangHoc { get; set; }
            public int NghiHoc { get; set; }
            public bool LaTong { get; set; }
        }
    }
}
