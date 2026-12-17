namespace FINAL_DESKTOP.Modules.HocTap.GUI
{
    partial class ucHocTap
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.tabHocTap = new System.Windows.Forms.TabControl();
            this.tpDiemDanh = new System.Windows.Forms.TabPage();
            this.lblLopDD = new System.Windows.Forms.Label();
            this.cboLopDD = new System.Windows.Forms.ComboBox();
            this.lblBuoi = new System.Windows.Forms.Label();
            this.cboBuoi = new System.Windows.Forms.ComboBox();
            this.lblThongTinBuoi = new System.Windows.Forms.Label();
            this.dgvDiemDanh = new System.Windows.Forms.DataGridView();
            this.lblTongDD = new System.Windows.Forms.Label();
            this.btnTatCaCoMat = new System.Windows.Forms.Button();
            this.btnLuuDiemDanh = new System.Windows.Forms.Button();
            this.tpChuyenCan = new System.Windows.Forms.TabPage();
            this.lblLopCC = new System.Windows.Forms.Label();
            this.cboLopCC = new System.Windows.Forms.ComboBox();
            this.lblQuyTacCC = new System.Windows.Forms.Label();
            this.dgvChuyenCan = new System.Windows.Forms.DataGridView();
            this.lblTongCC = new System.Windows.Forms.Label();
            this.tpKetQua = new System.Windows.Forms.TabPage();
            this.lblLopKQ = new System.Windows.Forms.Label();
            this.cboLopKQ = new System.Windows.Forms.ComboBox();
            this.lblTrangThaiBD = new System.Windows.Forms.Label();
            this.dgvDiem = new System.Windows.Forms.DataGridView();
            this.lblHuongDanKQ = new System.Windows.Forms.Label();
            this.btnNhanXet = new System.Windows.Forms.Button();
            this.btnMoKhoa = new System.Windows.Forms.Button();
            this.btnChotBangDiem = new System.Windows.Forms.Button();
            this.btnLuuDiem = new System.Windows.Forms.Button();
            this.tabHocTap.SuspendLayout();
            this.tpDiemDanh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiemDanh)).BeginInit();
            this.tpChuyenCan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChuyenCan)).BeginInit();
            this.tpKetQua.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).BeginInit();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblTieuDe.Location = new System.Drawing.Point(16, 10);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(117, 37);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "HỌC TẬP";
            //
            // tabHocTap
            //
            this.tabHocTap.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabHocTap.Controls.Add(this.tpDiemDanh);
            this.tabHocTap.Controls.Add(this.tpChuyenCan);
            this.tabHocTap.Controls.Add(this.tpKetQua);
            this.tabHocTap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabHocTap.Location = new System.Drawing.Point(16, 54);
            this.tabHocTap.Name = "tabHocTap";
            this.tabHocTap.Padding = new System.Drawing.Point(14, 5);
            this.tabHocTap.SelectedIndex = 0;
            this.tabHocTap.Size = new System.Drawing.Size(968, 560);
            this.tabHocTap.TabIndex = 1;
            this.tabHocTap.SelectedIndexChanged += new System.EventHandler(this.tabHocTap_SelectedIndexChanged);
            //
            // tpDiemDanh
            //
            this.tpDiemDanh.BackColor = System.Drawing.Color.White;
            this.tpDiemDanh.Controls.Add(this.lblLopDD);
            this.tpDiemDanh.Controls.Add(this.cboLopDD);
            this.tpDiemDanh.Controls.Add(this.lblBuoi);
            this.tpDiemDanh.Controls.Add(this.cboBuoi);
            this.tpDiemDanh.Controls.Add(this.lblThongTinBuoi);
            this.tpDiemDanh.Controls.Add(this.dgvDiemDanh);
            this.tpDiemDanh.Controls.Add(this.lblTongDD);
            this.tpDiemDanh.Controls.Add(this.btnTatCaCoMat);
            this.tpDiemDanh.Controls.Add(this.btnLuuDiemDanh);
            this.tpDiemDanh.Location = new System.Drawing.Point(4, 35);
            this.tpDiemDanh.Name = "tpDiemDanh";
            this.tpDiemDanh.Padding = new System.Windows.Forms.Padding(3);
            this.tpDiemDanh.Size = new System.Drawing.Size(960, 521);
            this.tpDiemDanh.TabIndex = 0;
            this.tpDiemDanh.Text = "Điểm danh";
            //
            // lblLopDD
            //
            this.lblLopDD.AutoSize = true;
            this.lblLopDD.Location = new System.Drawing.Point(12, 17);
            this.lblLopDD.Name = "lblLopDD";
            this.lblLopDD.Size = new System.Drawing.Size(32, 23);
            this.lblLopDD.TabIndex = 0;
            this.lblLopDD.Text = "Lớp";
            //
            // cboLopDD
            //
            this.cboLopDD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLopDD.Location = new System.Drawing.Point(56, 13);
            this.cboLopDD.Name = "cboLopDD";
            this.cboLopDD.Size = new System.Drawing.Size(330, 31);
            this.cboLopDD.TabIndex = 1;
            this.cboLopDD.SelectedIndexChanged += new System.EventHandler(this.cboLopDD_SelectedIndexChanged);
            //
            // lblBuoi
            //
            this.lblBuoi.AutoSize = true;
            this.lblBuoi.Location = new System.Drawing.Point(404, 17);
            this.lblBuoi.Name = "lblBuoi";
            this.lblBuoi.Size = new System.Drawing.Size(42, 23);
            this.lblBuoi.TabIndex = 2;
            this.lblBuoi.Text = "Buổi";
            //
            // cboBuoi
            //
            this.cboBuoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuoi.Location = new System.Drawing.Point(456, 13);
            this.cboBuoi.Name = "cboBuoi";
            this.cboBuoi.Size = new System.Drawing.Size(490, 31);
            this.cboBuoi.TabIndex = 3;
            this.cboBuoi.SelectedIndexChanged += new System.EventHandler(this.cboBuoi_SelectedIndexChanged);
            //
            // lblThongTinBuoi
            //
            this.lblThongTinBuoi.AutoSize = true;
            this.lblThongTinBuoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(47)))), ((int)(((byte)(86)))));
            this.lblThongTinBuoi.Location = new System.Drawing.Point(12, 54);
            this.lblThongTinBuoi.Name = "lblThongTinBuoi";
            this.lblThongTinBuoi.Size = new System.Drawing.Size(0, 23);
            this.lblThongTinBuoi.TabIndex = 4;
            //
            // dgvDiemDanh
            //
            this.dgvDiemDanh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDiemDanh.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvDiemDanh.Location = new System.Drawing.Point(12, 84);
            this.dgvDiemDanh.Name = "dgvDiemDanh";
            this.dgvDiemDanh.Size = new System.Drawing.Size(934, 374);
            this.dgvDiemDanh.TabIndex = 5;
            this.dgvDiemDanh.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvDiemDanh_CurrentCellDirtyStateChanged);
            this.dgvDiemDanh.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiemDanh_CellValueChanged);
            //
            // lblTongDD
            //
            this.lblTongDD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTongDD.AutoSize = true;
            this.lblTongDD.Location = new System.Drawing.Point(12, 476);
            this.lblTongDD.Name = "lblTongDD";
            this.lblTongDD.Size = new System.Drawing.Size(0, 23);
            this.lblTongDD.TabIndex = 6;
            //
            // btnTatCaCoMat
            //
            this.btnTatCaCoMat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTatCaCoMat.Location = new System.Drawing.Point(666, 468);
            this.btnTatCaCoMat.Name = "btnTatCaCoMat";
            this.btnTatCaCoMat.Size = new System.Drawing.Size(150, 40);
            this.btnTatCaCoMat.TabIndex = 7;
            this.btnTatCaCoMat.Text = "Tất cả có mặt";
            this.btnTatCaCoMat.Click += new System.EventHandler(this.btnTatCaCoMat_Click);
            //
            // btnLuuDiemDanh
            //
            this.btnLuuDiemDanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuDiemDanh.Location = new System.Drawing.Point(826, 468);
            this.btnLuuDiemDanh.Name = "btnLuuDiemDanh";
            this.btnLuuDiemDanh.Size = new System.Drawing.Size(120, 40);
            this.btnLuuDiemDanh.TabIndex = 8;
            this.btnLuuDiemDanh.Text = "Lưu";
            this.btnLuuDiemDanh.Click += new System.EventHandler(this.btnLuuDiemDanh_Click);
            //
            // tpChuyenCan
            //
            this.tpChuyenCan.BackColor = System.Drawing.Color.White;
            this.tpChuyenCan.Controls.Add(this.lblLopCC);
            this.tpChuyenCan.Controls.Add(this.cboLopCC);
            this.tpChuyenCan.Controls.Add(this.lblQuyTacCC);
            this.tpChuyenCan.Controls.Add(this.dgvChuyenCan);
            this.tpChuyenCan.Controls.Add(this.lblTongCC);
            this.tpChuyenCan.Location = new System.Drawing.Point(4, 35);
            this.tpChuyenCan.Name = "tpChuyenCan";
            this.tpChuyenCan.Padding = new System.Windows.Forms.Padding(3);
            this.tpChuyenCan.Size = new System.Drawing.Size(960, 521);
            this.tpChuyenCan.TabIndex = 1;
            this.tpChuyenCan.Text = "Theo dõi chuyên cần";
            //
            // lblLopCC
            //
            this.lblLopCC.AutoSize = true;
            this.lblLopCC.Location = new System.Drawing.Point(12, 17);
            this.lblLopCC.Name = "lblLopCC";
            this.lblLopCC.Size = new System.Drawing.Size(32, 23);
            this.lblLopCC.TabIndex = 0;
            this.lblLopCC.Text = "Lớp";
            //
            // cboLopCC
            //
            this.cboLopCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLopCC.Location = new System.Drawing.Point(56, 13);
            this.cboLopCC.Name = "cboLopCC";
            this.cboLopCC.Size = new System.Drawing.Size(330, 31);
            this.cboLopCC.TabIndex = 1;
            this.cboLopCC.SelectedIndexChanged += new System.EventHandler(this.cboLopCC_SelectedIndexChanged);
            //
            // lblQuyTacCC
            //
            this.lblQuyTacCC.AutoSize = true;
            this.lblQuyTacCC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(38)))), ((int)(((byte)(60)))));
            this.lblQuyTacCC.Location = new System.Drawing.Point(404, 17);
            this.lblQuyTacCC.Name = "lblQuyTacCC";
            this.lblQuyTacCC.Size = new System.Drawing.Size(446, 23);
            this.lblQuyTacCC.TabIndex = 2;
            this.lblQuyTacCC.Text = "Cảnh báo khi tỷ lệ dưới 80% hoặc vắng 3 buổi liên tiếp";
            //
            // dgvChuyenCan
            //
            this.dgvChuyenCan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvChuyenCan.Location = new System.Drawing.Point(12, 56);
            this.dgvChuyenCan.Name = "dgvChuyenCan";
            this.dgvChuyenCan.ReadOnly = true;
            this.dgvChuyenCan.Size = new System.Drawing.Size(934, 410);
            this.dgvChuyenCan.TabIndex = 3;
            //
            // lblTongCC
            //
            this.lblTongCC.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTongCC.AutoSize = true;
            this.lblTongCC.Location = new System.Drawing.Point(12, 478);
            this.lblTongCC.Name = "lblTongCC";
            this.lblTongCC.Size = new System.Drawing.Size(0, 23);
            this.lblTongCC.TabIndex = 4;
            //
            // tpKetQua
            //
            this.tpKetQua.BackColor = System.Drawing.Color.White;
            this.tpKetQua.Controls.Add(this.lblLopKQ);
            this.tpKetQua.Controls.Add(this.cboLopKQ);
            this.tpKetQua.Controls.Add(this.lblTrangThaiBD);
            this.tpKetQua.Controls.Add(this.dgvDiem);
            this.tpKetQua.Controls.Add(this.lblHuongDanKQ);
            this.tpKetQua.Controls.Add(this.btnNhanXet);
            this.tpKetQua.Controls.Add(this.btnMoKhoa);
            this.tpKetQua.Controls.Add(this.btnChotBangDiem);
            this.tpKetQua.Controls.Add(this.btnLuuDiem);
            this.tpKetQua.Location = new System.Drawing.Point(4, 35);
            this.tpKetQua.Name = "tpKetQua";
            this.tpKetQua.Padding = new System.Windows.Forms.Padding(3);
            this.tpKetQua.Size = new System.Drawing.Size(960, 521);
            this.tpKetQua.TabIndex = 2;
            this.tpKetQua.Text = "Kết quả học tập";
            //
            // lblLopKQ
            //
            this.lblLopKQ.AutoSize = true;
            this.lblLopKQ.Location = new System.Drawing.Point(12, 17);
            this.lblLopKQ.Name = "lblLopKQ";
            this.lblLopKQ.Size = new System.Drawing.Size(32, 23);
            this.lblLopKQ.TabIndex = 0;
            this.lblLopKQ.Text = "Lớp";
            //
            // cboLopKQ
            //
            this.cboLopKQ.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLopKQ.Location = new System.Drawing.Point(56, 13);
            this.cboLopKQ.Name = "cboLopKQ";
            this.cboLopKQ.Size = new System.Drawing.Size(330, 31);
            this.cboLopKQ.TabIndex = 1;
            this.cboLopKQ.SelectedIndexChanged += new System.EventHandler(this.cboLopKQ_SelectedIndexChanged);
            //
            // lblTrangThaiBD
            //
            this.lblTrangThaiBD.AutoSize = true;
            this.lblTrangThaiBD.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrangThaiBD.Location = new System.Drawing.Point(404, 17);
            this.lblTrangThaiBD.Name = "lblTrangThaiBD";
            this.lblTrangThaiBD.Size = new System.Drawing.Size(0, 23);
            this.lblTrangThaiBD.TabIndex = 2;
            //
            // dgvDiem
            //
            this.dgvDiem.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDiem.Location = new System.Drawing.Point(12, 56);
            this.dgvDiem.Name = "dgvDiem";
            this.dgvDiem.Size = new System.Drawing.Size(934, 372);
            this.dgvDiem.TabIndex = 3;
            this.dgvDiem.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvDiem_CellValidating);
            this.dgvDiem.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiem_CellEndEdit);
            //
            // lblHuongDanKQ
            //
            this.lblHuongDanKQ.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblHuongDanKQ.AutoSize = true;
            this.lblHuongDanKQ.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(47)))), ((int)(((byte)(86)))));
            this.lblHuongDanKQ.Location = new System.Drawing.Point(12, 438);
            this.lblHuongDanKQ.Name = "lblHuongDanKQ";
            this.lblHuongDanKQ.Size = new System.Drawing.Size(0, 23);
            this.lblHuongDanKQ.TabIndex = 4;
            //
            // btnNhanXet
            //
            this.btnNhanXet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNhanXet.Location = new System.Drawing.Point(12, 468);
            this.btnNhanXet.Name = "btnNhanXet";
            this.btnNhanXet.Size = new System.Drawing.Size(200, 40);
            this.btnNhanXet.TabIndex = 5;
            this.btnNhanXet.Text = "Nhận xét / Đề xuất khóa";
            this.btnNhanXet.Click += new System.EventHandler(this.btnNhanXet_Click);
            //
            // btnMoKhoa
            //
            this.btnMoKhoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMoKhoa.Location = new System.Drawing.Point(506, 468);
            this.btnMoKhoa.Name = "btnMoKhoa";
            this.btnMoKhoa.Size = new System.Drawing.Size(150, 40);
            this.btnMoKhoa.TabIndex = 6;
            this.btnMoKhoa.Text = "Mở khóa bảng điểm";
            this.btnMoKhoa.Click += new System.EventHandler(this.btnMoKhoa_Click);
            //
            // btnChotBangDiem
            //
            this.btnChotBangDiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChotBangDiem.Location = new System.Drawing.Point(666, 468);
            this.btnChotBangDiem.Name = "btnChotBangDiem";
            this.btnChotBangDiem.Size = new System.Drawing.Size(150, 40);
            this.btnChotBangDiem.TabIndex = 7;
            this.btnChotBangDiem.Text = "Chốt bảng điểm";
            this.btnChotBangDiem.Click += new System.EventHandler(this.btnChotBangDiem_Click);
            //
            // btnLuuDiem
            //
            this.btnLuuDiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuDiem.Location = new System.Drawing.Point(826, 468);
            this.btnLuuDiem.Name = "btnLuuDiem";
            this.btnLuuDiem.Size = new System.Drawing.Size(120, 40);
            this.btnLuuDiem.TabIndex = 8;
            this.btnLuuDiem.Text = "Lưu điểm";
            this.btnLuuDiem.Click += new System.EventHandler(this.btnLuuDiem_Click);
            //
            // ucHocTap
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.tabHocTap);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucHocTap";
            this.Size = new System.Drawing.Size(1000, 625);
            this.Load += new System.EventHandler(this.ucHocTap_Load);
            this.tabHocTap.ResumeLayout(false);
            this.tpDiemDanh.ResumeLayout(false);
            this.tpDiemDanh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiemDanh)).EndInit();
            this.tpChuyenCan.ResumeLayout(false);
            this.tpChuyenCan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChuyenCan)).EndInit();
            this.tpKetQua.ResumeLayout(false);
            this.tpKetQua.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TabControl tabHocTap;
        private System.Windows.Forms.TabPage tpDiemDanh;
        private System.Windows.Forms.Label lblLopDD;
        private System.Windows.Forms.ComboBox cboLopDD;
        private System.Windows.Forms.Label lblBuoi;
        private System.Windows.Forms.ComboBox cboBuoi;
        private System.Windows.Forms.Label lblThongTinBuoi;
        private System.Windows.Forms.DataGridView dgvDiemDanh;
        private System.Windows.Forms.Label lblTongDD;
        private System.Windows.Forms.Button btnTatCaCoMat;
        private System.Windows.Forms.Button btnLuuDiemDanh;
        private System.Windows.Forms.TabPage tpChuyenCan;
        private System.Windows.Forms.Label lblLopCC;
        private System.Windows.Forms.ComboBox cboLopCC;
        private System.Windows.Forms.Label lblQuyTacCC;
        private System.Windows.Forms.DataGridView dgvChuyenCan;
        private System.Windows.Forms.Label lblTongCC;
        private System.Windows.Forms.TabPage tpKetQua;
        private System.Windows.Forms.Label lblLopKQ;
        private System.Windows.Forms.ComboBox cboLopKQ;
        private System.Windows.Forms.Label lblTrangThaiBD;
        private System.Windows.Forms.DataGridView dgvDiem;
        private System.Windows.Forms.Label lblHuongDanKQ;
        private System.Windows.Forms.Button btnNhanXet;
        private System.Windows.Forms.Button btnMoKhoa;
        private System.Windows.Forms.Button btnChotBangDiem;
        private System.Windows.Forms.Button btnLuuDiem;
    }
}
