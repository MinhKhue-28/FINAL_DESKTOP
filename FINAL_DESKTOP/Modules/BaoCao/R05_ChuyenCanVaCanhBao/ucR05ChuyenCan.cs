using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using FINAL_DESKTOP.Common;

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
                GiaoDien.BaoLoi(ex);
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

        // ---------------------------------------------------------------------
        // LỌC NÂNG CAO (Advanced Search): chọn Cột - Toán tử - Giá trị, chọn VÀ/HOẶC rồi bấm Thêm điều kiện.
        // Mỗi lần thêm thì câu truy vấn được nối dài ra, ví dụ:
        //     (Họ tên like '%An%') and (Số buổi vắng between 1 and 3)
        // ---------------------------------------------------------------------
        string cauHien = "";   // câu truy vấn hiện cho người dùng xem
        string cauLoc = "";    // cùng câu đó nhưng dùng tên cột trong bảng, để đưa vào RowFilter

        private void XoaLoc()
        {
            chkChiCanhBao.Checked = false;
            cboCot.SelectedIndex = 0;
            cboToanTu.SelectedIndex = 0;
            rdoVa.Checked = true;
            txtGiaTri.Text = "";
            txtGiaTri2.Text = "";
            cauHien = "";
            cauLoc = "";
            lblCauTruyVan.Text = "";
        }

        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            XoaLoc();
        }

        // between cần 2 giá trị nên mới hiện ô thứ hai
        private void cboToanTu_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtGiaTri2.Visible = cboToanTu.Text == "between";
        }

        // Đọc chữ thành số, chấp nhận cả 7,5 lẫn 7.5
        private bool DocSo(string chu, out double so)
        {
            return double.TryParse(chu.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out so);
        }

        private void btnThemDK_Click(object sender, EventArgs e)
        {
            string cot = cboCot.Text;
            string toanTu = cboToanTu.Text;
            string dkHien = "";
            string dkLoc = "";

            if (cot == "Họ tên")   // cột chữ
            {
                // Bỏ các ký tự đại diện, dấu % sẽ được tự thêm ở hai đầu
                string chu = txtGiaTri.Text.Replace("%", "").Replace("*", "").Replace("[", "").Replace("]", "").Trim();
                if (chu == "")
                {
                    GiaoDien.BaoLoi("Vui lòng nhập giá trị cần tìm.");
                    return;
                }
                if (toanTu != "like" && toanTu != "=")
                {
                    GiaoDien.BaoLoi("Họ tên chỉ dùng toán tử like hoặc =.");
                    return;
                }
                if (toanTu == "like") chu = "%" + chu + "%";
                dkHien = "(Họ tên " + toanTu + " '" + chu + "')";
                dkLoc = "(HoTen " + toanTu + " '" + chu.Replace("'", "''") + "')";
            }
            else   // cột số
            {
                double so1;
                double so2 = 0;
                if (toanTu == "like")
                {
                    GiaoDien.BaoLoi(cot + " là số nên không dùng được like.");
                    return;
                }
                if (!DocSo(txtGiaTri.Text, out so1) || (toanTu == "between" && !DocSo(txtGiaTri2.Text, out so2)))
                {
                    GiaoDien.BaoLoi(cot + ": giá trị phải là số.");
                    return;
                }
                if (toanTu == "between" && so1 > so2)
                {
                    GiaoDien.BaoLoi("Giá trị đầu không được lớn hơn giá trị sau.");
                    return;
                }

                string tenCot = "VangLienTiep";
                if (cot == "Tỷ lệ có mặt (%)") tenCot = "TyLeSo";
                if (cot == "Số buổi vắng") tenCot = "Vang";
                string chu1 = so1.ToString(CultureInfo.InvariantCulture);   // RowFilter cần số viết dạng 7.5
                string chu2 = so2.ToString(CultureInfo.InvariantCulture);

                if (toanTu == "between")   // RowFilter không có between nên đổi thành >= và <=
                {
                    dkHien = "(" + cot + " between " + chu1 + " and " + chu2 + ")";
                    dkLoc = "(" + tenCot + " >= " + chu1 + " and " + tenCot + " <= " + chu2 + ")";
                }
                else
                {
                    dkHien = "(" + cot + " " + toanTu + " " + chu1 + ")";
                    dkLoc = "(" + tenCot + " " + toanTu + " " + chu1 + ")";
                }
                // Chưa điểm danh buổi nào thì chưa có tỷ lệ, không tính là khớp
                if (tenCot == "TyLeSo") dkLoc = "(SoBuoi > 0 and " + dkLoc + ")";
            }

            // Nối vào câu truy vấn. Điều kiện đầu tiên thì không cần and / or
            if (cauLoc != "")
            {
                string noi = " and ";
                if (rdoHoac.Checked) noi = " or ";
                cauHien += noi;
                cauLoc += noi;
            }
            cauHien += dkHien;
            cauLoc += dkLoc;
            lblCauTruyVan.Text = cauHien;
            txtGiaTri.Text = "";
            txtGiaTri2.Text = "";
        }

        // Dòng điều kiện in trên đầu báo cáo. Không lọc gì thì để trống
        private string MoTaDieuKien()
        {
            string moTa = "";
            if (chkChiCanhBao.Checked) moTa = "Chỉ học viên bị cảnh báo";
            if (moTa != "" && cauHien != "") moTa += "; ";
            moTa += cauHien;
            if (moTa == "") return " ";
            return "Điều kiện lọc: " + moTa;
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
                GiaoDien.BaoLoi("Từ ngày không được lớn hơn Đến ngày.");
                return;
            }
            if (txtGiaTri.Text.Trim() != "")
            {
                GiaoDien.BaoLoi("Bạn chưa bấm Thêm điều kiện cho giá trị vừa nhập.");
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

                    if (chkChiCanhBao.Checked && canhBao == "") continue;

                    bang.Rows.Add(hv.MaHV, hv.HoTen, lichSu.Count, coMat, vang, tyLeChu, tyLe, chuoiDaiNhat, canhBao);
                }

                // B4. Lọc nâng cao: đưa câu truy vấn vào RowFilter, để trống là lấy hết
                bang.DefaultView.RowFilter = cauLoc;
                bang = bang.DefaultView.ToTable();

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
                GiaoDien.BaoLoi(ex);
            }
        }
    }
}
