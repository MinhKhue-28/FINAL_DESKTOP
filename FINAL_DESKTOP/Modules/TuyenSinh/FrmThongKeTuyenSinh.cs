using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;

namespace FINAL_DESKTOP.Modules.TuyenSinh
{
    // 10.1 Báo cáo chuyển đổi tuyển sinh (chỉ Quản lý)
    public partial class FrmThongKeTuyenSinh : Form
    {
        private readonly TuyenSinhService dv;

        public FrmThongKeTuyenSinh()
        {
            InitializeComponent();
        }

        public FrmThongKeTuyenSinh(TuyenSinhService dv) : this()
        {
            this.dv = dv;
        }

        private void FrmThongKeTuyenSinh_Load(object sender, EventArgs e)
        {
            if (dv == null) return;
            GiaoDien.NutChinh(btnXem);
            GiaoDien.NutPhu(btnDong);
            foreach (DataGridView luoi in new[] { dgvNhanVien, dgvKhoa })
            {
                GiaoDien.Luoi(luoi);
                luoi.AutoGenerateColumns = false;
                GiaoDien.CotChu(luoi, "Nhom", luoi == dgvKhoa ? "Khóa học" : "Nhân viên", 150)
                    .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                GiaoDien.CotChu(luoi, "SoKhach", "Khách", 60);
                GiaoDien.CotChu(luoi, "DaDangKy", "Đăng ký", 70);
                GiaoDien.CotChu(luoi, "TuChoi", "Từ chối", 65);
                GiaoDien.CotChu(luoi, "TyLe", "Tỷ lệ", 60);
            }
            dtpTu.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDen.Value = DateTime.Today;
            btnXem_Click(null, EventArgs.Empty);
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            try
            {
                ThongKeTuyenSinh tk = dv.ThongKe(dtpTu.Value, dtpDen.Value);
                lblTongQuan.Text = string.Format(
                    "Tổng {0} khách  ·  Mới {1}  ·  Đã tư vấn {2}  ·  Đã đăng ký {3}  ·  Từ chối {4}  ·  Tỷ lệ chuyển đổi {5}",
                    tk.Tong, tk.Moi, tk.DaTuVan, tk.DaDangKy, tk.TuChoi, tk.TyLe);
                dgvNhanVien.DataSource = tk.TheoNhanVien;
                dgvKhoa.DataSource = tk.TheoKhoa;
            }
            catch (InvalidOperationException ex)
            {
                lblTongQuan.Text = ex.Message;
                dgvNhanVien.DataSource = null;
                dgvKhoa.DataSource = null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                GiaoDien.BaoLoi("Không lập được báo cáo.\n" + ex.GetBaseException().Message);
            }
        }
    }
}
