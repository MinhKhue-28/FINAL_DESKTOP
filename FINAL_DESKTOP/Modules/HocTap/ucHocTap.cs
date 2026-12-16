using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Modules.HocTap
{
    // Module Học tập: tab Điểm danh, Theo dõi chuyên cần (UC08) và Kết quả học tập (UC09)
    public partial class ucHocTap : UserControl
    {
        private readonly HocTapService dv;   // lớp nghiệp vụ, mọi truy vấn CSDL đi qua đây
        private bool dangTai;                // chặn sự kiện khi đang đổ dữ liệu vào control
        private BangDiem bangDiem;           // bảng điểm của lớp đang chọn ở tab Kết quả

        public ucHocTap()
        {
            InitializeComponent();
        }

        public ucHocTap(TaiKhoan tk) : this()
        {
            dv = new HocTapService(tk);
        }

        private void ucHocTap_Load(object sender, EventArgs e)
        {
            if (dv == null) return;   // đang mở trong Designer

            GiaoDien.Luoi(dgvDiemDanh);
            GiaoDien.Luoi(dgvChuyenCan);
            GiaoDien.Luoi(dgvDiem);
            GiaoDien.NutChinh(btnLuuDiemDanh);
            GiaoDien.NutPhu(btnTatCaCoMat);
            GiaoDien.NutChinh(btnLuuDiem);
            GiaoDien.NutPhu(btnChotBangDiem);
            GiaoDien.NutPhu(btnMoKhoa);
            GiaoDien.NutPhu(btnNhanXet);
            TaoCotDiemDanh();
            TaoCotChuyenCan();

            // Nhân viên tư vấn chỉ dùng tab Kết quả để đề xuất khóa học
            if (!dv.XemDuocDiemDanh)
            {
                tabHocTap.TabPages.Remove(tpDiemDanh);
                tabHocTap.TabPages.Remove(tpChuyenCan);
            }
            if (!dv.XemDuocKetQua)
            {
                tabHocTap.Visible = false;
                GiaoDien.BaoLoi("Tài khoản của bạn không có quyền dùng chức năng Học tập.");
                return;
            }

            try
            {
                List<LopChon> lop = dv.LayLop();
                DoLop(cboLopDD, lop);
                DoLop(cboLopCC, lop);
                DoLop(cboLopKQ, lop);
            }
            catch (Exception ex)
            {
                BaoLoiCSDL(ex);
            }
        }

        private void DoLop(ComboBox cbo, List<LopChon> lop)
        {
            dangTai = true;
            cbo.DataSource = new List<LopChon>(lop);
            cbo.SelectedIndex = -1;
            dangTai = false;
            if (lop.Count > 0) cbo.SelectedIndex = 0;
        }

        private void BaoLoiCSDL(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            GiaoDien.BaoLoi(ex is InvalidOperationException ? ex.Message
                : "Không thể làm việc với cơ sở dữ liệu. Vui lòng thử lại.\n" + ex.GetBaseException().Message);
        }

        private void tabHocTap_SelectedIndexChanged(object sender, EventArgs e)
        {
            // số liệu chuyên cần có thể đổi sau khi điểm danh, nên tải lại khi mở tab
            if (tabHocTap.SelectedTab == tpChuyenCan) TaiChuyenCan();
        }

        // ================= ĐIỂM DANH =================

        private void TaoCotDiemDanh()
        {
            dgvDiemDanh.AutoGenerateColumns = false;
            dgvDiemDanh.Columns.Clear();
            GiaoDien.CotChu(dgvDiemDanh, "MaGhiDanh", "Mã GD", 60).Visible = false;
            GiaoDien.CotChu(dgvDiemDanh, "MaHV", "Mã HV", 100);
            GiaoDien.CotChu(dgvDiemDanh, "HoTen", "Họ tên", 200);
            var cotTrangThai = new DataGridViewComboBoxColumn
            {
                Name = "TrangThai",
                DataPropertyName = "TrangThai",
                HeaderText = "Trạng thái",
                Width = 160,
                FlatStyle = FlatStyle.Flat
            };
            cotTrangThai.Items.AddRange(HocTapService.CacTrangThai);
            dgvDiemDanh.Columns.Add(cotTrangThai);
            GiaoDien.CotChu(dgvDiemDanh, "LyDoVang", "Lý do vắng / trễ", 220, false);
            GiaoDien.CotChu(dgvDiemDanh, "GhiChu", "Ghi chú", 190, false)
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void cboLopDD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTai || !(cboLopDD.SelectedItem is LopChon lop)) return;
            try
            {
                List<BuoiChon> buoi = dv.LayBuoi(lop.MaLop);
                dangTai = true;
                cboBuoi.DataSource = buoi;
                cboBuoi.SelectedIndex = -1;
                dangTai = false;
                dgvDiemDanh.DataSource = null;
                lblThongTinBuoi.Text = buoi.Count == 0 ? "Lớp chưa có lịch học." : "";
                lblTongDD.Text = "";
                // chọn sẵn buổi gần nhất đã tới ngày học
                int chon = buoi.FindLastIndex(b => !b.HienThi.Contains("Chưa diễn ra"));
                if (buoi.Count > 0) cboBuoi.SelectedIndex = chon >= 0 ? chon : 0;
            }
            catch (Exception ex) { BaoLoiCSDL(ex); }
        }

        private void cboBuoi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTai) return;
            TaiDiemDanh();
        }

        private void TaiDiemDanh()
        {
            if (!(cboBuoi.SelectedItem is BuoiChon buoi)) return;
            try
            {
                KetQuaTaiDiemDanh kq = dv.LayDiemDanh(buoi.MaBuoiHoc);
                dangTai = true;
                dgvDiemDanh.DataSource = new BindingSourceDiemDanh(kq.Dong);
                dangTai = false;

                bool choSua = kq.DuocLuu;
                foreach (DataGridViewColumn cot in dgvDiemDanh.Columns)
                    if (cot.Name == "TrangThai" || cot.Name == "LyDoVang" || cot.Name == "GhiChu")
                        cot.ReadOnly = !choSua;
                btnLuuDiemDanh.Enabled = choSua;
                btnTatCaCoMat.Enabled = choSua;

                string trangThai = kq.DaDiemDanh ? "Đã điểm danh" : "Chưa điểm danh";
                lblThongTinBuoi.Text = kq.ThongTinBuoi + " · " + trangThai
                    + (choSua ? "" : " · " + kq.GhiChuQuyen);
                lblThongTinBuoi.ForeColor = choSua ? GiaoDien.ChuDam : GiaoDien.Loi;
                CapNhatTongDiemDanh();
            }
            catch (Exception ex) { BaoLoiCSDL(ex); }
        }

        private List<DongDiemDanh> DongDiemDanhHienTai()
        {
            return (dgvDiemDanh.DataSource as BindingSourceDiemDanh)?.Dong ?? new List<DongDiemDanh>();
        }

        private void CapNhatTongDiemDanh()
        {
            List<DongDiemDanh> dong = DongDiemDanhHienTai();
            int vang = dong.Count(d => HocTapService.LaVang(d.TrangThai));
            int tre = dong.Count(d => d.TrangThai == HocTapService.DiTre);
            lblTongDD.Text = string.Format("Sĩ số: {0} · Có mặt: {1} (đi trễ {2}) · Vắng: {3}",
                dong.Count, dong.Count - vang, tre, vang);

            foreach (DataGridViewRow r in dgvDiemDanh.Rows)
            {
                string tt = r.Cells["TrangThai"].Value as string;
                r.DefaultCellStyle.BackColor = HocTapService.LaVang(tt) ? GiaoDien.NenCanhBao : Color.White;
            }
        }

        // ComboBox trong lưới chỉ ghi giá trị khi rời ô, nên ép ghi ngay để cập nhật số liệu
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

        private void btnTatCaCoMat_Click(object sender, EventArgs e)
        {
            dgvDiemDanh.EndEdit();
            foreach (DongDiemDanh d in DongDiemDanhHienTai())
            {
                d.TrangThai = HocTapService.CoMat;
                d.LyDoVang = null;
            }
            dgvDiemDanh.Refresh();
            CapNhatTongDiemDanh();
        }

        private void btnLuuDiemDanh_Click(object sender, EventArgs e)
        {
            if (!(cboBuoi.SelectedItem is BuoiChon buoi)) return;
            dgvDiemDanh.EndEdit();
            try
            {
                dv.LuuDiemDanh(buoi.MaBuoiHoc, DongDiemDanhHienTai());
                GiaoDien.ThongBao("Đã lưu điểm danh. Buổi học được ghi nhận Đã diễn ra.");
                // tải lại danh sách buổi để thấy trạng thái mới, giữ nguyên buổi đang chọn
                int viTri = cboBuoi.SelectedIndex;
                cboLopDD_SelectedIndexChanged(null, EventArgs.Empty);
                cboBuoi.SelectedIndex = viTri;
            }
            catch (Exception ex) { BaoLoiCSDL(ex); }
        }

        // ================= THEO DÕI CHUYÊN CẦN =================

        private void TaoCotChuyenCan()
        {
            dgvChuyenCan.AutoGenerateColumns = false;
            dgvChuyenCan.Columns.Clear();
            GiaoDien.CotChu(dgvChuyenCan, "MaHV", "Mã HV", 95);
            GiaoDien.CotChu(dgvChuyenCan, "HoTen", "Họ tên", 180);
            GiaoDien.CotChu(dgvChuyenCan, "SoBuoi", "Đã điểm danh", 105);
            GiaoDien.CotChu(dgvChuyenCan, "CoMat", "Có mặt", 75);
            GiaoDien.CotChu(dgvChuyenCan, "Vang", "Vắng", 65);
            GiaoDien.CotChu(dgvChuyenCan, "TyLe", "Tỷ lệ", 75);
            GiaoDien.CotChu(dgvChuyenCan, "VangLienTiep", "Vắng liên tiếp", 110);
            GiaoDien.CotChu(dgvChuyenCan, "CanhBao", "Cảnh báo", 200).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void cboLopCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangTai) TaiChuyenCan();
        }

        private void TaiChuyenCan()
        {
            if (!(cboLopCC.SelectedItem is LopChon lop)) return;
            try
            {
                List<DongChuyenCan> ds = dv.TongHopChuyenCan(lop.MaLop);
                dgvChuyenCan.DataSource = ds;
                foreach (DataGridViewRow r in dgvChuyenCan.Rows)
                {
                    bool coCanhBao = !string.IsNullOrEmpty(r.Cells["CanhBao"].Value as string);
                    r.DefaultCellStyle.BackColor = coCanhBao ? GiaoDien.NenCanhBao : Color.White;
                    r.DefaultCellStyle.ForeColor = coCanhBao ? GiaoDien.Loi : GiaoDien.ChuDam;
                }
                if (ds.All(d => d.SoBuoi == 0))
                    lblTongCC.Text = "Lớp chưa có dữ liệu điểm danh để tổng hợp.";
                else
                    lblTongCC.Text = string.Format("{0} học viên · {1} học viên cần cảnh báo",
                        ds.Count, ds.Count(d => d.CanhBao != ""));
            }
            catch (Exception ex) { BaoLoiCSDL(ex); }
        }

        // ================= KẾT QUẢ HỌC TẬP =================

        private void cboLopKQ_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangTai) TaiBangDiem();
        }

        private void TaiBangDiem()
        {
            if (!(cboLopKQ.SelectedItem is LopChon lop)) return;
            try
            {
                bangDiem = dv.LayBangDiem(lop.MaLop);
            }
            catch (Exception ex) { BaoLoiCSDL(ex); return; }

            dangTai = true;
            dgvDiem.Rows.Clear();
            dgvDiem.Columns.Clear();
            GiaoDien.CotChu(dgvDiem, "MaGhiDanh", "Mã GD", 60).Visible = false;
            GiaoDien.CotChu(dgvDiem, "MaHV", "Mã HV", 100);
            GiaoDien.CotChu(dgvDiem, "HoTen", "Họ tên", 200);
            foreach (CotDiem cot in bangDiem.Cot)
            {
                DataGridViewTextBoxColumn c = GiaoDien.CotChu(dgvDiem, cot.MaBaiKiemTra,
                    cot.Ten + " · thang " + cot.ThangDiem.ToString("0.#"), 160, !bangDiem.DuocNhapDiem);
                c.Tag = cot;
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (bangDiem.DuocNhapDiem) c.DefaultCellStyle.BackColor = GiaoDien.Nen;
            }
            GiaoDien.CotChu(dgvDiem, "TongKet", "Tổng kết", 90).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            GiaoDien.CotChu(dgvDiem, "XepLoai", "Xếp loại", 100).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvDiem.ColumnHeadersHeight = 68;   // tiêu đề cột điểm dài, cần 3 dòng

            foreach (DongDiem d in bangDiem.Dong)
            {
                int i = dgvDiem.Rows.Add();
                DataGridViewRow r = dgvDiem.Rows[i];
                r.Tag = d;
                r.Cells["MaGhiDanh"].Value = d.MaGhiDanh;
                r.Cells["MaHV"].Value = d.MaHV;
                r.Cells["HoTen"].Value = d.HoTen;
                foreach (CotDiem cot in bangDiem.Cot)
                    r.Cells[cot.MaBaiKiemTra].Value = d.Diem[cot.MaBaiKiemTra]?.ToString("0.#");
                HienTongKet(r);
            }
            dangTai = false;

            lblTrangThaiBD.Text = "Bảng điểm: " + bangDiem.TrangThai;
            lblTrangThaiBD.ForeColor = bangDiem.DaChot ? GiaoDien.Loi : GiaoDien.XanhDam;
            btnLuuDiem.Enabled = bangDiem.DuocNhapDiem;
            btnChotBangDiem.Enabled = bangDiem.DuocNhapDiem;
            btnMoKhoa.Visible = dv.LaQuanLy;
            btnMoKhoa.Enabled = bangDiem.DuocMoKhoa;
            btnLuuDiem.Visible = btnChotBangDiem.Visible = !dv.LaQuanLy || bangDiem.DuocNhapDiem;

            if (bangDiem.DaChot)
                lblHuongDanKQ.Text = dv.LaQuanLy ? "Bảng điểm đã chốt. Bấm Mở khóa để giáo viên sửa tiếp."
                                                 : "Bảng điểm đã chốt, không sửa được. Liên hệ Quản lý để mở khóa.";
            else if (bangDiem.DuocNhapDiem)
                lblHuongDanKQ.Text = "Nhập điểm vào ô nền xanh. Tổng kết tự tính theo trọng số khi đủ điểm.";
            else
                lblHuongDanKQ.Text = "Chỉ giáo viên phụ trách lớp được nhập điểm.";
        }

        private static bool DocDiem(object giaTri, out decimal? diem)
        {
            diem = null;
            string s = (giaTri as string ?? giaTri?.ToString() ?? "").Trim().Replace(',', '.');
            if (s == "") return true;
            if (!decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal d)) return false;
            diem = d;
            return true;
        }

        private void HienTongKet(DataGridViewRow r)
        {
            var diem = new Dictionary<string, decimal?>();
            foreach (CotDiem cot in bangDiem.Cot)
            {
                DocDiem(r.Cells[cot.MaBaiKiemTra].Value, out decimal? d);
                diem[cot.MaBaiKiemTra] = d;
            }
            decimal? tong = HocTapService.TinhTongKet(bangDiem.Cot, diem);
            r.Cells["TongKet"].Value = tong?.ToString("0.#") ?? "";
            r.Cells["XepLoai"].Value = tong == null ? "Chưa đủ điểm" : (tong >= bangDiem.NguongDat ? "Đạt" : "Chưa đạt");
        }

        // Kiểm tra điểm ngay khi rời ô: sai định dạng hoặc ngoài thang điểm thì giữ lại ô
        private void dgvDiem_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dangTai || !(dgvDiem.Columns[e.ColumnIndex].Tag is CotDiem cot)) return;
            DataGridViewRow r = dgvDiem.Rows[e.RowIndex];
            string loi = null;
            if (!DocDiem(e.FormattedValue, out decimal? diem)) loi = "Điểm phải là số";
            else if (diem != null) loi = HocTapService.KiemTraDiem(cot, diem.Value);
            r.ErrorText = loi ?? "";
            if (loi != null)
            {
                e.Cancel = true;
                GiaoDien.BaoLoi(r.Cells["HoTen"].Value + " - " + cot.Ten + ": " + loi);
            }
        }

        private void dgvDiem_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (!dangTai && e.RowIndex >= 0) HienTongKet(dgvDiem.Rows[e.RowIndex]);
        }

        private void btnLuuDiem_Click(object sender, EventArgs e)
        {
            if (!(cboLopKQ.SelectedItem is LopChon lop) || bangDiem == null) return;
            if (!dgvDiem.EndEdit()) return;
            try
            {
                dv.LuuDiem(lop.MaLop, DocBangDiemTuLuoi());
                GiaoDien.ThongBao("Đã lưu điểm.");
                TaiBangDiem();
            }
            catch (Exception ex) { BaoLoiCSDL(ex); }
        }

        // Đọc điểm người dùng vừa nhập trên lưới vào danh sách DongDiem
        private List<DongDiem> DocBangDiemTuLuoi()
        {
            var dong = new List<DongDiem>();
            foreach (DataGridViewRow r in dgvDiem.Rows)
            {
                var d = (DongDiem)r.Tag;
                foreach (CotDiem cot in bangDiem.Cot)
                {
                    DocDiem(r.Cells[cot.MaBaiKiemTra].Value, out decimal? diem);
                    d.Diem[cot.MaBaiKiemTra] = diem;
                }
                dong.Add(d);
            }
            return dong;
        }

        private void btnChotBangDiem_Click(object sender, EventArgs e)
        {
            if (!(cboLopKQ.SelectedItem is LopChon lop)) return;
            if (!dgvDiem.EndEdit()) return;
            if (!GiaoDien.XacNhan("Chốt bảng điểm lớp " + lop.MaLop + "?\nSau khi chốt, chỉ Quản lý mới mở khóa được.")) return;
            try
            {
                dv.LuuDiem(lop.MaLop, DocBangDiemTuLuoi());   // lưu các ô vừa sửa trước khi chốt
                dv.ChotBangDiem(lop.MaLop);
                GiaoDien.ThongBao("Đã chốt bảng điểm.");
            }
            catch (Exception ex) { BaoLoiCSDL(ex); }
            TaiBangDiem();
        }

        private void btnMoKhoa_Click(object sender, EventArgs e)
        {
            if (!(cboLopKQ.SelectedItem is LopChon lop)) return;
            if (!GiaoDien.XacNhan("Mở khóa bảng điểm lớp " + lop.MaLop + " để giáo viên sửa điểm?")) return;
            try
            {
                dv.MoKhoaBangDiem(lop.MaLop);
                GiaoDien.ThongBao("Đã mở khóa. Bảng điểm chuyển về Chưa chốt.");
            }
            catch (Exception ex) { BaoLoiCSDL(ex); }
            TaiBangDiem();
        }

        private void btnNhanXet_Click(object sender, EventArgs e)
        {
            if (dgvDiem.CurrentRow?.Tag is DongDiem d)
            {
                try
                {
                    ThongTinNhanXet tt = dv.LayNhanXet(d.MaGhiDanh);
                    using (var f = new FrmNhanXet(dv, tt))
                        f.ShowDialog(this);
                }
                catch (Exception ex) { BaoLoiCSDL(ex); }
            }
            else
                GiaoDien.BaoLoi("Chọn một học viên trong bảng điểm.");
        }
    }

    // Nguồn dữ liệu cho lưới điểm danh: giữ danh sách để đọc lại khi lưu
    internal class BindingSourceDiemDanh : BindingSource
    {
        public List<DongDiemDanh> Dong { get; }
        public BindingSourceDiemDanh(List<DongDiemDanh> dong) : base(dong, null) { Dong = dong; }
    }
}
