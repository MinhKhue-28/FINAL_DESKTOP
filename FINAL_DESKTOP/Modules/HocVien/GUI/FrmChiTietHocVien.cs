using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    public partial class FrmChiTietHocVien : Form
    {
        public FrmChiTietHocVien()
        {
            InitializeComponent();
        }

        public FrmChiTietHocVien(HocVienDTO hv) : this()
        {
            if (hv != null)
                HienThiThongTin(hv);
        }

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

        private string GiaTriHoacTrong(string giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri) ? "—" : giaTri;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
