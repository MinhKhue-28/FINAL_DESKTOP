namespace FINAL_DESKTOP.Modules.HocTap.GUI
{
    partial class FrmNhanXet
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
            this.lblHocVien = new System.Windows.Forms.Label();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.lblDiemManh = new System.Windows.Forms.Label();
            this.txtDiemManh = new System.Windows.Forms.TextBox();
            this.lblDiemYeu = new System.Windows.Forms.Label();
            this.txtDiemYeu = new System.Windows.Forms.TextBox();
            this.lblKhoaDeXuat = new System.Windows.Forms.Label();
            this.cboKhoaDeXuat = new System.Windows.Forms.ComboBox();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblHocVien
            //
            this.lblHocVien.AutoSize = true;
            this.lblHocVien.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHocVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblHocVien.Location = new System.Drawing.Point(20, 16);
            this.lblHocVien.Name = "lblHocVien";
            this.lblHocVien.Size = new System.Drawing.Size(0, 25);
            this.lblHocVien.TabIndex = 0;
            //
            // lblKetQua
            //
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Location = new System.Drawing.Point(20, 46);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(0, 23);
            this.lblKetQua.TabIndex = 1;
            //
            // lblDiemManh
            //
            this.lblDiemManh.AutoSize = true;
            this.lblDiemManh.Location = new System.Drawing.Point(20, 82);
            this.lblDiemManh.Name = "lblDiemManh";
            this.lblDiemManh.Size = new System.Drawing.Size(90, 23);
            this.lblDiemManh.TabIndex = 2;
            this.lblDiemManh.Text = "Điểm mạnh";
            //
            // txtDiemManh
            //
            this.txtDiemManh.Location = new System.Drawing.Point(20, 108);
            this.txtDiemManh.MaxLength = 250;
            this.txtDiemManh.Multiline = true;
            this.txtDiemManh.Name = "txtDiemManh";
            this.txtDiemManh.Size = new System.Drawing.Size(500, 62);
            this.txtDiemManh.TabIndex = 3;
            //
            // lblDiemYeu
            //
            this.lblDiemYeu.AutoSize = true;
            this.lblDiemYeu.Location = new System.Drawing.Point(20, 180);
            this.lblDiemYeu.Name = "lblDiemYeu";
            this.lblDiemYeu.Size = new System.Drawing.Size(122, 23);
            this.lblDiemYeu.TabIndex = 4;
            this.lblDiemYeu.Text = "Cần cải thiện";
            //
            // txtDiemYeu
            //
            this.txtDiemYeu.Location = new System.Drawing.Point(20, 206);
            this.txtDiemYeu.MaxLength = 250;
            this.txtDiemYeu.Multiline = true;
            this.txtDiemYeu.Name = "txtDiemYeu";
            this.txtDiemYeu.Size = new System.Drawing.Size(500, 62);
            this.txtDiemYeu.TabIndex = 5;
            //
            // lblKhoaDeXuat
            //
            this.lblKhoaDeXuat.AutoSize = true;
            this.lblKhoaDeXuat.Location = new System.Drawing.Point(20, 284);
            this.lblKhoaDeXuat.Name = "lblKhoaDeXuat";
            this.lblKhoaDeXuat.Size = new System.Drawing.Size(150, 23);
            this.lblKhoaDeXuat.TabIndex = 6;
            this.lblKhoaDeXuat.Text = "Khóa học đề xuất";
            //
            // cboKhoaDeXuat
            //
            this.cboKhoaDeXuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoaDeXuat.Location = new System.Drawing.Point(180, 280);
            this.cboKhoaDeXuat.Name = "cboKhoaDeXuat";
            this.cboKhoaDeXuat.Size = new System.Drawing.Size(340, 31);
            this.cboKhoaDeXuat.TabIndex = 7;
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(290, 334);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(110, 40);
            this.btnHuy.TabIndex = 9;
            this.btnHuy.Text = "Hủy";
            //
            // btnLuu
            //
            this.btnLuu.Location = new System.Drawing.Point(410, 334);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(110, 40);
            this.btnLuu.TabIndex = 8;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // FrmNhanXet
            //
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(544, 394);
            this.Controls.Add(this.lblHocVien);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.lblDiemManh);
            this.Controls.Add(this.txtDiemManh);
            this.Controls.Add(this.lblDiemYeu);
            this.Controls.Add(this.txtDiemYeu);
            this.Controls.Add(this.lblKhoaDeXuat);
            this.Controls.Add(this.cboKhoaDeXuat);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmNhanXet";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhận xét học viên";
            this.Load += new System.EventHandler(this.FrmNhanXet_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHocVien;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Label lblDiemManh;
        private System.Windows.Forms.TextBox txtDiemManh;
        private System.Windows.Forms.Label lblDiemYeu;
        private System.Windows.Forms.TextBox txtDiemYeu;
        private System.Windows.Forms.Label lblKhoaDeXuat;
        private System.Windows.Forms.ComboBox cboKhoaDeXuat;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
    }
}
