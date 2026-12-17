using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;
using FINAL_DESKTOP.Modules.HocTap.BLL;
using FINAL_DESKTOP.Modules.HocTap.DTO;

namespace FINAL_DESKTOP.Modules.HocTap.GUI
{
    // Module Học tập gồm 3 tab:
    //   1. Điểm danh            (UC08 - 8.2, 8.3)
    //   2. Theo dõi chuyên cần  (UC08 - 8.1)
    //   3. Kết quả học tập      (UC09 - 9.1 đến 9.5)
    // GUI chỉ lấy dữ liệu từ control, gọi BLL và hiện kết quả. Không truy vấn CSDL trực tiếp.
    public partial class ucHocTap : UserControl
    {
        HocTapBLL bll;
        bool dangTai = false;              // = true khi đang đổ dữ liệu vào control, để chặn sự kiện chạy thừa
        List<DongDiemDanh> dsDiemDanh;     // dữ liệu đang hiện trên lưới điểm danh
        BangDiemDTO bangDiem;              // bảng điểm của lớp đang chọn ở tab Kết quả

        // Constructor rỗng để mở được trong Designer
        public ucHocTap()
        {
            InitializeComponent();
        }

        // FrmMain gọi constructor này và truyền tài khoản đang đăng nhập
        public ucHocTap(TaiKhoan taiKhoan) : this()
        {
            bll = new HocTapBLL(taiKhoan);
        }

        private void ucHocTap_Load(object sender, EventArgs e)
        {
            if (bll == null) return;   // đang mở trong Designer

            // B1. Phân quyền: Nhân viên tư vấn chỉ thấy tab Kết quả; vai trò khác (KT) không dùng được
            if (!bll.XemDuocKetQua())
            {
                tabHocTap.Visible = false;
                GiaoDien.BaoLoi("Bạn không có quyền sử dụng chức năng này.");
                return;
            }
            if (!bll.XemDuocDiemDanh())
            {
                tabHocTap.TabPages.Remove(tpDiemDanh);
                tabHocTap.TabPages.Remove(tpChuyenCan);
            }

            // B2. Định dạng tiêu đề, nút, lưới và tạo cột
            GiaoDien.TieuDe(lblTieuDe);
            lblTongDD.ForeColor = GiaoDien.ChuPhu;
            lblTongCC.ForeColor = GiaoDien.ChuPhu;
            lblHuongDanKQ.ForeColor = GiaoDien.ChuPhu;
            GiaoDien.Luoi(dgvDiemDanh);
            GiaoDien.Luoi(dgvChuyenCan);
            GiaoDien.Luoi(dgvDiem);
            dgvDiem.AlternatingRowsDefaultCellStyle.BackColor = Color.Empty;   // tắt màu xen kẽ để ô nhập điểm giữ màu xanh
            GiaoDien.NutChinh(btnLuuDiemDanh);
            GiaoDien.NutPhu(btnTatCaCoMat);
            GiaoDien.NutChinh(btnLuuDiem);
            GiaoDien.NutPhu(btnChotBangDiem);
            GiaoDien.NutPhu(btnMoKhoa);
            GiaoDien.NutPhu(btnNhanXet);
            TaoCotDiemDanh();
            TaoCotChuyenCan();

            // B3. Đổ danh sách lớp vào 3 ComboBox (giáo viên chỉ thấy lớp của mình)
            try
            {
                List<MucChon> dsLop = bll.LayLop();
                DoLopVaoComboBox(cboLopDD, dsLop);
                DoLopVaoComboBox(cboLopCC, dsLop);
                DoLopVaoComboBox(cboLopKQ, dsLop);
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        private void DoLopVaoComboBox(ComboBox cbo, List<MucChon> dsLop)
        {
            dangTai = true;
            cbo.DataSource = new List<MucChon>(dsLop);   // mỗi ComboBox một bản sao để chọn độc lập
            cbo.SelectedIndex = -1;
            dangTai = false;
            if (dsLop.Count > 0) cbo.SelectedIndex = 0;  // chọn lớp đầu tiên -> chạy sự kiện tải dữ liệu
        }

        // Mở tab Chuyên cần thì tải lại, vì số liệu có thể vừa đổi sau khi điểm danh
        private void tabHocTap_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabHocTap.SelectedTab == tpChuyenCan) TaiChuyenCan();
        }

