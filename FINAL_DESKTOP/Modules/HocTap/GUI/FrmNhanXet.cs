using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;
using FINAL_DESKTOP.Modules.HocTap.BLL;
using FINAL_DESKTOP.Modules.HocTap.DTO;

namespace FINAL_DESKTOP.Modules.HocTap.GUI
{
    // UC09 - 9.5 Nhận xét học viên (giáo viên) + 9.2 Đề xuất khóa học tiếp theo (giáo viên, tư vấn)
    public partial class FrmNhanXet : Form
    {
        HocTapBLL bll;
        NhanXetDTO nx;

        public FrmNhanXet()
        {
            InitializeComponent();
        }

        public FrmNhanXet(HocTapBLL bll, NhanXetDTO nx) : this()
        {
            this.bll = bll;
            this.nx = nx;
        }

        private void FrmNhanXet_Load(object sender, EventArgs e)
        {
            if (bll == null) return;   // đang mở trong Designer
            GiaoDien.NutChinh(btnLuu);
            GiaoDien.NutPhu(btnHuy);

            // Thông tin học viên và nhận xét đã lưu (nếu có)
            lblHocVien.Text = nx.HocVien;
            lblKetQua.Text = nx.KetQua;
            txtDiemManh.Text = nx.DiemManh;
            txtDiemYeu.Text = nx.DiemYeu;

            // ComboBox khóa đề xuất: dòng đầu là "(Không đề xuất)"
            try
            {
                List<MucChon> dsKhoa = new List<MucChon>();
                dsKhoa.Add(new MucChon { Ma = "", Ten = "(Không đề xuất)" });
                dsKhoa.AddRange(bll.LayKhoaHoc());
                cboKhoaDeXuat.DisplayMember = "Ten";
                cboKhoaDeXuat.ValueMember = "Ma";
                cboKhoaDeXuat.DataSource = dsKhoa;
                if (nx.MaKhoaHocDeXuat != null) cboKhoaDeXuat.SelectedValue = nx.MaKhoaHocDeXuat.Trim();
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }

            // Phân quyền: nhân viên tư vấn chỉ được chọn khóa đề xuất, không sửa nhận xét
            bool duocNhanXet = bll.DuocNhanXet(nx);
            bool duocDeXuat = bll.DuocDeXuat(nx);
            txtDiemManh.ReadOnly = !duocNhanXet;
            txtDiemYeu.ReadOnly = !duocNhanXet;
            cboKhoaDeXuat.Enabled = duocDeXuat;
            btnLuu.Enabled = duocDeXuat;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maKhoa = "";
                if (cboKhoaDeXuat.SelectedValue != null) maKhoa = cboKhoaDeXuat.SelectedValue.ToString();
                bll.LuuNhanXet(nx.MaGhiDanh, txtDiemManh.Text, txtDiemYeu.Text, maKhoa);
                GiaoDien.ThongBao("Lưu nhận xét thành công!");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(ex);
            }
        }
    }
}
