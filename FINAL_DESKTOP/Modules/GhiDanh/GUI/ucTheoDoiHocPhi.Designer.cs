namespace FINAL_DESKTOP.Modules.GhiDanh.GUI
{
    partial class ucTheoDoiHocPhi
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
            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.flpChucNang = new System.Windows.Forms.FlowLayoutPanel();
            this.btnThuHocPhi = new System.Windows.Forms.Button();
            this.dgHocPhi = new System.Windows.Forms.DataGridView();
            this.colMaGhiDanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHocVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhaiThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConLai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHanNop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTinhTrang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.btnQuayLai = new System.Windows.Forms.Button();
            this.btnXemDanhSach = new System.Windows.Forms.Button();
            this.pnlTimKiem.SuspendLayout();
            this.flpChucNang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgHocPhi)).BeginInit();
            this.pnlDuoi.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(860, 40);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "THEO DÕI HỌC PHÍ";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlTimKiem  (ô tìm theo mã GD, mã HV, họ tên + nút Tìm)
            //
            this.pnlTimKiem.Controls.Add(this.lblTimKiem);
            this.pnlTimKiem.Controls.Add(this.txtTimKiem);
            this.pnlTimKiem.Controls.Add(this.btnTim);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Size = new System.Drawing.Size(860, 70);
            this.pnlTimKiem.TabIndex = 1;
            //
            // lblTimKiem
            //
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(0, 10);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm theo mã GD, mã HV hoặc họ tên";
            //
            // txtTimKiem
            //
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.Location = new System.Drawing.Point(0, 34);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(740, 25);
            this.txtTimKiem.TabIndex = 1;
            //
            // btnTim
            //
            this.btnTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnTim.Location = new System.Drawing.Point(752, 28);
            this.btnTim.Name = "btnTim";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            this.btnTim.Size = new System.Drawing.Size(108, 36);
            this.btnTim.TabIndex = 2;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            //
            // flpChucNang
            //
            this.flpChucNang.Controls.Add(this.btnThuHocPhi);
            this.flpChucNang.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpChucNang.Name = "flpChucNang";
            this.flpChucNang.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flpChucNang.Size = new System.Drawing.Size(860, 52);
            this.flpChucNang.TabIndex = 2;
            //
            // btnThuHocPhi
            //
            this.btnThuHocPhi.BackColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnThuHocPhi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThuHocPhi.ForeColor = System.Drawing.Color.White;
            this.btnThuHocPhi.Margin = new System.Windows.Forms.Padding(0);
            this.btnThuHocPhi.Name = "btnThuHocPhi";
            this.btnThuHocPhi.Size = new System.Drawing.Size(160, 38);
            this.btnThuHocPhi.TabIndex = 0;
            this.btnThuHocPhi.Text = "Thu Học Phí";
            this.btnThuHocPhi.UseVisualStyleBackColor = false;
            this.btnThuHocPhi.Click += new System.EventHandler(this.btnThuHocPhi_Click);
            //
            // dgHocPhi
            //
            this.dgHocPhi.AllowUserToAddRows = false;
            this.dgHocPhi.AllowUserToDeleteRows = false;
            this.dgHocPhi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgHocPhi.BackgroundColor = System.Drawing.Color.White;
            this.dgHocPhi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgHocPhi.EnableHeadersVisualStyles = false;
            this.dgHocPhi.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.dgHocPhi.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.dgHocPhi.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgHocPhi.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.dgHocPhi.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.dgHocPhi.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgHocPhi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaGhiDanh,
            this.colHocVien,
            this.colLop,
            this.colPhaiThu,
            this.colDaThu,
            this.colConLai,
            this.colHanNop,
            this.colTinhTrang});
            this.dgHocPhi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgHocPhi.MultiSelect = false;
            this.dgHocPhi.Name = "dgHocPhi";
            this.dgHocPhi.ReadOnly = true;
            this.dgHocPhi.RowHeadersVisible = false;
            this.dgHocPhi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgHocPhi.TabIndex = 3;
            //
            // các cột của dgHocPhi
            //
            this.colMaGhiDanh.DataPropertyName = "MaGhiDanh";
            this.colMaGhiDanh.HeaderText = "Mã GD";
            this.colMaGhiDanh.Name = "colMaGhiDanh";
            this.colMaGhiDanh.ReadOnly = true;
            this.colHocVien.DataPropertyName = "HoTen";
            this.colHocVien.HeaderText = "Học viên";
            this.colHocVien.Name = "colHocVien";
            this.colHocVien.ReadOnly = true;
            this.colLop.DataPropertyName = "TenLop";
            this.colLop.HeaderText = "Lớp";
            this.colLop.Name = "colLop";
            this.colLop.ReadOnly = true;
            this.colPhaiThu.DataPropertyName = "PhaiThu";
            this.colPhaiThu.DefaultCellStyle.Format = "N0";
            this.colPhaiThu.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPhaiThu.HeaderText = "Phải thu";
            this.colPhaiThu.Name = "colPhaiThu";
            this.colPhaiThu.ReadOnly = true;
            this.colDaThu.DataPropertyName = "DaThu";
            this.colDaThu.DefaultCellStyle.Format = "N0";
            this.colDaThu.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDaThu.HeaderText = "Đã thu";
            this.colDaThu.Name = "colDaThu";
            this.colDaThu.ReadOnly = true;
            this.colConLai.DataPropertyName = "ConLai";
            this.colConLai.DefaultCellStyle.Format = "N0";
            this.colConLai.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colConLai.HeaderText = "Còn lại";
            this.colConLai.Name = "colConLai";
            this.colConLai.ReadOnly = true;
            this.colHanNop.DataPropertyName = "HanNop";
            this.colHanNop.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.colHanNop.HeaderText = "Hạn nộp";
            this.colHanNop.Name = "colHanNop";
            this.colHanNop.ReadOnly = true;
            this.colTinhTrang.DataPropertyName = "TinhTrang";
            this.colTinhTrang.HeaderText = "Tình trạng";
            this.colTinhTrang.Name = "colTinhTrang";
            this.colTinhTrang.ReadOnly = true;
            //
            // pnlDuoi
            //
            this.pnlDuoi.Controls.Add(this.btnQuayLai);
            this.pnlDuoi.Controls.Add(this.btnXemDanhSach);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(860, 54);
            this.pnlDuoi.TabIndex = 4;
            //
            // btnQuayLai
            //
            this.btnQuayLai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQuayLai.BackColor = System.Drawing.Color.White;
            this.btnQuayLai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnQuayLai.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnQuayLai.Location = new System.Drawing.Point(0, 8);
            this.btnQuayLai.Name = "btnQuayLai";
            this.btnQuayLai.Size = new System.Drawing.Size(130, 38);
            this.btnQuayLai.TabIndex = 0;
            this.btnQuayLai.Text = "← Quay lại";
            this.btnQuayLai.UseVisualStyleBackColor = false;
            this.btnQuayLai.Click += new System.EventHandler(this.btnQuayLai_Click);
            //
            // btnXemDanhSach
            //
            this.btnXemDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXemDanhSach.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.btnXemDanhSach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXemDanhSach.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnXemDanhSach.Location = new System.Drawing.Point(700, 8);
            this.btnXemDanhSach.Name = "btnXemDanhSach";
            this.btnXemDanhSach.Click += new System.EventHandler(this.btnXemDanhSach_Click);
            this.btnXemDanhSach.Size = new System.Drawing.Size(160, 38);
            this.btnXemDanhSach.TabIndex = 1;
            this.btnXemDanhSach.Text = "Xem Danh Sách";
            this.btnXemDanhSach.UseVisualStyleBackColor = false;
            //
            // ucTheoDoiHocPhi
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dgHocPhi);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.flpChucNang);
            this.Controls.Add(this.pnlTimKiem);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucTheoDoiHocPhi";
            this.Load += new System.EventHandler(this.ucTheoDoiHocPhi_Load);
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(880, 600);
            this.pnlTimKiem.ResumeLayout(false);
            this.pnlTimKiem.PerformLayout();
            this.flpChucNang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgHocPhi)).EndInit();
            this.pnlDuoi.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.FlowLayoutPanel flpChucNang;
        private System.Windows.Forms.Button btnThuHocPhi;
        private System.Windows.Forms.DataGridView dgHocPhi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaGhiDanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHocVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhaiThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConLai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanNop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTinhTrang;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.Button btnQuayLai;
        private System.Windows.Forms.Button btnXemDanhSach;
    }
}
