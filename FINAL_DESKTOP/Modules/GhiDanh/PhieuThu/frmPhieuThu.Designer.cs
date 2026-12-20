namespace FINAL_DESKTOP.Modules.GhiDanh
{
    partial class frmPhieuThu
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
            this.pnlTren = new System.Windows.Forms.Panel();
            this.btnXuatPDF = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnXemPhieu = new System.Windows.Forms.Button();
            this.txtSoBienLai = new System.Windows.Forms.TextBox();
            this.lblSoBienLai = new System.Windows.Forms.Label();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.lblDaIn = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.pnlTren.SuspendLayout();
            this.pnlDuoi.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTren
            // 
            this.pnlTren.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.pnlTren.Controls.Add(this.btnXuatPDF);
            this.pnlTren.Controls.Add(this.btnIn);
            this.pnlTren.Controls.Add(this.btnXemPhieu);
            this.pnlTren.Controls.Add(this.txtSoBienLai);
            this.pnlTren.Controls.Add(this.lblSoBienLai);
            this.pnlTren.Controls.Add(this.lblTieuDe);
            this.pnlTren.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTren.Location = new System.Drawing.Point(0, 0);
            this.pnlTren.Name = "pnlTren";
            this.pnlTren.Size = new System.Drawing.Size(984, 100);
            this.pnlTren.TabIndex = 0;
            // 
            // btnXuatPDF
            // 
            this.btnXuatPDF.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatPDF.BackColor = System.Drawing.Color.White;
            this.btnXuatPDF.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnXuatPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatPDF.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXuatPDF.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnXuatPDF.Location = new System.Drawing.Point(836, 54);
            this.btnXuatPDF.Name = "btnXuatPDF";
            this.btnXuatPDF.Size = new System.Drawing.Size(130, 32);
            this.btnXuatPDF.TabIndex = 5;
            this.btnXuatPDF.Text = "Xuất PDF";
            this.btnXuatPDF.UseVisualStyleBackColor = false;
            this.btnXuatPDF.Click += new System.EventHandler(this.btnXuatPDF_Click);
            // 
            // btnIn
            // 
            this.btnIn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnIn.FlatAppearance.BorderSize = 0;
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.Location = new System.Drawing.Point(696, 54);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(130, 32);
            this.btnIn.TabIndex = 4;
            this.btnIn.Text = "In";
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnXemPhieu
            // 
            this.btnXemPhieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnXemPhieu.FlatAppearance.BorderSize = 0;
            this.btnXemPhieu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemPhieu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXemPhieu.ForeColor = System.Drawing.Color.White;
            this.btnXemPhieu.Location = new System.Drawing.Point(345, 54);
            this.btnXemPhieu.Name = "btnXemPhieu";
            this.btnXemPhieu.Size = new System.Drawing.Size(130, 32);
            this.btnXemPhieu.TabIndex = 3;
            this.btnXemPhieu.Text = "Xem phiếu";
            this.btnXemPhieu.UseVisualStyleBackColor = false;
            this.btnXemPhieu.Click += new System.EventHandler(this.btnXemPhieu_Click);
            // 
            // txtSoBienLai
            // 
            this.txtSoBienLai.BackColor = System.Drawing.Color.White;
            this.txtSoBienLai.Location = new System.Drawing.Point(110, 57);
            this.txtSoBienLai.Name = "txtSoBienLai";
            this.txtSoBienLai.Size = new System.Drawing.Size(220, 25);
            this.txtSoBienLai.TabIndex = 2;
            // 
            // lblSoBienLai
            // 
            this.lblSoBienLai.AutoSize = true;
            this.lblSoBienLai.Location = new System.Drawing.Point(18, 60);
            this.lblSoBienLai.Name = "lblSoBienLai";
            this.lblSoBienLai.Size = new System.Drawing.Size(71, 19);
            this.lblSoBienLai.TabIndex = 1;
            this.lblSoBienLai.Text = "Số biên lai";
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 6);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(984, 40);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "PHIẾU THU HỌC PHÍ";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.Location = new System.Drawing.Point(0, 100);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(984, 501);
            this.reportViewer1.TabIndex = 1;
            this.reportViewer1.PrintingBegin += new Microsoft.Reporting.WinForms.ReportPrintEventHandler(this.reportViewer1_PrintingBegin);
            // 
            // pnlDuoi
            // 
            this.pnlDuoi.BackColor = System.Drawing.Color.White;
            this.pnlDuoi.Controls.Add(this.lblDaIn);
            this.pnlDuoi.Controls.Add(this.btnDong);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(0, 601);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(984, 60);
            this.pnlDuoi.TabIndex = 2;
            // 
            // lblDaIn
            // 
            this.lblDaIn.AutoSize = true;
            this.lblDaIn.ForeColor = System.Drawing.Color.DimGray;
            this.lblDaIn.Location = new System.Drawing.Point(18, 21);
            this.lblDaIn.Name = "lblDaIn";
            this.lblDaIn.Size = new System.Drawing.Size(0, 19);
            this.lblDaIn.TabIndex = 0;
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.BackColor = System.Drawing.Color.White;
            this.btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnDong.Location = new System.Drawing.Point(836, 14);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(130, 32);
            this.btnDong.TabIndex = 1;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmPhieuThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.pnlTren);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmPhieuThu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phiếu thu học phí";
            this.Load += new System.EventHandler(this.frmPhieuThu_Load);
            this.pnlTren.ResumeLayout(false);
            this.pnlTren.PerformLayout();
            this.pnlDuoi.ResumeLayout(false);
            this.pnlDuoi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTren;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblSoBienLai;
        private System.Windows.Forms.TextBox txtSoBienLai;
        private System.Windows.Forms.Button btnXemPhieu;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnXuatPDF;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.Label lblDaIn;
        private System.Windows.Forms.Button btnDong;
    }
}
