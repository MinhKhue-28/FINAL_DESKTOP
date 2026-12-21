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
            this.khung = new System.Windows.Forms.TableLayoutPanel();
            this.viewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.khung.SuspendLayout();
            this.SuspendLayout();
            // khung
            this.khung.ColumnCount = 1;
            this.khung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.khung.Controls.Add(this.viewer, 0, 4);
            this.khung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.khung.Name = "khung";
            this.khung.RowCount = 6;
            this.khung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.khung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 47F));
            this.khung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 0F));
            this.khung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.khung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.khung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            // viewer
            this.viewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewer.LocalReport.ReportEmbeddedResource = "FINAL_DESKTOP.Modules.BaoCao.R01_HocVienTheoThang.R01_HocVienTheoThang.rdlc";
            this.viewer.Name = "viewer";
            this.viewer.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local;
            this.viewer.ShowToolBar = false;
            this.viewer.TabIndex = 0;
            // UcBaoCaoHocVienTheoThang
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.khung);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "UcBaoCaoHocVienTheoThang";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1040, 680);
            this.khung.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.TableLayoutPanel khung;
        private Microsoft.Reporting.WinForms.ReportViewer viewer;
    }
}
