using System;
using System.Drawing;
using System.Windows.Forms;

namespace FINAL_DESKTOP.Common
{
    // Màu, nút, lưới và hộp thông báo dùng chung.
    // Lấy theo tab "Thống nhất" trong Docs nhóm và màn hình Học viên, FrmMain đã code.
    internal static class GiaoDien
    {
        public static readonly Color XanhDam = Color.FromArgb(33, 62, 115);        // #213e73 màu chính
        public static readonly Color XanhHover = Color.FromArgb(49, 87, 143);      // #31578f
        public static readonly Color XanhNhat = Color.FromArgb(234, 240, 255);     // #eaf0ff
        public static readonly Color ChuNutPhu = Color.FromArgb(35, 72, 172);      // #2348ac
        public static readonly Color VienNutPhu = Color.FromArgb(197, 212, 243);   // #c5d4f3
        public static readonly Color HoverNutPhu = Color.FromArgb(219, 229, 252);  // #dbe5fc
        public static readonly Color ChuDam = Color.FromArgb(23, 41, 83);          // #172953 chữ thường
        public static readonly Color ChuPhu = Color.FromArgb(90, 108, 138);        // #5a6c8a chữ phụ, dòng tổng
        public static readonly Color KeLuoi = Color.FromArgb(221, 229, 241);       // #dde5f1
        public static readonly Color DongChon = Color.FromArgb(227, 236, 252);     // #e3ecfc
        public static readonly Color DongXenKe = Color.FromArgb(248, 250, 253);    // #f8fafd
        public static readonly Color Nen = Color.FromArgb(242, 246, 253);          // #f2f6fd ô được nhập
        public static readonly Color Loi = Color.FromArgb(176, 39, 55);            // #b02737 chữ báo lỗi
        public static readonly Color NenCanhBao = Color.FromArgb(252, 236, 238);   // #fcecee

        // Nút chính: nền xanh đậm, chữ trắng (Lưu, Thêm, Tìm...)
        public static void NutChinh(Button nut)
        {
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderSize = 0;
            nut.FlatAppearance.MouseOverBackColor = XanhHover;
            nut.BackColor = XanhDam;
            nut.ForeColor = Color.White;
            nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nut.Cursor = Cursors.Hand;
        }

        // Nút phụ: nền xanh nhạt, chữ xanh (Cập nhật, Hủy, Đóng...)
        public static void NutPhu(Button nut)
        {
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderColor = VienNutPhu;
            nut.FlatAppearance.MouseOverBackColor = HoverNutPhu;
            nut.BackColor = XanhNhat;
            nut.ForeColor = ChuNutPhu;
            nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nut.Cursor = Cursors.Hand;
        }

        // Bật / tắt nút chính (nền xanh đậm).
        // Nút bị tắt thì Windows tô chữ màu xám, nằm trên nền xanh đậm sẽ không đọc được,
        // nên đổi nền sang xám nhạt cho dễ nhìn.
        public static void BatNut(Button nut, bool duocBam)
        {
            nut.Enabled = duocBam;
            if (duocBam) nut.BackColor = XanhDam;
            else nut.BackColor = Color.Gainsboro;
        }

        // Tiêu đề màn hình: Segoe UI 15 đậm, xanh đậm
        public static void TieuDe(Label lbl)
        {
            lbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lbl.ForeColor = XanhDam;
        }

        // Kiểu chung cho DataGridView: tiêu đề xanh đậm, chỉ kẻ ngang, dòng xen kẽ
        public static void Luoi(DataGridView luoi)
        {
            luoi.BackgroundColor = Color.White;
            luoi.BorderStyle = BorderStyle.FixedSingle;
            luoi.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            luoi.GridColor = KeLuoi;
            luoi.EnableHeadersVisualStyles = false;
            luoi.ColumnHeadersDefaultCellStyle.BackColor = XanhDam;
            luoi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            luoi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            luoi.ColumnHeadersDefaultCellStyle.SelectionBackColor = XanhDam;
            luoi.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            luoi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            luoi.ColumnHeadersHeight = 40;
            luoi.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            luoi.DefaultCellStyle.ForeColor = ChuDam;
            luoi.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.DefaultCellStyle.SelectionBackColor = DongChon;
            luoi.DefaultCellStyle.SelectionForeColor = ChuDam;
            luoi.AlternatingRowsDefaultCellStyle.BackColor = DongXenKe;
            luoi.RowTemplate.Height = 36;
            luoi.RowHeadersVisible = false;
            luoi.AllowUserToAddRows = false;
            luoi.AllowUserToDeleteRows = false;
            luoi.AllowUserToResizeRows = false;
            luoi.AutoGenerateColumns = false;   // cột do mình tự tạo bằng ThemCot
        }

        // Thêm một cột chữ vào lưới. tenThuocTinh = tên thuộc tính trong DTO sẽ hiện ở cột này.
        // Trả về cột vừa tạo để chỉnh thêm (ẩn, cho sửa, giãn hết chiều ngang...).
        public static DataGridViewTextBoxColumn ThemCot(DataGridView luoi, string tenThuocTinh, string tieuDe, int rong)
        {
            DataGridViewTextBoxColumn cot = new DataGridViewTextBoxColumn();
            cot.Name = tenThuocTinh;
            cot.DataPropertyName = tenThuocTinh;
            cot.HeaderText = tieuDe;
            cot.Width = rong;
            cot.ReadOnly = true;
            cot.SortMode = DataGridViewColumnSortMode.NotSortable;
            luoi.Columns.Add(cot);
            return cot;
        }

        public static void BaoLoi(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Hiện lỗi bắt được trong try-catch:
        // - ArgumentException do BLL ném ra (vi phạm luật) -> hiện đúng câu BLL viết
        // - lỗi khác (mất kết nối SQL Server...) -> báo lỗi kết nối, chi tiết ghi ra cửa sổ Output
        public static void BaoLoi(Exception ex)
        {
            if (ex is ArgumentException)
            {
                BaoLoi(ex.Message);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine(ex);
                BaoLoi("Không thể kết nối cơ sở dữ liệu. Vui lòng thử lại.");
            }
        }

        public static void ThongBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool XacNhan(string noiDung)
        {
            DialogResult traLoi = MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return traLoi == DialogResult.Yes;
        }
    }
}
