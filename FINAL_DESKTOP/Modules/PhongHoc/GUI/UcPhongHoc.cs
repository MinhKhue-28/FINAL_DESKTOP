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
    // Màn Quản lý phòng học (Khuê), gắn vào form chính qua nút Phòng học
    // Giao diện tạo bằng code trong constructor (không kéo thả Designer), mọi nút đều nằm ở đây
    // Ai cũng xem được danh sách và lịch phòng; chỉ Admin (AD) và kỹ thuật (KT) mới thấy nút Thêm, Sửa, Bảo trì
    public sealed class UcPhongHoc : UserControl
    {
        // Các ô, nút trên màn hình. GiaoDienPhong ở cuối file lo phần màu và cỡ chữ chung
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

        // Constructor rỗng để mở được trong Designer
        public UcPhongHoc() : this(null)
        {
        }

        // FrmMain truyền tài khoản đang đăng nhập vào đây
        public UcPhongHoc(TaiKhoan taiKhoan)
        {
            this.taiKhoan = taiKhoan;
            bool duocSua = taiKhoan?.MaVaiTro == "AD" || taiKhoan?.MaVaiTro == "KT";
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            Padding = new Padding(24, 16, 24, 16);
            Size = new Size(960, 600);

            // Khung chia 6 hàng: tiêu đề, ô tìm, chọn ngày + ca, bảng phòng, chi tiết, hàng nút
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6 };
            foreach (int cao in new[] { 52, 48, 48 })
                khung.RowStyles.Add(new RowStyle(SizeType.Absolute, cao));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 0));   // ẩn khung chi tiết phòng, muốn hiện lại thì để 90
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            Controls.Add(khung);

            var tieuDe = GiaoDienPhong.Chu("QUẢN LÝ PHÒNG HỌC", true);
            tieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            tieuDe.BackColor = Color.FromArgb(234, 240, 252);
            tieuDe.Padding = new Padding(8, 0, 0, 0);
            tieuDe.Dock = DockStyle.Fill;
            tieuDe.Margin = new Padding(3, 0, 3, 12);
            tieuDe.TextAlign = ContentAlignment.MiddleLeft;
            khung.Controls.Add(tieuDe, 0, 0);

            // Hàng 2: tìm theo mã/tên phòng, lọc tình trạng, nút Thêm phòng
            var tim = GiaoDienPhong.Nut("Tìm");
            var them = GiaoDienPhong.Nut("+ Thêm phòng");
            them.Visible = duocSua;
            trangThai.Items.AddRange(new object[] { "Tất cả", "Trống", "Đã xếp lớp", "Bảo trì" });
            trangThai.SelectedIndex = 0;
            khung.Controls.Add(GiaoDienPhong.Hang(GiaoDienPhong.Chu("Mã hoặc tên phòng", false), tuKhoa, trangThai, tim, them), 0, 1);

            // Hàng 3: chọn ngày và ca học để xem phòng nào trống, phòng nào đã có lớp
            var xemTinhTrang = GiaoDienPhong.Nut("Xem tình trạng");
            khung.Controls.Add(GiaoDienPhong.Hang(GiaoDienPhong.Chu("Ngày học", false), ngay,
                GiaoDienPhong.Chu("Ca học", false), caHoc, xemTinhTrang), 0, 2);

            // Hàng 4 là bảng phòng, hàng 5 là khung chi tiết phòng đang chọn, hàng 6 là các nút
            bang.Columns[0].FillWeight = 70;
            bang.Columns[1].FillWeight = 135;
            bang.Columns[2].FillWeight = 65;
            khung.Controls.Add(bang, 0, 3);
            chiTiet.Visible = false;
            chiTiet.Dock = DockStyle.Fill;
            chiTiet.AutoEllipsis = true;
            chiTiet.BackColor = GiaoDienPhong.XanhNhat;
            chiTiet.Padding = new Padding(12, 9, 12, 9);
            khung.Controls.Add(chiTiet, 0, 4);
            sua.Visible = baoTri.Visible = duocSua;
            khung.Controls.Add(GiaoDienPhong.Hang(sua, lich, baoTri), 0, 5);

            // Gắn sự kiện: bấm Tìm, Xem tình trạng, đổi ngày hoặc Enter trong ô tìm đều tải lại bảng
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
            // Chọn dòng nào thì hiện chi tiết phòng đó
            bang.SelectionChanged += (s, e) => HienChiTiet();
            them.Click += (s, e) => MoSua(null);
            sua.Click += (s, e) => { if (DangChon != null) MoSua(DangChon.Phong); };
            // Xem lịch phòng trong ngày đang chọn
            lich.Click += (s, e) =>
            {
                if (DangChon == null) return;
                using (var form = new FrmLichPhong(DangChon.Phong, ngay.Value.Date, service))
                    form.ShowDialog(this);
            };
            // Ghi nhận bảo trì cho phòng đang chọn
            baoTri.Click += (s, e) =>
            {
                if (DangChon == null) return;
                using (var form = new FrmBaoTriPhong(DangChon.Phong, taiKhoan, service))
                    form.ShowDialog(this);
            };
            // Mở màn là tải danh sách ngay (trừ lúc đang mở trong Designer)
            Load += (s, e) =>
            {
                if (taiKhoan != null && !DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                    TaiDanhSach();
            };
            HienChiTiet();
        }

        // Phòng đang chọn trên bảng (lưu trong Tag của dòng)
        private DongPhong DangChon => bang.CurrentRow?.Tag as DongPhong;

        // Tải lại bảng phòng theo ô tìm, ngày, ca và tình trạng đang chọn
        private void TaiDanhSach()
        {
            try
            {
                // Nhớ phòng đang chọn và ca đang lọc để tải lại xong vẫn chọn đúng chỗ cũ
                string maCu = DangChon?.Phong.MaPhong;
                string locCa = (caHoc.SelectedItem as LichPhong)?.KhungGio;
                List<Phong> phong = service.LayPhong(tuKhoa.Text.Trim());
                List<LichPhong> lichNgay = service.LayLich(ngay.Value.Date);
                // Đổ lại danh sách ca theo các khung giờ có học trong ngày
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
                // Tình trạng phòng: đang hoạt động mà có lớp trùng ca là "Đã xếp lớp", không có là "Trống"; còn lại hiện đúng trạng thái phòng (vd Bảo trì)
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
                // Không còn phòng cũ thì chọn dòng đầu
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

        // Hiện chi tiết phòng đang chọn: giáo viên dạy trong ca và ghi chú. Chưa chọn thì khóa 3 nút
        private void HienChiTiet()
        {
            DongPhong dong = DangChon;
            sua.Enabled = lich.Enabled = baoTri.Enabled = dong != null;
            chiTiet.Text = dong == null ? "Chưa có phòng được chọn." :
                "Chi tiết phòng " + dong.Phong.MaPhong +
                "\nGiáo viên: " + (dong.Lich.Count == 0 ? "—" : string.Join(", ", dong.Lich.Select(x => x.GiaoVien).Distinct())) +
                "\nGhi chú: " + (dong.Phong.GhiChu ?? "—");
        }

        // Mở form Thêm/Sửa phòng. Truyền null là thêm mới. Lưu xong thì tải lại bảng
        private void MoSua(Phong phong)
        {
            using (var form = new FrmCapNhatPhong(phong, taiKhoan?.MaTaiKhoan, service))
                if (form.ShowDialog(this) == DialogResult.OK)
                    TaiDanhSach();
        }

        // Dữ liệu gắn vào mỗi dòng của bảng: thông tin phòng và các lớp học trong ca
        private sealed class DongPhong
        {
            public Phong Phong { get; set; }
            public List<LichPhong> Lich { get; set; }
        }
    }

    // Các hàm tạo nhãn, nút, bảng, ô chọn ngày cùng 1 kiểu màu xanh navy của nhóm, dùng chung cho các form Phòng học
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

        // Báo lỗi: lỗi do mình kiểm tra (InvalidOperationException) thì hiện đúng câu đó, lỗi khác thì báo chung là kiểm tra kết nối
        public static void BaoLoi(IWin32Window chu, Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            string loi = ex is InvalidOperationException ? ex.Message :
                "Không thể hoàn tất thao tác. Hãy kiểm tra kết nối QLTT và thử lại.";
            MessageBox.Show(chu, loi, "Phòng học", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
