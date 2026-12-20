using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocVien.BLL;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    public partial class FrmNhapExcelHocVien : Form
    {
        private readonly HocVienBLL bll = new HocVienBLL();
        private readonly string maNVLap;
        private List<DongNhapExcelHocVien> danhSachDong = new List<DongNhapExcelHocVien>();

        public FrmNhapExcelHocVien() : this(null)
        {
        }

        public FrmNhapExcelHocVien(string maNVLap)
        {
            this.maNVLap = maNVLap;
            InitializeComponent();
            DatLaiTrangThaiBanDau();
        }

        private void DatLaiTrangThaiBanDau()
        {
            txtDuongDan.Text = "";
            dgvXemTruoc.Rows.Clear();
            lblChiTietTieuDe.Text = "Chi tiết dòng";
            lblChiTietCaNhan.Text = "Chọn tệp Excel (.xlsx hoặc .csv) để xem trước dữ liệu.";
            lblChiTietHocTap.Text = "";
            lblChiTietNguoiLienHe.Text = "";
            lblThongKe.Text = "Chưa chọn tệp";
            btnNhap.Text = "Nhập hồ sơ hợp lệ";
            btnNhap.Enabled = false;
        }

        private void btnChonTep_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Excel hoặc CSV (*.xlsx;*.csv)|*.xlsx;*.csv|Tất cả tệp (*.*)|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    danhSachDong = bll.DocVaKiemTraExcel(dlg.FileName);
                    txtDuongDan.Text = dlg.FileName;
                    HienThiXemTruoc();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);
                    MessageBox.Show("Không thể đọc tệp đã chọn. Vui lòng kiểm tra định dạng tệp.", "Nhập Excel");
                }
            }
        }

        private void HienThiXemTruoc()
        {
            dgvXemTruoc.Rows.Clear();

            foreach (DongNhapExcelHocVien item in danhSachDong)
            {
                HocVienDTO hv = item.HocVien;
                int rowIndex = dgvXemTruoc.Rows.Add(
                    item.SoDong.ToString(),
                    hv.HoTen,
                    item.NgaySinhHienThi,
                    hv.SDT,
                    GiaTri(hv.TrinhDoDauVao),
                    item.KetQua);

                DataGridViewRow row = dgvXemTruoc.Rows[rowIndex];
                row.Tag = item;
                row.Cells[5].Style.ForeColor = item.HopLe
                    ? Color.FromArgb(17, 132, 66)
                    : Color.FromArgb(176, 39, 55);
            }

            int soHopLe = danhSachDong.Count(d => d.HopLe);
            int soLoi = danhSachDong.Count - soHopLe;
            lblThongKe.Text = soHopLe + " hợp lệ • " + soLoi + " lỗi";
            btnNhap.Text = "Nhập " + soHopLe + " hồ sơ hợp lệ";
            btnNhap.Enabled = soHopLe > 0;

            if (danhSachDong.Count == 0)
            {
                lblChiTietTieuDe.Text = "Chi tiết dòng";
                lblChiTietCaNhan.Text = "Tệp không có dữ liệu học viên.";
                lblChiTietHocTap.Text = "";
                lblChiTietNguoiLienHe.Text = "";
            }
        }

        private void dgvXemTruoc_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvXemTruoc.CurrentRow == null)
                return;

            DongNhapExcelHocVien item = dgvXemTruoc.CurrentRow.Tag as DongNhapExcelHocVien;
            if (item == null || item.HocVien == null)
                return;

            HocVienDTO hv = item.HocVien;
            lblChiTietTieuDe.Text = "Chi tiết dòng " + item.SoDong;
            lblChiTietCaNhan.Text =
                "Họ tên: " + GiaTri(hv.HoTen) + "\r\n" +
                "Ngày sinh: " + GiaTri(item.NgaySinhHienThi) + "\r\n" +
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

        private string GiaTri(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? "—" : s;
        }

        private void btnTaiTepMau_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV UTF-8 (*.csv)|*.csv";
                dlg.FileName = "Mau_HoSoHocVien.xlsx";
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    bll.TaoTepMau(dlg.FileName);
                    MessageBox.Show("Đã tạo tệp mẫu thành công.", "Tải tệp mẫu");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);
                    MessageBox.Show("Không thể lưu tệp mẫu.", "Tải tệp mẫu");
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            btnNhap.Enabled = false;
            btnHuy.Enabled = false;
            btnChonTep.Enabled = false;

            try
            {
                int daNhap = bll.NhapDanhSachHopLe(danhSachDong, maNVLap);
                MessageBox.Show("Đã nhập thành công " + daNhap + " hồ sơ học viên.", "Nhập Excel");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Nhập Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("Không thể lưu danh sách học viên vào cơ sở dữ liệu.", "Nhập Excel");
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnNhap.Enabled = danhSachDong.Any(d => d.HopLe);
                    btnHuy.Enabled = true;
                    btnChonTep.Enabled = true;
                }
            }
        }
    }
}
