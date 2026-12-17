namespace FINAL_DESKTOP.Modules.TuyenSinh.GUI
{
    partial class FrmThongKeTuyenSinh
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTu = new System.Windows.Forms.Label();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.btnXem = new System.Windows.Forms.Button();
            this.pnlTongQuan = new System.Windows.Forms.Panel();
            this.lblTongQuan = new System.Windows.Forms.Label();
            this.lblTheoNV = new System.Windows.Forms.Label();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.lblTheoKhoa = new System.Windows.Forms.Label();
            this.dgvKhoa = new System.Windows.Forms.DataGridView();
            this.btnDong = new System.Windows.Forms.Button();
            this.pnlTongQuan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoa)).BeginInit();
            this.SuspendLayout();
            //
            // lblTu
            //
            this.lblTu.AutoSize = true;
            this.lblTu.Location = new System.Drawing.Point(16, 22);
            this.lblTu.Name = "lblTu";
            this.lblTu.Text = "Từ ngày";
            //
            // dtpTu
            //
            this.dtpTu.CustomFormat = "dd/MM/yyyy";
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTu.Location = new System.Drawing.Point(90, 18);
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.Size = new System.Drawing.Size(140, 30);
            this.dtpTu.TabIndex = 0;
            //
            // lblDen
            //
            this.lblDen.AutoSize = true;
            this.lblDen.Location = new System.Drawing.Point(250, 22);
            this.lblDen.Name = "lblDen";
            this.lblDen.Text = "Đến ngày";
            //
            // dtpDen
            //
            this.dtpDen.CustomFormat = "dd/MM/yyyy";
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDen.Location = new System.Drawing.Point(330, 18);
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.Size = new System.Drawing.Size(140, 30);
            this.dtpDen.TabIndex = 1;
            //
            // btnXem
            //
            this.btnXem.Location = new System.Drawing.Point(490, 13);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(110, 40);
            this.btnXem.TabIndex = 2;
            this.btnXem.Text = "Xem";
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            //
            // pnlTongQuan
            //
            this.pnlTongQuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.pnlTongQuan.Controls.Add(this.lblTongQuan);
            this.pnlTongQuan.Location = new System.Drawing.Point(16, 64);
            this.pnlTongQuan.Name = "pnlTongQuan";
            this.pnlTongQuan.Size = new System.Drawing.Size(840, 56);
            this.pnlTongQuan.TabIndex = 3;
            //
            // lblTongQuan
            //
            this.lblTongQuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTongQuan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTongQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblTongQuan.Name = "lblTongQuan";
            this.lblTongQuan.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblTongQuan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTheoNV
            //
            this.lblTheoNV.AutoSize = true;
            this.lblTheoNV.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTheoNV.Location = new System.Drawing.Point(16, 132);
            this.lblTheoNV.Name = "lblTheoNV";
            this.lblTheoNV.Text = "Theo nhân viên phụ trách";
            //
            // dgvNhanVien
            //
            this.dgvNhanVien.Location = new System.Drawing.Point(16, 160);
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.Size = new System.Drawing.Size(410, 260);
            this.dgvNhanVien.TabIndex = 4;
            //
            // lblTheoKhoa
            //
            this.lblTheoKhoa.AutoSize = true;
            this.lblTheoKhoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTheoKhoa.Location = new System.Drawing.Point(446, 132);
            this.lblTheoKhoa.Name = "lblTheoKhoa";
            this.lblTheoKhoa.Text = "Theo khóa học quan tâm";
            //
            // dgvKhoa
            //
            this.dgvKhoa.Location = new System.Drawing.Point(446, 160);
            this.dgvKhoa.Name = "dgvKhoa";
            this.dgvKhoa.ReadOnly = true;
            this.dgvKhoa.Size = new System.Drawing.Size(410, 260);
            this.dgvKhoa.TabIndex = 5;
            //
            // btnDong
            //
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDong.Location = new System.Drawing.Point(746, 436);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 40);
            this.btnDong.TabIndex = 6;
            this.btnDong.Text = "Đóng";
            //
            // FrmThongKeTuyenSinh
            //
            this.AcceptButton = this.btnXem;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(872, 492);
            this.Controls.Add(this.lblTu);
            this.Controls.Add(this.dtpTu);
            this.Controls.Add(this.lblDen);
            this.Controls.Add(this.dtpDen);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.pnlTongQuan);
            this.Controls.Add(this.lblTheoNV);
            this.Controls.Add(this.dgvNhanVien);
            this.Controls.Add(this.lblTheoKhoa);
            this.Controls.Add(this.dgvKhoa);
            this.Controls.Add(this.btnDong);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThongKeTuyenSinh";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo cáo chuyển đổi tuyển sinh";
            this.Load += new System.EventHandler(this.FrmThongKeTuyenSinh_Load);
            this.pnlTongQuan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoa)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Panel pnlTongQuan;
        private System.Windows.Forms.Label lblTongQuan;
        private System.Windows.Forms.Label lblTheoNV;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.Label lblTheoKhoa;
        private System.Windows.Forms.DataGridView dgvKhoa;
        private System.Windows.Forms.Button btnDong;
    }
}
