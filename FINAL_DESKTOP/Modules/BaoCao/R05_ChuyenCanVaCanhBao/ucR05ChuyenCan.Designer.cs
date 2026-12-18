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
            this.lblDieuKien1 = new System.Windows.Forms.Label();
            this.cboChiTieu1 = new System.Windows.Forms.ComboBox();
            this.cboToanTu1 = new System.Windows.Forms.ComboBox();
            this.txtGiaTri1 = new System.Windows.Forms.TextBox();
            this.lblKetHop = new System.Windows.Forms.Label();
            this.cboKetHop = new System.Windows.Forms.ComboBox();
            this.lblDieuKien2 = new System.Windows.Forms.Label();
            this.cboChiTieu2 = new System.Windows.Forms.ComboBox();
            this.cboToanTu2 = new System.Windows.Forms.ComboBox();
            this.txtGiaTri2 = new System.Windows.Forms.TextBox();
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
            this.grpNangCao.Controls.Add(this.lblDieuKien1);
            this.grpNangCao.Controls.Add(this.cboChiTieu1);
            this.grpNangCao.Controls.Add(this.cboToanTu1);
            this.grpNangCao.Controls.Add(this.txtGiaTri1);
            this.grpNangCao.Controls.Add(this.lblKetHop);
            this.grpNangCao.Controls.Add(this.cboKetHop);
            this.grpNangCao.Controls.Add(this.lblDieuKien2);
            this.grpNangCao.Controls.Add(this.cboChiTieu2);
            this.grpNangCao.Controls.Add(this.cboToanTu2);
            this.grpNangCao.Controls.Add(this.txtGiaTri2);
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
            // lblDieuKien1
            // 
            this.lblDieuKien1.AutoSize = true;
            this.lblDieuKien1.Location = new System.Drawing.Point(12, 30);
            this.lblDieuKien1.Text = "Điều kiện 1:";
            this.lblDieuKien1.Name = "lblDieuKien1";
            // 
            // cboChiTieu1
            // 
            this.cboChiTieu1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChiTieu1.FormattingEnabled = true;
            this.cboChiTieu1.Items.AddRange(new object[] {
            "(Không lọc)",
            "Họ tên",
            "Tỷ lệ có mặt (%)",
            "Số buổi vắng",
            "Vắng liên tiếp"});
            this.cboChiTieu1.Location = new System.Drawing.Point(100, 27);
            this.cboChiTieu1.Size = new System.Drawing.Size(170, 25);
            this.cboChiTieu1.Name = "cboChiTieu1";
            // 
            // cboToanTu1
            // 
            this.cboToanTu1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToanTu1.FormattingEnabled = true;
            this.cboToanTu1.Items.AddRange(new object[] {
            "=",
            ">",
            ">=",
            "<",
            "<=",
            "chứa"});
            this.cboToanTu1.Location = new System.Drawing.Point(280, 27);
            this.cboToanTu1.Size = new System.Drawing.Size(70, 25);
            this.cboToanTu1.Name = "cboToanTu1";
            // 
            // txtGiaTri1
            // 
            this.txtGiaTri1.Location = new System.Drawing.Point(360, 27);
            this.txtGiaTri1.Size = new System.Drawing.Size(150, 25);
            this.txtGiaTri1.Name = "txtGiaTri1";
            // 
            // lblKetHop
            // 
            this.lblKetHop.AutoSize = true;
            this.lblKetHop.Location = new System.Drawing.Point(530, 30);
            this.lblKetHop.Text = "Kết hợp:";
            this.lblKetHop.Name = "lblKetHop";
            // 
            // cboKetHop
            // 
            this.cboKetHop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKetHop.FormattingEnabled = true;
            this.cboKetHop.Items.AddRange(new object[] {
            "VÀ",
            "HOẶC"});
            this.cboKetHop.Location = new System.Drawing.Point(595, 27);
            this.cboKetHop.Size = new System.Drawing.Size(80, 25);
            this.cboKetHop.Name = "cboKetHop";
            // 
            // lblDieuKien2
            // 
            this.lblDieuKien2.AutoSize = true;
            this.lblDieuKien2.Location = new System.Drawing.Point(12, 64);
            this.lblDieuKien2.Text = "Điều kiện 2:";
            this.lblDieuKien2.Name = "lblDieuKien2";
            // 
            // cboChiTieu2
            // 
            this.cboChiTieu2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChiTieu2.FormattingEnabled = true;
            this.cboChiTieu2.Items.AddRange(new object[] {
            "(Không lọc)",
            "Họ tên",
            "Tỷ lệ có mặt (%)",
            "Số buổi vắng",
            "Vắng liên tiếp"});
            this.cboChiTieu2.Location = new System.Drawing.Point(100, 61);
            this.cboChiTieu2.Size = new System.Drawing.Size(170, 25);
            this.cboChiTieu2.Name = "cboChiTieu2";
            // 
            // cboToanTu2
            // 
            this.cboToanTu2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToanTu2.FormattingEnabled = true;
            this.cboToanTu2.Items.AddRange(new object[] {
            "=",
            ">",
            ">=",
            "<",
            "<=",
            "chứa"});
            this.cboToanTu2.Location = new System.Drawing.Point(280, 61);
            this.cboToanTu2.Size = new System.Drawing.Size(70, 25);
            this.cboToanTu2.Name = "cboToanTu2";
            // 
            // txtGiaTri2
            // 
            this.txtGiaTri2.Location = new System.Drawing.Point(360, 61);
            this.txtGiaTri2.Size = new System.Drawing.Size(150, 25);
            this.txtGiaTri2.Name = "txtGiaTri2";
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
        private System.Windows.Forms.Label lblDieuKien1;
        private System.Windows.Forms.ComboBox cboChiTieu1;
        private System.Windows.Forms.ComboBox cboToanTu1;
        private System.Windows.Forms.TextBox txtGiaTri1;
        private System.Windows.Forms.Label lblKetHop;
        private System.Windows.Forms.ComboBox cboKetHop;
        private System.Windows.Forms.Label lblDieuKien2;
        private System.Windows.Forms.ComboBox cboChiTieu2;
        private System.Windows.Forms.ComboBox cboToanTu2;
        private System.Windows.Forms.TextBox txtGiaTri2;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnXoaLoc;
        private Microsoft.Reporting.WinForms.ReportViewer rvBaoCao;
    }
}
