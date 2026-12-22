using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocVien.BLL;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    // Form Thêm học viên / Cập nhật hồ sơ. Không truyền học viên là thêm mới, có truyền là sửa
    public partial class FrmCapNhatHocVien : Form
    {
        // hocVienHienTai = null nghĩa là đang thêm mới
        private readonly HocVienBLL bll = new HocVienBLL();
        private readonly HocVienDTO hocVienHienTai;
        private readonly string maNVLap;

        // Constructor rỗng để mở được trong Designer
        public FrmCapNhatHocVien() : this((string)null)
        {
        }

        // Thêm mới: giới tính, trạng thái chọn sẵn dòng đầu; trạng thái khóa lại; ngày sinh mặc định 18 tuổi
        public FrmCapNhatHocVien(string maNVLap)
        {
            this.maNVLap = maNVLap;
            InitializeComponent();
            cboGioiTinh.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.Enabled = false;
            dtpNgaySinh.Value = DateTime.Today.AddYears(-18);
        }

        // Sửa hồ sơ: điền sẵn thông tin cũ lên form, mở cho đổi trạng thái hồ sơ
        public FrmCapNhatHocVien(HocVienDTO hv, string maNVLap = null) : this(maNVLap)
        {
            if (hv == null)
                return;

            hocVienHienTai = hv;
            lblTieuDe.Text = "CẬP NHẬT HỒ SƠ • " + hv.MaHV;
            Text = "Cập nhật hồ sơ - " + hv.MaHV;
            cboTrangThai.Enabled = true;

            txtHoTen.Text = hv.HoTen;
            txtSDT.Text = hv.SDT;
            if (!string.IsNullOrEmpty(hv.GioiTinh) && cboGioiTinh.Items.Contains(hv.GioiTinh))
                cboGioiTinh.SelectedItem = hv.GioiTinh;
            dtpNgaySinh.Value = hv.NgaySinh;
            txtEmail.Text = hv.Email;
            txtDiaChi.Text = hv.DiaChi ?? "";
            if (!string.IsNullOrEmpty(hv.TrangThaiHoSo) && cboTrangThai.Items.Contains(hv.TrangThaiHoSo))
                cboTrangThai.SelectedItem = hv.TrangThaiHoSo;

            cboTrinhDo.Text = hv.TrinhDoDauVao ?? "";
            txtMucTieu.Text = hv.MucTieuHoc ?? "";

            txtTenPH.Text = hv.TenPH ?? "";
            txtSDTPH.Text = hv.SDTPH ?? "";
            if (!string.IsNullOrEmpty(hv.QuanHePH) && cboQuanHe.Items.Contains(hv.QuanHePH))
                cboQuanHe.SelectedItem = hv.QuanHePH;
        }

        // Nút Hủy: đóng form, không lưu
        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Nút Lưu: gom dữ liệu trên form rồi gọi BLL. BLL kiểm tra dữ liệu, sai thì báo lỗi ngay dưới form
        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblThongBao.Text = "";

            HocVienDTO duLieu = new HocVienDTO
            {
                MaHV = hocVienHienTai?.MaHV,
                HoTen = txtHoTen.Text,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = cboGioiTinh.SelectedItem?.ToString(),
                SDT = txtSDT.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                TrinhDoDauVao = cboTrinhDo.Text,
                MucTieuHoc = txtMucTieu.Text,
                TenPH = txtTenPH.Text,
                SDTPH = txtSDTPH.Text,
                QuanHePH = cboQuanHe.Text,
                TrangThaiHoSo = cboTrangThai.SelectedItem?.ToString() ?? "Mới",
                NgayLapHoSo = hocVienHienTai != null ? hocVienHienTai.NgayLapHoSo : DateTime.Today
            };

            // Khóa 2 nút trong lúc lưu để không bấm 2 lần
            btnLuu.Enabled = false;
            btnHuy.Enabled = false;

            try
            {
                // Thêm mới thì BLL tự sinh mã học viên và trả về; sửa thì giữ mã cũ
                if (hocVienHienTai == null)
                {
                    string maMoi = bll.ThemMoi(duLieu, maNVLap);
                    MessageBox.Show("Đã thêm học viên " + maMoi + ".", "Học viên");
                }
                else
                {
                    bll.CapNhat(duLieu);
                    MessageBox.Show("Đã cập nhật hồ sơ " + duLieu.MaHV + ".", "Học viên");
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            // Lỗi do BLL/DAL kiểm tra (thiếu thông tin, sai SĐT, dưới 18 tuổi thiếu phụ huynh...) thì hiện đúng câu đó
            catch (InvalidOperationException ex)
            {
                lblThongBao.Text = ex.Message;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                lblThongBao.Text = "Không thể lưu hồ sơ học viên. Vui lòng kiểm tra kết nối cơ sở dữ liệu.";
            }
            // Lưu xong hoặc lỗi thì mở lại 2 nút (nếu form chưa đóng)
            finally
            {
                if (!IsDisposed)
                {
                    btnLuu.Enabled = true;
                    btnHuy.Enabled = true;
                }
            }
        }
    }
}
