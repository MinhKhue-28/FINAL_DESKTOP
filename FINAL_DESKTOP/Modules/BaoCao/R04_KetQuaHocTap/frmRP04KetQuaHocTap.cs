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

        public frmRP04KetQuaHocTap()
        {
            InitializeComponent();
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Xóa lọc: đưa ô Cột về mục đầu, ô toán tử với giá trị tự xóa theo
        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            cboCot.SelectedIndex = 0;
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
        // Điểm thì so sánh lớn nhỏ, Kết quả chỉ có =, Mã HV/Họ tên thì Chứa hoặc =
        private void cboCot_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtGiaTri.Clear();
            cboToanTu.Items.Clear();
            if (cboCot.Text == "Điểm tổng kết")
                cboToanTu.Items.AddRange(new[] { ">=", "<=", "=", ">", "<" });
            else if (cboCot.Text == "Kết quả")
                cboToanTu.Items.Add("=");
            else if (cboCot.Text == "Mã HV" || cboCot.Text == "Họ tên")
                cboToanTu.Items.AddRange(new[] { "Chứa", "=" });

            cboToanTu.Enabled = txtGiaTri.Enabled = cboToanTu.Items.Count > 0;
            if (cboToanTu.Enabled)
                cboToanTu.SelectedIndex = 0;
        }

        // Nút Xem: lấy học viên đã duyệt của khóa/lớp đang chọn kèm điểm, lọc thêm theo ô nâng cao rồi đổ vào RDLC
        private void btnXem_Click(object sender, EventArgs e)
        {
            string maKhoa = cboKhoaHoc.SelectedValue as string;
            string maLop = cboLop.SelectedValue as string;
            string giaTri = txtGiaTri.Text.Trim();
            // Có chọn lọc nâng cao mà chưa nhập giá trị thì báo
            if (txtGiaTri.Enabled && giaTri == "")
            {
                MessageBox.Show("Vui lòng nhập giá trị cần tìm.");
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
                    bool chua = cboToanTu.Text == "Chứa";
                    if (cboCot.Text == "Mã HV")
                        query = query.Where(x => chua ? x.MaHV.Contains(giaTri) : x.MaHV == giaTri);
                    else if (cboCot.Text == "Họ tên")
                        query = query.Where(x => chua ? x.HoTen.Contains(giaTri) : x.HoTen == giaTri);
                    else if (cboCot.Text == "Kết quả")
                        query = query.Where(x => x.KetQua == giaTri);
                    else if (cboCot.Text == "Điểm tổng kết")
                    {
                        decimal diem = decimal.Parse(giaTri.Replace(',', '.'), CultureInfo.InvariantCulture);
                        switch (cboToanTu.Text)
                        {
                            case ">=": query = query.Where(x => x.DiemTongKet >= diem); break;
                            case "<=": query = query.Where(x => x.DiemTongKet <= diem); break;
                            case ">": query = query.Where(x => x.DiemTongKet > diem); break;
                            case "<": query = query.Where(x => x.DiemTongKet < diem); break;
                            case "=": query = query.Where(x => x.DiemTongKet == diem); break;
                        }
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
