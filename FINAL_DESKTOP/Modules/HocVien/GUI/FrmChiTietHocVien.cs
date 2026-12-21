using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    // Form xem hồ sơ học viên (chỉ đọc), mở khi bấm Xem chi tiết ở màn Học viên
    public partial class FrmChiTietHocVien : Form
    {
        // Constructor rỗng để mở được trong Designer
        public FrmChiTietHocVien()
        {
            InitializeComponent();
        }

        // Màn Học viên truyền học viên đang chọn vào đây
        public FrmChiTietHocVien(HocVienDTO hv) : this()
        {
            if (hv != null)
                HienThiThongTin(hv);
        }

        // Đổ thông tin học viên lên các nhãn: thông tin cá nhân, học tập, phụ huynh
        private void HienThiThongTin(HocVienDTO hv)
        {
            lblTieuDe.Text = "Hồ sơ học viên • " + hv.MaHV;
            Text = "Hồ sơ học viên - " + hv.MaHV;

            lblHoTen.Text = GiaTriHoacTrong(hv.HoTen);
            lblSDT.Text = GiaTriHoacTrong(hv.SDT);
            lblGioiTinh.Text = GiaTriHoacTrong(hv.GioiTinh);
            lblNgaySinh.Text = hv.NgaySinh.ToString("dd/MM/yyyy");
            lblEmail.Text = GiaTriHoacTrong(hv.Email);
            lblDiaChi.Text = GiaTriHoacTrong(hv.DiaChi);
            lblTrangThai.Text = GiaTriHoacTrong(hv.TrangThaiHoSo);

            lblTrinhDo.Text = GiaTriHoacTrong(hv.TrinhDoDauVao);
            lblMucTieu.Text = GiaTriHoacTrong(hv.MucTieuHoc);

            lblTenPH.Text = GiaTriHoacTrong(hv.TenPH);
            lblSDTPH.Text = GiaTriHoacTrong(hv.SDTPH);
            lblQuanHe.Text = GiaTriHoacTrong(hv.QuanHePH);
        }

        // Ô nào trống thì hiện "—" cho dễ nhìn
        private string GiaTriHoacTrong(string giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri) ? "—" : giaTri;
        }

        // Nút Đóng
        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
