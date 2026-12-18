using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;

namespace FINAL_DESKTOP.Modules.HocTap
{
    // Đặt using trong namespace để GhiDanh, HocVien... luôn là bảng trong EF,
    // không bị nhầm với thư mục Modules.GhiDanh, Modules.HocVien của các bạn khác.
    using FINAL_DESKTOP.Data.EntityFramework;

    // Module Học tập (LINQ to Entities) gồm 3 tab:
    //   1. Điểm danh            (UC08 - 8.2, 8.3)
    //   2. Theo dõi chuyên cần  (UC08 - 8.1)
    //   3. Kết quả học tập      (UC09 - 9.1 đến 9.5)
    // Mỗi chức năng tự mở QLTTEntities, truy vấn bằng from ... where ... select rồi hiện lên form.
    public partial class ucHocTap : UserControl
    {
        string maTaiKhoan;
        string vaiTro;   // AD, QL, TV, KT, GV
        string maGV;     // chỉ có khi tài khoản là giáo viên

        List<BuoiHoc> dsBuoi;      // các buổi của lớp đang chọn ở tab Điểm danh
        string maLopKQ;            // lớp đang chọn ở tab Kết quả
        List<BaiKiemTra> dsBai;    // các bài kiểm tra của lớp đó = các cột điểm
        string maGhiDanhNX;        // học viên đang được nhận xét

        // Constructor rỗng để mở được trong Designer
        public ucHocTap()
        {
            InitializeComponent();
        }

        // FrmMain gọi constructor này và truyền tài khoản đang đăng nhập
        public ucHocTap(TaiKhoan taiKhoan) : this()
        {
            maTaiKhoan = taiKhoan.MaTaiKhoan;
            vaiTro = taiKhoan.MaVaiTro;

            QLTTEntities db = new QLTTEntities();
            maGV = (from g in db.GiaoViens
                    where g.MaTaiKhoan == maTaiKhoan
                    select g.MaGV).FirstOrDefault();
        }

        private void ucHocTap_Load(object sender, EventArgs e)
        {
            if (maTaiKhoan == null) return;   // đang mở trong Designer

            // B1. Phân quyền
            //   Điểm danh + Chuyên cần: Giáo viên, Quản lý, Admin
            //   Kết quả học tập: thêm Nhân viên tư vấn (để đề xuất khóa học tiếp theo)
            bool xemDiemDanh = vaiTro == "GV" || vaiTro == "QL" || vaiTro == "AD";
            bool xemKetQua = xemDiemDanh || vaiTro == "TV";
            if (!xemKetQua)
            {
                tabHocTap.Visible = false;
                MessageBox.Show("Bạn không có quyền sử dụng chức năng này.");
                return;
            }
            if (!xemDiemDanh)
            {
                tabHocTap.TabPages.Remove(tpDiemDanh);
                tabHocTap.TabPages.Remove(tpChuyenCan);
            }
            btnLuuDiem.Visible = vaiTro != "QL";          // Quản lý không nhập điểm, chỉ mở khóa
            btnChotBangDiem.Visible = vaiTro != "QL";
            btnMoKhoa.Visible = vaiTro == "QL";

            // B2. Tạo cột cho lưới điểm danh và chuyên cần
            TaoCotDiemDanh();
            TaoCotChuyenCan();

            // B3. Đổ dữ liệu vào các ComboBox
            try
            {
                Load_KhoaHoc();
                XoaNhanXet();
                Load_Lop(cboLopDD);
                Load_Lop(cboLopCC);
                Load_Lop(cboLopKQ);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // Danh sách lớp. Giáo viên chỉ thấy lớp mình phụ trách hoặc có dạy buổi nào đó (dạy thay).
        // Gán DataSource xong, ComboBox tự chọn lớp đầu tiên nên sự kiện SelectedIndexChanged chạy và tải dữ liệu.
        private void Load_Lop(ComboBox cbo)
        {
            QLTTEntities db = new QLTTEntities();
            bool laGV = vaiTro == "GV";
            var listlop = from l in db.LopHocs
                          where !laGV
                             || l.MaGVPhuTrach == maGV
                             || (from b in l.BuoiHocs where b.MaGV == maGV select b).Count() > 0
                          orderby l.NgayKhaiGiang descending
                          select new
                          {
                              l.MaLop,
                              Ten = l.MaLop + " - " + l.TenLop + " (" + l.TrangThaiLop + ")"
                          };
            cbo.DisplayMember = "Ten";
            cbo.ValueMember = "MaLop";
            cbo.DataSource = listlop.ToList();
        }

        // Khóa học để đề xuất, dòng đầu là "(Không đề xuất)"
        private void Load_KhoaHoc()
        {
            QLTTEntities db = new QLTTEntities();
            var listkhoa = (from k in db.KhoaHocs
                            orderby k.MaKhoaHoc
                            select new
                            {
                                Ma = k.MaKhoaHoc.Trim(),
                                Ten = k.MaKhoaHoc.Trim() + " - " + k.TenKhoaHoc
                            }).ToList();
            listkhoa.Insert(0, new { Ma = "", Ten = "(Không đề xuất)" });
            cboKhoaDeXuat.DisplayMember = "Ten";
            cboKhoaDeXuat.ValueMember = "Ma";
            cboKhoaDeXuat.DataSource = listkhoa;
        }

        // Học viên đang học trong lớp: bỏ các ghi danh Chờ duyệt / Từ chối / Đã hủy
        private List<GhiDanh> Load_HocVienCuaLop(QLTTEntities db, string maLop)
        {
            var listhv = from g in db.GhiDanhs
                         where g.MaLop == maLop
                            && g.TrangThaiGhiDanh != "Chờ duyệt"
                            && g.TrangThaiGhiDanh != "Từ chối"
                            && g.TrangThaiGhiDanh != "Đã hủy"
                         orderby g.HocVien.HoTen
                         select g;
            return listhv.ToList();
        }

        // Vắng có phép và vắng không phép đều tính là vắng; đi trễ vẫn tính là có mặt
        private bool LaVang(string trangThai)
        {
            return trangThai == "Vắng có phép" || trangThai == "Vắng không phép";
        }

        // Mở tab Chuyên cần thì tải lại, vì số liệu có thể vừa đổi sau khi điểm danh
        private void tabHocTap_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabHocTap.SelectedTab == tpChuyenCan) Load_ChuyenCan();
        }

