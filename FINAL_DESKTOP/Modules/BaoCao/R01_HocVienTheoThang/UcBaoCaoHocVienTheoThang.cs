using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;
using Microsoft.Reporting.WinForms;

namespace FINAL_DESKTOP.Modules.BaoCao.R01_HocVienTheoThang
{
    // Khi dùng menu Báo cáo, đăng ký QuayLai để hiển thị lại màn chính.
    public sealed partial class UcBaoCaoHocVienTheoThang : UserControl
    {
        private static readonly Color Xanh = Color.FromArgb(33, 62, 115);
        private static readonly CultureInfo VanHoa = CultureInfo.GetCultureInfo("vi-VN");
        private readonly DateTimePicker tuThang = TaoChonThang();
        private readonly DateTimePicker denThang = TaoChonThang();
        private readonly FlowLayoutPanel danhSachLoc = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, AutoScroll = true, WrapContents = false,
            FlowDirection = FlowDirection.TopDown
        };
        private readonly List<DieuKien> dieuKiens = new List<DieuKien>();
        private readonly Button btnIn = Nut("In");
        private readonly Button btnExcel = Nut("Xuất Excel");
        private readonly Button btnPdf = Nut("Xuất PDF");
        private readonly Label trangThai = Chu("Chọn khoảng tháng rồi bấm Xem.");
        private readonly Button btnNangCao = Nut("Bộ lọc nâng cao");
        private readonly TableLayoutPanel boLoc;
        private readonly Button xoa = Nut("Xóa bộ lọc");
        private bool coKetQua;

        public event EventHandler QuayLai;

        public UcBaoCaoHocVienTheoThang()
        {
            InitializeComponent();
            tuThang.Value = DateTime.Today.AddMonths(-2);
            denThang.Value = DateTime.Today;
            tuThang.ValueChanged += ThayDoiBoLoc;
            denThang.ValueChanged += ThayDoiBoLoc;


            var quayLai = Nut("← Quay lại");
            quayLai.Click += (s, e) => QuayLai?.Invoke(this, EventArgs.Empty);
            var tieuDe = Chu("Học viên theo tháng");
            tieuDe.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            tieuDe.ForeColor = Xanh;
            tieuDe.Margin = new Padding(12, 0, 0, 0);
            quayLai.Anchor = tieuDe.Anchor = AnchorStyles.Left;
            khung.Controls.Add(Hang(quayLai, tieuDe), 0, 0);

            var xem = Nut("Xem");
            xem.BackColor = Xanh;
            xem.ForeColor = Color.White;
            xem.UseVisualStyleBackColor = false;
            xem.Click += (s, e) => XemBaoCao();
            btnNangCao.Click += (s, e) => HienBoLoc(!boLoc.Visible);
            var thanhLoc = Hang(Chu("Từ tháng"), tuThang, Chu("Đến tháng"), denThang, btnNangCao, xem);
            foreach (Control item in thanhLoc.Controls)
            {
                item.Anchor = AnchorStyles.Left;
                item.Margin = new Padding(3, 3, item is DateTimePicker ? 16 : 7, 3);
            }
            khung.Controls.Add(thanhLoc, 0, 1);

            var loc = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                BackColor = Color.FromArgb(235, 240, 248), Padding = new Padding(6) };
            loc.RowStyles.Add(new RowStyle(SizeType.Absolute, 31));
            loc.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            loc.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            loc.Controls.Add(Hang(NhanCot("Kết hợp", 78), NhanCot("Chỉ tiêu", 204),
                NhanCot("Toán tử", 112), NhanCot("Giá trị", 176)), 0, 0);
            loc.Controls.Add(danhSachLoc, 0, 1);
            var them = Nut("+ Thêm điều kiện");
            them.Click += (s, e) => ThemDieuKien();
            xoa.Click += (s, e) =>
            {
                foreach (DieuKien item in dieuKiens.ToArray())
                    item.Hang.Dispose();
                dieuKiens.Clear();
                CapNhatKetHop();
            };
            loc.Controls.Add(Hang(them, xoa), 0, 2);
            boLoc = loc;
            khung.Controls.Add(boLoc, 0, 2);
            HienBoLoc(false);
            khung.Controls.Add(trangThai, 0, 3);
            viewer.Visible = false;

