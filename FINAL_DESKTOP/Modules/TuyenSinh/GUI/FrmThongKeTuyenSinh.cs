using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Modules.TuyenSinh.BLL;
using FINAL_DESKTOP.Modules.TuyenSinh.DTO;

namespace FINAL_DESKTOP.Modules.TuyenSinh.GUI
{
    // 10.1 Báo cáo chuyển đổi tuyển sinh (chỉ Quản lý)
    public partial class FrmThongKeTuyenSinh : Form
    {
        TuyenSinhBLL bll;

        public FrmThongKeTuyenSinh()
        {
            InitializeComponent();
        }

        public FrmThongKeTuyenSinh(TuyenSinhBLL bll) : this()
        {
            this.bll = bll;
        }

        private void FrmThongKeTuyenSinh_Load(object sender, EventArgs e)
        {
            if (bll == null) return;   // đang mở trong Designer
            GiaoDien.NutChinh(btnXem);
            GiaoDien.NutPhu(btnDong);
            TaoCot(dgvNhanVien, "Nhân viên");
            TaoCot(dgvKhoa, "Khóa học");

            // mặc định xem từ đầu năm đến hôm nay
            dtpTu.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDen.Value = DateTime.Today;
            btnXem_Click(null, null);
        }

        // Hai lưới có cùng các cột, chỉ khác tên cột đầu
        private void TaoCot(DataGridView luoi, string tenNhom)
        {
            GiaoDien.Luoi(luoi);
            GiaoDien.ThemCot(luoi, "Nhom", tenNhom, 150).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            GiaoDien.ThemCot(luoi, "SoKhach", "Khách", 60);
            GiaoDien.ThemCot(luoi, "DaDangKy", "Đăng ký", 70);
            GiaoDien.ThemCot(luoi, "TuChoi", "Từ chối", 65);
            GiaoDien.ThemCot(luoi, "TyLe", "Tỷ lệ", 60);
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            try
            {
                ThongKeTuyenSinh tk = bll.ThongKe(dtpTu.Value, dtpDen.Value);
                lblTongQuan.Text = "Tổng: " + tk.Tong + " khách   |   Mới: " + tk.Moi
                    + "   |   Đã tư vấn: " + tk.DaTuVan + "   |   Đã đăng ký: " + tk.DaDangKy
                    + "   |   Từ chối: " + tk.TuChoi + "   |   Tỷ lệ chuyển đổi: " + tk.TyLe;
                dgvNhanVien.DataSource = tk.TheoNhanVien;
                dgvKhoa.DataSource = tk.TheoKhoa;
            }
            catch (ArgumentException ex)
            {
                // không có dữ liệu / sai khoảng ngày: ghi lên nhãn thay vì bật hộp thoại
                lblTongQuan.Text = ex.Message;
                dgvNhanVien.DataSource = null;
                dgvKhoa.DataSource = null;
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }
    }
}
