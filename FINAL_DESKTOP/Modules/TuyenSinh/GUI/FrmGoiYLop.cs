using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Modules.TuyenSinh.BLL;
using FINAL_DESKTOP.Modules.TuyenSinh.DTO;

namespace FINAL_DESKTOP.Modules.TuyenSinh.GUI
{
    // 10.4 Gợi ý lớp đang tuyển sinh, còn chỗ, theo các khóa khách quan tâm
    public partial class FrmGoiYLop : Form
    {
        TuyenSinhBLL bll;
        List<string> maKhoa;   // các khóa khách quan tâm

        public FrmGoiYLop()
        {
            InitializeComponent();
        }

        public FrmGoiYLop(TuyenSinhBLL bll, string tenKhach, List<string> maKhoa) : this()
        {
            this.bll = bll;
            this.maKhoa = maKhoa;
            lblKhach.Text = "Khách hàng: " + tenKhach;
        }

        private void FrmGoiYLop_Load(object sender, EventArgs e)
        {
            if (bll == null) return;   // đang mở trong Designer
            GiaoDien.Luoi(dgvLop);
            GiaoDien.NutPhu(btnDong);
            lblTong.ForeColor = GiaoDien.ChuPhu;
            GiaoDien.ThemCot(dgvLop, "MaLop", "Lớp", 60);
            GiaoDien.ThemCot(dgvLop, "KhoaHoc", "Khóa học", 170);
            GiaoDien.ThemCot(dgvLop, "KhaiGiang", "Khai giảng", 115).DefaultCellStyle.Format = "dd/MM/yyyy";
            GiaoDien.ThemCot(dgvLop, "LichHoc", "Lịch học", 160);
            GiaoDien.ThemCot(dgvLop, "GiaoVien", "Giáo viên", 160);
            // Học phí hiện kiểu Việt Nam: 1.800.000 đ
            DataGridViewTextBoxColumn cotHocPhi = GiaoDien.ThemCot(dgvLop, "HocPhi", "Học phí", 105);
            cotHocPhi.DefaultCellStyle.Format = "#,0 đ";
            cotHocPhi.DefaultCellStyle.FormatProvider = new CultureInfo("vi-VN");
            GiaoDien.ThemCot(dgvLop, "ConCho", "Còn chỗ", 70).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TaiLop(null, null);
        }

        // Tải lại mỗi khi tick / bỏ tick 2 ô lọc (Designer gắn cả 2 CheckBox vào hàm này)
        private void TaiLop(object sender, EventArgs e)
        {
            if (bll == null) return;
            try
            {
                List<string> khoaCanLoc = new List<string>();   // rỗng = mọi khóa
                if (chkTheoKhoa.Checked) khoaCanLoc = maKhoa;

                List<LopGoiY> ds = bll.GoiYLop(khoaCanLoc, chkConCho.Checked);
                dgvLop.DataSource = ds;

                if (ds.Count == 0)
                    lblTong.Text = "Không có lớp phù hợp.";
                else
                    lblTong.Text = "Hiển thị " + ds.Count + " lớp";
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }
    }
}
