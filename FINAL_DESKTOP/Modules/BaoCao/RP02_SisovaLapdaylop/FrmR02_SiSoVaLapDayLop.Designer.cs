namespace FINAL_DESKTOP.Modules.BaoCao.RP02_SisovaLapdaylop
{
    partial class FrmR02_SiSoVaLapDayLop
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnQuayLai = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblKhoaHoc = new System.Windows.Forms.Label();
            this.cboKhoaHoc = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThaiLop = new System.Windows.Forms.ComboBox();
            this.btnXem = new System.Windows.Forms.Button();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.lblCot = new System.Windows.Forms.Label();
            this.cboCot = new System.Windows.Forms.ComboBox();
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.cboToanTu = new System.Windows.Forms.ComboBox();
            this.lblKetHop = new System.Windows.Forms.Label();
            this.txtGiaTri = new System.Windows.Forms.TextBox();
            this.txtGiaTri2 = new System.Windows.Forms.TextBox();
            this.rdoAnd = new System.Windows.Forms.RadioButton();
            this.rdoOr = new System.Windows.Forms.RadioButton();
            this.btnThemDK = new System.Windows.Forms.Button();
            this.btnXoaDK = new System.Windows.Forms.Button();
            this.lblDieuKien = new System.Windows.Forms.Label();
            this.pnlReport = new System.Windows.Forms.Panel();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.grpLoc.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            this.pnlReport.SuspendLayout();
            this.SuspendLayout();
            // Bố trí giống R05: khung Điều kiện lọc, khung Lọc nâng cao, bên dưới là báo cáo.
            // Tên cửa sổ và nút X đã có sẵn nên ẩn nút Quay lại và dòng tiêu đề.
            // 
            // btnQuayLai
            // 
            this.btnQuayLai.Name = "btnQuayLai";
            this.btnQuayLai.Visible = false;
            this.btnQuayLai.Click += new System.EventHandler(this.btnQuayLai_Click);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "SỈ SỐ VÀ TỶ LỆ LẤP ĐẦY LỚP";
            this.lblTieuDe.Visible = false;
            // 
            // grpLoc
            // 
            this.grpLoc.Controls.Add(this.lblKhoaHoc);
            this.grpLoc.Controls.Add(this.cboKhoaHoc);
            this.grpLoc.Controls.Add(this.lblTrangThai);
            this.grpLoc.Controls.Add(this.cboTrangThaiLop);
            this.grpLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLoc.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpLoc.ForeColor = System.Drawing.Color.Black;
            this.grpLoc.Location = new System.Drawing.Point(6, 6);
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Size = new System.Drawing.Size(1238, 66);
            this.grpLoc.TabStop = false;
            this.grpLoc.Text = "Điều kiện lọc";
            // 
            // lblKhoaHoc
            // 
            this.lblKhoaHoc.AutoSize = true;
            this.lblKhoaHoc.Location = new System.Drawing.Point(12, 30);
            this.lblKhoaHoc.Name = "lblKhoaHoc";
            this.lblKhoaHoc.Text = "Khóa học:";
            // 
            // cboKhoaHoc
            // 
            this.cboKhoaHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoaHoc.FormattingEnabled = true;
            this.cboKhoaHoc.Location = new System.Drawing.Point(85, 27);
            this.cboKhoaHoc.Name = "cboKhoaHoc";
            this.cboKhoaHoc.Size = new System.Drawing.Size(305, 25);
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(410, 30);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Text = "Trạng thái lớp:";
            // 
            // cboTrangThaiLop
            // 
            this.cboTrangThaiLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiLop.FormattingEnabled = true;
            this.cboTrangThaiLop.Location = new System.Drawing.Point(510, 27);
            this.cboTrangThaiLop.Name = "cboTrangThaiLop";
            this.cboTrangThaiLop.Size = new System.Drawing.Size(150, 25);
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.lblCot);
            this.grpTimKiem.Controls.Add(this.cboCot);
            this.grpTimKiem.Controls.Add(this.cboToanTu);
            this.grpTimKiem.Controls.Add(this.txtGiaTri);
            this.grpTimKiem.Controls.Add(this.txtGiaTri2);
            this.grpTimKiem.Controls.Add(this.lblKetHop);
            this.grpTimKiem.Controls.Add(this.rdoAnd);
            this.grpTimKiem.Controls.Add(this.rdoOr);
            this.grpTimKiem.Controls.Add(this.btnThemDK);
            this.grpTimKiem.Controls.Add(this.lblDieuKien);
            this.grpTimKiem.Controls.Add(this.btnXem);
            this.grpTimKiem.Controls.Add(this.btnXoaDK);
            this.grpTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpTimKiem.ForeColor = System.Drawing.Color.Black;
            this.grpTimKiem.Location = new System.Drawing.Point(6, 76);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(1238, 100);
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Lọc nâng cao";
            // 
            // lblCot
            // 
            this.lblCot.AutoSize = true;
            this.lblCot.Location = new System.Drawing.Point(12, 30);
            this.lblCot.Name = "lblCot";
            this.lblCot.Text = "Điều kiện:";
            // 
            // cboCot
            // 
            this.cboCot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCot.Items.AddRange(new object[] { "Lớp", "Sĩ số duyệt", "Đang chiếm chỗ", "Còn chỗ", "Lấp đầy (%)" });
            this.cboCot.Location = new System.Drawing.Point(100, 27);
            this.cboCot.Name = "cboCot";
            this.cboCot.Size = new System.Drawing.Size(170, 25);
            // 
            // cboToanTu
            // 
            this.cboToanTu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToanTu.Items.AddRange(new object[] { "like", "=", "<>", ">", "<", ">=", "<=", "between" });
            this.cboToanTu.Location = new System.Drawing.Point(280, 27);
            this.cboToanTu.Name = "cboToanTu";
            this.cboToanTu.Size = new System.Drawing.Size(80, 25);
            this.cboToanTu.SelectedIndexChanged += new System.EventHandler(this.cboToanTu_SelectedIndexChanged);
            // 
            // txtGiaTri
            // 
            this.txtGiaTri.Location = new System.Drawing.Point(370, 27);
            this.txtGiaTri.Name = "txtGiaTri";
            this.txtGiaTri.Size = new System.Drawing.Size(110, 25);
            // 
            // txtGiaTri2
            // 
            this.txtGiaTri2.Location = new System.Drawing.Point(486, 27);
            this.txtGiaTri2.Name = "txtGiaTri2";
            this.txtGiaTri2.Size = new System.Drawing.Size(90, 25);
            this.txtGiaTri2.Visible = false;
            // 
            // lblKetHop
            // 
            this.lblKetHop.AutoSize = true;
            this.lblKetHop.Location = new System.Drawing.Point(590, 30);
            this.lblKetHop.Name = "lblKetHop";
            this.lblKetHop.Text = "Kết hợp:";
            // 
            // rdoAnd
            // 
            this.rdoAnd.Checked = true;
            this.rdoAnd.Location = new System.Drawing.Point(655, 28);
            this.rdoAnd.Name = "rdoAnd";
            this.rdoAnd.Size = new System.Drawing.Size(50, 24);
            this.rdoAnd.TabStop = true;
            this.rdoAnd.Text = "VÀ";
            // 
            // rdoOr
            // 
            this.rdoOr.Location = new System.Drawing.Point(710, 28);
            this.rdoOr.Name = "rdoOr";
            this.rdoOr.Size = new System.Drawing.Size(75, 24);
            this.rdoOr.Text = "HOẶC";
            // 
            // btnThemDK
            // 
            this.btnThemDK.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.btnThemDK.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnThemDK.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnThemDK.Location = new System.Drawing.Point(100, 59);
            this.btnThemDK.Name = "btnThemDK";
            this.btnThemDK.Size = new System.Drawing.Size(150, 32);
            this.btnThemDK.Text = "+ Thêm điều kiện";
            this.btnThemDK.UseVisualStyleBackColor = false;
            this.btnThemDK.Click += new System.EventHandler(this.btnThemDK_Click);
            // 
            // lblDieuKien
            // 
            this.lblDieuKien.Location = new System.Drawing.Point(260, 60);
            this.lblDieuKien.Name = "lblDieuKien";
            this.lblDieuKien.Size = new System.Drawing.Size(545, 34);
            this.lblDieuKien.Text = "";
            this.lblDieuKien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnXem
            // 
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.Location = new System.Drawing.Point(820, 24);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(140, 34);
            this.btnXem.Text = "Xem báo cáo";
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // btnXoaDK
            // 
            this.btnXoaDK.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.btnXoaDK.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnXoaDK.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnXoaDK.Location = new System.Drawing.Point(820, 60);
            this.btnXoaDK.Name = "btnXoaDK";
            this.btnXoaDK.Size = new System.Drawing.Size(140, 34);
            this.btnXoaDK.Text = "Xóa lọc";
            this.btnXoaDK.UseVisualStyleBackColor = false;
            this.btnXoaDK.Click += new System.EventHandler(this.btnXoaDK_Click);
            // 
            // pnlReport
            // 
            this.pnlReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlReport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReport.Controls.Add(this.reportViewer1);
            this.pnlReport.Location = new System.Drawing.Point(6, 182);
            this.pnlReport.Name = "pnlReport";
            this.pnlReport.Size = new System.Drawing.Size(1238, 612);
            // 
            // reportViewer1
            // 
            this.reportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            // 
            // FrmR02_SiSoVaLapDayLop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1250, 800);
            this.Controls.Add(this.btnQuayLai);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.grpLoc);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.pnlReport);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "FrmR02_SiSoVaLapDayLop";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sĩ số và tỷ lệ lấp đầy lớp";
            this.Load += new System.EventHandler(this.FrmR02_SiSoVaLapDayLop_Load);
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.pnlReport.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnQuayLai;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblKhoaHoc;
        private System.Windows.Forms.ComboBox cboKhoaHoc;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThaiLop;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblCot;
        private System.Windows.Forms.ComboBox cboCot;
        private System.Windows.Forms.GroupBox grpLoc;
        private System.Windows.Forms.ComboBox cboToanTu;
        private System.Windows.Forms.Label lblKetHop;
        private System.Windows.Forms.TextBox txtGiaTri;
        private System.Windows.Forms.TextBox txtGiaTri2;
        private System.Windows.Forms.RadioButton rdoAnd;
        private System.Windows.Forms.RadioButton rdoOr;
        private System.Windows.Forms.Button btnThemDK;
        private System.Windows.Forms.Button btnXoaDK;
        private System.Windows.Forms.Label lblDieuKien;
        private System.Windows.Forms.Panel pnlReport;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    }
}