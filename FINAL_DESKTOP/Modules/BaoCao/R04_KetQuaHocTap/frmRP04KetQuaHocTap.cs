using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using FINAL_DESKTOP.Data.EntityFramework;

namespace FINAL_DESKTOP.Modules.BaoCao.R04_KetQuaHocTap
{
    public partial class frmRP04KetQuaHocTap : Form
    {
        // Đọc hết lớp 1 lần lúc mở form, đổi khóa học thì lọc lại trong danh sách này, khỏi vô DB lại
        private List<LopHoc> danhSachLop;

        // Các điều kiện đã thêm ở phần Lọc nâng cao
        private class DieuKien
        {
            public bool Hoac;              // true: nối với điều kiện trước bằng HOẶC
            public string Cot, ToanTu, GiaTri;
            public decimal Diem, DenDiem;  // chỉ dùng cho cột Điểm tổng kết
        }
        private List<DieuKien> dieuKiens = new List<DieuKien>();

        public frmRP04KetQuaHocTap()
        {
            InitializeComponent();
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Xóa lọc: bỏ hết điều kiện, đưa các ô về ban đầu
        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            dieuKiens.Clear();
            lblCauTruyVan.Text = "";
            rdoVa.Checked = true;
            cboCot.SelectedIndex = 0;
            cboToanTu.SelectedIndex = 0;
            txtGiaTri.Clear();
            txtGiaTri2.Clear();
        }

        // Mở form: nạp khóa học (có thêm dòng Tất cả khóa học), chưa chọn lớp thì khóa nút Xem
        private void frmRP04KetQuaHocTap_Load(object sender, EventArgs e)
        {
            cboCot.SelectedIndex = 0;
            btnXem.Enabled = false;
            try
            {
                using (var db = new QLTTEntities())
                {
                    db.Database.Connection.ConnectionString = Properties.Settings.Default.QLTTConnectionString;
                    danhSachLop = db.LopHocs.OrderBy(l => l.TenLop).ToList();
                    var khoa = db.KhoaHocs.OrderBy(k => k.TenKhoaHoc).ToList();
                    khoa.Insert(0, new KhoaHoc { TenKhoaHoc = "Tất cả khóa học" });
                    cboKhoaHoc.DataSource = khoa;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Không đọc được danh mục");
            }
        }

        // Chọn khóa học thì ô Lớp chỉ còn lớp của khóa đó (chọn Tất cả thì maKhoa = null, hiện hết)
        private void cboKhoaHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maKhoa = cboKhoaHoc.SelectedValue as string;
            var lop = danhSachLop.Where(l => maKhoa == null || l.MaKhoaHoc == maKhoa).ToList();
            if (lop.Count > 0)
                lop.Insert(0, new LopHoc { TenLop = "Tất cả lớp", TrangThaiBangDiem = "Xem theo từng lớp" });

            cboLop.DataSource = lop;
        }

        // Chọn lớp thì hiện trạng thái bảng điểm, lớp đã chốt thì ghi thêm ngày chốt
        private void cboLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            rvKetQua.Reset();
            var lop = cboLop.SelectedItem as LopHoc;
            btnXem.Enabled = lop != null;
            lblTrangThai.Text = lop == null ? "Chưa có lớp" : lop.TrangThaiBangDiem;
            if (lop != null && lop.TrangThaiBangDiem == "Đã chốt" && lop.NgayChotDiem.HasValue)
                lblTrangThai.Text += lop.NgayChotDiem.Value.ToString(" 'ngày' dd/MM/yyyy");
        }

