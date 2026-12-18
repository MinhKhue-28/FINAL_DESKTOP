using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace FINAL_DESKTOP.Modules.BaoCao.R05_ChuyenCanVaCanhBao
{
    // Đặt using trong namespace để GhiDanh, HocVien... luôn là bảng trong EF
    using FINAL_DESKTOP.Data.EntityFramework;

    // R05 - Bảng chuyên cần và cảnh báo (báo cáo RDLC, Chương 7-1).
    // Chọn lớp + khoảng ngày (+ lọc nâng cao) -> bấm Xem báo cáo -> ReportViewer hiện file R05_ChuyenCan.rdlc.
    // Thanh công cụ của ReportViewer có sẵn nút In và Xuất (Excel, PDF, Word).
    public partial class ucR05ChuyenCan : UserControl
    {
        string maTaiKhoan;
        string vaiTro;   // AD, QL, TV, KT, GV
        string maGV;     // chỉ có khi tài khoản là giáo viên

        // Constructor rỗng để mở được trong Designer
        public ucR05ChuyenCan()
        {
            InitializeComponent();
        }

        // Form Báo cáo / FrmMain gọi constructor này và truyền tài khoản đang đăng nhập
        public ucR05ChuyenCan(TaiKhoan taiKhoan) : this()
        {
            maTaiKhoan = taiKhoan.MaTaiKhoan;
            vaiTro = taiKhoan.MaVaiTro;

            QLTTEntities db = new QLTTEntities();
            maGV = (from g in db.GiaoViens
                    where g.MaTaiKhoan == maTaiKhoan
                    select g.MaGV).FirstOrDefault();
        }

        private void ucR05ChuyenCan_Load(object sender, EventArgs e)
        {
            if (maTaiKhoan == null) return;   // đang mở trong Designer

            // Quản lý, Admin, Giáo viên được xem (giống tab Theo dõi chuyên cần)
            if (vaiTro != "GV" && vaiTro != "QL" && vaiTro != "AD")
            {
                grpLoc.Visible = false;
                grpNangCao.Visible = false;
                rvBaoCao.Visible = false;
                MessageBox.Show("Bạn không có quyền xem báo cáo này.");
                return;
            }

            try
            {
                Load_Lop();
                dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
                dtpDenNgay.Value = DateTime.Today;
                XoaLoc();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // Danh sách lớp. Giáo viên chỉ thấy lớp mình phụ trách hoặc có dạy buổi nào đó.
        private void Load_Lop()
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
            cboLop.DisplayMember = "Ten";
            cboLop.ValueMember = "MaLop";
            cboLop.DataSource = listlop.ToList();
        }

        // Đưa phần Lọc nâng cao về mặc định: không lọc
        private void XoaLoc()
        {
            chkChiCanhBao.Checked = false;
            cboChiTieu1.SelectedIndex = 0;
            cboChiTieu2.SelectedIndex = 0;
            cboToanTu1.SelectedIndex = 0;
            cboToanTu2.SelectedIndex = 0;
            cboKetHop.SelectedIndex = 0;
            txtGiaTri1.Text = "";
            txtGiaTri2.Text = "";
        }

        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            XoaLoc();
        }

        // ---------------------------------------------------------------------
        // LỌC NÂNG CAO: mỗi dòng gồm Chỉ tiêu - Toán tử - Giá trị, ví dụ "Tỷ lệ có mặt (%)  <  80".
        // Chỉ tiêu "(Không lọc)" nghĩa là bỏ qua dòng đó.
        // ---------------------------------------------------------------------

        // Đọc chữ thành số, chấp nhận cả 7,5 lẫn 7.5
        private bool DocSo(string chu, out double so)
        {
            return double.TryParse(chu.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out so);
        }

        // Kiểm tra một dòng điều kiện. Trả về câu báo lỗi, hoặc "" nếu hợp lệ.
        private string KiemTraDieuKien(ComboBox cboChiTieu, ComboBox cboToanTu, TextBox txtGiaTri)
        {
            if (cboChiTieu.SelectedIndex <= 0) return "";
            if (txtGiaTri.Text.Trim() == "")
                return "Vui lòng nhập giá trị cho điều kiện " + cboChiTieu.Text + ".";

            if (cboChiTieu.Text == "Họ tên")   // chỉ tiêu dạng chữ
            {
                if (cboToanTu.Text != "=" && cboToanTu.Text != "chứa")
                    return "Họ tên chỉ dùng toán tử = hoặc chứa.";
                return "";
            }

            // chỉ tiêu dạng số
            if (cboToanTu.Text == "chứa")
                return cboChiTieu.Text + " không dùng được toán tử \"chứa\".";
            double so;
            if (!DocSo(txtGiaTri.Text, out so))
                return cboChiTieu.Text + ": giá trị phải là số.";
            return "";
        }

        // Một học viên có thỏa một dòng điều kiện không (đã kiểm tra hợp lệ trước đó)
        private bool ThoaDieuKien(ComboBox cboChiTieu, ComboBox cboToanTu, TextBox txtGiaTri,
            string hoTen, int soBuoi, double tyLe, int vang, int vangLienTiep)
        {
            string toanTu = cboToanTu.Text;

            // Chưa điểm danh buổi nào thì chưa có tỷ lệ: không khớp điều kiện tỷ lệ nào
            if (cboChiTieu.Text == "Tỷ lệ có mặt (%)" && soBuoi == 0) return false;

            if (cboChiTieu.Text == "Họ tên")   // không phân biệt hoa thường
            {
                string tim = txtGiaTri.Text.Trim().ToLower();
                if (toanTu == "=") return hoTen.ToLower() == tim;
                return hoTen.ToLower().Contains(tim);
            }

            double giaTri;
            DocSo(txtGiaTri.Text, out giaTri);
            double cuaHV;
            if (cboChiTieu.Text == "Tỷ lệ có mặt (%)") cuaHV = tyLe;
            else if (cboChiTieu.Text == "Số buổi vắng") cuaHV = vang;
            else cuaHV = vangLienTiep;

            if (toanTu == "=") return cuaHV == giaTri;
            if (toanTu == ">") return cuaHV > giaTri;
            if (toanTu == ">=") return cuaHV >= giaTri;
            if (toanTu == "<") return cuaHV < giaTri;
            return cuaHV <= giaTri;
        }

        // Ghép 2 dòng điều kiện bằng VÀ / HOẶC. Dòng nào "(Không lọc)" thì bỏ qua.
        private bool ThoaLocNangCao(string hoTen, int soBuoi, double tyLe, int vang, int vangLienTiep)
        {
            bool co1 = cboChiTieu1.SelectedIndex > 0;
            bool co2 = cboChiTieu2.SelectedIndex > 0;
            if (!co1 && !co2) return true;

            bool thoa1 = co1 && ThoaDieuKien(cboChiTieu1, cboToanTu1, txtGiaTri1, hoTen, soBuoi, tyLe, vang, vangLienTiep);
            bool thoa2 = co2 && ThoaDieuKien(cboChiTieu2, cboToanTu2, txtGiaTri2, hoTen, soBuoi, tyLe, vang, vangLienTiep);
            if (!co2) return thoa1;
            if (!co1) return thoa2;
            if (cboKetHop.Text == "HOẶC") return thoa1 || thoa2;
            return thoa1 && thoa2;
        }

        // Câu mô tả điều kiện lọc, in trên đầu báo cáo
        private string MoTaDieuKien()
        {
            string dk1 = cboChiTieu1.Text + " " + cboToanTu1.Text + " " + txtGiaTri1.Text.Trim();
            string dk2 = cboChiTieu2.Text + " " + cboToanTu2.Text + " " + txtGiaTri2.Text.Trim();
            bool co1 = cboChiTieu1.SelectedIndex > 0;
            bool co2 = cboChiTieu2.SelectedIndex > 0;

            string nangCao = "";
            if (co1 && co2) nangCao = dk1 + " " + cboKetHop.Text + " " + dk2;
            else if (co1) nangCao = dk1;
            else if (co2) nangCao = dk2;

            string moTa = "";
            if (chkChiCanhBao.Checked) moTa = "Chỉ học viên bị cảnh báo";
            if (nangCao != "")
            {
                if (moTa != "") moTa += "; ";
                moTa += nangCao;
            }
            if (moTa == "") return "Tất cả học viên";
            return moTa;
        }

        // ---------------------------------------------------------------------
        // XEM BÁO CÁO
        // ---------------------------------------------------------------------
        private void btnXem_Click(object sender, EventArgs e)
        {
            // B1. Kiểm tra dữ liệu nhập
            if (cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn lớp.");
                return;
            }
            string maLop = cboLop.SelectedValue.ToString();
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            if (tuNgay > denNgay)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày.");
                return;
            }
            string loi = KiemTraDieuKien(cboChiTieu1, cboToanTu1, txtGiaTri1);
            if (loi == "") loi = KiemTraDieuKien(cboChiTieu2, cboToanTu2, txtGiaTri2);
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }

            try
            {
                // B2. Bảng dữ liệu cho báo cáo. Tên cột phải trùng tên Field trong file .rdlc
                DataTable bang = new DataTable();
                bang.Columns.Add("MaHV", typeof(string));
                bang.Columns.Add("HoTen", typeof(string));
                bang.Columns.Add("SoBuoi", typeof(int));          // số buổi đã điểm danh trong khoảng ngày
                bang.Columns.Add("CoMat", typeof(int));           // có mặt + đi trễ
                bang.Columns.Add("Vang", typeof(int));            // vắng có phép + vắng không phép
                bang.Columns.Add("TyLe", typeof(string));         // "66.7%", chưa có buổi nào thì "-"
                bang.Columns.Add("TyLeSo", typeof(double));       // 66.7, dùng để lọc
                bang.Columns.Add("VangLienTiep", typeof(int));    // chuỗi vắng liên tiếp dài nhất
                bang.Columns.Add("CanhBao", typeof(string));      // rỗng = không cần cảnh báo

                // B3. Học viên đang học trong lớp (bỏ Chờ duyệt / Từ chối / Đã hủy)
                QLTTEntities db = new QLTTEntities();
                var listhv = from g in db.GhiDanhs
                             where g.MaLop == maLop
                                && g.TrangThaiGhiDanh != "Chờ duyệt"
                                && g.TrangThaiGhiDanh != "Từ chối"
                                && g.TrangThaiGhiDanh != "Đã hủy"
                             orderby g.HocVien.HoTen
                             select new { g.MaGhiDanh, g.MaHV, g.HocVien.HoTen };

                foreach (var hv in listhv.ToList())
                {
                    // Các lần điểm danh của học viên trong khoảng ngày, xếp theo ngày học
                    List<string> lichSu = (from c in db.ChuyenCans
                                           where c.MaGhiDanh == hv.MaGhiDanh
                                              && c.BuoiHoc.NgayHoc >= tuNgay
                                              && c.BuoiHoc.NgayHoc <= denNgay
                                           orderby c.BuoiHoc.NgayHoc, c.BuoiHoc.GioBatDau
                                           select c.TrangThaiDiemDanh).ToList();

                    // Đếm vắng và chuỗi vắng liên tiếp dài nhất (cùng công thức với tab Theo dõi chuyên cần)
                    int vang = 0;
                    int chuoiHienTai = 0;
                    int chuoiDaiNhat = 0;
                    foreach (string trangThai in lichSu)
                    {
                        if (trangThai == "Vắng có phép" || trangThai == "Vắng không phép")
                        {
                            vang++;
                            chuoiHienTai++;
                            if (chuoiHienTai > chuoiDaiNhat) chuoiDaiNhat = chuoiHienTai;
                        }
                        else
                        {
                            chuoiHienTai = 0;
                        }
                    }
                    int coMat = lichSu.Count - vang;

                    double tyLe = 100;   // chưa điểm danh buổi nào thì coi như đủ, không cảnh báo
                    string tyLeChu = "-";
                    string canhBao = "";
                    if (lichSu.Count > 0)
                    {
                        tyLe = Math.Round(100.0 * coMat / lichSu.Count, 1);
                        tyLeChu = tyLe + "%";
                        if (tyLe < 80) canhBao = "Chuyên cần dưới 80%";
                    }
                    if (chuoiDaiNhat >= 3)
                    {
                        if (canhBao != "") canhBao += ", ";
                        canhBao += "Vắng " + chuoiDaiNhat + " buổi liên tiếp";
                    }

                    // B4. Lọc: chỉ học viên bị cảnh báo, rồi Lọc nâng cao
                    if (chkChiCanhBao.Checked && canhBao == "") continue;
                    if (!ThoaLocNangCao(hv.HoTen, lichSu.Count, tyLe, vang, chuoiDaiNhat)) continue;

                    bang.Rows.Add(hv.MaHV, hv.HoTen, lichSu.Count, coMat, vang, tyLeChu, tyLe, chuoiDaiNhat, canhBao);
                }

                // B5. Gắn file báo cáo và dữ liệu. "dsChuyenCan" phải trùng tên DataSet trong file .rdlc
                rvBaoCao.LocalReport.ReportEmbeddedResource =
                    "FINAL_DESKTOP.Modules.BaoCao.R05_ChuyenCanVaCanhBao.R05_ChuyenCan.rdlc";
                rvBaoCao.LocalReport.DataSources.Clear();
                rvBaoCao.LocalReport.DataSources.Add(new ReportDataSource("dsChuyenCan", bang));

                // B6. Tham số in trên đầu báo cáo, rồi vẽ báo cáo
                ReportParameter[] thamSo =
                {
                    new ReportParameter("TenLop", cboLop.Text),
                    new ReportParameter("KhoangNgay", "Từ " + tuNgay.ToString("dd/MM/yyyy") + " đến " + denNgay.ToString("dd/MM/yyyy")),
                    new ReportParameter("DieuKien", MoTaDieuKien())
                };
                rvBaoCao.LocalReport.SetParameters(thamSo);
                rvBaoCao.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xem báo cáo: " + ex.Message);
            }
        }
    }
}
