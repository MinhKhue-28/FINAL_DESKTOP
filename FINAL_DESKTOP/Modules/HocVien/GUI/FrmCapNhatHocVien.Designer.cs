namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    partial class FrmCapNhatHocVien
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
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.pnlCaNhan = new System.Windows.Forms.Panel();
            this.pnlHeadCaNhan = new System.Windows.Forms.Panel();
            this.lblHeadCaNhan = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.pnlHocTap = new System.Windows.Forms.Panel();
            this.pnlHeadHocTap = new System.Windows.Forms.Panel();
            this.lblHeadHocTap = new System.Windows.Forms.Label();
            this.lblTrinhDo = new System.Windows.Forms.Label();
            this.cboTrinhDo = new System.Windows.Forms.ComboBox();
            this.lblMucTieu = new System.Windows.Forms.Label();
            this.txtMucTieu = new System.Windows.Forms.TextBox();
            this.pnlPhuHuynh = new System.Windows.Forms.Panel();
            this.pnlHeadPhuHuynh = new System.Windows.Forms.Panel();
            this.lblHeadPhuHuynh = new System.Windows.Forms.Label();
            this.lblTenPH = new System.Windows.Forms.Label();
            this.txtTenPH = new System.Windows.Forms.TextBox();
            this.lblSDTPH = new System.Windows.Forms.Label();
            this.txtSDTPH = new System.Windows.Forms.TextBox();
            this.lblQuanHe = new System.Windows.Forms.Label();
            this.cboQuanHe = new System.Windows.Forms.ComboBox();
            this.pnlCuoi = new System.Windows.Forms.Panel();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.pnlTieuDe.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.pnlCaNhan.SuspendLayout();
            this.pnlHeadCaNhan.SuspendLayout();
            this.pnlHocTap.SuspendLayout();
            this.pnlHeadHocTap.SuspendLayout();
            this.pnlPhuHuynh.SuspendLayout();
            this.pnlHeadPhuHuynh.SuspendLayout();
            this.pnlCuoi.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTieuDe
            // 
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(780, 56);
            this.pnlTieuDe.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(780, 56);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thêm học viên mới";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlNoiDung
            // 
            this.pnlNoiDung.AutoScroll = true;
            this.pnlNoiDung.BackColor = System.Drawing.Color.White;
            this.pnlNoiDung.Controls.Add(this.pnlPhuHuynh);
            this.pnlNoiDung.Controls.Add(this.pnlHocTap);
            this.pnlNoiDung.Controls.Add(this.pnlCaNhan);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(0, 56);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Size = new System.Drawing.Size(780, 504);
            this.pnlNoiDung.TabIndex = 1;
            // 
            // pnlCaNhan
            // 
            this.pnlCaNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.pnlCaNhan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCaNhan.Controls.Add(this.cboTrangThai);
            this.pnlCaNhan.Controls.Add(this.lblTrangThai);
            this.pnlCaNhan.Controls.Add(this.txtDiaChi);
            this.pnlCaNhan.Controls.Add(this.lblDiaChi);
            this.pnlCaNhan.Controls.Add(this.txtEmail);
            this.pnlCaNhan.Controls.Add(this.lblEmail);
            this.pnlCaNhan.Controls.Add(this.dtpNgaySinh);
            this.pnlCaNhan.Controls.Add(this.lblNgaySinh);
            this.pnlCaNhan.Controls.Add(this.cboGioiTinh);
            this.pnlCaNhan.Controls.Add(this.lblGioiTinh);
            this.pnlCaNhan.Controls.Add(this.txtSDT);
            this.pnlCaNhan.Controls.Add(this.lblSDT);
            this.pnlCaNhan.Controls.Add(this.txtHoTen);
            this.pnlCaNhan.Controls.Add(this.lblHoTen);
            this.pnlCaNhan.Controls.Add(this.pnlHeadCaNhan);
            this.pnlCaNhan.Location = new System.Drawing.Point(24, 16);
            this.pnlCaNhan.Name = "pnlCaNhan";
            this.pnlCaNhan.Size = new System.Drawing.Size(732, 210);
            this.pnlCaNhan.TabIndex = 0;
            // 
            // pnlHeadCaNhan
            // 
            this.pnlHeadCaNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.pnlHeadCaNhan.Controls.Add(this.lblHeadCaNhan);
            this.pnlHeadCaNhan.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeadCaNhan.Location = new System.Drawing.Point(0, 0);
            this.pnlHeadCaNhan.Name = "pnlHeadCaNhan";
            this.pnlHeadCaNhan.Size = new System.Drawing.Size(730, 34);
            this.pnlHeadCaNhan.TabIndex = 0;
            // 
            // lblHeadCaNhan
            // 
            this.lblHeadCaNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeadCaNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeadCaNhan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblHeadCaNhan.Location = new System.Drawing.Point(0, 0);
            this.lblHeadCaNhan.Name = "lblHeadCaNhan";
            this.lblHeadCaNhan.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.lblHeadCaNhan.Size = new System.Drawing.Size(730, 34);
            this.lblHeadCaNhan.TabIndex = 0;
            this.lblHeadCaNhan.Text = "Thông tin cá nhân";
            this.lblHeadCaNhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHoTen
            // 
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHoTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblHoTen.Location = new System.Drawing.Point(16, 48);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(80, 28);
            this.lblHoTen.TabIndex = 1;
            this.lblHoTen.Text = "Họ tên *";
            this.lblHoTen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtHoTen
            // 
            this.txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtHoTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.txtHoTen.Location = new System.Drawing.Point(100, 48);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(220, 25);
            this.txtHoTen.TabIndex = 0;
            // 
            // lblSDT
            // 
            this.lblSDT.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSDT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblSDT.Location = new System.Drawing.Point(336, 48);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(58, 28);
            this.lblSDT.TabIndex = 3;
            this.lblSDT.Text = "SĐT *";
            this.lblSDT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSDT
            // 
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDT.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSDT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.txtSDT.Location = new System.Drawing.Point(398, 48);
            this.txtSDT.MaxLength = 10;
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(134, 25);
            this.txtSDT.TabIndex = 1;
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGioiTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblGioiTinh.Location = new System.Drawing.Point(546, 48);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(70, 28);
            this.lblGioiTinh.TabIndex = 5;
            this.lblGioiTinh.Text = "Giới tính";
            this.lblGioiTinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboGioiTinh
            // 
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboGioiTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.cboGioiTinh.FormattingEnabled = true;
            this.cboGioiTinh.Items.AddRange(new object[] {
            "Nam",
            "Nữ",
            "Khác"});
            this.cboGioiTinh.Location = new System.Drawing.Point(618, 48);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.Size = new System.Drawing.Size(96, 25);
            this.cboGioiTinh.TabIndex = 2;
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNgaySinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblNgaySinh.Location = new System.Drawing.Point(16, 88);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(80, 28);
            this.lblNgaySinh.TabIndex = 7;
            this.lblNgaySinh.Text = "Ngày sinh *";
            this.lblNgaySinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(100, 88);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(220, 25);
            this.dtpNgaySinh.TabIndex = 3;
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblEmail.Location = new System.Drawing.Point(336, 88);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(58, 28);
            this.lblEmail.TabIndex = 9;
            this.lblEmail.Text = "Email *";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.txtEmail.Location = new System.Drawing.Point(398, 88);
            this.txtEmail.MaxLength = 120;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(316, 25);
            this.txtEmail.TabIndex = 4;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDiaChi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblDiaChi.Location = new System.Drawing.Point(16, 128);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(80, 28);
            this.lblDiaChi.TabIndex = 11;
            this.lblDiaChi.Text = "Địa chỉ";
            this.lblDiaChi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDiaChi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.txtDiaChi.Location = new System.Drawing.Point(100, 128);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(614, 25);
            this.txtDiaChi.TabIndex = 5;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblTrangThai.Location = new System.Drawing.Point(16, 168);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(116, 28);
            this.lblTrangThai.TabIndex = 13;
            this.lblTrangThai.Text = "Trạng thái hồ sơ";
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Mới",
            "Đã ghi danh",
            "Đang học",
            "Đã hoàn thành",
            "Đã nghỉ"});
            this.cboTrangThai.Location = new System.Drawing.Point(140, 168);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(220, 25);
            this.cboTrangThai.TabIndex = 6;
            // 
            // pnlHocTap
            // 
            this.pnlHocTap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.pnlHocTap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHocTap.Controls.Add(this.txtMucTieu);
            this.pnlHocTap.Controls.Add(this.lblMucTieu);
            this.pnlHocTap.Controls.Add(this.cboTrinhDo);
            this.pnlHocTap.Controls.Add(this.lblTrinhDo);
            this.pnlHocTap.Controls.Add(this.pnlHeadHocTap);
            this.pnlHocTap.Location = new System.Drawing.Point(24, 240);
            this.pnlHocTap.Name = "pnlHocTap";
            this.pnlHocTap.Size = new System.Drawing.Size(732, 122);
            this.pnlHocTap.TabIndex = 1;
            // 
            // pnlHeadHocTap
            // 
            this.pnlHeadHocTap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.pnlHeadHocTap.Controls.Add(this.lblHeadHocTap);
            this.pnlHeadHocTap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeadHocTap.Location = new System.Drawing.Point(0, 0);
            this.pnlHeadHocTap.Name = "pnlHeadHocTap";
            this.pnlHeadHocTap.Size = new System.Drawing.Size(730, 34);
            this.pnlHeadHocTap.TabIndex = 0;
            // 
            // lblHeadHocTap
            // 
            this.lblHeadHocTap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeadHocTap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeadHocTap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblHeadHocTap.Location = new System.Drawing.Point(0, 0);
            this.lblHeadHocTap.Name = "lblHeadHocTap";
            this.lblHeadHocTap.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.lblHeadHocTap.Size = new System.Drawing.Size(730, 34);
            this.lblHeadHocTap.TabIndex = 0;
            this.lblHeadHocTap.Text = "Thông tin học tập";
            this.lblHeadHocTap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTrinhDo
            // 
            this.lblTrinhDo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTrinhDo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblTrinhDo.Location = new System.Drawing.Point(16, 46);
            this.lblTrinhDo.Name = "lblTrinhDo";
            this.lblTrinhDo.Size = new System.Drawing.Size(124, 28);
            this.lblTrinhDo.TabIndex = 1;
            this.lblTrinhDo.Text = "Trình độ đầu vào";
            this.lblTrinhDo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboTrinhDo
            // 
            this.cboTrinhDo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTrinhDo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.cboTrinhDo.FormattingEnabled = true;
            this.cboTrinhDo.Items.AddRange(new object[] {
            "A1",
            "A2",
            "B1",
            "4.5",
            "5.0",
            "450+",
            "700+"});
            this.cboTrinhDo.Location = new System.Drawing.Point(146, 46);
            this.cboTrinhDo.Name = "cboTrinhDo";
            this.cboTrinhDo.Size = new System.Drawing.Size(568, 25);
            this.cboTrinhDo.TabIndex = 0;
            // 
            // lblMucTieu
            // 
            this.lblMucTieu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMucTieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblMucTieu.Location = new System.Drawing.Point(16, 82);
            this.lblMucTieu.Name = "lblMucTieu";
            this.lblMucTieu.Size = new System.Drawing.Size(124, 28);
            this.lblMucTieu.TabIndex = 3;
            this.lblMucTieu.Text = "Mục tiêu học";
            this.lblMucTieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMucTieu
            // 
            this.txtMucTieu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMucTieu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMucTieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.txtMucTieu.Location = new System.Drawing.Point(146, 82);
            this.txtMucTieu.MaxLength = 150;
            this.txtMucTieu.Name = "txtMucTieu";
            this.txtMucTieu.Size = new System.Drawing.Size(568, 25);
            this.txtMucTieu.TabIndex = 1;
            // 
            // pnlPhuHuynh
            // 
            this.pnlPhuHuynh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.pnlPhuHuynh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPhuHuynh.Controls.Add(this.cboQuanHe);
            this.pnlPhuHuynh.Controls.Add(this.lblQuanHe);
            this.pnlPhuHuynh.Controls.Add(this.txtSDTPH);
            this.pnlPhuHuynh.Controls.Add(this.lblSDTPH);
            this.pnlPhuHuynh.Controls.Add(this.txtTenPH);
            this.pnlPhuHuynh.Controls.Add(this.lblTenPH);
            this.pnlPhuHuynh.Controls.Add(this.pnlHeadPhuHuynh);
            this.pnlPhuHuynh.Location = new System.Drawing.Point(24, 376);
            this.pnlPhuHuynh.Name = "pnlPhuHuynh";
            this.pnlPhuHuynh.Size = new System.Drawing.Size(732, 120);
            this.pnlPhuHuynh.TabIndex = 2;
            // 
            // pnlHeadPhuHuynh
            // 
            this.pnlHeadPhuHuynh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.pnlHeadPhuHuynh.Controls.Add(this.lblHeadPhuHuynh);
            this.pnlHeadPhuHuynh.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeadPhuHuynh.Location = new System.Drawing.Point(0, 0);
            this.pnlHeadPhuHuynh.Name = "pnlHeadPhuHuynh";
            this.pnlHeadPhuHuynh.Size = new System.Drawing.Size(730, 34);
            this.pnlHeadPhuHuynh.TabIndex = 0;
            // 
            // lblHeadPhuHuynh
            // 
            this.lblHeadPhuHuynh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeadPhuHuynh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeadPhuHuynh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblHeadPhuHuynh.Location = new System.Drawing.Point(0, 0);
            this.lblHeadPhuHuynh.Name = "lblHeadPhuHuynh";
            this.lblHeadPhuHuynh.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.lblHeadPhuHuynh.Size = new System.Drawing.Size(730, 34);
            this.lblHeadPhuHuynh.TabIndex = 0;
            this.lblHeadPhuHuynh.Text = "Phụ huynh / người liên hệ (bắt buộc nếu dưới 18 tuổi)";
            this.lblHeadPhuHuynh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTenPH
            // 
            this.lblTenPH.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTenPH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblTenPH.Location = new System.Drawing.Point(16, 46);
            this.lblTenPH.Name = "lblTenPH";
            this.lblTenPH.Size = new System.Drawing.Size(124, 28);
            this.lblTenPH.TabIndex = 1;
            this.lblTenPH.Text = "Họ tên phụ huynh";
            this.lblTenPH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTenPH
            // 
            this.txtTenPH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenPH.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTenPH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.txtTenPH.Location = new System.Drawing.Point(146, 46);
            this.txtTenPH.MaxLength = 100;
            this.txtTenPH.Name = "txtTenPH";
            this.txtTenPH.Size = new System.Drawing.Size(568, 25);
            this.txtTenPH.TabIndex = 0;
            // 
            // lblSDTPH
            // 
            this.lblSDTPH.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSDTPH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblSDTPH.Location = new System.Drawing.Point(16, 82);
            this.lblSDTPH.Name = "lblSDTPH";
            this.lblSDTPH.Size = new System.Drawing.Size(124, 28);
            this.lblSDTPH.TabIndex = 3;
            this.lblSDTPH.Text = "SĐT phụ huynh";
            this.lblSDTPH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSDTPH
            // 
            this.txtSDTPH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDTPH.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSDTPH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.txtSDTPH.Location = new System.Drawing.Point(146, 82);
            this.txtSDTPH.MaxLength = 10;
            this.txtSDTPH.Name = "txtSDTPH";
            this.txtSDTPH.Size = new System.Drawing.Size(220, 25);
            this.txtSDTPH.TabIndex = 1;
            // 
            // lblQuanHe
            // 
            this.lblQuanHe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblQuanHe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblQuanHe.Location = new System.Drawing.Point(398, 82);
            this.lblQuanHe.Name = "lblQuanHe";
            this.lblQuanHe.Size = new System.Drawing.Size(76, 28);
            this.lblQuanHe.TabIndex = 5;
            this.lblQuanHe.Text = "Quan hệ";
            this.lblQuanHe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboQuanHe
            // 
            this.cboQuanHe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQuanHe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboQuanHe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.cboQuanHe.FormattingEnabled = true;
            this.cboQuanHe.Items.AddRange(new object[] {
            "",
            "Cha",
            "Mẹ",
            "Anh/Chị",
            "Người giám hộ"});
            this.cboQuanHe.Location = new System.Drawing.Point(480, 82);
            this.cboQuanHe.Name = "cboQuanHe";
            this.cboQuanHe.Size = new System.Drawing.Size(234, 25);
            this.cboQuanHe.TabIndex = 2;
            // 
            // pnlCuoi
            // 
            this.pnlCuoi.BackColor = System.Drawing.Color.White;
            this.pnlCuoi.Controls.Add(this.btnLuu);
            this.pnlCuoi.Controls.Add(this.btnHuy);
            this.pnlCuoi.Controls.Add(this.lblThongBao);
            this.pnlCuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCuoi.Location = new System.Drawing.Point(0, 560);
            this.pnlCuoi.Name = "pnlCuoi";
            this.pnlCuoi.Size = new System.Drawing.Size(780, 64);
            this.pnlCuoi.TabIndex = 2;
            // 
            // lblThongBao
            // 
            this.lblThongBao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThongBao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(39)))), ((int)(((byte)(55)))));
            this.lblThongBao.Location = new System.Drawing.Point(24, 12);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(460, 40);
            this.lblThongBao.TabIndex = 0;
            this.lblThongBao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(212)))), ((int)(((byte)(243)))));
            this.btnHuy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(229)))), ((int)(((byte)(252)))));
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(72)))), ((int)(((byte)(172)))));
            this.btnHuy.Location = new System.Drawing.Point(498, 12);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(120, 38);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(87)))), ((int)(((byte)(143)))));
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(630, 12);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(126, 38);
            this.btnLuu.TabIndex = 2;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FrmCapNhatHocVien
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(780, 624);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlCuoi);
            this.Controls.Add(this.pnlTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmCapNhatHocVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hồ sơ học viên";
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlNoiDung.ResumeLayout(false);
            this.pnlCaNhan.ResumeLayout(false);
            this.pnlCaNhan.PerformLayout();
            this.pnlHeadCaNhan.ResumeLayout(false);
            this.pnlHocTap.ResumeLayout(false);
            this.pnlHocTap.PerformLayout();
            this.pnlHeadHocTap.ResumeLayout(false);
            this.pnlPhuHuynh.ResumeLayout(false);
            this.pnlPhuHuynh.PerformLayout();
            this.pnlHeadPhuHuynh.ResumeLayout(false);
            this.pnlCuoi.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Panel pnlCaNhan;
        private System.Windows.Forms.Panel pnlHeadCaNhan;
        private System.Windows.Forms.Label lblHeadCaNhan;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Panel pnlHocTap;
        private System.Windows.Forms.Panel pnlHeadHocTap;
        private System.Windows.Forms.Label lblHeadHocTap;
        private System.Windows.Forms.Label lblTrinhDo;
        private System.Windows.Forms.ComboBox cboTrinhDo;
        private System.Windows.Forms.Label lblMucTieu;
        private System.Windows.Forms.TextBox txtMucTieu;
        private System.Windows.Forms.Panel pnlPhuHuynh;
        private System.Windows.Forms.Panel pnlHeadPhuHuynh;
        private System.Windows.Forms.Label lblHeadPhuHuynh;
        private System.Windows.Forms.Label lblTenPH;
        private System.Windows.Forms.TextBox txtTenPH;
        private System.Windows.Forms.Label lblSDTPH;
        private System.Windows.Forms.TextBox txtSDTPH;
        private System.Windows.Forms.Label lblQuanHe;
        private System.Windows.Forms.ComboBox cboQuanHe;
        private System.Windows.Forms.Panel pnlCuoi;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
    }
}
