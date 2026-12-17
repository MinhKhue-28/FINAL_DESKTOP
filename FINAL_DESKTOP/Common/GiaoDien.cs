using System;
using System.Drawing;
using System.Windows.Forms;

namespace FINAL_DESKTOP.Common
{
    // Màu, nút, lưới và hộp thông báo dùng chung (theo tab "Thống nhất" trong Docs nhóm).
    // Gọi một dòng GiaoDien.NutChinh(btnLuu) thay vì chỉnh tay từng thuộc tính trên Designer.
    internal static class GiaoDien
    {
        public static readonly Color XanhDam = Color.FromArgb(33, 62, 115);      // #213e73 - màu chủ đạo
        public static readonly Color XanhHover = Color.FromArgb(49, 87, 143);
        public static readonly Color XanhNhat = Color.FromArgb(234, 240, 255);
        public static readonly Color Nen = Color.FromArgb(242, 246, 253);
        public static readonly Color Vien = Color.FromArgb(212, 222, 239);
        public static readonly Color ChuDam = Color.FromArgb(23, 47, 86);
        public static readonly Color Loi = Color.FromArgb(166, 38, 60);
        public static readonly Color NenCanhBao = Color.FromArgb(253, 236, 238);

        // Nút chính: nền xanh đậm, chữ trắng (Lưu, Thêm...)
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

        // Nút phụ: nền trắng, viền xanh (Hủy, Tìm...)
        public static void NutPhu(Button nut)
        {
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderColor = XanhDam;
            nut.FlatAppearance.MouseOverBackColor = XanhNhat;
            nut.BackColor = Color.White;
            nut.ForeColor = XanhDam;
            nut.Font = new Font("Segoe UI", 10F);
            nut.Cursor = Cursors.Hand;
        }

        // Kiểu chung cho DataGridView: tiêu đề xanh đậm, không cho người dùng thêm / xóa dòng
        public static void Luoi(DataGridView luoi)
        {
            luoi.BackgroundColor = Color.White;
            luoi.BorderStyle = BorderStyle.FixedSingle;
            luoi.GridColor = Vien;
            luoi.EnableHeadersVisualStyles = false;
            luoi.ColumnHeadersDefaultCellStyle.BackColor = XanhDam;
            luoi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            luoi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            luoi.ColumnHeadersDefaultCellStyle.SelectionBackColor = XanhDam;
            luoi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            luoi.ColumnHeadersHeight = 34;
            luoi.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            luoi.DefaultCellStyle.ForeColor = ChuDam;
            luoi.DefaultCellStyle.SelectionBackColor = XanhNhat;
            luoi.DefaultCellStyle.SelectionForeColor = ChuDam;
            luoi.RowTemplate.Height = 30;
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
        // - lỗi khác (mất kết nối SQL Server...) -> báo lỗi CSDL
        public static void BaoLoi(Exception ex)
        {
            if (ex is ArgumentException)
                BaoLoi(ex.Message);
            else
                BaoLoi("Không làm việc được với cơ sở dữ liệu.\n" + ex.GetBaseException().Message);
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
