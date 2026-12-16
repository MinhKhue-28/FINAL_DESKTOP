using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.PhongHoc.Data;
using Phong = FINAL_DESKTOP.Data.EntityFramework.PhongHoc;

namespace FINAL_DESKTOP.Modules.PhongHoc.GUI
{
    public sealed class UcPhongHoc : UserControl
    {
        private readonly PhongHocService service = new PhongHocService();
        private readonly TaiKhoan taiKhoan;
        private readonly TextBox tuKhoa = new TextBox { Width = 230, MaxLength = 60 };
        private readonly ComboBox trangThai = GiaoDienPhong.Combo(162);
        private readonly ComboBox caHoc = GiaoDienPhong.Combo(176);
        private readonly DateTimePicker ngay = GiaoDienPhong.ChonNgay();
        private readonly DataGridView bang = GiaoDienPhong.Bang("Mã phòng", "Tên phòng", "Sức chứa", "Tình trạng", "Lớp");
        private readonly Label chiTiet = GiaoDienPhong.Chu("", false);
        private readonly Button sua = GiaoDienPhong.Nut("Sửa thông tin");
        private readonly Button lich = GiaoDienPhong.Nut("Xem lịch phòng");
        private readonly Button baoTri = GiaoDienPhong.Nut("Ghi nhận bảo trì");

        public UcPhongHoc() : this(null)
        {
        }

        public UcPhongHoc(TaiKhoan taiKhoan)
        {
            this.taiKhoan = taiKhoan;
            bool duocSua = taiKhoan?.MaVaiTro == "AD" || taiKhoan?.MaVaiTro == "KT";
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            Padding = new Padding(24, 16, 24, 16);
            Size = new Size(960, 600);

            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6 };
            foreach (int cao in new[] { 52, 48, 48 })
                khung.RowStyles.Add(new RowStyle(SizeType.Absolute, cao));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            Controls.Add(khung);

            var tieuDe = GiaoDienPhong.Chu("Quản lý phòng học", true);
            tieuDe.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            tieuDe.Dock = DockStyle.Fill;
            tieuDe.Margin = new Padding(3, 0, 8, 0);
            tieuDe.TextAlign = ContentAlignment.MiddleLeft;
            khung.Controls.Add(tieuDe, 0, 0);

            var tim = GiaoDienPhong.Nut("Tìm");
            var them = GiaoDienPhong.Nut("+ Thêm phòng");
            them.Visible = duocSua;
            trangThai.Items.AddRange(new object[] { "Tất cả", "Trống", "Đã xếp lớp", "Bảo trì" });
            trangThai.SelectedIndex = 0;
            khung.Controls.Add(GiaoDienPhong.Hang(GiaoDienPhong.Chu("Mã hoặc tên phòng", false), tuKhoa, trangThai, tim, them), 0, 1);

            var xemTinhTrang = GiaoDienPhong.Nut("Xem tình trạng");
            khung.Controls.Add(GiaoDienPhong.Hang(GiaoDienPhong.Chu("Ngày học", false), ngay,
                GiaoDienPhong.Chu("Ca học", false), caHoc, xemTinhTrang), 0, 2);

            bang.Columns[0].FillWeight = 70;
            bang.Columns[1].FillWeight = 135;
            bang.Columns[2].FillWeight = 65;
            khung.Controls.Add(bang, 0, 3);
            chiTiet.Dock = DockStyle.Fill;
            chiTiet.AutoEllipsis = true;
            chiTiet.BackColor = GiaoDienPhong.XanhNhat;
            chiTiet.Padding = new Padding(12, 9, 12, 9);
            khung.Controls.Add(chiTiet, 0, 4);
            sua.Visible = baoTri.Visible = duocSua;
            khung.Controls.Add(GiaoDienPhong.Hang(sua, lich, baoTri), 0, 5);

