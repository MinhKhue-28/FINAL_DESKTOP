namespace FINAL_DESKTOP.Modules.BaoCao.R01_HocVienTheoThang
{
    partial class UcBaoCaoHocVienTheoThang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.lblTuThang = new System.Windows.Forms.Label();
            this.tuThang = new System.Windows.Forms.DateTimePicker();
            this.lblDenThang = new System.Windows.Forms.Label();
            this.denThang = new System.Windows.Forms.DateTimePicker();
            this.trangThai = new System.Windows.Forms.Label();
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
            this.pnlBaoCao = new System.Windows.Forms.Panel();
            this.viewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.grpLoc.SuspendLayout();
            this.grpNangCao.SuspendLayout();
            this.pnlBaoCao.SuspendLayout();
            this.SuspendLayout();
            // Vị trí các ô giống R02 và R05: khung Điều kiện lọc, khung Lọc nâng cao, bên dưới là báo cáo
            // 
            // grpLoc
            // 
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Controls.Add(this.lblTuThang);
            this.grpLoc.Controls.Add(this.tuThang);
            this.grpLoc.Controls.Add(this.lblDenThang);
            this.grpLoc.Controls.Add(this.denThang);
            this.grpLoc.Controls.Add(this.trangThai);
            this.grpLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLoc.ForeColor = System.Drawing.Color.Black;
            this.grpLoc.Location = new System.Drawing.Point(6, 6);
            this.grpLoc.Size = new System.Drawing.Size(1048, 66);
            this.grpLoc.TabStop = false;
            this.grpLoc.Text = "Điều kiện lọc";
            // 
            // lblTuThang
            // 
            this.lblTuThang.Name = "lblTuThang";
            this.lblTuThang.AutoSize = true;
            this.lblTuThang.Location = new System.Drawing.Point(12, 30);
            this.lblTuThang.Text = "Từ tháng:";
            // 
            // tuThang
            // 
            this.tuThang.Name = "tuThang";
            this.tuThang.CustomFormat = "MM/yyyy";
            this.tuThang.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tuThang.Location = new System.Drawing.Point(85, 27);
            this.tuThang.ShowUpDown = true;
            this.tuThang.Size = new System.Drawing.Size(98, 25);
            // 
            // lblDenThang
            // 
            this.lblDenThang.Name = "lblDenThang";
            this.lblDenThang.AutoSize = true;
            this.lblDenThang.Location = new System.Drawing.Point(205, 30);
            this.lblDenThang.Text = "Đến tháng:";
            // 
            // denThang
            // 
            this.denThang.Name = "denThang";
            this.denThang.CustomFormat = "MM/yyyy";
            this.denThang.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.denThang.Location = new System.Drawing.Point(285, 27);
            this.denThang.ShowUpDown = true;
            this.denThang.Size = new System.Drawing.Size(98, 25);
            // 
            // trangThai
            // 
            this.trangThai.Name = "trangThai";
            this.trangThai.AutoSize = true;
            this.trangThai.Location = new System.Drawing.Point(410, 30);
            this.trangThai.Text = "";
            // 
            // grpNangCao
            // 
            this.grpNangCao.Name = "grpNangCao";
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
            this.grpNangCao.ForeColor = System.Drawing.Color.Black;
            this.grpNangCao.Location = new System.Drawing.Point(6, 76);
            this.grpNangCao.Size = new System.Drawing.Size(1048, 100);
            this.grpNangCao.TabStop = false;
            this.grpNangCao.Text = "Lọc nâng cao";
            // 
            // lblDieuKien
            // 
            this.lblDieuKien.Name = "lblDieuKien";
            this.lblDieuKien.AutoSize = true;
            this.lblDieuKien.Location = new System.Drawing.Point(12, 30);
            this.lblDieuKien.Text = "Điều kiện:";
            // 
            // cboCot
            // 
            this.cboCot.Name = "cboCot";
            this.cboCot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCot.Items.AddRange(new object[] { "Học viên mới", "Đang học cuối tháng", "Nghỉ trong tháng" });
            this.cboCot.Location = new System.Drawing.Point(100, 27);
            this.cboCot.Size = new System.Drawing.Size(170, 25);
            // 
            // cboToanTu
            // 
            this.cboToanTu.Name = "cboToanTu";
            this.cboToanTu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToanTu.Items.AddRange(new object[] { "=", ">=", "<=", ">", "<", "between" });
            this.cboToanTu.Location = new System.Drawing.Point(280, 27);
            this.cboToanTu.Size = new System.Drawing.Size(80, 25);
            this.cboToanTu.SelectedIndexChanged += new System.EventHandler(this.cboToanTu_SelectedIndexChanged);
            // 
            // txtGiaTri
            // 
            this.txtGiaTri.Name = "txtGiaTri";
            this.txtGiaTri.Location = new System.Drawing.Point(370, 27);
            this.txtGiaTri.Size = new System.Drawing.Size(110, 25);
            // 
            // txtGiaTri2
            // 
            this.txtGiaTri2.Name = "txtGiaTri2";
            this.txtGiaTri2.Location = new System.Drawing.Point(486, 27);
            this.txtGiaTri2.Size = new System.Drawing.Size(90, 25);
            this.txtGiaTri2.Visible = false;
            // 
            // lblKetHop
            // 
            this.lblKetHop.Name = "lblKetHop";
            this.lblKetHop.AutoSize = true;
            this.lblKetHop.Location = new System.Drawing.Point(590, 30);
            this.lblKetHop.Text = "Kết hợp:";
            // 
            // rdoVa
            // 
            this.rdoVa.Name = "rdoVa";
            this.rdoVa.Checked = true;
            this.rdoVa.Location = new System.Drawing.Point(655, 28);
            this.rdoVa.Size = new System.Drawing.Size(50, 24);
            this.rdoVa.TabStop = true;
            this.rdoVa.Text = "VÀ";
            // 
            // rdoHoac
            // 
            this.rdoHoac.Name = "rdoHoac";
            this.rdoHoac.Location = new System.Drawing.Point(710, 28);
            this.rdoHoac.Size = new System.Drawing.Size(75, 24);
            this.rdoHoac.Text = "HOẶC";
            // 
            // btnThemDK
            // 
            this.btnThemDK.Name = "btnThemDK";
            this.btnThemDK.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.btnThemDK.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnThemDK.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnThemDK.Location = new System.Drawing.Point(100, 59);
            this.btnThemDK.Size = new System.Drawing.Size(150, 32);
            this.btnThemDK.Text = "+ Thêm điều kiện";
            this.btnThemDK.UseVisualStyleBackColor = false;
            this.btnThemDK.Click += new System.EventHandler(this.btnThemDK_Click);
            // 
            // lblCauTruyVan
            // 
            this.lblCauTruyVan.Name = "lblCauTruyVan";
            this.lblCauTruyVan.AutoEllipsis = true;
            this.lblCauTruyVan.Location = new System.Drawing.Point(260, 58);
            this.lblCauTruyVan.Size = new System.Drawing.Size(545, 36);
            this.lblCauTruyVan.Text = "";
            this.lblCauTruyVan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnXem
            // 
            this.btnXem.Name = "btnXem";
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.Location = new System.Drawing.Point(820, 24);
            this.btnXem.Size = new System.Drawing.Size(140, 34);
            this.btnXem.Text = "Xem báo cáo";
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // btnXoaLoc
            // 
            this.btnXoaLoc.Name = "btnXoaLoc";
            this.btnXoaLoc.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.btnXoaLoc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnXoaLoc.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnXoaLoc.Location = new System.Drawing.Point(820, 60);
            this.btnXoaLoc.Size = new System.Drawing.Size(140, 34);
            this.btnXoaLoc.Text = "Xóa lọc";
            this.btnXoaLoc.UseVisualStyleBackColor = false;
            this.btnXoaLoc.Click += new System.EventHandler(this.btnXoaLoc_Click);
            // 
            // pnlBaoCao
            // 
            this.pnlBaoCao.Name = "pnlBaoCao";
            this.pnlBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBaoCao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBaoCao.Controls.Add(this.viewer);
            this.pnlBaoCao.Location = new System.Drawing.Point(6, 182);
            this.pnlBaoCao.Size = new System.Drawing.Size(1048, 532);
            // viewer
            this.viewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewer.LocalReport.ReportEmbeddedResource = "FINAL_DESKTOP.Modules.BaoCao.R01_HocVienTheoThang.R01_HocVienTheoThang.rdlc";
            this.viewer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.viewer.Name = "viewer";
            this.viewer.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local;
            this.viewer.ShowToolBar = true;
            this.viewer.TabIndex = 0;
            this.viewer.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            // UcBaoCaoHocVienTheoThang
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grpLoc);
            this.Controls.Add(this.grpNangCao);
            this.Controls.Add(this.pnlBaoCao);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "UcBaoCaoHocVienTheoThang";
            this.Size = new System.Drawing.Size(1060, 720);
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            this.grpNangCao.ResumeLayout(false);
            this.grpNangCao.PerformLayout();
            this.pnlBaoCao.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.GroupBox grpLoc;
        private System.Windows.Forms.Label lblTuThang;
        private System.Windows.Forms.DateTimePicker tuThang;
        private System.Windows.Forms.Label lblDenThang;
        private System.Windows.Forms.DateTimePicker denThang;
        private System.Windows.Forms.Label trangThai;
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
        private System.Windows.Forms.Panel pnlBaoCao;
        private Microsoft.Reporting.WinForms.ReportViewer viewer;
    }
}
