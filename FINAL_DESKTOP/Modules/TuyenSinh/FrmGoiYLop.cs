using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;

namespace FINAL_DESKTOP.Modules.TuyenSinh
{
    // 10.4 Gợi ý lớp đang tuyển sinh, còn chỗ, theo khóa khách quan tâm
    public partial class FrmGoiYLop : Form
    {
        private readonly TuyenSinhService dv;
        private readonly List<string> maKhoa;

        public FrmGoiYLop()
        {
            InitializeComponent();
        }

        public FrmGoiYLop(TuyenSinhService dv, string tenKhach, List<string> maKhoa) : this()
        {
            this.dv = dv;
            this.maKhoa = maKhoa;
            lblKhach.Text = "Khách: " + tenKhach + " · Quan tâm: " + string.Join(", ", maKhoa);
        }

        private void FrmGoiYLop_Load(object sender, EventArgs e)
        {
            if (dv == null) return;
            GiaoDien.Luoi(dgvLop);
            GiaoDien.NutPhu(btnDong);
            dgvLop.AutoGenerateColumns = false;
            GiaoDien.CotChu(dgvLop, "MaLop", "Lớp", 60);
            GiaoDien.CotChu(dgvLop, "KhoaHoc", "Khóa học", 200);
            GiaoDien.CotChu(dgvLop, "KhaiGiang", "Khai giảng", 100);
            GiaoDien.CotChu(dgvLop, "LichHoc", "Lịch học", 170);
            GiaoDien.CotChu(dgvLop, "GiaoVien", "Giáo viên", 140);
            GiaoDien.CotChu(dgvLop, "HocPhi", "Học phí", 100);
            GiaoDien.CotChu(dgvLop, "ConCho", "Còn chỗ", 70).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TaiLop(null, EventArgs.Empty);
        }

        private void TaiLop(object sender, EventArgs e)
        {
            if (dv == null) return;
            try
            {
                List<LopGoiY> ds = dv.GoiYLop(chkTheoKhoa.Checked ? maKhoa : null, chkConCho.Checked);
                dgvLop.DataSource = ds;
                lblTong.Text = ds.Count == 0
                    ? "Hiện chưa có lớp phù hợp. Ghi nhận nhu cầu và hẹn liên hệ khi mở lớp mới."
                    : ds.Count + " lớp phù hợp";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                GiaoDien.BaoLoi("Không tải được danh sách lớp.\n" + ex.GetBaseException().Message);
            }
        }
    }
}
