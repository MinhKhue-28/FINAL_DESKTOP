using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.PhongHoc.Data;
using Phong = FINAL_DESKTOP.Data.EntityFramework.PhongHoc;

namespace FINAL_DESKTOP.Modules.PhongHoc.GUI
{
    internal abstract class FrmPhongCoSo : Form
    {
        protected FrmPhongCoSo(string tieuDe, Size kichThuoc)
        {
            Text = tieuDe;
            ClientSize = kichThuoc;
            MinimumSize = Size;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            Padding = new Padding(20, 14, 20, 14);
            ShowInTaskbar = false;
            MaximizeBox = false;
            MinimizeBox = false;
        }

        protected TableLayoutPanel TaoKhungNhap(Button nutLuu, int soDong)
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = soDong + 2 };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 154));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 47));
            for (int i = 1; i <= soDong; i++)
                khung.RowStyles.Add(i == soDong ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, 42));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            var tieuDe = GiaoDienPhong.Chu(Text, true);
            tieuDe.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            tieuDe.Dock = DockStyle.Fill;
            khung.Controls.Add(tieuDe, 0, 0);
            khung.SetColumnSpan(tieuDe, 2);

            var huy = GiaoDienPhong.Nut("Hủy");
            huy.DialogResult = DialogResult.Cancel;
            var nut = GiaoDienPhong.Hang(nutLuu, huy);
            nut.FlowDirection = FlowDirection.RightToLeft;
            khung.Controls.Add(nut, 0, soDong + 1);
            khung.SetColumnSpan(nut, 2);
            Controls.Add(khung);
            CancelButton = huy;
            return khung;
        }

        protected static void DatO(TableLayoutPanel khung, int dong, string ten, Control o)
        {
            khung.Controls.Add(GiaoDienPhong.Chu(ten, false), 0, dong);
            o.Dock = DockStyle.Fill;
            o.Margin = new Padding(3, 5, 3, 7);
            khung.Controls.Add(o, 1, dong);
        }

        protected static TextBox OChu(string text = "", int toiDa = 100, bool nhieuDong = false, bool chiDoc = false)
        {
            return new TextBox { Text = text ?? "", MaxLength = toiDa, Multiline = nhieuDong, ReadOnly = chiDoc,
                ScrollBars = nhieuDong ? ScrollBars.Vertical : ScrollBars.None };
        }
    }

    internal sealed class FrmCapNhatPhong : FrmPhongCoSo
    {
        public FrmCapNhatPhong(Phong phong, string maTaiKhoan, PhongHocService service)
            : base(phong == null ? "Thêm phòng học" : "Sửa thông tin phòng học", new Size(590, 420))
        {
            var luu = GiaoDienPhong.Nut(phong == null ? "Lưu phòng" : "Lưu thay đổi");
            var khung = TaoKhungNhap(luu, 5);
            var ten = OChu(phong?.TenPhong, 60);
            var sucChua = new NumericUpDown { Minimum = 1, Maximum = int.MaxValue, Value = phong?.SucChua ?? 20 };
            var trangThai = GiaoDienPhong.Combo(200);
            trangThai.Items.AddRange(new object[] { "Hoạt động", "Bảo trì" });
            if (phong != null && !trangThai.Items.Contains(phong.TrangThaiPhong))
                trangThai.Items.Add(phong.TrangThaiPhong);
            trangThai.SelectedItem = phong?.TrangThaiPhong ?? "Hoạt động";
            var ghiChu = OChu(phong?.GhiChu, 200, true);

            DatO(khung, 1, "Mã phòng", OChu(phong?.MaPhong ?? "Tự sinh khi lưu", chiDoc: true));
            DatO(khung, 2, "Tên phòng *", ten);
            DatO(khung, 3, "Sức chứa *", sucChua);
            DatO(khung, 4, "Trạng thái phòng", trangThai);
            DatO(khung, 5, "Ghi chú", ghiChu);
            luu.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(ten.Text))
                {
                    MessageBox.Show(this, "Vui lòng nhập tên phòng.");
                    ten.Focus();
                    return;
                }
                try
                {
                    service.LuuPhong(new Phong
                    {
                        MaPhong = phong?.MaPhong,
                        TenPhong = ten.Text.Trim(),
                        SucChua = (int)sucChua.Value,
                        TrangThaiPhong = Convert.ToString(trangThai.SelectedItem),
                        GhiChu = string.IsNullOrWhiteSpace(ghiChu.Text) ? null : ghiChu.Text.Trim()
                    }, maTaiKhoan);
                    DialogResult = DialogResult.OK;
                }
                catch (Exception ex) { GiaoDienPhong.BaoLoi(this, ex); }
            };
        }
    }

    internal sealed class FrmLichPhong : FrmPhongCoSo
    {
        public FrmLichPhong(Phong phong, DateTime ngayChon, PhongHocService service)
            : base("Lịch sử dụng phòng " + phong.MaPhong, new Size(760, 440))
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            var ngay = GiaoDienPhong.ChonNgay();
            ngay.Value = ngayChon;
            var bang = GiaoDienPhong.Bang("Khung giờ", "Lớp", "Giáo viên", "Lịch phòng");
            var dong = GiaoDienPhong.Nut("Đóng");
            dong.DialogResult = DialogResult.Cancel;
            CancelButton = dong;
            khung.Controls.Add(GiaoDienPhong.Hang(GiaoDienPhong.Chu("Ngày học", false), ngay), 0, 0);
            khung.Controls.Add(bang, 0, 1);
            var chan = GiaoDienPhong.Hang(dong);
            chan.FlowDirection = FlowDirection.RightToLeft;
            khung.Controls.Add(chan, 0, 2);
            Controls.Add(khung);

            Action tai = () =>
            {
                bang.Rows.Clear();
                try
                {
                    var lichNgay = service.LayLich(ngay.Value.Date);
                    var lichPhong = lichNgay.Where(x => x.MaPhong == phong.MaPhong).ToList();
                    foreach (var ca in lichNgay.GroupBy(x => x.KhungGio).Select(g => g.First()))
                    {
                        var trung = lichPhong.Where(x => x.BatDau < ca.KetThuc && x.KetThuc > ca.BatDau).ToList();
                        string tinhTrang = phong.TrangThaiPhong != "Hoạt động" ? phong.TrangThaiPhong :
                            (trung.Count == 0 ? "Trống" : "Đã xếp lớp");
                        bang.Rows.Add(ca.KhungGio, Hop(trung.Select(x => x.MaLop)), Hop(trung.Select(x => x.GiaoVien)), tinhTrang);
                    }
                    if (bang.Rows.Count == 0)
                        bang.Rows.Add("—", "—", "—", "Không có lịch trong ngày");
                }
                catch (Exception ex) { GiaoDienPhong.BaoLoi(this, ex); }
            };
            Shown += (s, e) => tai();
            ngay.ValueChanged += (s, e) => tai();
        }

        private static string Hop(System.Collections.Generic.IEnumerable<string> danhSach)
        {
            string text = string.Join(", ", danhSach.Where(x => !string.IsNullOrEmpty(x)).Distinct());
            return text.Length == 0 ? "—" : text;
        }
    }

    internal sealed class FrmBaoTriPhong : FrmPhongCoSo
    {
        public FrmBaoTriPhong(Phong phong, TaiKhoan taiKhoan, PhongHocService service)
            : base("Ghi nhận sửa chữa, bảo trì", new Size(640, 490))
        {
            var luu = GiaoDienPhong.Nut("Lưu ghi nhận");
            var khung = TaoKhungNhap(luu, 6);
            var thietBi = OChu();
            var ngay = GiaoDienPhong.ChonNgay();
            ngay.MaxDate = DateTime.Today;
            var trangThai = GiaoDienPhong.Combo(220);
            trangThai.Items.AddRange(new object[] { "Chờ xử lý", "Đang xử lý", "Đã hoàn tất" });
            trangThai.SelectedIndex = 0;
            var noiDung = OChu(toiDa: 500, nhieuDong: true);
            DatO(khung, 1, "Phòng", OChu(phong.MaPhong + " – " + phong.TenPhong, chiDoc: true));
            DatO(khung, 2, "Thiết bị *", thietBi);
            DatO(khung, 3, "Ngày ghi nhận", ngay);
            DatO(khung, 4, "Người ghi nhận", OChu(taiKhoan?.HoTen, chiDoc: true));
            DatO(khung, 5, "Trạng thái xử lý", trangThai);
            DatO(khung, 6, "Nội dung *", noiDung);
            luu.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(thietBi.Text) || string.IsNullOrWhiteSpace(noiDung.Text))
                {
                    MessageBox.Show(this, "Vui lòng nhập thiết bị và nội dung.");
                    return;
                }

                try
                {
                    service.GhiNhanBaoTri(new BaoTriPhongHoc
                    {
                        MaPhong = phong.MaPhong,
                        MaTaiKhoan = taiKhoan?.MaTaiKhoan,
                        NgayGhiNhan = ngay.Value.Date,
                        ThietBi = thietBi.Text.Trim(),
                        NoiDung = noiDung.Text.Trim(),
                        TrangThaiXuLy = Convert.ToString(trangThai.SelectedItem)
                    });
                    MessageBox.Show(this, "Đã lưu ghi nhận bảo trì.", "Phòng học");
                    DialogResult = DialogResult.OK;
                }
                catch (Exception ex) { GiaoDienPhong.BaoLoi(this, ex); }
            };
        }
    }
}
