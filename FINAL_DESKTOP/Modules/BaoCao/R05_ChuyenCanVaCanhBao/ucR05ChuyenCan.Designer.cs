namespace FINAL_DESKTOP.Modules.BaoCao.R05_ChuyenCanVaCanhBao
{
    partial class ucR05ChuyenCan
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
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.chkChiCanhBao = new System.Windows.Forms.CheckBox();
            this.grpNangCao = new System.Windows.Forms.GroupBox();
            this.lblDieuKien = new System.Windows.Forms.Label();
            this.cboCot = new System.Windows.Forms.ComboBox();
            this.cboToanTu = new System.Windows.Forms.ComboBox();
            this.txtGiaTri = new System.Windows.Forms.TextBox();
            this.txtGiaTri2 = new System.Windows.Forms.TextBox();
            this.lblKetHop = new System.Windows.Forms.Label();
            this.rdoVa = new System.Windows.Forms.RadioButton();
            this.rdoHoac = new System.Windows.Forms.RadioButton();
            this.btnThemDK = new System.Windows.Forms.Button();
            this.lblCauTruyVan = new System.Windows.Forms.Label();
            this.btnXem = new System.Windows.Forms.Button();
            this.btnXoaLoc = new System.Windows.Forms.Button();
            this.rvBaoCao = new Microsoft.Reporting.WinForms.ReportViewer();
            this.grpLoc.SuspendLayout();
            this.grpNangCao.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpLoc
            // 
            this.grpLoc.Controls.Add(this.lblLop);
            this.grpLoc.Controls.Add(this.cboLop);
            this.grpLoc.Controls.Add(this.lblTuNgay);
            this.grpLoc.Controls.Add(this.dtpTuNgay);
            this.grpLoc.Controls.Add(this.lblDenNgay);
            this.grpLoc.Controls.Add(this.dtpDenNgay);
            this.grpLoc.Controls.Add(this.chkChiCanhBao);
            this.grpLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLoc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpLoc.ForeColor = System.Drawing.Color.Black;
            this.grpLoc.Location = new System.Drawing.Point(6, 6);
            this.grpLoc.Size = new System.Drawing.Size(1048, 66);
            this.grpLoc.TabStop = false;
            this.grpLoc.Text = "Điều kiện lọc";
            this.grpLoc.Name = "grpLoc";
            // 
            // lblLop
            // 
            this.lblLop.AutoSize = true;
            this.lblLop.Location = new System.Drawing.Point(12, 30);
            this.lblLop.Text = "Lớp:";
            this.lblLop.Name = "lblLop";
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.FormattingEnabled = true;
            this.cboLop.Location = new System.Drawing.Point(60, 27);
            this.cboLop.Size = new System.Drawing.Size(330, 25);
            this.cboLop.Name = "cboLop";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(410, 30);
            this.lblTuNgay.Text = "Từ ngày:";
            this.lblTuNgay.Name = "lblTuNgay";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(475, 27);
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 25);
            this.dtpTuNgay.Name = "dtpTuNgay";
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(620, 30);
            this.lblDenNgay.Text = "Đến ngày:";
            this.lblDenNgay.Name = "lblDenNgay";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(693, 27);
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 25);
            this.dtpDenNgay.Name = "dtpDenNgay";
            // 
            // chkChiCanhBao
            // 
            this.chkChiCanhBao.AutoSize = true;
            this.chkChiCanhBao.Location = new System.Drawing.Point(838, 29);
            this.chkChiCanhBao.Text = "Chỉ hiện HV bị cảnh báo";
            this.chkChiCanhBao.UseVisualStyleBackColor = true;
            this.chkChiCanhBao.Name = "chkChiCanhBao";
            // 
            // grpNangCao
            // 
            this.grpNangCao.Controls.Add(this.lblDieuKien);
            this.grpNangCao.Controls.Add(this.cboCot);
            this.grpNangCao.Controls.Add(this.cboToanTu);
            this.grpNangCao.Controls.Add(this.txtGiaTri);
            this.grpNangCao.Controls.Add(this.txtGiaTri2);
            this.grpNangCao.Controls.Add(this.lblKetHop);
            this.grpNangCao.Controls.Add(this.rdoVa);
            this.grpNangCao.Controls.Add(this.rdoHoac);
            this.grpNangCao.Controls.Add(this.btnThemDK);
            this.grpNangCao.Controls.Add(this.lblCauTruyVan);
            this.grpNangCao.Controls.Add(this.btnXem);
            this.grpNangCao.Controls.Add(this.btnXoaLoc);
            this.grpNangCao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpNangCao.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpNangCao.ForeColor = System.Drawing.Color.Black;
            this.grpNangCao.Location = new System.Drawing.Point(6, 76);
            this.grpNangCao.Size = new System.Drawing.Size(1048, 100);
            this.grpNangCao.TabStop = false;
            this.grpNangCao.Text = "Lọc nâng cao";
            this.grpNangCao.Name = "grpNangCao";
            // 
            // lblDieuKien
            // 
            this.lblDieuKien.AutoSize = true;
            this.lblDieuKien.Location = new System.Drawing.Point(12, 30);
            this.lblDieuKien.Text = "Điều kiện:";
            this.lblDieuKien.Name = "lblDieuKien";
            // 
            // cboCot
            // 
            this.cboCot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCot.FormattingEnabled = true;
            this.cboCot.Items.AddRange(new object[] {
            "Họ tên",
            "Tỷ lệ có mặt (%)",
            "Số buổi vắng",
            "Vắng liên tiếp"});
            this.cboCot.Location = new System.Drawing.Point(100, 27);
            this.cboCot.Size = new System.Drawing.Size(170, 25);
            this.cboCot.Name = "cboCot";
            // 
            // cboToanTu
            // 
            this.cboToanTu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToanTu.FormattingEnabled = true;
            this.cboToanTu.Items.AddRange(new object[] {
            "like",
            "=",
            ">=",
            "<=",
            ">",
            "<",
            "between"});
            this.cboToanTu.Location = new System.Drawing.Point(280, 27);
            this.cboToanTu.Size = new System.Drawing.Size(80, 25);
            this.cboToanTu.SelectedIndexChanged += new System.EventHandler(this.cboToanTu_SelectedIndexChanged);
            this.cboToanTu.Name = "cboToanTu";
            // 
            // txtGiaTri
            // 
            this.txtGiaTri.Location = new System.Drawing.Point(370, 27);
            this.txtGiaTri.Size = new System.Drawing.Size(110, 25);
            this.txtGiaTri.Name = "txtGiaTri";
            // 
            // txtGiaTri2
            // 
            this.txtGiaTri2.Location = new System.Drawing.Point(486, 27);
            this.txtGiaTri2.Size = new System.Drawing.Size(90, 25);
            this.txtGiaTri2.Visible = false;
            this.txtGiaTri2.Name = "txtGiaTri2";
            // 
            // lblKetHop
            // 
            this.lblKetHop.AutoSize = true;
            this.lblKetHop.Location = new System.Drawing.Point(590, 30);
            this.lblKetHop.Text = "Kết hợp:";
            this.lblKetHop.Name = "lblKetHop";
            // 
            // rdoVa
            // 
            this.rdoVa.Checked = true;
            this.rdoVa.Location = new System.Drawing.Point(655, 28);
            this.rdoVa.Size = new System.Drawing.Size(50, 24);
            this.rdoVa.TabStop = true;
            this.rdoVa.Text = "VÀ";
            this.rdoVa.Name = "rdoVa";
            // 
            // rdoHoac
            // 
            this.rdoHoac.Location = new System.Drawing.Point(710, 28);
            this.rdoHoac.Size = new System.Drawing.Size(75, 24);
            this.rdoHoac.Text = "HOẶC";
            this.rdoHoac.Name = "rdoHoac";
            // 
            // btnThemDK
            // 
            this.btnThemDK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnThemDK.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemDK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnThemDK.Location = new System.Drawing.Point(100, 59);
            this.btnThemDK.Size = new System.Drawing.Size(150, 32);
            this.btnThemDK.Text = "+ Thêm điều kiện";
            this.btnThemDK.UseVisualStyleBackColor = false;
            this.btnThemDK.Click += new System.EventHandler(this.btnThemDK_Click);
            this.btnThemDK.Name = "btnThemDK";
            // 
            // lblCauTruyVan
            // 
            this.lblCauTruyVan.AutoEllipsis = true;
            this.lblCauTruyVan.Location = new System.Drawing.Point(260, 58);
            this.lblCauTruyVan.Size = new System.Drawing.Size(545, 36);
            this.lblCauTruyVan.Text = "";
            this.lblCauTruyVan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCauTruyVan.Name = "lblCauTruyVan";
            // 
            // btnXem
            // 
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.Location = new System.Drawing.Point(820, 24);
            this.btnXem.Size = new System.Drawing.Size(140, 34);
            this.btnXem.Text = "Xem báo cáo";
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            this.btnXem.Name = "btnXem";
            // 
            // btnXoaLoc
            // 
            this.btnXoaLoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnXoaLoc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnXoaLoc.Location = new System.Drawing.Point(820, 60);
            this.btnXoaLoc.Size = new System.Drawing.Size(140, 34);
            this.btnXoaLoc.Text = "Xóa lọc";
            this.btnXoaLoc.UseVisualStyleBackColor = false;
            this.btnXoaLoc.Click += new System.EventHandler(this.btnXoaLoc_Click);
            this.btnXoaLoc.Name = "btnXoaLoc";
            // 
            // rvBaoCao
            // 
            this.rvBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.rvBaoCao.Location = new System.Drawing.Point(6, 182);
            this.rvBaoCao.Size = new System.Drawing.Size(1048, 532);
            this.rvBaoCao.Name = "rvBaoCao";
            this.rvBaoCao.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            // 
            // ucR05ChuyenCan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grpLoc);
            this.Controls.Add(this.grpNangCao);
            this.Controls.Add(this.rvBaoCao);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ucR05ChuyenCan";
            this.Size = new System.Drawing.Size(1060, 720);
            this.Load += new System.EventHandler(this.ucR05ChuyenCan_Load);
            this.grpNangCao.ResumeLayout(false);
            this.grpNangCao.PerformLayout();
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpLoc;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.CheckBox chkChiCanhBao;
        private System.Windows.Forms.GroupBox grpNangCao;
        private System.Windows.Forms.Label lblDieuKien;
        private System.Windows.Forms.ComboBox cboCot;
        private System.Windows.Forms.ComboBox cboToanTu;
        private System.Windows.Forms.TextBox txtGiaTri;
        private System.Windows.Forms.TextBox txtGiaTri2;
        private System.Windows.Forms.Label lblKetHop;
        private System.Windows.Forms.RadioButton rdoVa;
        private System.Windows.Forms.RadioButton rdoHoac;
        private System.Windows.Forms.Button btnThemDK;
        private System.Windows.Forms.Label lblCauTruyVan;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnXoaLoc;
        private Microsoft.Reporting.WinForms.ReportViewer rvBaoCao;
    }
}