            tim.Click += (s, e) => TaiDanhSach();
            xemTinhTrang.Click += (s, e) => TaiDanhSach();
            ngay.ValueChanged += (s, e) => TaiDanhSach();
            tuKhoa.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    TaiDanhSach();
                }
            };
            bang.SelectionChanged += (s, e) => HienChiTiet();
            them.Click += (s, e) => MoSua(null);
            sua.Click += (s, e) => { if (DangChon != null) MoSua(DangChon.Phong); };
            lich.Click += (s, e) =>
            {
                if (DangChon == null) return;
                using (var form = new FrmLichPhong(DangChon.Phong, ngay.Value.Date, service))
                    form.ShowDialog(this);
            };
            baoTri.Click += (s, e) =>
            {
                if (DangChon == null) return;
                using (var form = new FrmBaoTriPhong(DangChon.Phong, taiKhoan, service))
                    form.ShowDialog(this);
            };
            Load += (s, e) =>
            {
                if (taiKhoan != null && !DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                    TaiDanhSach();
            };
            HienChiTiet();
        }

        private DongPhong DangChon => bang.CurrentRow?.Tag as DongPhong;

        private void TaiDanhSach()
        {
            try
            {
                string maCu = DangChon?.Phong.MaPhong;
                string locCa = (caHoc.SelectedItem as LichPhong)?.KhungGio;
                List<Phong> phong = service.LayPhong(tuKhoa.Text.Trim());
                List<LichPhong> lichNgay = service.LayLich(ngay.Value.Date);
                caHoc.Items.Clear();
                caHoc.Items.Add("Tất cả ca");
                caHoc.DisplayMember = nameof(LichPhong.KhungGio);
                foreach (LichPhong ca in lichNgay.GroupBy(x => x.KhungGio).Select(g => g.First()))
                    caHoc.Items.Add(ca);
                int viTri = Enumerable.Range(0, caHoc.Items.Count)
                    .FirstOrDefault(i => (caHoc.Items[i] as LichPhong)?.KhungGio == locCa);
                caHoc.SelectedIndex = viTri;
                LichPhong caChon = caHoc.SelectedItem as LichPhong;
                string locTrangThai = Convert.ToString(trangThai.SelectedItem);

                bang.Rows.Clear();
                foreach (Phong p in phong)
                {
                    List<LichPhong> lichPhong = lichNgay.Where(x => x.MaPhong == p.MaPhong &&
                        (caChon == null || (x.BatDau < caChon.KetThuc && x.KetThuc > caChon.BatDau))).ToList();
                    string tinhTrang = p.TrangThaiPhong == "Hoạt động"
                        ? (lichPhong.Count > 0 ? "Đã xếp lớp" : "Trống")
                        : p.TrangThaiPhong;
                    if (locTrangThai != "Tất cả" && locTrangThai != tinhTrang)
                        continue;

                    string lop = string.Join(", ", lichPhong.Select(x => x.MaLop).Distinct());
                    int dong = bang.Rows.Add(p.MaPhong, p.TenPhong, p.SucChua, tinhTrang, lop == "" ? "—" : lop);
                    bang.Rows[dong].Tag = new DongPhong { Phong = p, Lich = lichPhong };
                    if (p.MaPhong == maCu)
                        bang.CurrentCell = bang.Rows[dong].Cells[0];
                }
                if (bang.CurrentCell == null && bang.Rows.Count > 0)
                    bang.CurrentCell = bang.Rows[0].Cells[0];
                HienChiTiet();
            }
            catch (Exception ex)
            {
                bang.Rows.Clear();
                HienChiTiet();
                GiaoDienPhong.BaoLoi(this, ex);
            }
        }

        private void HienChiTiet()
        {
            DongPhong dong = DangChon;
            sua.Enabled = lich.Enabled = baoTri.Enabled = dong != null;
            chiTiet.Text = dong == null ? "Chưa có phòng được chọn." :
                "Chi tiết phòng " + dong.Phong.MaPhong +
                "\nGiáo viên: " + (dong.Lich.Count == 0 ? "—" : string.Join(", ", dong.Lich.Select(x => x.GiaoVien).Distinct())) +
                "\nGhi chú: " + (dong.Phong.GhiChu ?? "—");
        }

        private void MoSua(Phong phong)
        {
            using (var form = new FrmCapNhatPhong(phong, taiKhoan?.MaTaiKhoan, service))
                if (form.ShowDialog(this) == DialogResult.OK)
                    TaiDanhSach();
        }

        private sealed class DongPhong
        {
            public Phong Phong { get; set; }
            public List<LichPhong> Lich { get; set; }
        }
    }

    internal static class GiaoDienPhong
    {
        public static readonly Color Xanh = Color.FromArgb(33, 62, 115);
        public static readonly Color XanhNhat = Color.FromArgb(234, 240, 255);

        public static Label Chu(string text, bool dam)
        {
            return new Label { Text = text, AutoSize = !dam, ForeColor = Xanh,
                Font = new Font("Segoe UI", 10, dam ? FontStyle.Bold : FontStyle.Regular), Margin = new Padding(3, 9, 8, 3) };
        }

        public static Button Nut(string text)
        {
            return new Button { Text = text, AutoSize = true, Height = 34, MinimumSize = new Size(82, 34),
                FlatStyle = FlatStyle.Flat, BackColor = Xanh, ForeColor = Color.White, UseVisualStyleBackColor = false };
        }

        public static FlowLayoutPanel Hang(params Control[] controls)
        {
            var hang = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true, Padding = new Padding(0, 3, 0, 0) };
            hang.Controls.AddRange(controls);
            return hang;
        }

        public static DateTimePicker ChonNgay()
        {
            return new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 140 };
        }

        public static ComboBox Combo(int rong)
        {
            return new ComboBox { Width = rong, DropDownStyle = ComboBoxStyle.DropDownList };
        }

        public static DataGridView Bang(params string[] cot)
        {
            var bang = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                MultiSelect = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle, EnableHeadersVisualStyles = false, ColumnHeadersHeight = 34,
                GridColor = Color.FromArgb(215, 225, 246)
            };
            bang.RowTemplate.Height = 32;
            bang.ColumnHeadersDefaultCellStyle.BackColor = Xanh;
            bang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            bang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 246, 253);
            bang.DefaultCellStyle.SelectionBackColor = XanhNhat;
            bang.DefaultCellStyle.SelectionForeColor = Xanh;
            for (int i = 0; i < cot.Length; i++)
                bang.Columns.Add("Cot" + i, cot[i]);
            return bang;
        }

        public static void BaoLoi(IWin32Window chu, Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            string loi = ex is InvalidOperationException ? ex.Message :
                "Không thể hoàn tất thao tác. Hãy kiểm tra kết nối QLTT và thử lại.";
            MessageBox.Show(chu, loi, "Phòng học", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
