using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FINAL_DESKTOP.Common;

namespace FINAL_DESKTOP.Modules.HocTap
{
    // 9.5 Nhận xét học viên + 9.2 Đề xuất khóa học tiếp theo
    public partial class FrmNhanXet : Form
    {
        private readonly HocTapService dv;
        private readonly ThongTinNhanXet tt;

        private class KhoaChon
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
        }

        public FrmNhanXet()
        {
            InitializeComponent();
        }

        public FrmNhanXet(HocTapService dv, ThongTinNhanXet tt) : this()
        {
            this.dv = dv;
            this.tt = tt;
        }

        private void FrmNhanXet_Load(object sender, EventArgs e)
        {
            if (dv == null) return;
            GiaoDien.NutChinh(btnLuu);
            GiaoDien.NutPhu(btnHuy);

            lblHocVien.Text = tt.HocVien;
            lblKetQua.Text = tt.KetQua;
            txtDiemManh.Text = tt.DiemManh;
            txtDiemYeu.Text = tt.DiemYeu;

            var khoa = new List<KhoaChon> { new KhoaChon { Ma = "", Ten = "(Không đề xuất)" } };
            khoa.AddRange(dv.LayKhoaHoc().Select(k => new KhoaChon { Ma = k.MaKhoaHoc, Ten = k.MaKhoaHoc + " - " + k.TenKhoaHoc }));
            cboKhoaDeXuat.DisplayMember = "Ten";
            cboKhoaDeXuat.ValueMember = "Ma";
            cboKhoaDeXuat.DataSource = khoa;
            cboKhoaDeXuat.SelectedValue = tt.MaKhoaHocDeXuat ?? "";

            // nhân viên tư vấn chỉ được chọn khóa đề xuất
            txtDiemManh.ReadOnly = txtDiemYeu.ReadOnly = !tt.DuocNhanXet;
            cboKhoaDeXuat.Enabled = tt.DuocDeXuat;
            btnLuu.Enabled = tt.DuocNhanXet || tt.DuocDeXuat;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                dv.LuuNhanXet(tt.MaGhiDanh, txtDiemManh.Text, txtDiemYeu.Text, cboKhoaDeXuat.SelectedValue as string);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                GiaoDien.BaoLoi(ex is InvalidOperationException ? ex.Message : "Không lưu được nhận xét. Vui lòng thử lại.");
            }
        }
    }
}
