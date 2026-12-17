namespace FINAL_DESKTOP.Modules.TuyenSinh.GUI
{
    partial class FrmGoiYLop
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
            this.lblKhach = new System.Windows.Forms.Label();
            this.chkTheoKhoa = new System.Windows.Forms.CheckBox();
            this.chkConCho = new System.Windows.Forms.CheckBox();
            this.dgvLop = new System.Windows.Forms.DataGridView();
            this.lblTong = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).BeginInit();
            this.SuspendLayout();
            //
            // lblKhach
            //
            this.lblKhach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKhach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblKhach.Location = new System.Drawing.Point(16, 14);
            this.lblKhach.Name = "lblKhach";
            this.lblKhach.Size = new System.Drawing.Size(860, 26);
            this.lblKhach.TabIndex = 0;
            //
            // chkTheoKhoa
            //
            this.chkTheoKhoa.AutoSize = true;
            this.chkTheoKhoa.Checked = true;
            this.chkTheoKhoa.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTheoKhoa.Location = new System.Drawing.Point(16, 46);
            this.chkTheoKhoa.Name = "chkTheoKhoa";
            this.chkTheoKhoa.TabIndex = 1;
            this.chkTheoKhoa.Text = "Chỉ khóa khách quan tâm";
            this.chkTheoKhoa.CheckedChanged += new System.EventHandler(this.TaiLop);
            //
            // chkConCho
            //
            this.chkConCho.AutoSize = true;
            this.chkConCho.Checked = true;
            this.chkConCho.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkConCho.Location = new System.Drawing.Point(260, 46);
            this.chkConCho.Name = "chkConCho";
            this.chkConCho.TabIndex = 2;
            this.chkConCho.Text = "Chỉ lớp còn chỗ";
            this.chkConCho.CheckedChanged += new System.EventHandler(this.TaiLop);
            //
            // dgvLop
            //
            this.dgvLop.Location = new System.Drawing.Point(16, 80);
            this.dgvLop.Name = "dgvLop";
            this.dgvLop.ReadOnly = true;
            this.dgvLop.Size = new System.Drawing.Size(860, 300);
            this.dgvLop.TabIndex = 3;
            //
            // lblTong
            //
            this.lblTong.AutoSize = true;
            this.lblTong.Location = new System.Drawing.Point(16, 398);
            this.lblTong.Name = "lblTong";
            this.lblTong.TabIndex = 4;
            //
            // btnDong
            //
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDong.Location = new System.Drawing.Point(766, 390);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 40);
            this.btnDong.TabIndex = 5;
            this.btnDong.Text = "Đóng";
            //
            // FrmGoiYLop
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(892, 446);
            this.Controls.Add(this.lblKhach);
            this.Controls.Add(this.chkTheoKhoa);
            this.Controls.Add(this.chkConCho);
            this.Controls.Add(this.dgvLop);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.btnDong);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmGoiYLop";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gợi ý lớp đang tuyển sinh";
            this.Load += new System.EventHandler(this.FrmGoiYLop_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblKhach;
        private System.Windows.Forms.CheckBox chkTheoKhoa;
        private System.Windows.Forms.CheckBox chkConCho;
        private System.Windows.Forms.DataGridView dgvLop;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Button btnDong;
    }
}
