using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using FINAL_DESKTOP.QLTTDataSetTableAdapters;   // TableAdapter do QLTTDataSet.xsd sinh ra
using FINAL_DESKTOP.Data.EntityFramework;   // dùng bộ database chung của nhóm thay cho Model1 riêng

namespace FINAL_DESKTOP
{
    public partial class FrmR02_SiSoVaLapDayLop : Form
    {
        private const string TatCa = "Tất cả";

        // Tên cột hiển thị trong cboCot -> tên cột trong bảng SiSoLop của DataSet
        private static readonly Dictionary<string, string> CotMap = new Dictionary<string, string>
        {
            { "Lớp", "TenLop" },
            { "Sĩ số duyệt", "SiSoDuocDuyet" },
            { "Đang chiếm chỗ", "DangChiemCho" },
            { "Còn chỗ", "ConCho" },
            { "Lấp đầy (%)", "LapDay" }
        };

        // Danh sách điều kiện Advance Search (mỗi lần bấm Add là thêm 1 dòng)
        private readonly List<(bool LaAnd, string Cot, string ToanTu, string Gt1, string Gt2)> _dieuKien
            = new List<(bool LaAnd, string Cot, string ToanTu, string Gt1, string Gt2)>();

        public FrmR02_SiSoVaLapDayLop()
        {
            InitializeComponent();
        }

        // ================= Mở form =================
        private void FrmR02_SiSoVaLapDayLop_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            reportViewer1.ShowToolBar = false;          // dùng nút In / Xuất của mình
            cboCot.SelectedIndex = 0;
            cboToanTu.SelectedIndex = 0;
            txtGiaTri2.Visible = false;

            NapBoLoc();
            CapNhatNhanDieuKien();
            btnXem_Click(sender, e);
        }

