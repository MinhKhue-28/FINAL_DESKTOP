using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Modules.TuyenSinh.BLL;
using FINAL_DESKTOP.Modules.TuyenSinh.DTO;

namespace FINAL_DESKTOP.Modules.TuyenSinh.GUI
{
    // 10.2 Ghi nhận khách hàng tiềm năng (Thêm) + 10.3 Cập nhật tình trạng tư vấn (Sửa)
    public partial class FrmKhachHang : Form
    {
        TuyenSinhBLL bll;
        string maKHTN;         // "" = đang thêm khách mới
        KhachDTO khach;        // thông tin khách đang hiện trên form

        // ucTuyenSinh đọc mã này sau khi form đóng để chọn lại dòng vừa lưu
        public string MaDaLuu;

        public FrmKhachHang()
        {
            InitializeComponent();
        }

        public FrmKhachHang(TuyenSinhBLL bll, string maKHTN) : this()
        {
            this.bll = bll;
            this.maKHTN = maKHTN;
        }

        private void FrmKhachHang_Load(object sender, EventArgs e)
        {
            if (bll == null) return;   // đang mở trong Designer
            GiaoDien.NutChinh(btnLuu);
            GiaoDien.NutPhu(btnHuy);
            try
            {
                // B1. Lấy thông tin khách: thêm mới thì tạo khách trống, sửa thì đọc từ CSDL
                if (maKHTN == "")
                {
                    khach = new KhachDTO();
                    khach.TrangThai = TuyenSinhBLL.Moi;
                    khach.MaNVPhuTrach = bll.MaNVHienTai();   // mặc định người đang nhập phụ trách
                    Text = "Thêm khách hàng tiềm năng";
                }
                else
                {
                    khach = bll.LayKhach(maKHTN);
                    Text = "Cập nhật khách hàng " + maKHTN;
                }

                // B2. Đổ danh sách khóa học vào CheckedListBox, tick những khóa khách quan tâm
                List<MucChon> dsKhoa = bll.LayKhoaHoc();
                foreach (MucChon k in dsKhoa)
                    clbKhoa.Items.Add(k, khach.MaKhoa.Contains(k.Ma));

                // B3. ComboBox nhân viên phụ trách
                List<MucChon> dsNV = bll.LayNhanVienTuVan();
                if (khach.MaNVPhuTrach != null && dsNV.Find(n => n.Ma == khach.MaNVPhuTrach) == null)
                    dsNV.Add(new MucChon { Ma = khach.MaNVPhuTrach, Ten = khach.MaNVPhuTrach + " (đã nghỉ)" });
                cboNhanVien.DisplayMember = "Ten";
                cboNhanVien.ValueMember = "Ma";
                cboNhanVien.DataSource = dsNV;
                if (khach.MaNVPhuTrach != null) cboNhanVien.SelectedValue = khach.MaNVPhuTrach;
                else cboNhanVien.SelectedIndex = -1;

                // B4. ComboBox trạng thái: "Đã đăng ký" chỉ có được qua nút Chuyển học viên
                if (khach.TrangThai == TuyenSinhBLL.DaDangKy)
                {
                    cboTrangThai.Items.Add(TuyenSinhBLL.DaDangKy);
                    cboTrangThai.Enabled = false;
                    lblTrung.Text = "Đã chuyển thành học viên " + khach.MaHV + ".";
                }
                else
                {
                    cboTrangThai.Items.Add(TuyenSinhBLL.Moi);
                    cboTrangThai.Items.Add(TuyenSinhBLL.DaTuVan);
                    cboTrangThai.Items.Add(TuyenSinhBLL.TuChoi);
                }
                cboTrangThai.SelectedItem = khach.TrangThai;

                // B5. Các ô chữ
                txtHoTen.Text = khach.HoTen;
                txtSDT.Text = khach.SDT;
                txtEmail.Text = khach.Email;
                txtLyDo.Text = khach.LyDoTuChoi;
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
                Close();
            }
        }

        // Chỉ khi chọn "Từ chối" mới cho nhập lý do
        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool tuChoi = (cboTrangThai.Text == TuyenSinhBLL.TuChoi);
            lblLyDo.Enabled = tuChoi;
            txtLyDo.Enabled = tuChoi;
        }

        // Rời ô SĐT hoặc Email: báo ngay nếu SĐT sai định dạng hoặc trùng với khách khác
        private void KiemTraTrung(object sender, EventArgs e)
        {
            if (bll == null || khach == null || khach.MaHV != null) return;
            string sdt = txtSDT.Text.Trim();
            if (sdt == "")
            {
                lblTrung.Text = "";
                return;
            }
            if (!bll.SDTHopLe(sdt))
            {
                lblTrung.Text = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.";
                return;
            }
            try
            {
                List<string> trung = bll.TimTrung(sdt, txtEmail.Text, maKHTN);
                if (trung.Count == 0) lblTrung.Text = "";
                else lblTrung.Text = "SĐT hoặc email đã có ở khách: " + string.Join("; ", trung);
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // B1. Đọc dữ liệu từ các control vào DTO
            khach.HoTen = txtHoTen.Text;
            khach.SDT = txtSDT.Text;
            khach.Email = txtEmail.Text;
            khach.TrangThai = cboTrangThai.Text;
            khach.LyDoTuChoi = txtLyDo.Text;
            khach.MaNVPhuTrach = null;
            if (cboNhanVien.SelectedValue != null) khach.MaNVPhuTrach = cboNhanVien.SelectedValue.ToString();
            khach.MaKhoa = new List<string>();
            foreach (MucChon k in clbKhoa.CheckedItems)
                khach.MaKhoa.Add(k.Ma);

            try
            {
                // B2. Trùng SĐT / email: chỉ cảnh báo, người dùng vẫn được chọn lưu tiếp
                List<string> trung = bll.TimTrung(khach.SDT, khach.Email, maKHTN);
                if (trung.Count > 0)
                {
                    bool vanLuu = GiaoDien.XacNhan("Số điện thoại hoặc email đã có ở khách:\n"
                        + string.Join("\n", trung) + "\n\nBạn có chắc muốn lưu?");
                    if (!vanLuu) return;
                }

                // B3. BLL kiểm tra luật rồi lưu; sai luật sẽ ném lỗi và nhảy xuống catch
                MaDaLuu = bll.LuuKhach(khach);
                if (maKHTN == "") GiaoDien.ThongBao("Thêm khách hàng thành công!");
                else GiaoDien.ThongBao("Cập nhật khách hàng thành công!");
                DialogResult = DialogResult.OK;   // đóng form, báo cho màn hình chính tải lại
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }
    }
}