        // =====================================================================
        // TAB 1: ĐIỂM DANH (UC08 - 8.3 Điểm danh buổi học, 8.2 Sửa điểm danh)
        // =====================================================================

        private void TaoCotDiemDanh()
        {
            GiaoDien.ThemCot(dgvDiemDanh, "MaHV", "Mã HV", 100);
            GiaoDien.ThemCot(dgvDiemDanh, "HoTen", "Họ tên", 200);

            // Cột Trạng thái là ComboBox để chọn 1 trong 4 trạng thái
            DataGridViewComboBoxColumn cotTrangThai = new DataGridViewComboBoxColumn();
            cotTrangThai.Name = "TrangThai";
            cotTrangThai.DataPropertyName = "TrangThai";
            cotTrangThai.HeaderText = "Trạng thái";
            cotTrangThai.Width = 160;
            cotTrangThai.FlatStyle = FlatStyle.Flat;
            cotTrangThai.Items.Add(HocTapBLL.CoMat);
            cotTrangThai.Items.Add(HocTapBLL.DiTre);
            cotTrangThai.Items.Add(HocTapBLL.VangCoPhep);
            cotTrangThai.Items.Add(HocTapBLL.VangKhongPhep);
            dgvDiemDanh.Columns.Add(cotTrangThai);

            GiaoDien.ThemCot(dgvDiemDanh, "LyDoVang", "Lý do vắng / trễ", 220);
            GiaoDien.ThemCot(dgvDiemDanh, "GhiChu", "Ghi chú", 190).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        // Chọn lớp -> đổ danh sách buổi học của lớp
        private void cboLopDD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTai || cboLopDD.SelectedItem == null) return;
            MucChon lop = (MucChon)cboLopDD.SelectedItem;
            try
            {
                List<BuoiChon> dsBuoi = bll.LayBuoi(lop.Ma);
                dangTai = true;
                cboBuoi.DataSource = dsBuoi;
                cboBuoi.SelectedIndex = -1;
                dangTai = false;

                dgvDiemDanh.DataSource = null;
                lblTongDD.Text = "";
                if (dsBuoi.Count == 0)
                {
                    lblThongTinBuoi.Text = "Lớp chưa có lịch học.";
                    return;
                }

                // Chọn sẵn buổi gần nhất đã tới ngày học (buổi cuối cùng không phải "Chưa diễn ra")
                int viTri = 0;
                for (int i = 0; i < dsBuoi.Count; i++)
                {
                    if (dsBuoi[i].TrangThai != "Chưa diễn ra") viTri = i;
                }
                cboBuoi.SelectedIndex = viTri;
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        private void cboBuoi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangTai) TaiDiemDanh();
        }