        // =====================================================================
        // TAB 1: ĐIỂM DANH (UC08 - 8.3 Điểm danh buổi học, 8.2 Sửa điểm danh)
        // =====================================================================

        private void TaoCotDiemDanh()
        {
            dgvDiemDanh.AutoGenerateColumns = false;
            GiaoDien.ThemCot(dgvDiemDanh, "MaGhiDanh", "Mã ghi danh", 80).Visible = false;   // cột ẩn, dùng khi lưu
            GiaoDien.ThemCot(dgvDiemDanh, "MaHV", "Mã HV", 100);
            GiaoDien.ThemCot(dgvDiemDanh, "HoTen", "Họ tên", 200);

            // Cột Trạng thái là ComboBox để chọn 1 trong 4 trạng thái
            DataGridViewComboBoxColumn cotTrangThai = new DataGridViewComboBoxColumn();
            cotTrangThai.Name = "TrangThai";
            cotTrangThai.HeaderText = "Trạng thái";
            cotTrangThai.Items.Add("Có mặt");
            cotTrangThai.Items.Add("Đi trễ");
            cotTrangThai.Items.Add("Vắng có phép");
            cotTrangThai.Items.Add("Vắng không phép");
            cotTrangThai.Width = 160;
            dgvDiemDanh.Columns.Add(cotTrangThai);

            GiaoDien.ThemCot(dgvDiemDanh, "LyDoVang", "Lý do vắng / trễ", 220).ReadOnly = false;
            GiaoDien.ThemCot(dgvDiemDanh, "GhiChu", "Ghi chú", 200).ReadOnly = false;
        }

