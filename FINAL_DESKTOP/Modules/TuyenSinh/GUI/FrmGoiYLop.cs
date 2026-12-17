using System;
using System.Collections.Generic;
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
            lblKhach.Text = "Khách: " + tenKhach;
        }

        private void FrmGoiYLop_Load(object sender, EventArgs e)
        {
            if (bll == null) return;   // đang mở trong Designer
            GiaoDien.Luoi(dgvLop);
            GiaoDien.NutPhu(btnDong);
            GiaoDien.ThemCot(dgvLop, "MaLop", "Lớp", 60);
            GiaoDien.ThemCot(dgvLop, "KhoaHoc", "Khóa học", 200);
            GiaoDien.ThemCot(dgvLop, "KhaiGiang", "Khai giảng", 100).DefaultCellStyle.Format = "dd/MM/yyyy";
            GiaoDien.ThemCot(dgvLop, "LichHoc", "Lịch học", 170);
            GiaoDien.ThemCot(dgvLop, "GiaoVien", "Giáo viên", 140);
            GiaoDien.ThemCot(dgvLop, "HocPhi", "Học phí", 100).DefaultCellStyle.Format = "#,0 đ";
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
                    lblTong.Text = "Hiện chưa có lớp phù hợp. Ghi nhận nhu cầu và hẹn liên hệ khi mở lớp mới.";
                else
                    lblTong.Text = ds.Count + " lớp phù hợp";
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }
    }
}