        private void NapBoLoc()
        {
            using (var db = new QLTTEntities())
            {
                var dsKhoa = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("", TatCa) };
                dsKhoa.AddRange(db.KhoaHocs.OrderBy(k => k.TenKhoaHoc).ToList()
                                  .Select(k => new KeyValuePair<string, string>(k.MaKhoaHoc, k.TenKhoaHoc)));
                cboKhoaHoc.DisplayMember = "Value";
                cboKhoaHoc.ValueMember = "Key";
                cboKhoaHoc.DataSource = dsKhoa;

                var dsTrangThai = db.LopHocs.Select(l => l.TrangThaiLop).Distinct().OrderBy(x => x).ToList();
                dsTrangThai.Insert(0, TatCa);
                cboTrangThaiLop.DataSource = dsTrangThai;
            }
        }

        // ================= Nút Xem =================
        private void btnXem_Click(object sender, EventArgs e)
        {
            try
            {
                string maKhoa = cboKhoaHoc.SelectedValue as string;
                if (string.IsNullOrEmpty(maKhoa)) maKhoa = null;          // null = tất cả khóa
                string trangThai = cboTrangThaiLop.SelectedItem as string;
                if (trangThai == TatCa) trangThai = null;                  // null = tất cả trạng thái

                // Nạp 2 bảng LopHoc và GhiDanh từ database (TableAdapter do wizard sinh ra)
                var ds = new QLTTDataSet { EnforceConstraints = false };
                new LopHocTableAdapter().Fill(ds.LopHoc);
                new GhiDanhTableAdapter().Fill(ds.GhiDanh);

                // Số ghi danh đang chiếm chỗ của từng lớp (đã duyệt, không bị từ chối)
                var demTheoLop = ds.GhiDanh
                    .Where(g => g.TrangThaiDuyet != "Chờ duyệt" && g.TrangThaiDuyet != "Từ chối"
                             && g.TrangThaiGhiDanh != "Chờ duyệt" && g.TrangThaiGhiDanh != "Từ chối")
                    .GroupBy(g => g.MaLop)
                    .ToDictionary(x => x.Key, x => x.Count());

                // Điền 3 cột tự thêm vào bảng LopHoc (DangChiemCho, ConCho, LapDay)
                foreach (var l in ds.LopHoc)
                {
                    int dang;
                    demTheoLop.TryGetValue(l.MaLop, out dang);
                    l.DangChiemCho = dang.ToString(CultureInfo.InvariantCulture);
                    l.ConCho = Math.Max(l.SiSoDuocDuyet - dang, 0).ToString(CultureInfo.InvariantCulture);
                    l.LapDay = (l.SiSoDuocDuyet > 0 ? (double)dang / l.SiSoDuocDuyet : 0)
                                   .ToString(CultureInfo.InvariantCulture);
                }

                // Lọc theo khóa, trạng thái lớp và Advance Search
                var cacLoc = new List<string>();
                if (maKhoa != null) cacLoc.Add("[MaKhoaHoc] = '" + maKhoa.Replace("'", "''") + "'");
                if (trangThai != null) cacLoc.Add("[TrangThaiLop] = '" + trangThai.Replace("'", "''") + "'");
                string loc = TaoRowFilter();
                if (loc != "") cacLoc.Add("(" + loc + ")");
                var view = new DataView(ds.LopHoc, string.Join(" AND ", cacLoc), "TenLop", DataViewRowState.CurrentRows);
                var bang = view.ToTable();
                bang.Columns["SiSoDuocDuyet"].ColumnName = "SiSoDuyet";

                reportViewer1.LocalReport.ReportPath = Path.Combine(Application.StartupPath, "Report_R02_SiSoVaLapDayLop.rdlc");
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsSiSoLop", bang));
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được báo cáo: " + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= Advance Search =================
        private void cboToanTu_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtGiaTri2.Visible = cboToanTu.Text == "between";   // between cần 2 giá trị
        }

        private void btnThemDK_Click(object sender, EventArgs e)
        {
            string cot = cboCot.Text, tt = cboToanTu.Text;
            string v1 = txtGiaTri.Text.Trim(), v2 = txtGiaTri2.Text.Trim();

            if (v1 == "") { MessageBox.Show("Nhập giá trị cần tìm."); txtGiaTri.Focus(); return; }

            if (cot == "Lớp")
            {
                if (tt != "like" && tt != "=" && tt != "<>")
                { MessageBox.Show("Cột Lớp chỉ dùng like, = hoặc <>."); return; }
            }
            else
            {
                if (tt == "like") { MessageBox.Show("Cột số không dùng like."); return; }
                double a, b;
                if (!TryParseSo(v1, out a)) { MessageBox.Show("Giá trị phải là số."); return; }
                if (tt == "between")
                {
                    if (!TryParseSo(v2, out b)) { MessageBox.Show("Nhập giá trị thứ hai (số)."); return; }
                    if (a > b) { MessageBox.Show("Giá trị thứ nhất phải nhỏ hơn hoặc bằng giá trị thứ hai."); return; }
                }
            }

            _dieuKien.Add((rdoAnd.Checked, cot, tt, v1, v2));
            txtGiaTri.Clear();
            txtGiaTri2.Clear();
            CapNhatNhanDieuKien();
        }

        private void btnXoaDK_Click(object sender, EventArgs e)
        {
            _dieuKien.Clear();
            CapNhatNhanDieuKien();
        }

        private static bool TryParseSo(string s, out double v)
        {
            return double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
        }

        // Đổi số người dùng nhập thành chuỗi số cho RowFilter (Lấp đầy nhập theo %, cột lưu 0..1)
        private static string So(string s, bool phanTram)
        {
            double v; TryParseSo(s, out v);
            if (phanTram) v /= 100.0;
            return v.ToString(CultureInfo.InvariantCulture);
        }

        // Hiện điều kiện dạng chữ: (Lớp like 'A1') and (Sĩ số duyệt between 20 and 25)
        private void CapNhatNhanDieuKien()
        {
            if (_dieuKien.Count == 0) { lblDieuKien.Text = "(chưa có điều kiện)"; return; }
            var sb = new StringBuilder();
            for (int i = 0; i < _dieuKien.Count; i++)
            {
                var d = _dieuKien[i];
                if (i > 0) sb.Append(d.LaAnd ? " and " : " or ");
                if (d.Cot == "Lớp") sb.Append($"({d.Cot} {d.ToanTu} '{d.Gt1}')");
                else if (d.ToanTu == "between") sb.Append($"({d.Cot} between {d.Gt1} and {d.Gt2})");
                else sb.Append($"({d.Cot} {d.ToanTu} {d.Gt1})");
            }
            lblDieuKien.Text = sb.ToString();
        }

        // Ghép điều kiện thành chuỗi RowFilter của DataView. AND được tính trước OR.
        private string TaoRowFilter()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < _dieuKien.Count; i++)
            {
                var d = _dieuKien[i];
                if (i > 0) sb.Append(d.LaAnd ? " AND " : " OR ");

                string c = "[" + CotMap[d.Cot] + "]";
                bool phanTram = d.Cot == "Lấp đầy (%)";

                if (d.Cot == "Lớp")
                {
                    string v = d.Gt1.Replace("'", "''");
                    if (d.ToanTu == "like")
                    {
                        string mau = v.Contains("%") ? v : "%" + v + "%";
                        sb.Append("(" + c + " LIKE '" + mau + "')");
                    }
                    else
                        sb.Append("(" + c + " " + d.ToanTu + " '" + v + "')");    // = hoặc <>
                }
                else if (d.ToanTu == "between")
                    sb.Append("(" + c + " >= " + So(d.Gt1, phanTram) + " AND " + c + " <= " + So(d.Gt2, phanTram) + ")");
                else
                    sb.Append("(" + c + " " + d.ToanTu + " " + So(d.Gt1, phanTram) + ")");
            }
            return sb.ToString();
        }

        // ================= In / Xuất =================
        private void btnIn_Click(object sender, EventArgs e)
        {
            reportViewer1.PrintDialog();
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            Xuat("PDF", "pdf", "PDF (*.pdf)|*.pdf");
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            Xuat("EXCELOPENXML", "xlsx", "Excel (*.xlsx)|*.xlsx");
        }

        private void Xuat(string dinhDang, string duoi, string boLoc)
        {
            try
            {
                byte[] data = reportViewer1.LocalReport.Render(dinhDang);
                using (var dlg = new SaveFileDialog { Filter = boLoc, FileName = "SiSoLapDayLop." + duoi })
                {
                    if (dlg.ShowDialog() != DialogResult.OK) return;
                    File.WriteAllBytes(dlg.FileName, data);
                    MessageBox.Show("Đã lưu file.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xuất được file: " + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}