        // Chọn lớp -> đổ danh sách buổi học của lớp
        private void cboLopDD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLopDD.SelectedValue == null) return;
            string maLop = cboLopDD.SelectedValue.ToString();
            try
            {
                QLTTEntities db = new QLTTEntities();
                dsBuoi = (from b in db.BuoiHocs
                          where b.MaLop == maLop
                          orderby b.NgayHoc, b.GioBatDau
                          select b).ToList();

                dgvDiemDanh.Rows.Clear();
                cboBuoi.Items.Clear();
                for (int i = 0; i < dsBuoi.Count; i++)
                {
                    BuoiHoc b = dsBuoi[i];
                    cboBuoi.Items.Add("Buổi " + (i + 1) + " - " + b.NgayHoc.ToString("dd/MM/yyyy")
                        + " (" + b.GioBatDau.ToString(@"hh\:mm") + "-" + b.GioKetThuc.ToString(@"hh\:mm") + ") - "
                        + b.TrangThaiBuoiHoc);
                }
                if (dsBuoi.Count == 0)
                {
                    txtTrangThaiDD.Text = "Lớp chưa có lịch học";
                    return;
                }

                // Chọn sẵn buổi gần nhất đã tới ngày học (buổi cuối cùng không phải "Chưa diễn ra")
                int viTri = 0;
                for (int i = 0; i < dsBuoi.Count; i++)
                {
                    if (dsBuoi[i].TrangThaiBuoiHoc != "Chưa diễn ra") viTri = i;
                }
                cboBuoi.SelectedIndex = viTri;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải buổi học: " + ex.Message);
            }
        }

        private void cboBuoi_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_DiemDanh();
        }

        // Thời điểm điểm danh lần đầu của buổi (null = buổi chưa được điểm danh)
        private DateTime? LanDiemDanhDau(QLTTEntities db, string maBuoi)
        {
            List<DateTime> ds = (from c in db.ChuyenCans
                                 where c.MaBuoiHoc == maBuoi
                                 orderby c.ThoiDiemDiemDanh
                                 select c.ThoiDiemDiemDanh).ToList();
            if (ds.Count == 0) return null;
            return ds[0];   // đã xếp tăng dần nên phần tử đầu là lần sớm nhất
        }

        // Trả về lý do KHÔNG được lưu điểm danh; trả về "" nghĩa là được lưu.
        private string LyDoKhongDuocDiemDanh(QLTTEntities db, BuoiHoc buoi, int soHocVien)
        {
            if (buoi.TrangThaiBuoiHoc == "Đã hủy") return "Buổi học đã hủy.";
            if (soHocVien == 0) return "Lớp chưa có học viên.";
            if (buoi.NgayHoc.Date > DateTime.Today) return "Buổi học chưa diễn ra.";
            if (vaiTro == "QL") return "";   // Quản lý được sửa bất cứ lúc nào

            if (vaiTro == "GV")
            {
                // giáo viên phải là người dạy buổi này hoặc phụ trách lớp
                string gvPhuTrach = (from l in db.LopHocs
                                     where l.MaLop == buoi.MaLop
                                     select l.MaGVPhuTrach).FirstOrDefault();
                if (buoi.MaGV != maGV && gvPhuTrach != maGV)
                    return "Bạn không phụ trách buổi học này.";

                // giáo viên chỉ được sửa trong 24 giờ kể từ lần điểm danh đầu tiên
                DateTime? lanDau = LanDiemDanhDau(db, buoi.MaBuoiHoc);
                if (lanDau != null && lanDau.Value.AddHours(24) < DateTime.Now)
                    return "Đã quá 24 giờ, chỉ Quản lý được sửa điểm danh.";
                return "";
            }
            return "Bạn chỉ được xem điểm danh.";
        }

        // Tải danh sách điểm danh của buổi đang chọn và bật / tắt quyền sửa
        private void Load_DiemDanh()
        {
            if (cboBuoi.SelectedIndex < 0) return;
            string maBuoi = dsBuoi[cboBuoi.SelectedIndex].MaBuoiHoc;
            try
            {
                QLTTEntities db = new QLTTEntities();
                BuoiHoc buoi = db.BuoiHocs.Find(maBuoi);
                txtPhong.Text = buoi.PhongHoc.TenPhong;
                txtGiaoVien.Text = buoi.GiaoVien.HoTen;

                // Mỗi học viên một dòng. Chưa điểm danh thì mặc định "Có mặt".
                dgvDiemDanh.Rows.Clear();
                foreach (GhiDanh g in Load_HocVienCuaLop(db, buoi.MaLop))
                {
                    ChuyenCan cc = (from c in db.ChuyenCans
                                    where c.MaBuoiHoc == maBuoi && c.MaGhiDanh == g.MaGhiDanh
                                    select c).FirstOrDefault();
                    if (cc == null)
                        dgvDiemDanh.Rows.Add(g.MaGhiDanh, g.MaHV, g.HocVien.HoTen, "Có mặt", null, null);
                    else   // đã điểm danh trước đó thì hiện lại kết quả cũ
                        dgvDiemDanh.Rows.Add(g.MaGhiDanh, g.MaHV, g.HocVien.HoTen, cc.TrangThaiDiemDanh, cc.LyDoVang, cc.GhiChu);
                }

                // Được sửa hay không ("" = được sửa)
                string lyDo = LyDoKhongDuocDiemDanh(db, buoi, dgvDiemDanh.Rows.Count);
                bool duocSua = (lyDo == "");
                dgvDiemDanh.ReadOnly = !duocSua;
                dgvDiemDanh.Columns["MaHV"].ReadOnly = true;
                dgvDiemDanh.Columns["HoTen"].ReadOnly = true;
                GiaoDien.BatNut(btnLuuDiemDanh, duocSua);
                btnTatCaCoMat.Enabled = duocSua;

                if (LanDiemDanhDau(db, maBuoi) != null) txtTrangThaiDD.Text = "Đã điểm danh";
                else txtTrangThaiDD.Text = "Chưa điểm danh";
                if (!duocSua) txtTrangThaiDD.Text += " (" + lyDo.TrimEnd('.') + ")";

                DemDiemDanh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải điểm danh: " + ex.Message);
            }
        }

        // Đếm sĩ số / có mặt / đi trễ / vắng của buổi đang xem
        private void DemDiemDanh()
        {
            int vang = 0;
            int diTre = 0;
            foreach (DataGridViewRow dong in dgvDiemDanh.Rows)
            {
                string trangThai = Convert.ToString(dong.Cells["TrangThai"].Value);
                if (LaVang(trangThai)) vang++;
                if (trangThai == "Đi trễ") diTre++;
            }
            txtSiSo.Text = dgvDiemDanh.Rows.Count.ToString();
            txtCoMat.Text = (dgvDiemDanh.Rows.Count - vang).ToString();
            txtDiTre.Text = diTre.ToString();
            txtVang.Text = vang.ToString();
        }

        // Chọn trạng thái trong ô ComboBox thì ghi ngay vào ô (mặc định lưới chờ rời khỏi ô mới ghi)
        private void dgvDiemDanh_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvDiemDanh.IsCurrentCellDirty) dgvDiemDanh.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        // Đổi trạng thái một học viên thì đếm lại sĩ số / có mặt / đi trễ / vắng ngay
        private void dgvDiemDanh_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) DemDiemDanh();
        }

        // Đặt nhanh cả lớp "Có mặt", sau đó chỉ cần sửa vài bạn vắng
        private void btnTatCaCoMat_Click(object sender, EventArgs e)
        {
            dgvDiemDanh.EndEdit();
            foreach (DataGridViewRow dong in dgvDiemDanh.Rows)
            {
                dong.Cells["TrangThai"].Value = "Có mặt";
                dong.Cells["LyDoVang"].Value = null;
            }
            DemDiemDanh();
        }

        // Ô trống / toàn khoảng trắng thì lưu NULL vào CSDL
        private string TrongThanhNull(object giaTri)
        {
            string s = Convert.ToString(giaTri).Trim();
            if (s == "") return null;
            return s;
        }

        // Sinh mã kế tiếp theo tiền tố. Ví dụ: DD99 -> DD100, KQ13 -> KQ14
        private string TaoMaMoi(List<string> maDaCo, string tienTo, int soChuSo)
        {
            int lonNhat = 0;
            foreach (string ma in maDaCo)
            {
                int so;
                if (ma.StartsWith(tienTo) && int.TryParse(ma.Substring(tienTo.Length), out so) && so > lonNhat)
                    lonNhat = so;
            }
            return tienTo + (lonNhat + 1).ToString().PadLeft(soChuSo, '0');
        }

        // Lưu điểm danh cả buổi, rồi ghi nhận buổi học "Đã diễn ra"
        private void btnLuuDiemDanh_Click(object sender, EventArgs e)
        {
            if (cboBuoi.SelectedIndex < 0) return;
            string maBuoi = dsBuoi[cboBuoi.SelectedIndex].MaBuoiHoc;
            dgvDiemDanh.EndEdit();   // ghi nốt ô đang sửa dở
            try
            {
                QLTTEntities db = new QLTTEntities();
                BuoiHoc buoi = db.BuoiHocs.Find(maBuoi);

                // B1. Kiểm tra lại quyền (không tin vào việc nút đã bị khóa)
                string lyDo = LyDoKhongDuocDiemDanh(db, buoi, dgvDiemDanh.Rows.Count);
                if (lyDo != "")
                {
                    MessageBox.Show(lyDo);
                    return;
                }

                // B2. Từng học viên: kiểm tra trạng thái, có bản ghi thì sửa, chưa có thì thêm mới
                List<string> maDaCo = (from c in db.ChuyenCans select c.MaDiemDanh).ToList();
                foreach (DataGridViewRow dong in dgvDiemDanh.Rows)
                {
                    string maGhiDanh = dong.Cells["MaGhiDanh"].Value.ToString();
                    string trangThai = Convert.ToString(dong.Cells["TrangThai"].Value);
                    if (trangThai != "Có mặt" && trangThai != "Đi trễ" && !LaVang(trangThai))
                    {
                        MessageBox.Show("Trạng thái điểm danh của " + dong.Cells["HoTen"].Value + " không hợp lệ.");
                        return;   // chưa SaveChanges nên chưa có gì bị lưu
                    }

                    ChuyenCan cc = (from c in db.ChuyenCans
                                    where c.MaBuoiHoc == maBuoi && c.MaGhiDanh == maGhiDanh
                                    select c).FirstOrDefault();
                    if (cc == null)
                    {
                        cc = new ChuyenCan();
                        cc.MaDiemDanh = TaoMaMoi(maDaCo, "DD", 2);
                        maDaCo.Add(cc.MaDiemDanh);   // để mã của học viên sau không bị trùng
                        cc.MaBuoiHoc = maBuoi;
                        cc.MaGhiDanh = maGhiDanh;
                        cc.ThoiDiemDiemDanh = DateTime.Now;
                        db.ChuyenCans.Add(cc);
                    }
                    cc.TrangThaiDiemDanh = trangThai;
                    cc.LyDoVang = TrongThanhNull(dong.Cells["LyDoVang"].Value);
                    if (trangThai == "Có mặt") cc.LyDoVang = null;   // có mặt thì không cần lý do
                    cc.GhiChu = TrongThanhNull(dong.Cells["GhiChu"].Value);
                }

                // B3. Buổi học chuyển sang "Đã diễn ra", rồi lưu tất cả một lần
                buoi.TrangThaiBuoiHoc = "Đã diễn ra";
                if (buoi.ThoiDiemXacNhanDienRa == null) buoi.ThoiDiemXacNhanDienRa = DateTime.Now;
                db.SaveChanges();   // một lần SaveChanges: lưu hết hoặc không lưu gì
                MessageBox.Show("Lưu điểm danh thành công!");

                // Tải lại danh sách buổi để thấy trạng thái mới, giữ nguyên buổi đang chọn
                int viTri = cboBuoi.SelectedIndex;
                cboLopDD_SelectedIndexChanged(null, null);
                cboBuoi.SelectedIndex = viTri;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu điểm danh: " + ex.Message);
            }
        }

        // =====================================================================
        // TAB 2: THEO DÕI CHUYÊN CẦN (UC08 - 8.1 Cảnh báo chuyên cần)
        // Cảnh báo khi: tỷ lệ có mặt dưới 80% (không đủ điều kiện dự thi) hoặc vắng từ 3 buổi liên tiếp
        // =====================================================================

        private void TaoCotChuyenCan()
        {
            dgvChuyenCan.AutoGenerateColumns = false;
            GiaoDien.ThemCot(dgvChuyenCan, "MaHV", "Mã HV", 95);
            GiaoDien.ThemCot(dgvChuyenCan, "HoTen", "Họ tên", 170);
            GiaoDien.ThemCot(dgvChuyenCan, "SoBuoi", "Đã điểm danh", 110);
            GiaoDien.ThemCot(dgvChuyenCan, "CoMat", "Có mặt", 80);
            GiaoDien.ThemCot(dgvChuyenCan, "Vang", "Vắng", 70);
            GiaoDien.ThemCot(dgvChuyenCan, "TyLe", "Tỷ lệ", 70);
            GiaoDien.ThemCot(dgvChuyenCan, "VangLienTiep", "Vắng liên tiếp", 110);
            GiaoDien.ThemCot(dgvChuyenCan, "CanhBao", "Cảnh báo", 210);
        }

        private void cboLopCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_ChuyenCan();
        }

        private void chkChiCanhBao_CheckedChanged(object sender, EventArgs e)
        {
            Load_ChuyenCan();
        }

        // Các trạng thái điểm danh của một học viên, xếp theo ngày học (để đếm vắng liên tiếp)
        private List<string> Load_LichSuDiemDanh(QLTTEntities db, string maGhiDanh)
        {
            var listtt = from c in db.ChuyenCans
                         where c.MaGhiDanh == maGhiDanh
                         orderby c.BuoiHoc.NgayHoc, c.BuoiHoc.GioBatDau
                         select c.TrangThaiDiemDanh;
            return listtt.ToList();
        }

        // Tỷ lệ có mặt, ví dụ "66.7%". Chưa điểm danh buổi nào thì "-".
        private string TinhTyLe(List<string> lichSu)
        {
            if (lichSu.Count == 0) return "-";
            int coMat = 0;
            foreach (string trangThai in lichSu)
            {
                if (!LaVang(trangThai)) coMat++;
            }
            return Math.Round(100.0 * coMat / lichSu.Count, 1) + "%";
        }

        private void Load_ChuyenCan()
        {
            if (cboLopCC.SelectedValue == null) return;
            string maLop = cboLopCC.SelectedValue.ToString();
            try
            {
                QLTTEntities db = new QLTTEntities();
                dgvChuyenCan.Rows.Clear();
                int duoi80 = 0;
                int vang3 = 0;

                foreach (GhiDanh g in Load_HocVienCuaLop(db, maLop))
                {
                    List<string> lichSu = Load_LichSuDiemDanh(db, g.MaGhiDanh);

                    // Đếm số buổi vắng và chuỗi vắng liên tiếp dài nhất
                    int vang = 0;
                    int chuoiHienTai = 0;
                    int chuoiDaiNhat = 0;
                    foreach (string trangThai in lichSu)
                    {
                        if (LaVang(trangThai))
                        {
                            vang++;
                            chuoiHienTai++;
                            if (chuoiHienTai > chuoiDaiNhat) chuoiDaiNhat = chuoiHienTai;
                        }
                        else
                        {
                            chuoiHienTai = 0;   // có mặt thì chuỗi vắng bị ngắt
                        }
                    }

                    string canhBao = "";
                    if (lichSu.Count > 0 && 100.0 * (lichSu.Count - vang) / lichSu.Count < 80)
                    {
                        canhBao = "Chuyên cần dưới 80%";
                        duoi80++;
                    }
                    if (chuoiDaiNhat >= 3)
                    {
                        if (canhBao != "") canhBao += ", ";
                        canhBao += "Vắng " + chuoiDaiNhat + " buổi liên tiếp";
                        vang3++;
                    }

                    // Tick "Chỉ hiện học viên bị cảnh báo" thì bỏ qua học viên không có cảnh báo
                    if (chkChiCanhBao.Checked && canhBao == "") continue;

                    int i = dgvChuyenCan.Rows.Add(g.MaHV, g.HocVien.HoTen, lichSu.Count, lichSu.Count - vang,
                        vang, TinhTyLe(lichSu), chuoiDaiNhat, canhBao);
                    if (canhBao != "") dgvChuyenCan.Rows[i].DefaultCellStyle.ForeColor = Color.Red;
                }

                // Ô tóm tắt: số buổi đã diễn ra / tổng số buổi, số HV dưới 80%, số HV vắng từ 3 buổi liên tiếp
                int tongBuoi = (from b in db.BuoiHocs where b.MaLop == maLop select b).Count();
                int daDienRa = (from b in db.BuoiHocs
                                where b.MaLop == maLop && b.TrangThaiBuoiHoc == "Đã diễn ra"
                                select b).Count();
                txtBuoiDaDienRa.Text = daDienRa + " / " + tongBuoi;
                txtDuoi80.Text = duoi80.ToString();
                txtVang3.Text = vang3.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chuyên cần: " + ex.Message);
            }
        }

        // =====================================================================
        // TAB 3: KẾT QUẢ HỌC TẬP (UC09)
        // Mỗi bài kiểm tra là một cột điểm (tên cột Diem0, Diem1...), cột thứ j ứng với dsBai[j].
        // =====================================================================

        private void cboLopKQ_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_BangDiem();
        }

        // "Giữa khóa (40%)"
        private string TenBai(BaiKiemTra bai)
        {
            return bai.TenBaiKiemTra + " (" + bai.TrongSo.ToString("0.#") + "%)";
        }

        // Kiểm tra một ô điểm. Trả về câu báo lỗi, hoặc "" nếu điểm hợp lệ.
        private string KiemTraDiem(BaiKiemTra bai, decimal diem)
        {
            if (diem < 0 || diem > bai.ThangDiemToiDa)
                return "Điểm phải từ 0 đến " + bai.ThangDiemToiDa.ToString("0.#");
            if (bai.BuocDiem > 0 && diem % bai.BuocDiem != 0)   // % là phép chia lấy dư
                return "Điểm không hợp lệ (bước điểm là " + bai.BuocDiem.ToString("0.#") + ")";
            return "";
        }

        // Điểm tổng kết = tổng (điểm bài x trọng số %), làm tròn 1 chữ số thập phân.
        // Còn thiếu điểm bài nào thì chưa tính được -> trả về null.
        private decimal? TinhTongKet(decimal?[] diem)
        {
            if (dsBai.Count == 0) return null;
            decimal tong = 0;
            for (int j = 0; j < dsBai.Count; j++)
            {
                if (diem[j] == null) return null;
                tong += diem[j].Value * dsBai[j].TrongSo / 100;
            }
            return Math.Round(tong, 1, MidpointRounding.AwayFromZero);   // 5.25 -> 5.3
        }

        private string XepLoai(decimal? tongKet, decimal nguongDat)
        {
            if (tongKet == null) return "Chưa đủ điểm";
            if (tongKet.Value >= nguongDat) return "Đạt";
            return "Chưa đạt";
        }

        private void Load_BangDiem()
        {
            if (cboLopKQ.SelectedValue == null) return;
            maLopKQ = cboLopKQ.SelectedValue.ToString();
            try
            {
                QLTTEntities db = new QLTTEntities();
                LopHoc lop = db.LopHocs.Find(maLopKQ);
                decimal nguongDat = lop.KhoaHoc.NguongDiemHoanThanh;
                dsBai = (from b in db.BaiKiemTras
                         where b.MaKhoaHoc == lop.MaKhoaHoc && b.TrangThai == "Đang áp dụng"
                         orderby b.MaBaiKiemTra
                         select b).ToList();

                // Chỉ giáo viên phụ trách lớp được nhập điểm, và bảng điểm chưa chốt
                bool daChot = lop.TrangThaiBangDiem == "Đã chốt";
                bool duocNhap = vaiTro == "GV" && lop.MaGVPhuTrach == maGV && !daChot;

                // B1. Tạo cột: Mã HV, Họ tên, mỗi bài kiểm tra một cột, Tổng kết, Xếp loại, Chuyên cần
                dgvDiem.Rows.Clear();
                dgvDiem.Columns.Clear();
                GiaoDien.ThemCot(dgvDiem, "MaGhiDanh", "Mã ghi danh", 80).Visible = false;
                GiaoDien.ThemCot(dgvDiem, "MaHV", "Mã HV", 100);
                GiaoDien.ThemCot(dgvDiem, "HoTen", "Họ tên", 200);
                for (int j = 0; j < dsBai.Count; j++)
                {
                    DataGridViewTextBoxColumn cot = GiaoDien.ThemCot(dgvDiem, "Diem" + j,
                        TenBai(dsBai[j]) + " - thang " + dsBai[j].ThangDiemToiDa.ToString("0.#"), 190);
                    cot.ReadOnly = !duocNhap;
                }
                GiaoDien.ThemCot(dgvDiem, "TongKet", "Tổng kết", 90);
                GiaoDien.ThemCot(dgvDiem, "XepLoai", "Xếp loại", 110);
                GiaoDien.ThemCot(dgvDiem, "ChuyenCan", "Chuyên cần", 90);

                // B2. Mỗi học viên một dòng: điểm từng bài, tổng kết, xếp loại, chuyên cần
                foreach (GhiDanh g in Load_HocVienCuaLop(db, maLopKQ))
                {
                    int i = dgvDiem.Rows.Add();
                    DataGridViewRow dong = dgvDiem.Rows[i];
                    dong.Cells["MaGhiDanh"].Value = g.MaGhiDanh;
                    dong.Cells["MaHV"].Value = g.MaHV;
                    dong.Cells["HoTen"].Value = g.HocVien.HoTen;

                    decimal?[] diem = new decimal?[dsBai.Count];
                    for (int j = 0; j < dsBai.Count; j++)
                    {
                        DiemBaiKiemTra d = db.DiemBaiKiemTras.Find(g.MaGhiDanh, dsBai[j].MaBaiKiemTra);
                        if (d != null)
                        {
                            diem[j] = d.DiemSo;
                            dong.Cells["Diem" + j].Value = d.DiemSo.ToString("0.#");
                        }
                    }
                    decimal? tongKet = TinhTongKet(diem);
                    if (tongKet != null) dong.Cells["TongKet"].Value = tongKet.Value.ToString("0.#");
                    dong.Cells["XepLoai"].Value = XepLoai(tongKet, nguongDat);
                    dong.Cells["ChuyenCan"].Value = TinhTyLe(Load_LichSuDiemDanh(db, g.MaGhiDanh));
                }

                // B3. Trạng thái bảng điểm và bật / tắt nút theo quyền
                txtTrangThaiBD.Text = lop.TrangThaiBangDiem;
                txtKhoaKQ.Text = lop.MaKhoaHoc.Trim() + " - đạt từ " + nguongDat.ToString("0.#");
                GiaoDien.BatNut(btnLuuDiem, duocNhap);
                GiaoDien.BatNut(btnChotBangDiem, duocNhap);
                btnMoKhoa.Enabled = vaiTro == "QL" && daChot;   // chỉ Quản lý mở khóa, và bảng đang chốt
                XoaNhanXet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải bảng điểm: " + ex.Message);
            }
        }

        // 9.3 Lưu điểm. Trả về true nếu lưu được (nút Chốt dùng lại hàm này).
        private bool LuuDiem()
        {
            QLTTEntities db = new QLTTEntities();
            LopHoc lop = db.LopHocs.Find(maLopKQ);
            decimal nguongDat = lop.KhoaHoc.NguongDiemHoanThanh;

            // B1. Kiểm tra quyền trên dữ liệu mới nhất trong CSDL
            if (lop.TrangThaiBangDiem == "Đã chốt")
            {
                MessageBox.Show("Bảng điểm đã chốt, không thể sửa điểm.");
                return false;
            }
            if (vaiTro != "GV" || lop.MaGVPhuTrach != maGV)
            {
                MessageBox.Show("Bạn không có quyền nhập điểm lớp này.");
                return false;
            }

            // B2. Từng học viên: đọc và kiểm tra điểm trên lưới, ghi điểm, tính tổng kết
            List<string> maKetQuaDaCo = (from k in db.KetQuaHocTaps select k.MaKetQua).ToList();
            foreach (DataGridViewRow dong in dgvDiem.Rows)
            {
                string maGhiDanh = dong.Cells["MaGhiDanh"].Value.ToString();
                string hoTen = dong.Cells["HoTen"].Value.ToString();
                decimal?[] diem = new decimal?[dsBai.Count];

                for (int j = 0; j < dsBai.Count; j++)
                {
                    // Đọc chữ trong ô thành số, chấp nhận cả 7,5 lẫn 7.5. Ô trống = chưa nhập.
                    string chu = Convert.ToString(dong.Cells["Diem" + j].Value).Trim().Replace(',', '.');
                    DiemBaiKiemTra d = db.DiemBaiKiemTras.Find(maGhiDanh, dsBai[j].MaBaiKiemTra);
                    if (chu == "")
                    {
                        if (d != null) db.DiemBaiKiemTras.Remove(d);   // ô bị xóa trống: xóa điểm đã lưu
                        continue;
                    }
                    decimal so;
                    if (!decimal.TryParse(chu, NumberStyles.Number, CultureInfo.InvariantCulture, out so))
                    {
                        MessageBox.Show(hoTen + ": điểm phải là số.");
                        return false;   // chưa SaveChanges nên chưa có gì bị lưu
                    }
                    string loi = KiemTraDiem(dsBai[j], so);
                    if (loi != "")
                    {
                        MessageBox.Show(hoTen + " - " + TenBai(dsBai[j]) + ": " + loi);
                        return false;
                    }
                    diem[j] = so;

                    if (d == null)
                    {
                        d = new DiemBaiKiemTra();
                        d.MaGhiDanh = maGhiDanh;
                        d.MaBaiKiemTra = dsBai[j].MaBaiKiemTra;
                        db.DiemBaiKiemTras.Add(d);
                    }
                    if (d.DiemSo != so || d.MaNguoiNhap == null)   // chỉ ghi người nhập khi điểm thay đổi
                    {
                        d.DiemSo = so;
                        d.MaNguoiNhap = maTaiKhoan;
                        d.NgayNhap = DateTime.Today;
                    }
                }

                // Kết quả tổng kết: chỉ lưu khi đã đủ điểm
                decimal? tongKet = TinhTongKet(diem);
                if (tongKet != null)
                {
                    KetQuaHocTap kq = (from k in db.KetQuaHocTaps
                                       where k.MaGhiDanh == maGhiDanh
                                       select k).FirstOrDefault();
                    if (kq == null)
                    {
                        kq = new KetQuaHocTap();
                        kq.MaKetQua = TaoMaMoi(maKetQuaDaCo, "KQ", 2);
                        maKetQuaDaCo.Add(kq.MaKetQua);
                        kq.MaGhiDanh = maGhiDanh;
                        db.KetQuaHocTaps.Add(kq);
                    }
                    kq.DiemTongKet = tongKet.Value;
                    kq.XepLoai = XepLoai(tongKet, nguongDat);
                    kq.NgayCapNhat = DateTime.Today;
                }
            }

            // B3. Lưu tất cả một lần
            db.SaveChanges();
            return true;
        }

        private void btnLuuDiem_Click(object sender, EventArgs e)
        {
            if (maLopKQ == null) return;
            dgvDiem.EndEdit();   // ghi nốt ô đang gõ dở
            try
            {
                if (LuuDiem())
                {
                    MessageBox.Show("Lưu điểm thành công!");
                    Load_BangDiem();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu điểm: " + ex.Message);
            }
        }

        // 9.4 Chốt bảng điểm: lưu các ô vừa sửa, đủ điểm hết mới chốt
        private void btnChotBangDiem_Click(object sender, EventArgs e)
        {
            if (maLopKQ == null) return;
            dgvDiem.EndEdit();
            if (!GiaoDien.XacNhan("Bạn có chắc muốn chốt bảng điểm lớp " + maLopKQ + "? Sau khi chốt sẽ không sửa được điểm.")) return;
            try
            {
                if (!LuuDiem()) return;
                if (dgvDiem.Rows.Count == 0)
                {
                    MessageBox.Show("Lớp chưa có học viên.");
                    return;
                }

                // Phải đủ điểm tất cả học viên, tất cả bài kiểm tra mới chốt được
                List<string> thieu = new List<string>();
                foreach (DataGridViewRow dong in dgvDiem.Rows)
                {
                    for (int j = 0; j < dsBai.Count; j++)
                    {
                        if (Convert.ToString(dong.Cells["Diem" + j].Value).Trim() == "")
                            thieu.Add(dong.Cells["HoTen"].Value + " - " + TenBai(dsBai[j]));
                    }
                }
                if (thieu.Count > 0)
                {
                    string danhSach = "";
                    for (int i = 0; i < thieu.Count && i < 10; i++)   // hiện tối đa 10 dòng
                        danhSach += "\n" + thieu[i];
                    if (thieu.Count > 10) danhSach += "\n...";
                    MessageBox.Show("Chưa nhập đủ điểm, không thể chốt bảng điểm:" + danhSach);
                    Load_BangDiem();
                    return;
                }

                QLTTEntities db = new QLTTEntities();
                LopHoc lop = db.LopHocs.Find(maLopKQ);
                lop.TrangThaiBangDiem = "Đã chốt";
                lop.NgayChotDiem = DateTime.Today;
                db.SaveChanges();
                MessageBox.Show("Chốt bảng điểm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chốt bảng điểm: " + ex.Message);
            }
            Load_BangDiem();
        }

        // 9.1 Mở khóa bảng điểm (chỉ Quản lý)
        private void btnMoKhoa_Click(object sender, EventArgs e)
        {
            if (maLopKQ == null) return;
            if (!GiaoDien.XacNhan("Bạn có chắc muốn mở khóa bảng điểm lớp " + maLopKQ + "?")) return;
            try
            {
                QLTTEntities db = new QLTTEntities();
                LopHoc lop = db.LopHocs.Find(maLopKQ);
                if (vaiTro != "QL")
                {
                    MessageBox.Show("Bạn không có quyền mở khóa bảng điểm.");
                    return;
                }
                if (lop.TrangThaiBangDiem != "Đã chốt")
                {
                    MessageBox.Show("Bảng điểm chưa được chốt.");
                    return;
                }
                lop.TrangThaiBangDiem = "Chưa chốt";
                lop.NgayChotDiem = null;
                db.SaveChanges();
                MessageBox.Show("Mở khóa bảng điểm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở khóa: " + ex.Message);
            }
            Load_BangDiem();
        }

        // ---------------------------------------------------------------------
        // 9.5 Nhận xét + 9.2 Đề xuất khóa học: bấm vào một học viên trên lưới điểm
        //   Nhận xét điểm mạnh / yếu: giáo viên phụ trách lớp
        //   Đề xuất khóa học tiếp theo: giáo viên phụ trách lớp hoặc nhân viên tư vấn
        // ---------------------------------------------------------------------

        // Xóa trắng phần Nhận xét học viên
        private void XoaNhanXet()
        {
            maGhiDanhNX = null;
            txtHocVienNX.Text = "";
            txtKetQuaNX.Text = "";
            txtDiemManh.Text = "";
            txtDiemYeu.Text = "";
            if (cboKhoaDeXuat.Items.Count > 0) cboKhoaDeXuat.SelectedIndex = 0;
            txtDiemManh.ReadOnly = true;
            txtDiemYeu.ReadOnly = true;
            cboKhoaDeXuat.Enabled = false;
            GiaoDien.BatNut(btnLuuNhanXet, false);
        }

        private void dgvDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow dong = dgvDiem.Rows[e.RowIndex];
            string maGhiDanh = dong.Cells["MaGhiDanh"].Value.ToString();
            XoaNhanXet();
            txtHocVienNX.Text = dong.Cells["MaHV"].Value + " - " + dong.Cells["HoTen"].Value;
            try
            {
                QLTTEntities db = new QLTTEntities();
                GhiDanh g = db.GhiDanhs.Find(maGhiDanh);
                KetQuaHocTap kq = (from k in db.KetQuaHocTaps
                                   where k.MaGhiDanh == maGhiDanh
                                   select k).FirstOrDefault();
                if (kq == null)
                {
                    txtKetQuaNX.Text = "Chưa có kết quả";   // chưa đủ điểm thì chưa nhận xét được
                    return;
                }

                maGhiDanhNX = maGhiDanh;
                txtKetQuaNX.Text = kq.DiemTongKet.ToString("0.#") + " - " + kq.XepLoai;
                txtDiemManh.Text = kq.NhanXetDiemManh;
                txtDiemYeu.Text = kq.NhanXetDiemYeu;
                if (kq.MaKhoaHocDeXuat != null) cboKhoaDeXuat.SelectedValue = kq.MaKhoaHocDeXuat.Trim();

                bool duocNhanXet = vaiTro == "GV" && g.LopHoc.MaGVPhuTrach == maGV;
                bool duocDeXuat = duocNhanXet || vaiTro == "TV";
                txtDiemManh.ReadOnly = !duocNhanXet;
                txtDiemYeu.ReadOnly = !duocNhanXet;
                cboKhoaDeXuat.Enabled = duocDeXuat;
                GiaoDien.BatNut(btnLuuNhanXet, duocDeXuat);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhận xét: " + ex.Message);
            }
        }

        private void btnLuuNhanXet_Click(object sender, EventArgs e)
        {
            if (maGhiDanhNX == null)
            {
                MessageBox.Show("Vui lòng chọn một học viên đã có kết quả trong danh sách.");
                return;
            }
            try
            {
                QLTTEntities db = new QLTTEntities();
                GhiDanh g = db.GhiDanhs.Find(maGhiDanhNX);
                KetQuaHocTap kq = (from k in db.KetQuaHocTaps
                                   where k.MaGhiDanh == maGhiDanhNX
                                   select k).FirstOrDefault();

                // Kiểm tra lại quyền
                bool duocNhanXet = vaiTro == "GV" && g.LopHoc.MaGVPhuTrach == maGV;
                bool duocDeXuat = duocNhanXet || vaiTro == "TV";
                if (!duocDeXuat)
                {
                    MessageBox.Show("Bạn không có quyền nhận xét học viên này.");
                    return;
                }

                if (duocNhanXet)   // nhân viên tư vấn chỉ lưu khóa đề xuất, giữ nguyên nhận xét
                {
                    kq.NhanXetDiemManh = TrongThanhNull(txtDiemManh.Text);
                    kq.NhanXetDiemYeu = TrongThanhNull(txtDiemYeu.Text);
                }
                kq.MaKhoaHocDeXuat = TrongThanhNull(cboKhoaDeXuat.SelectedValue);
                kq.NgayCapNhat = DateTime.Today;
                db.SaveChanges();
                MessageBox.Show("Lưu nhận xét thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu nhận xét: " + ex.Message);
            }
        }
    }
}