        // Lọc nâng cao: chọn cột nào thì ô toán tử đổi theo cột đó
        // Điểm thì so sánh lớn nhỏ, Kết quả chỉ có =, Mã HV/Họ tên thì like hoặc =
        private void cboCot_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtGiaTri.Clear();
            cboToanTu.Items.Clear();
            if (cboCot.Text == "Điểm tổng kết")
                cboToanTu.Items.AddRange(new[] { "=", ">=", "<=", ">", "<", "between" });
            else if (cboCot.Text == "Kết quả")
                cboToanTu.Items.Add("=");
            else
                cboToanTu.Items.AddRange(new[] { "like", "=" });
            cboToanTu.SelectedIndex = 0;
        }

        // between cần 2 giá trị nên mới hiện ô thứ hai
        private void cboToanTu_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtGiaTri2.Clear();
            txtGiaTri2.Visible = cboToanTu.Text == "between";
        }

        private bool DocDiem(string chu, out decimal diem)
        {
            return decimal.TryParse(chu.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out diem);
        }

        // Thêm 1 điều kiện, nối với điều kiện trước bằng VÀ/HOẶC. Câu truy vấn hiện ra bên cạnh nút
        private void btnThemDK_Click(object sender, EventArgs e)
        {
            var dk = new DieuKien { Hoac = rdoHoac.Checked, Cot = cboCot.Text, ToanTu = cboToanTu.Text };
            dk.GiaTri = txtGiaTri.Text.Replace("%", "").Trim();
            if (dk.GiaTri == "")
            {
                MessageBox.Show("Vui lòng nhập giá trị cần tìm.");
                return;
            }

            string giaTriHien = "'" + dk.GiaTri + "'";
            if (dk.ToanTu == "like") giaTriHien = "'%" + dk.GiaTri + "%'";
            if (dk.Cot == "Điểm tổng kết")
            {
                bool trongKhoang = dk.ToanTu == "between";
                if (!DocDiem(dk.GiaTri, out dk.Diem) || (trongKhoang && !DocDiem(txtGiaTri2.Text, out dk.DenDiem)))
                {
                    MessageBox.Show("Điểm tổng kết: giá trị phải là số.");
                    return;
                }
                if (trongKhoang && dk.Diem > dk.DenDiem)
                {
                    MessageBox.Show("Giá trị đầu không được lớn hơn giá trị sau.");
                    return;
                }
                giaTriHien = dk.Diem.ToString(CultureInfo.InvariantCulture);
                if (trongKhoang) giaTriHien += " and " + dk.DenDiem.ToString(CultureInfo.InvariantCulture);
            }

            if (dieuKiens.Count > 0)
                lblCauTruyVan.Text += dk.Hoac ? " or " : " and ";
            lblCauTruyVan.Text += "(" + dk.Cot + " " + dk.ToanTu + " " + giaTriHien + ")";
            dieuKiens.Add(dk);
            txtGiaTri.Clear();
            txtGiaTri2.Clear();
        }

        // Nút Xem: lấy học viên đã duyệt của khóa/lớp đang chọn kèm điểm, lọc thêm theo ô nâng cao rồi đổ vào RDLC
        private void btnXem_Click(object sender, EventArgs e)
        {
            string maKhoa = cboKhoaHoc.SelectedValue as string;
            string maLop = cboLop.SelectedValue as string;
            // Đã nhập giá trị mà quên bấm Thêm thì báo
            if (txtGiaTri.Text.Trim() != "")
            {
                MessageBox.Show("Bạn chưa bấm Thêm điều kiện cho giá trị vừa nhập.");
                return;
            }

            rvKetQua.Reset();
            try
            {
                using (var db = new QLTTEntities())
                {
                    db.Database.Connection.ConnectionString = Properties.Settings.Default.QLTTConnectionString;

                    
                    var query = from g in db.GhiDanhs
                                join lop in db.LopHocs on g.MaLop equals lop.MaLop
                                join khoa in db.KhoaHocs on lop.MaKhoaHoc equals khoa.MaKhoaHoc
                                from kq in g.KetQuaHocTaps.DefaultIfEmpty() // DefaultIfEmpty() để giữ học viên mà chưa có điểm
                                where (maKhoa == null || khoa.MaKhoaHoc == maKhoa)
                                   && (maLop == null || g.MaLop == maLop)
                                   && (g.TrangThaiDuyet == "Đã duyệt" || g.TrangThaiDuyet == "Không cần duyệt")
                                orderby g.MaLop, g.MaHV
                                select new
                                {
                                    g.MaLop, g.MaHV, g.HocVien.HoTen, lop.TenLop, khoa.TenKhoaHoc,
                                    TenGiaoVien = lop.GiaoVien.HoTen,
                                    lop.NgayChotDiem, lop.TrangThaiBangDiem, khoa.NguongDiemHoanThanh,
                                    DiemTienDo = g.DiemBaiKiemTras // lấy  điểm tiến độ và thi thử
                                        .Where(d => d.BaiKiemTra.TenBaiKiemTra.Contains("tiến độ"))
                                        .Max(d => (decimal?)d.DiemSo),
                                    DiemThiThu = g.DiemBaiKiemTras
                                        .Where(d => d.BaiKiemTra.TenBaiKiemTra.Contains("thi thử"))
                                        .Max(d => (decimal?)d.DiemSo),
                                    DiemTongKet = (decimal?)kq.DiemTongKet,
                                    KetQua = kq == null ? "Chưa có điểm" :
                                        kq.DiemTongKet >= khoa.NguongDiemHoanThanh ? "Đạt" : "Chưa đạt"
                                };

                    // lấy điều kiện từ advanced
                    // VÀ thì lọc tiếp trên kết quả đang có. HOẶC thì cất kết quả đó lại, lọc lại từ đầu rồi gộp (Union)
                    if (dieuKiens.Count > 0)
                    {
                        var tatCa = query;
                        var ketQua = query.Where(x => false);
                        foreach (DieuKien dk in dieuKiens)
                        {
                            if (dk.Hoac && dk != dieuKiens[0])
                            {
                                ketQua = ketQua.Union(query);
                                query = tatCa;
                            }
                            string giaTri = dk.GiaTri;
                            bool chua = dk.ToanTu == "like";
                            if (dk.Cot == "Mã HV")
                                query = query.Where(x => chua ? x.MaHV.Contains(giaTri) : x.MaHV == giaTri);
                            else if (dk.Cot == "Họ tên")
                                query = query.Where(x => chua ? x.HoTen.Contains(giaTri) : x.HoTen == giaTri);
                            else if (dk.Cot == "Kết quả")
                                query = query.Where(x => x.KetQua == giaTri);
                            else if (dk.Cot == "Điểm tổng kết")
                            {
                                decimal diem = dk.Diem, denDiem = dk.DenDiem;
                                switch (dk.ToanTu)
                                {
                                    case ">=": query = query.Where(x => x.DiemTongKet >= diem); break;
                                    case "<=": query = query.Where(x => x.DiemTongKet <= diem); break;
                                    case ">": query = query.Where(x => x.DiemTongKet > diem); break;
                                    case "<": query = query.Where(x => x.DiemTongKet < diem); break;
                                    case "=": query = query.Where(x => x.DiemTongKet == diem); break;
                                    case "between": query = query.Where(x => x.DiemTongKet >= diem && x.DiemTongKet <= denDiem); break;
                                }
                            }
                        }
                        query = ketQua.Union(query).OrderBy(x => x.MaLop).ThenBy(x => x.MaHV);
                    }

                    var ds = query.ToList(); // ktra nếu rỗng
                    if (ds.Count == 0)
                    {
                        MessageBox.Show("Không có học viên phù hợp.");
                        return;
                    }

                    // Gắn mẫu RP04KetQuaHocTap.rdlc, tên nguồn dữ liệu dsR04 phải trùng với tên trong rdlc
                    var report = rvKetQua.LocalReport;
                    report.ReportEmbeddedResource = GetType().Namespace + ".RP04KetQuaHocTap.rdlc";
                    report.DataSources.Add(new ReportDataSource("dsR04", ds));
                    rvKetQua.RefreshReport();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Không thể xem báo cáo");
            }
        }
    }
}