            btnIn.Click += (s, e) => ThucHien(() => viewer.PrintDialog());
            btnExcel.Click += (s, e) => Xuat("EXCELOPENXML", "xlsx", "Excel");
            btnPdf.Click += (s, e) => Xuat("PDF", "pdf", "PDF");
            var chan = Hang(btnPdf, btnExcel, btnIn);
            chan.FlowDirection = FlowDirection.RightToLeft;
            khung.Controls.Add(chan, 0, 5);
            ChoPhepXuat(false);
            viewer.RenderingComplete += (s, e) =>
            {
                if (!viewer.Visible) return;
                ChoPhepXuat(e.Exception == null);
                if (e.Exception != null)
                    trangThai.Text = "Không thể hiển thị báo cáo. Vui lòng thử lại.";
            };
        }

        private void ThayDoiBoLoc(object sender, EventArgs e)
        {
            ChoPhepXuat(false);
            viewer.Visible = false;
            trangThai.Text = "Bấm Xem để cập nhật báo cáo.";
        }

        private void HienBoLoc(bool hien)
        {
            boLoc.Visible = hien;
            // Hiện tối đa 3 dòng, các dòng còn lại xem bằng thanh cuộn.
            int soDong = Math.Min(3, dieuKiens.Count);
            boLoc.GetControlFromPosition(0, 0).Visible = soDong > 0;
            boLoc.RowStyles[0].Height = soDong > 0 ? 30 : 0;
            danhSachLoc.Visible = xoa.Visible = soDong > 0;
            khung.RowStyles[2].Height = hien ? 64 + boLoc.RowStyles[0].Height +
                (soDong > 0 ? 6 + 43 * soDong : 0) : 0;
            btnNangCao.Text = hien ? "Bộ lọc nâng cao ▲" :
                (dieuKiens.Count == 0 ? "Bộ lọc nâng cao ▼" : "Bộ lọc nâng cao (" + dieuKiens.Count + ") ▼");
        }

        private void ThemDieuKien()
        {
            var loc = new DieuKien
            {
                KetHop = Chon(78, "VÀ", "HOẶC"),
                Cot = Chon(204, "Học viên mới", "Đang học cuối tháng", "Nghỉ trong tháng"),
                ToanTu = Chon(112, "=", ">", "≥", "<", "≤", "Trong khoảng"),
                GiaTri = GiaTri(), GiaTriDen = GiaTri()
            };
            loc.Cot.Font = Font;
            int canh = loc.Cot.Height;
            var bo = new Button
            {
                Text = "×", AccessibleName = "Xóa điều kiện",
                Size = new Size(canh, canh), FlatStyle = FlatStyle.Flat,
                BackColor = Color.White, ForeColor = Xanh
            };
            var hang = Hang(loc.KetHop, loc.Cot, loc.ToanTu, loc.GiaTri, loc.GiaTriDen, bo);
            foreach (Control item in hang.Controls)
                item.Anchor = AnchorStyles.Left;
            hang.Dock = DockStyle.None;
            hang.AutoSize = true;
            hang.AutoScroll = false;
            hang.Padding = System.Windows.Forms.Padding.Empty;
            loc.Hang = hang;
            loc.GiaTriDen.Visible = false;
            loc.KetHop.SelectedIndexChanged += ThayDoiBoLoc;
            loc.Cot.SelectedIndexChanged += ThayDoiBoLoc;
            loc.ToanTu.SelectedIndexChanged += ThayDoiBoLoc;
            loc.GiaTri.ValueChanged += ThayDoiBoLoc;
            loc.GiaTriDen.ValueChanged += ThayDoiBoLoc;
            loc.ToanTu.SelectedIndexChanged += (s, e) => loc.GiaTriDen.Visible = loc.ToanTu.SelectedIndex == 5;
            bo.Click += (s, e) =>
            {
                dieuKiens.Remove(loc);
                hang.Dispose();
                CapNhatKetHop();
            };
            dieuKiens.Add(loc);
            danhSachLoc.Controls.Add(hang);
            CapNhatKetHop();
        }

        private void CapNhatKetHop()
        {
            HienBoLoc(true);
            ThayDoiBoLoc(this, EventArgs.Empty);
            for (int i = 0; i < dieuKiens.Count; i++)
                dieuKiens[i].KetHop.Enabled = i > 0;
        }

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
                if (dieuKiens.Any(d => d.ToanTu.SelectedIndex == 5 && d.GiaTri.Value > d.GiaTriDen.Value))
                    throw new InvalidOperationException("Trong khoảng yêu cầu giá trị đầu không lớn hơn giá trị cuối.");

                ChoPhepXuat(false);
                viewer.Visible = false;
                trangThai.Text = "Đang tải báo cáo…";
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

                viewer.Reset();
                viewer.ProcessingMode = ProcessingMode.Local;
                viewer.ShowToolBar = false;
                viewer.LocalReport.ReportEmbeddedResource = "FINAL_DESKTOP.Modules.BaoCao.R01_HocVienTheoThang.R01_HocVienTheoThang.rdlc";
                viewer.LocalReport.DataSources.Add(new ReportDataSource("BaoCaoR01", ketQua));
                viewer.Visible = true;
                viewer.RefreshReport();
                trangThai.Text = string.Format(VanHoa, "Hiển thị {0}/{1} tháng  ·  {2:MM/yyyy} – {3:MM/yyyy}",
                    soThang, cacThang.Count, tu, den);
            });
        }

        private static List<DongR01> TongHop(DateTime tu, DateTime den)
        {
            DateTime het = den.AddMonths(1);
            using (var db = new QLTTEntities())
            {
                var lapHoSo = db.HocViens.AsNoTracking()
                    .Where(h => h.NgayLapHoSo >= tu && h.NgayLapHoSo < het)
                    .GroupBy(h => new { Nam = h.NgayLapHoSo.Year, Thang = h.NgayLapHoSo.Month })
                    .Select(g => new { g.Key.Nam, g.Key.Thang, So = g.Count() }).ToList();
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
        private bool KhopDieuKien(DongR01 dong)
        {
            bool nhomVa = true;
            for (int i = 0; i < dieuKiens.Count; i++)
            {
                DieuKien dk = dieuKiens[i];
                if (i > 0 && dk.KetHop.SelectedIndex == 1)
                {
                    if (nhomVa) return true;
                    nhomVa = true;
                }
                nhomVa = nhomVa && dk.Khop(dong);
            }
            return nhomVa;
        }

        private void Xuat(string dinhDang, string duoi, string ten)
        {
            if (!coKetQua) return;
            ThucHien(() =>
            {
                using (var save = new SaveFileDialog
                {
                    Filter = ten + " (*." + duoi + ")|*." + duoi,
                    FileName = "R01_HocVienTheoThang." + duoi, DefaultExt = duoi
                })
                {
                    if (save.ShowDialog(this) != DialogResult.OK) return;
                    File.WriteAllBytes(save.FileName, viewer.LocalReport.Render(dinhDang));
                    MessageBox.Show(this, "Đã lưu báo cáo.", "Báo cáo R01");
                }
            });
        }

        private void ChoPhepXuat(bool bat)
        {
            coKetQua = bat;
            btnIn.Enabled = btnExcel.Enabled = btnPdf.Enabled = bat;
        }

        private void ThucHien(Action action)
        {
            try { action(); }
            catch (Exception ex)
            {
                if (!coKetQua)
                    trangThai.Text = "Chưa tải được báo cáo. Kiểm tra điều kiện và bấm Xem lại.";
                MessageBox.Show(this, ex.GetBaseException().Message, "Báo cáo R01",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static DateTime DauThang(DateTime d) => new DateTime(d.Year, d.Month, 1);

        private static DateTimePicker TaoChonThang() => new DateTimePicker
        {
            CustomFormat = "MM/yyyy", Format = DateTimePickerFormat.Custom, ShowUpDown = true, Width = 98,
            Margin = new Padding(3, 7, 8, 3)
        };

        private static Label Chu(string text) => new Label
        {
            Text = text, AutoSize = true, Margin = new Padding(4, 9, 8, 3)
        };

        private static Label NhanCot(string text, int rong) => new Label
        {
            Text = text, Width = rong, ForeColor = Xanh, Margin = new Padding(3, 3, 3, 0)
        };

        private static Button Nut(string text) => new Button
        {
            Text = text, AutoSize = true, MinimumSize = new Size(45, 31), FlatStyle = FlatStyle.Flat,
            BackColor = Color.White, ForeColor = Xanh
        };

        private static FlowLayoutPanel Hang(params Control[] controls)
        {
            var hang = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            hang.Controls.AddRange(controls);
            return hang;
        }

        private static ComboBox Chon(int rong, params string[] items)
        {
            var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = rong };
            c.Items.AddRange(items);
            c.SelectedIndex = 0;
            return c;
        }

        private static NumericUpDown GiaTri() => new NumericUpDown
        {
            Width = 85, Minimum = 0, Maximum = int.MaxValue, ThousandsSeparator = true
        };

        private sealed class DieuKien
        {
            public FlowLayoutPanel Hang;
            public ComboBox KetHop, Cot, ToanTu;
            public NumericUpDown GiaTri, GiaTriDen;

            public bool Khop(DongR01 dong)
            {
                int so = Cot.SelectedIndex == 0 ? dong.HocVienMoi : (Cot.SelectedIndex == 1 ? dong.DangHoc : dong.NghiHoc);
                int a = (int)GiaTri.Value;
                switch (ToanTu.SelectedIndex)
                {
                    case 0: return so == a;
                    case 1: return so > a;
                    case 2: return so >= a;
                    case 3: return so < a;
                    case 4: return so <= a;
                    case 5: return so >= a && so <= (int)GiaTriDen.Value;
                    default: throw new InvalidOperationException("Toán tử lọc chưa hợp lệ.");
                }
            }
        }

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
