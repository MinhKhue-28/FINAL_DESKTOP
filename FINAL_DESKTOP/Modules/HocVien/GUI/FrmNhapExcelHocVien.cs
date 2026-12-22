using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.HocVien.BLL;
using FINAL_DESKTOP.Modules.HocVien.DTO;

namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    // Form Nhập học viên từ Excel/CSV: chọn tệp, xem trước từng dòng hợp lệ hay lỗi, rồi mới bấm Nhập
    public partial class FrmNhapExcelHocVien : Form
    {
        private readonly HocVienBLL bll = new HocVienBLL();
        private readonly string maNVLap;
        // Các dòng đã đọc từ tệp (kèm kết quả kiểm tra)
        private List<DongNhapExcelHocVien> danhSachDong = new List<DongNhapExcelHocVien>();

        // Constructor rỗng để mở được trong Designer
        public FrmNhapExcelHocVien() : this(null)
        {
        }

        // Màn Học viên truyền mã nhân viên vào để ghi người lập hồ sơ
        public FrmNhapExcelHocVien(string maNVLap)
        {
            this.maNVLap = maNVLap;
            InitializeComponent();
            DatLaiTrangThaiBanDau();
        }

        // Lúc mới mở: chưa có tệp, bảng trống, khóa nút Nhập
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

        // Nút Chọn tệp: đọc tệp và kiểm tra từng dòng (chưa lưu DB), rồi hiện bản xem trước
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

        // Đổ các dòng lên bảng xem trước: cột Kết quả màu xanh là hợp lệ, màu đỏ là lỗi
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

            // Đếm số dòng hợp lệ/lỗi, nút Nhập ghi rõ sẽ nhập bao nhiêu hồ sơ. Không có dòng hợp lệ thì khóa nút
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

        // Chọn 1 dòng thì hiện đủ thông tin dòng đó ở khung chi tiết bên cạnh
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

        // Ô trống thì hiện "—"
        private string GiaTri(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? "—" : s;
        }

        // Nút Tải tệp mẫu: lưu file Excel mẫu có sẵn tiêu đề cột và 2 dòng ví dụ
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

        // Nút Hủy: đóng form, không nhập gì
        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Nút Nhập: chỉ lưu các dòng hợp lệ. Nhập xong báo số hồ sơ đã nhập rồi đóng form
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
            // Lỗi do DAL kiểm tra (vd có SĐT vừa bị người khác thêm trước) thì hiện đúng câu đó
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
