namespace FINAL_DESKTOP.Modules.TuyenSinh.GUI
{
    partial class FrmChuyenHocVien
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
            this.chkLienKet = new System.Windows.Forms.CheckBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.rdoNam = new System.Windows.Forms.RadioButton();
            this.rdoNu = new System.Windows.Forms.RadioButton();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblTrinhDo = new System.Windows.Forms.Label();
            this.txtTrinhDo = new System.Windows.Forms.TextBox();
            this.lblMucTieu = new System.Windows.Forms.Label();
            this.txtMucTieu = new System.Windows.Forms.TextBox();
            this.grpPhuHuynh = new System.Windows.Forms.GroupBox();
            this.lblTenPH = new System.Windows.Forms.Label();
            this.txtTenPH = new System.Windows.Forms.TextBox();
            this.lblSDTPH = new System.Windows.Forms.Label();
            this.txtSDTPH = new System.Windows.Forms.TextBox();
            this.lblQuanHePH = new System.Windows.Forms.Label();
            this.txtQuanHePH = new System.Windows.Forms.TextBox();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnTao = new System.Windows.Forms.Button();
            this.grpPhuHuynh.SuspendLayout();
            this.SuspendLayout();
            //
            // lblKhach
            //
            this.lblKhach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKhach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblKhach.Location = new System.Drawing.Point(20, 14);
            this.lblKhach.Name = "lblKhach";
            this.lblKhach.Size = new System.Drawing.Size(560, 26);
            this.lblKhach.TabIndex = 0;
            //
            // chkLienKet
            //
            this.chkLienKet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(38)))), ((int)(((byte)(60)))));
            this.chkLienKet.Location = new System.Drawing.Point(20, 42);
            this.chkLienKet.Name = "chkLienKet";
            this.chkLienKet.Size = new System.Drawing.Size(560, 28);
            this.chkLienKet.TabIndex = 1;
            this.chkLienKet.Visible = false;
            this.chkLienKet.CheckedChanged += new System.EventHandler(this.chkLienKet_CheckedChanged);
            //
            // lblHoTen
            //
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(20, 81);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Text = "Họ tên *";
            //
            // txtHoTen
            //
            this.txtHoTen.Location = new System.Drawing.Point(150, 78);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(430, 30);
            this.txtHoTen.TabIndex = 2;
            //
            // lblSDT
            //
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(20, 119);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Text = "SĐT *";
            //
            // txtSDT
            //
            this.txtSDT.Location = new System.Drawing.Point(150, 116);
            this.txtSDT.MaxLength = 10;
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(150, 30);
            this.txtSDT.TabIndex = 3;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(312, 119);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email *";
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(380, 116);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(200, 30);
            this.txtEmail.TabIndex = 4;
            //
            // lblNgaySinh
            //
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Location = new System.Drawing.Point(20, 157);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Text = "Ngày sinh *";
            //
            // dtpNgaySinh
            //
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(150, 154);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(150, 30);
            this.dtpNgaySinh.TabIndex = 5;
            this.dtpNgaySinh.ValueChanged += new System.EventHandler(this.dtpNgaySinh_ValueChanged);
            //
            // lblGioiTinh
            //
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Location = new System.Drawing.Point(312, 157);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Text = "Giới tính";
            //
            // rdoNam
            //
            this.rdoNam.AutoSize = true;
            this.rdoNam.Checked = true;
            this.rdoNam.Location = new System.Drawing.Point(390, 155);
            this.rdoNam.Name = "rdoNam";
            this.rdoNam.TabIndex = 6;
            this.rdoNam.TabStop = true;
            this.rdoNam.Text = "Nam";
            //
            // rdoNu
            //
            this.rdoNu.AutoSize = true;
            this.rdoNu.Location = new System.Drawing.Point(460, 155);
            this.rdoNu.Name = "rdoNu";
            this.rdoNu.TabIndex = 7;
            this.rdoNu.Text = "Nữ";
            //
            // lblDiaChi
            //
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Location = new System.Drawing.Point(20, 195);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Text = "Địa chỉ";
            //
            // txtDiaChi
            //
            this.txtDiaChi.Location = new System.Drawing.Point(150, 192);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(430, 30);
            this.txtDiaChi.TabIndex = 8;
            //
            // lblTrinhDo
            //
            this.lblTrinhDo.AutoSize = true;
            this.lblTrinhDo.Location = new System.Drawing.Point(20, 233);
            this.lblTrinhDo.Name = "lblTrinhDo";
            this.lblTrinhDo.Text = "Trình độ đầu vào";
            //
            // txtTrinhDo
            //
            this.txtTrinhDo.Location = new System.Drawing.Point(150, 230);
            this.txtTrinhDo.MaxLength = 100;
            this.txtTrinhDo.Name = "txtTrinhDo";
            this.txtTrinhDo.Size = new System.Drawing.Size(430, 30);
            this.txtTrinhDo.TabIndex = 9;
            //
            // lblMucTieu
            //
            this.lblMucTieu.AutoSize = true;
            this.lblMucTieu.Location = new System.Drawing.Point(20, 271);
            this.lblMucTieu.Name = "lblMucTieu";
            this.lblMucTieu.Text = "Mục tiêu học";
            //
            // txtMucTieu
            //
            this.txtMucTieu.Location = new System.Drawing.Point(150, 268);
            this.txtMucTieu.MaxLength = 200;
            this.txtMucTieu.Name = "txtMucTieu";
            this.txtMucTieu.Size = new System.Drawing.Size(430, 30);
            this.txtMucTieu.TabIndex = 10;
            //
            // grpPhuHuynh
            //
            this.grpPhuHuynh.Controls.Add(this.lblTenPH);
            this.grpPhuHuynh.Controls.Add(this.txtTenPH);
            this.grpPhuHuynh.Controls.Add(this.lblSDTPH);
            this.grpPhuHuynh.Controls.Add(this.txtSDTPH);
            this.grpPhuHuynh.Controls.Add(this.lblQuanHePH);
            this.grpPhuHuynh.Controls.Add(this.txtQuanHePH);
            this.grpPhuHuynh.Location = new System.Drawing.Point(20, 310);
            this.grpPhuHuynh.Name = "grpPhuHuynh";
            this.grpPhuHuynh.Size = new System.Drawing.Size(560, 112);
            this.grpPhuHuynh.TabIndex = 11;
            this.grpPhuHuynh.TabStop = false;
            this.grpPhuHuynh.Text = "Phụ huynh (bắt buộc nếu dưới 18 tuổi)";
            //
            // lblTenPH
            //
            this.lblTenPH.AutoSize = true;
            this.lblTenPH.Location = new System.Drawing.Point(12, 33);
            this.lblTenPH.Name = "lblTenPH";
            this.lblTenPH.Text = "Họ tên";
            //
            // txtTenPH
            //
            this.txtTenPH.Location = new System.Drawing.Point(130, 30);
            this.txtTenPH.MaxLength = 100;
            this.txtTenPH.Name = "txtTenPH";
            this.txtTenPH.Size = new System.Drawing.Size(415, 30);
            this.txtTenPH.TabIndex = 0;
            //
            // lblSDTPH
            //
            this.lblSDTPH.AutoSize = true;
            this.lblSDTPH.Location = new System.Drawing.Point(12, 71);
            this.lblSDTPH.Name = "lblSDTPH";
            this.lblSDTPH.Text = "SĐT";
            //
            // txtSDTPH
            //
            this.txtSDTPH.Location = new System.Drawing.Point(130, 68);
            this.txtSDTPH.MaxLength = 10;
            this.txtSDTPH.Name = "txtSDTPH";
            this.txtSDTPH.Size = new System.Drawing.Size(150, 30);
            this.txtSDTPH.TabIndex = 1;
            //
            // lblQuanHePH
            //
            this.lblQuanHePH.AutoSize = true;
            this.lblQuanHePH.Location = new System.Drawing.Point(292, 71);
            this.lblQuanHePH.Name = "lblQuanHePH";
            this.lblQuanHePH.Text = "Quan hệ";
            //
            // txtQuanHePH
            //
            this.txtQuanHePH.Location = new System.Drawing.Point(370, 68);
            this.txtQuanHePH.MaxLength = 50;
            this.txtQuanHePH.Name = "txtQuanHePH";
            this.txtQuanHePH.Size = new System.Drawing.Size(175, 30);
            this.txtQuanHePH.TabIndex = 2;
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(330, 440);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(110, 40);
            this.btnHuy.TabIndex = 13;
            this.btnHuy.Text = "Hủy";
            //
            // btnTao
            //
            this.btnTao.Location = new System.Drawing.Point(450, 440);
            this.btnTao.Name = "btnTao";
            this.btnTao.Size = new System.Drawing.Size(130, 40);
            this.btnTao.TabIndex = 12;
            this.btnTao.Text = "Tạo hồ sơ";
            this.btnTao.Click += new System.EventHandler(this.btnTao_Click);
            //
            // FrmChuyenHocVien
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(604, 500);
            this.Controls.Add(this.lblKhach);
            this.Controls.Add(this.chkLienKet);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.lblSDT);
            this.Controls.Add(this.txtSDT);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblNgaySinh);
            this.Controls.Add(this.dtpNgaySinh);
            this.Controls.Add(this.lblGioiTinh);
            this.Controls.Add(this.rdoNam);
            this.Controls.Add(this.rdoNu);
            this.Controls.Add(this.lblDiaChi);
            this.Controls.Add(this.txtDiaChi);
            this.Controls.Add(this.lblTrinhDo);
            this.Controls.Add(this.txtTrinhDo);
            this.Controls.Add(this.lblMucTieu);
            this.Controls.Add(this.txtMucTieu);
            this.Controls.Add(this.grpPhuHuynh);
            this.Controls.Add(this.btnTao);
            this.Controls.Add(this.btnHuy);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmChuyenHocVien";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chuyển thành học viên";
            this.Load += new System.EventHandler(this.FrmChuyenHocVien_Load);
            this.grpPhuHuynh.ResumeLayout(false);
            this.grpPhuHuynh.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblKhach;
        private System.Windows.Forms.CheckBox chkLienKet;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.RadioButton rdoNam;
        private System.Windows.Forms.RadioButton rdoNu;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblTrinhDo;
        private System.Windows.Forms.TextBox txtTrinhDo;
        private System.Windows.Forms.Label lblMucTieu;
        private System.Windows.Forms.TextBox txtMucTieu;
        private System.Windows.Forms.GroupBox grpPhuHuynh;
        private System.Windows.Forms.Label lblTenPH;
        private System.Windows.Forms.TextBox txtTenPH;
        private System.Windows.Forms.Label lblSDTPH;
        private System.Windows.Forms.TextBox txtSDTPH;
        private System.Windows.Forms.Label lblQuanHePH;
        private System.Windows.Forms.TextBox txtQuanHePH;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnTao;
    }
}
