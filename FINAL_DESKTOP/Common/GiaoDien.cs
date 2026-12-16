using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FINAL_DESKTOP.Common
{
    // Màu, chữ và kiểu control dùng chung cho các module (theo tab "Thống nhất" trong Docs nhóm)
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
        }

        // Thêm một cột chữ vào lưới; trả về cột để chỉnh tiếp nếu cần
        public static DataGridViewTextBoxColumn CotChu(DataGridView luoi, string ten, string tieuDe, int rong, bool chiDoc = true)
        {
            var cot = new DataGridViewTextBoxColumn
            {
                Name = ten,
                DataPropertyName = ten,
                HeaderText = tieuDe,
                Width = rong,
                ReadOnly = chiDoc,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            luoi.Columns.Add(cot);
            return cot;
        }

        public static void BaoLoi(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ThongBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool XacNhan(string noiDung)
        {
            return MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Sinh mã kế tiếp theo tiền tố: DD99 -> DD100, HV000036 -> HV000037
        public static string MaKeTiep(IEnumerable<string> maDaCo, string tienTo, int doDaiSo)
        {
            int lonNhat = 0;
            foreach (string ma in maDaCo)
            {
                if (ma == null || !ma.StartsWith(tienTo)) continue;
                if (int.TryParse(ma.Substring(tienTo.Length), out int so) && so > lonNhat) lonNhat = so;
            }
            return tienTo + (lonNhat + 1).ToString().PadLeft(doDaiSo, '0');
        }
    }
}