        // Tải danh sách điểm danh của buổi đang chọn và bật / tắt quyền sửa
        private void TaiDiemDanh()
        {
            if (cboBuoi.SelectedItem == null) return;
            BuoiChon buoiChon = (BuoiChon)cboBuoi.SelectedItem;
            try
            {
                ThongTinBuoi buoi = bll.LayThongTinBuoi(buoiChon.MaBuoiHoc);
                dsDiemDanh = bll.LayDiemDanh(buoi);
                dangTai = true;
                dgvDiemDanh.DataSource = dsDiemDanh;
                dangTai = false;

                // BLL trả về lý do không được sửa; "" = được sửa
                string lyDo = bll.LyDoKhongDuocDiemDanh(buoi, dsDiemDanh.Count);
                bool duocSua = (lyDo == "");
                dgvDiemDanh.Columns["TrangThai"].ReadOnly = !duocSua;
                dgvDiemDanh.Columns["LyDoVang"].ReadOnly = !duocSua;
                dgvDiemDanh.Columns["GhiChu"].ReadOnly = !duocSua;
                btnLuuDiemDanh.Enabled = duocSua;
                btnTatCaCoMat.Enabled = duocSua;

                string trangThai = "Chưa điểm danh";
                if (bll.DaDiemDanh(buoi.MaBuoiHoc)) trangThai = "Đã điểm danh";
                lblThongTinBuoi.Text = buoi.MoTa + "   |   " + trangThai;
                if (duocSua)
                {
                    lblThongTinBuoi.ForeColor = GiaoDien.ChuDam;
                }
                else
                {
                    lblThongTinBuoi.Text += "   |   " + lyDo;
                    lblThongTinBuoi.ForeColor = GiaoDien.Loi;
                }
                CapNhatTongDiemDanh();
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // Đếm sĩ số / có mặt / vắng ở dưới lưới và tô nền hồng các dòng vắng
        private void CapNhatTongDiemDanh()
        {
            if (dsDiemDanh == null) return;
            int vang = 0;
            int diTre = 0;
            foreach (DongDiemDanh d in dsDiemDanh)
            {
                if (bll.LaVang(d.TrangThai)) vang++;
                if (d.TrangThai == HocTapBLL.DiTre) diTre++;
            }
            lblTongDD.Text = "Sĩ số: " + dsDiemDanh.Count + "   |   Có mặt: " + (dsDiemDanh.Count - vang)
                + " (đi trễ: " + diTre + ")   |   Vắng: " + vang;

            foreach (DataGridViewRow dong in dgvDiemDanh.Rows)
            {
                string trangThai = Convert.ToString(dong.Cells["TrangThai"].Value);
                if (bll.LaVang(trangThai)) dong.DefaultCellStyle.BackColor = GiaoDien.NenCanhBao;
                else dong.DefaultCellStyle.BackColor = Color.Empty;   // Empty = để lưới tự tô màu xen kẽ
            }
        }

        // ComboBox trong lưới chỉ ghi giá trị khi rời ô. Ép ghi ngay khi vừa chọn để số liệu cập nhật liền.
        private void dgvDiemDanh_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvDiemDanh.IsCurrentCellDirty && dgvDiemDanh.CurrentCell is DataGridViewComboBoxCell)
                dgvDiemDanh.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvDiemDanh_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dangTai || e.RowIndex < 0) return;
            if (dgvDiemDanh.Columns[e.ColumnIndex].Name == "TrangThai") CapNhatTongDiemDanh();
        }

        // Đặt nhanh cả lớp "Có mặt", sau đó chỉ cần sửa vài bạn vắng
        private void btnTatCaCoMat_Click(object sender, EventArgs e)
        {
            if (dsDiemDanh == null) return;
            dgvDiemDanh.EndEdit();
            foreach (DongDiemDanh d in dsDiemDanh)
            {
                d.TrangThai = HocTapBLL.CoMat;
                d.LyDoVang = null;
            }
            dgvDiemDanh.Refresh();   // vẽ lại lưới vì đã sửa thẳng vào danh sách
            CapNhatTongDiemDanh();
        }

        private void btnLuuDiemDanh_Click(object sender, EventArgs e)
        {
            if (cboBuoi.SelectedItem == null || dsDiemDanh == null) return;
            BuoiChon buoi = (BuoiChon)cboBuoi.SelectedItem;
            dgvDiemDanh.EndEdit();   // ghi nốt ô đang sửa dở vào danh sách
            try
            {
                // Lưới gắn trực tiếp với dsDiemDanh nên dsDiemDanh đã chứa dữ liệu người dùng vừa sửa
                bll.LuuDiemDanh(buoi.MaBuoiHoc, dsDiemDanh);
                GiaoDien.ThongBao("Lưu điểm danh thành công!");

                // Tải lại danh sách buổi để thấy trạng thái mới, giữ nguyên buổi đang chọn
                int viTri = cboBuoi.SelectedIndex;
                cboLopDD_SelectedIndexChanged(null, null);
                cboBuoi.SelectedIndex = viTri;
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // =====================================================================
        // TAB 2: THEO DÕI CHUYÊN CẦN (UC08 - 8.1 Cảnh báo chuyên cần)
        // =====================================================================

        private void TaoCotChuyenCan()
        {
            GiaoDien.ThemCot(dgvChuyenCan, "MaHV", "Mã HV", 95);
            GiaoDien.ThemCot(dgvChuyenCan, "HoTen", "Họ tên", 170);
            GiaoDien.ThemCot(dgvChuyenCan, "SoBuoi", "Đã điểm danh", 125);
            GiaoDien.ThemCot(dgvChuyenCan, "CoMat", "Có mặt", 85);
            GiaoDien.ThemCot(dgvChuyenCan, "Vang", "Vắng", 70);
            GiaoDien.ThemCot(dgvChuyenCan, "TyLe", "Tỷ lệ", 75);
            GiaoDien.ThemCot(dgvChuyenCan, "VangLienTiep", "Vắng liên tiếp", 135);
            GiaoDien.ThemCot(dgvChuyenCan, "CanhBao", "Cảnh báo", 200).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void cboLopCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangTai) TaiChuyenCan();
        }

        private void TaiChuyenCan()
        {
            if (cboLopCC.SelectedItem == null) return;
            MucChon lop = (MucChon)cboLopCC.SelectedItem;
            try
            {
                List<DongChuyenCan> ds = bll.TongHopChuyenCan(lop.Ma);
                dgvChuyenCan.DataSource = ds;

                // Tô đỏ học viên cần cảnh báo và đếm số lượng
                int soCanhBao = 0;
                int soCoDuLieu = 0;
                foreach (DataGridViewRow dong in dgvChuyenCan.Rows)
                {
                    DongChuyenCan d = (DongChuyenCan)dong.DataBoundItem;
                    if (d.SoBuoi > 0) soCoDuLieu++;
                    if (d.CanhBao != "")
                    {
                        soCanhBao++;
                        dong.DefaultCellStyle.BackColor = GiaoDien.NenCanhBao;
                        dong.DefaultCellStyle.ForeColor = GiaoDien.Loi;
                    }
                }

                if (soCoDuLieu == 0)
                    lblTongCC.Text = "Lớp chưa có dữ liệu điểm danh.";
                else
                    lblTongCC.Text = "Hiển thị " + ds.Count + " học viên, " + soCanhBao + " học viên cần cảnh báo";
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // =====================================================================
        // TAB 3: KẾT QUẢ HỌC TẬP (UC09)
        // Lưới điểm không gắn DataSource: mỗi bài kiểm tra là một cột tạo bằng vòng lặp,
        // dòng thứ i trên lưới ứng với bangDiem.Dong[i].
        // =====================================================================

        private void cboLopKQ_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangTai) TaiBangDiem();
        }

        private void TaiBangDiem()
        {
            if (cboLopKQ.SelectedItem == null) return;
            MucChon lop = (MucChon)cboLopKQ.SelectedItem;
            try
            {
                bangDiem = bll.LayBangDiem(lop.Ma);
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
                return;
            }
            bool duocNhap = bll.DuocNhapDiem(bangDiem);

            dangTai = true;
            dgvDiem.Rows.Clear();
            dgvDiem.Columns.Clear();

            // B1. Tạo cột: Mã HV, Họ tên, mỗi bài kiểm tra một cột (tên cột Diem0, Diem1...), Tổng kết, Xếp loại
            GiaoDien.ThemCot(dgvDiem, "MaHV", "Mã HV", 100);
            GiaoDien.ThemCot(dgvDiem, "HoTen", "Họ tên", 200);
            for (int i = 0; i < bangDiem.Cot.Count; i++)
            {
                CotDiem cotDiem = bangDiem.Cot[i];
                DataGridViewTextBoxColumn cot = GiaoDien.ThemCot(dgvDiem, "Diem" + i,
                    cotDiem.Ten + "\nThang điểm " + cotDiem.ThangDiem.ToString("0.#"), 190);
                cot.ReadOnly = !duocNhap;
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (duocNhap) cot.DefaultCellStyle.BackColor = GiaoDien.Nen;   // ô nền xanh = ô được nhập
            }
            GiaoDien.ThemCot(dgvDiem, "TongKet", "Tổng kết", 90).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            GiaoDien.ThemCot(dgvDiem, "XepLoai", "Xếp loại", 100).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvDiem.ColumnHeadersHeight = 58;   // tiêu đề cột điểm dài, cần 2 dòng chữ

            // B2. Thêm từng học viên vào lưới
            foreach (DongDiem d in bangDiem.Dong)
            {
                int i = dgvDiem.Rows.Add();
                DataGridViewRow dong = dgvDiem.Rows[i];
                dong.Cells["MaHV"].Value = d.MaHV;
                dong.Cells["HoTen"].Value = d.HoTen;
                for (int j = 0; j < bangDiem.Cot.Count; j++)
                {
                    if (d.Diem[j] != null) dong.Cells["Diem" + j].Value = d.Diem[j].Value.ToString("0.#");
                }
                HienTongKet(i);
            }
            dangTai = false;

            // B3. Trạng thái bảng điểm và các nút theo quyền
            lblTrangThaiBD.Text = "Bảng điểm: " + bangDiem.Lop.TrangThaiBangDiem;
            if (bll.DaChot(bangDiem)) lblTrangThaiBD.ForeColor = GiaoDien.Loi;
            else lblTrangThaiBD.ForeColor = GiaoDien.XanhDam;

            btnLuuDiem.Enabled = duocNhap;
            btnChotBangDiem.Enabled = duocNhap;
            btnLuuDiem.Visible = !bll.LaQuanLy();          // Quản lý không nhập điểm, chỉ mở khóa
            btnChotBangDiem.Visible = !bll.LaQuanLy();
            btnMoKhoa.Visible = bll.LaQuanLy();
            btnMoKhoa.Enabled = bll.DuocMoKhoa(bangDiem);

            if (bll.DaChot(bangDiem) && bll.LaQuanLy())
                lblHuongDanKQ.Text = "Bảng điểm đã chốt.";
            else if (bll.DaChot(bangDiem))
                lblHuongDanKQ.Text = "Bảng điểm đã chốt. Liên hệ Quản lý nếu cần sửa điểm.";
            else if (duocNhap)
                lblHuongDanKQ.Text = "Nhập điểm vào các ô màu xanh.";
            else
                lblHuongDanKQ.Text = "Chỉ giáo viên phụ trách lớp được nhập điểm.";
        }

        // Đọc chữ trong ô thành điểm. Ô trống -> null. Chấp nhận cả dấu phẩy (7,5) lẫn dấu chấm (7.5).
        private decimal? DocDiem(object giaTri)
        {
            string chu = Convert.ToString(giaTri).Trim().Replace(',', '.');
            if (chu == "") return null;
            decimal diem;
            if (!decimal.TryParse(chu, NumberStyles.Number, CultureInfo.InvariantCulture, out diem))
                throw new ArgumentException("Điểm phải là số");
            return diem;
        }

        // Đọc các điểm trên dòng thứ i của lưới
        private decimal?[] DocDiemCuaDong(int i)
        {
            decimal?[] diem = new decimal?[bangDiem.Cot.Count];
            for (int j = 0; j < bangDiem.Cot.Count; j++)
                diem[j] = DocDiem(dgvDiem.Rows[i].Cells["Diem" + j].Value);
            return diem;
        }

        // Tính lại tổng kết + xếp loại của dòng thứ i (gọi BLL tính, GUI chỉ hiện)
        private void HienTongKet(int i)
        {
            decimal? tongKet = bll.TinhTongKet(bangDiem.Cot, DocDiemCuaDong(i));
            if (tongKet == null) dgvDiem.Rows[i].Cells["TongKet"].Value = "";
            else dgvDiem.Rows[i].Cells["TongKet"].Value = tongKet.Value.ToString("0.#");
            dgvDiem.Rows[i].Cells["XepLoai"].Value = bll.XepLoai(tongKet, bangDiem.Lop.NguongDat);
        }

        // Kiểm tra điểm ngay khi rời ô: sai thì báo lỗi và giữ con trỏ ở lại ô đó
        private void dgvDiem_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            string tenCot = dgvDiem.Columns[e.ColumnIndex].Name;
            if (dangTai || !tenCot.StartsWith("Diem")) return;   // chỉ kiểm tra các cột điểm

            CotDiem cot = bangDiem.Cot[int.Parse(tenCot.Substring(4))];   // "Diem2" -> bài kiểm tra thứ 2
            string loi = "";
            try
            {
                decimal? diem = DocDiem(e.FormattedValue);
                if (diem != null) loi = bll.KiemTraDiem(cot, diem.Value);
            }
            catch (ArgumentException ex)
            {
                loi = ex.Message;
            }

            if (loi != "")
            {
                e.Cancel = true;
                GiaoDien.BaoLoi(dgvDiem.Rows[e.RowIndex].Cells["HoTen"].Value + " - " + cot.Ten + ": " + loi);
            }
        }

        // Sửa xong một ô -> tính lại tổng kết dòng đó
        private void dgvDiem_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (!dangTai && e.RowIndex >= 0) HienTongKet(e.RowIndex);
        }

        // Chép điểm đang hiện trên lưới vào bangDiem.Dong để gửi xuống BLL
        private void DocBangDiemTuLuoi()
        {
            for (int i = 0; i < bangDiem.Dong.Count; i++)
                bangDiem.Dong[i].Diem = DocDiemCuaDong(i);
        }

        // 9.3 Lưu điểm
        private void btnLuuDiem_Click(object sender, EventArgs e)
        {
            if (bangDiem == null || !dgvDiem.EndEdit()) return;   // EndEdit = false khi ô đang sửa bị sai
            try
            {
                DocBangDiemTuLuoi();
                bll.LuuDiem(bangDiem);
                GiaoDien.ThongBao("Lưu điểm thành công!");
                TaiBangDiem();
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }

        // 9.4 Chốt bảng điểm: lưu các ô vừa sửa rồi mới chốt
        private void btnChotBangDiem_Click(object sender, EventArgs e)
        {
            if (bangDiem == null || !dgvDiem.EndEdit()) return;
            string maLop = bangDiem.Lop.MaLop;
            if (!GiaoDien.XacNhan("Bạn có chắc muốn chốt bảng điểm lớp " + maLop + "? Sau khi chốt sẽ không sửa được điểm.")) return;
            try
            {
                DocBangDiemTuLuoi();
                bll.LuuDiem(bangDiem);
                bll.ChotBangDiem(maLop);
                GiaoDien.ThongBao("Chốt bảng điểm thành công!");
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
            TaiBangDiem();
        }

        // 9.1 Mở khóa bảng điểm (Quản lý)
        private void btnMoKhoa_Click(object sender, EventArgs e)
        {
            if (bangDiem == null) return;
            string maLop = bangDiem.Lop.MaLop;
            if (!GiaoDien.XacNhan("Bạn có chắc muốn mở khóa bảng điểm lớp " + maLop + "?")) return;
            try
            {
                bll.MoKhoaBangDiem(maLop);
                GiaoDien.ThongBao("Mở khóa bảng điểm thành công!");
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
            TaiBangDiem();
        }

        // 9.5 Nhận xét + 9.2 Đề xuất khóa học cho học viên đang chọn
        private void btnNhanXet_Click(object sender, EventArgs e)
        {
            if (bangDiem == null || dgvDiem.CurrentRow == null)
            {
                GiaoDien.BaoLoi("Vui lòng chọn một học viên trong danh sách.");
                return;
            }
            DongDiem hocVien = bangDiem.Dong[dgvDiem.CurrentRow.Index];
            try
            {
                NhanXetDTO nx = bll.LayNhanXet(hocVien.MaGhiDanh);
                FrmNhanXet f = new FrmNhanXet(bll, nx);
                f.ShowDialog(this);
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }
    }
}
