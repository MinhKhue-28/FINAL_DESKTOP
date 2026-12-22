using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocVien.BLL;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    // Form Xuất danh sách học viên ra Excel/CSV: chọn xuất theo bộ lọc đang dùng hoặc xuất tất cả, xem trước rồi lưu
    public partial class FrmXuatExcelHocVien : Form
    {
        private readonly HocVienBLL bll = new HocVienBLL();
        // 2 danh sách màn Học viên truyền qua: theo bộ lọc đang chọn và toàn bộ
        private readonly List<HocVienDTO> danhSachTheoBoLoc;
        private readonly List<HocVienDTO> danhSachTatCa;

        // Constructor rỗng để mở được trong Designer
        public FrmXuatExcelHocVien()
        {
            InitializeComponent();
            danhSachTheoBoLoc = new List<HocVienDTO>();
            danhSachTatCa = new List<HocVienDTO>();
        }

        // Nhận 2 danh sách và tên trạng thái đang lọc để hiện lên form
        public FrmXuatExcelHocVien(
            List<HocVienDTO> theoBoLoc,
            List<HocVienDTO> tatCa,
            string trangThaiLoc) : this()
        {
            danhSachTheoBoLoc = theoBoLoc ?? new List<HocVienDTO>();
            danhSachTatCa = tatCa ?? new List<HocVienDTO>();
            lblTrangThaiLoc.Text = "Trạng thái hồ sơ: " + (string.IsNullOrWhiteSpace(trangThaiLoc) ? "Tất cả trạng thái" : trangThaiLoc);
            NapDanhSach();
        }

        // Đang chọn "Theo bộ lọc" thì lấy danh sách lọc, không thì lấy tất cả
        private List<HocVienDTO> LayNguonHienTai()
        {
            return rdoTheoBoLoc.Checked ? danhSachTheoBoLoc : danhSachTatCa;
        }

        // Đổ danh sách sẽ xuất lên bảng, hiện tổng số. Không có ai thì khóa nút Lưu
        private void NapDanhSach()
        {
            List<HocVienDTO> nguon = LayNguonHienTai();
            dgvDanhSachXuat.Rows.Clear();

            foreach (HocVienDTO hv in nguon)
            {
                int dong = dgvDanhSachXuat.Rows.Add(
                    hv.MaHV,
                    hv.HoTen,
                    hv.NgaySinh.ToString("dd/MM/yyyy"),
                    hv.SDT,
                    hv.TrangThaiHoSo);
                dgvDanhSachXuat.Rows[dong].Tag = hv;
            }

            lblTongXuat.Text = "Số hồ sơ sẽ xuất: " + nguon.Count;
            btnLuuExcel.Enabled = nguon.Count > 0;
            if (nguon.Count == 0)
                XoaChiTiet();
        }

        // Đổi phạm vi xuất (theo bộ lọc / tất cả) thì đổ lại bảng
        private void PhamVi_CheckedChanged(object sender, EventArgs e)
        {
            NapDanhSach();
        }

        // Chọn 1 dòng thì hiện đủ thông tin học viên đó ở khung chi tiết
        private void dgvDanhSachXuat_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhSachXuat.CurrentRow == null)
                return;

            HocVienDTO hv = dgvDanhSachXuat.CurrentRow.Tag as HocVienDTO;
            if (hv == null)
                return;

            lblChiTietTieuDe.Text = "Chi tiết học viên • " + hv.MaHV;
            lblChiTietCaNhan.Text =
                "Họ tên: " + GiaTri(hv.HoTen) + "\r\n" +
                "Ngày sinh: " + hv.NgaySinh.ToString("dd/MM/yyyy") + "\r\n" +
                "Giới tính: " + GiaTri(hv.GioiTinh) + "\r\n" +
                "SĐT: " + GiaTri(hv.SDT) + "\r\n" +
                "Email: " + GiaTri(hv.Email);
            lblChiTietHocTap.Text =
                "Đầu vào: " + GiaTri(hv.TrinhDoDauVao) + "\r\n" +
                "Mục tiêu: " + GiaTri(hv.MucTieuHoc) + "\r\n" +
                "Địa chỉ: " + GiaTri(hv.DiaChi);
            lblChiTietNguoiLienHe.Text =
                "Họ tên: " + GiaTri(hv.TenPH) + "\r\n" +
                "SĐT: " + GiaTri(hv.SDTPH) + "\r\n" +
                "Quan hệ: " + GiaTri(hv.QuanHePH);
        }

        // Xóa trắng khung chi tiết
        private void XoaChiTiet()
        {
            lblChiTietTieuDe.Text = "Chi tiết học viên";
            lblChiTietCaNhan.Text = "";
            lblChiTietHocTap.Text = "";
            lblChiTietNguoiLienHe.Text = "";
        }

        // Ô trống thì hiện "—"
        private string GiaTri(string giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri) ? "—" : giaTri;
        }

        // Nút Hủy: đóng form
        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Nút Lưu Excel: chọn chỗ lưu (tên mặc định có ngày hôm nay), rồi gọi BLL ghi tệp
        private void btnLuuExcel_Click(object sender, EventArgs e)
        {
            List<HocVienDTO> nguon = LayNguonHienTai();
            if (nguon.Count == 0)
            {
                MessageBox.Show("Không có hồ sơ nào để xuất.", "Xuất Excel");
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV UTF-8 (*.csv)|*.csv";
                dlg.FileName = "DanhSachHocVien_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    bll.XuatRaExcel(dlg.FileName, nguon);
                    MessageBox.Show("Đã xuất " + nguon.Count + " hồ sơ học viên.", "Xuất Excel");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);
                    MessageBox.Show("Không thể lưu tệp Excel. Vui lòng kiểm tra xem tệp có đang mở ở ứng dụng khác không.", "Xuất Excel");
                }
            }
        }
    }
}
