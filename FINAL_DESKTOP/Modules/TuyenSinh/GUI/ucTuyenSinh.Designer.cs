namespace FINAL_DESKTOP.Modules.TuyenSinh.GUI
{
    partial class ucTuyenSinh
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
            this.tabTuyenSinh = new System.Windows.Forms.TabControl();
            this.tpKhach = new System.Windows.Forms.TabPage();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaKH = new System.Windows.Forms.Label();
            this.txtMaKH = new System.Windows.Forms.TextBox();
            this.lblMaHV = new System.Windows.Forms.Label();
            this.txtMaHV = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.clbKhoa = new System.Windows.Forms.CheckedListBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnChuyenHV = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.dgvKhach = new System.Windows.Forms.DataGridView();
            this.tpGoiY = new System.Windows.Forms.TabPage();
            this.grpGoiY = new System.Windows.Forms.GroupBox();
            this.lblKhoaGoiY = new System.Windows.Forms.Label();
            this.cboKhoaGoiY = new System.Windows.Forms.ComboBox();
            this.chkConCho = new System.Windows.Forms.CheckBox();
            this.btnXemLop = new System.Windows.Forms.Button();
            this.dgvLop = new System.Windows.Forms.DataGridView();
            this.tpThongKe = new System.Windows.Forms.TabPage();
            this.grpThoiGian = new System.Windows.Forms.GroupBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnXemTK = new System.Windows.Forms.Button();
            this.lblTong = new System.Windows.Forms.Label();
            this.txtTong = new System.Windows.Forms.TextBox();
            this.lblMoi = new System.Windows.Forms.Label();
            this.txtMoi = new System.Windows.Forms.TextBox();
            this.lblDaTuVan = new System.Windows.Forms.Label();
            this.txtDaTuVan = new System.Windows.Forms.TextBox();
            this.lblDaDangKy = new System.Windows.Forms.Label();
            this.txtDaDangKy = new System.Windows.Forms.TextBox();
            this.lblTuChoi = new System.Windows.Forms.Label();
            this.txtTuChoi = new System.Windows.Forms.TextBox();
            this.lblTyLe = new System.Windows.Forms.Label();
            this.txtTyLe = new System.Windows.Forms.TextBox();
            this.grpTheoNV = new System.Windows.Forms.GroupBox();
            this.dgvTheoNV = new System.Windows.Forms.DataGridView();
            this.grpTheoKhoa = new System.Windows.Forms.GroupBox();
            this.dgvTheoKhoa = new System.Windows.Forms.DataGridView();
            this.tabTuyenSinh.SuspendLayout();
            this.tpKhach.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.tpGoiY.SuspendLayout();
            this.grpGoiY.SuspendLayout();
            this.tpThongKe.SuspendLayout();
            this.grpThoiGian.SuspendLayout();
            this.grpTheoNV.SuspendLayout();
            this.grpTheoKhoa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoNV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoKhoa)).BeginInit();
            this.SuspendLayout();
            // 
            // tabTuyenSinh
            // 
            this.tabTuyenSinh.Controls.Add(this.tpKhach);
            this.tabTuyenSinh.Controls.Add(this.tpGoiY);
            this.tabTuyenSinh.Controls.Add(this.tpThongKe);
            this.tabTuyenSinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabTuyenSinh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabTuyenSinh.Location = new System.Drawing.Point(0, 0);
            this.tabTuyenSinh.SelectedIndex = 0;
            this.tabTuyenSinh.Size = new System.Drawing.Size(1060, 720);
            this.tabTuyenSinh.SelectedIndexChanged += new System.EventHandler(this.tabTuyenSinh_SelectedIndexChanged);
            this.tabTuyenSinh.Name = "tabTuyenSinh";
            // 
            // tpKhach
            // 
            this.tpKhach.Controls.Add(this.grpThongTin);
            this.tpKhach.Controls.Add(this.btnThem);
            this.tpKhach.Controls.Add(this.btnSua);
            this.tpKhach.Controls.Add(this.btnLamMoi);
            this.tpKhach.Controls.Add(this.btnChuyenHV);
            this.tpKhach.Controls.Add(this.txtTimKiem);
            this.tpKhach.Controls.Add(this.cboLocTrangThai);
            this.tpKhach.Controls.Add(this.btnTim);
            this.tpKhach.Controls.Add(this.dgvKhach);
            this.tpKhach.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tpKhach.Location = new System.Drawing.Point(4, 26);
            this.tpKhach.Padding = new System.Windows.Forms.Padding(3);
            this.tpKhach.Size = new System.Drawing.Size(1052, 690);
            this.tpKhach.Text = "Khách hàng tiềm năng";
            this.tpKhach.UseVisualStyleBackColor = true;
            this.tpKhach.Name = "tpKhach";
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaKH);
            this.grpThongTin.Controls.Add(this.txtMaKH);
            this.grpThongTin.Controls.Add(this.lblMaHV);
            this.grpThongTin.Controls.Add(this.txtMaHV);
            this.grpThongTin.Controls.Add(this.lblHoTen);
            this.grpThongTin.Controls.Add(this.txtHoTen);
            this.grpThongTin.Controls.Add(this.lblSDT);
            this.grpThongTin.Controls.Add(this.txtSDT);
            this.grpThongTin.Controls.Add(this.lblEmail);
            this.grpThongTin.Controls.Add(this.txtEmail);
            this.grpThongTin.Controls.Add(this.lblNhanVien);
            this.grpThongTin.Controls.Add(this.cboNhanVien);
            this.grpThongTin.Controls.Add(this.lblTrangThai);
            this.grpThongTin.Controls.Add(this.cboTrangThai);
            this.grpThongTin.Controls.Add(this.lblLyDo);
            this.grpThongTin.Controls.Add(this.txtLyDo);
            this.grpThongTin.Controls.Add(this.lblKhoa);
            this.grpThongTin.Controls.Add(this.clbKhoa);
            this.grpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongTin.ForeColor = System.Drawing.Color.Black;
            this.grpThongTin.Location = new System.Drawing.Point(6, 6);
            this.grpThongTin.Size = new System.Drawing.Size(1040, 170);
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin khách hàng";
            this.grpThongTin.Name = "grpThongTin";
            // 
            // lblMaKH
            // 
            this.lblMaKH.AutoSize = true;
            this.lblMaKH.Location = new System.Drawing.Point(12, 31);
            this.lblMaKH.Text = "Mã KH:";
            this.lblMaKH.Name = "lblMaKH";
            // 
            // txtMaKH
            // 
            this.txtMaKH.Location = new System.Drawing.Point(120, 28);
            this.txtMaKH.ReadOnly = true;
            this.txtMaKH.Size = new System.Drawing.Size(200, 25);
            this.txtMaKH.Name = "txtMaKH";
            // 
            // lblMaHV
            // 
            this.lblMaHV.AutoSize = true;
            this.lblMaHV.Location = new System.Drawing.Point(345, 31);
            this.lblMaHV.Text = "Mã học viên:";
            this.lblMaHV.Name = "lblMaHV";
            // 
            // txtMaHV
            // 
            this.txtMaHV.Location = new System.Drawing.Point(455, 28);
            this.txtMaHV.ReadOnly = true;
            this.txtMaHV.Size = new System.Drawing.Size(200, 25);
            this.txtMaHV.Name = "txtMaHV";
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(12, 65);
            this.lblHoTen.Text = "Họ tên:";
            this.lblHoTen.Name = "lblHoTen";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(120, 62);
            this.txtHoTen.Size = new System.Drawing.Size(200, 25);
            this.txtHoTen.Name = "txtHoTen";
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(345, 65);
            this.lblSDT.Text = "Số điện thoại:";
            this.lblSDT.Name = "lblSDT";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(455, 62);
            this.txtSDT.Size = new System.Drawing.Size(200, 25);
            this.txtSDT.Name = "txtSDT";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(12, 99);
            this.lblEmail.Text = "Email:";
            this.lblEmail.Name = "lblEmail";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(120, 96);
            this.txtEmail.Size = new System.Drawing.Size(200, 25);
            this.txtEmail.Name = "txtEmail";
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Location = new System.Drawing.Point(345, 99);
            this.lblNhanVien.Text = "NV phụ trách:";
            this.lblNhanVien.Name = "lblNhanVien";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(455, 96);
            this.cboNhanVien.Size = new System.Drawing.Size(200, 25);
            this.cboNhanVien.Name = "cboNhanVien";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(12, 133);
            this.lblTrangThai.Text = "Trạng thái:";
            this.lblTrangThai.Name = "lblTrangThai";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Mới",
            "Đã tư vấn",
            "Từ chối",
            "Đã đăng ký"});
            this.cboTrangThai.Location = new System.Drawing.Point(120, 130);
            this.cboTrangThai.Size = new System.Drawing.Size(200, 25);
            this.cboTrangThai.SelectedIndexChanged += new System.EventHandler(this.cboTrangThai_SelectedIndexChanged);
            this.cboTrangThai.Name = "cboTrangThai";
            // 
            // lblLyDo
            // 
            this.lblLyDo.AutoSize = true;
            this.lblLyDo.Location = new System.Drawing.Point(345, 133);
            this.lblLyDo.Text = "Lý do từ chối:";
            this.lblLyDo.Name = "lblLyDo";
            // 
            // txtLyDo
            // 
            this.txtLyDo.Location = new System.Drawing.Point(455, 130);
            this.txtLyDo.Size = new System.Drawing.Size(200, 25);
            this.txtLyDo.Name = "txtLyDo";
            // 
            // lblKhoa
            // 
            this.lblKhoa.AutoSize = true;
            this.lblKhoa.Location = new System.Drawing.Point(690, 31);
            this.lblKhoa.Text = "Khóa quan tâm:";
            this.lblKhoa.Name = "lblKhoa";
            // 
            // clbKhoa
            // 
            this.clbKhoa.CheckOnClick = true;
            this.clbKhoa.FormattingEnabled = true;
            this.clbKhoa.Location = new System.Drawing.Point(690, 55);
            this.clbKhoa.Size = new System.Drawing.Size(335, 104);
            this.clbKhoa.Name = "clbKhoa";
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(6, 184);
            this.btnThem.Size = new System.Drawing.Size(104, 34);
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnThem.Name = "btnThem";
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(116, 184);
            this.btnSua.Size = new System.Drawing.Size(104, 34);
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnSua.Name = "btnSua";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(226, 184);
            this.btnLamMoi.Size = new System.Drawing.Size(104, 34);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.btnLamMoi.Name = "btnLamMoi";
            // 
            // btnChuyenHV
            // 
            this.btnChuyenHV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnChuyenHV.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChuyenHV.ForeColor = System.Drawing.Color.White;
            this.btnChuyenHV.Location = new System.Drawing.Point(336, 184);
            this.btnChuyenHV.Size = new System.Drawing.Size(150, 34);
            this.btnChuyenHV.Text = "Chuyển học viên";
            this.btnChuyenHV.UseVisualStyleBackColor = false;
            this.btnChuyenHV.Click += new System.EventHandler(this.btnChuyenHV_Click);
            this.btnChuyenHV.Name = "btnChuyenHV";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(6, 232);
            this.txtTimKiem.Size = new System.Drawing.Size(400, 25);
            this.txtTimKiem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimKiem_KeyDown);
            this.txtTimKiem.Name = "txtTimKiem";
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Items.AddRange(new object[] {
            "Tất cả trạng thái",
            "Mới",
            "Đã tư vấn",
            "Từ chối",
            "Đã đăng ký"});
            this.cboLocTrangThai.Location = new System.Drawing.Point(416, 232);
            this.cboLocTrangThai.Size = new System.Drawing.Size(180, 25);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnTim.Location = new System.Drawing.Point(606, 228);
            this.btnTim.Size = new System.Drawing.Size(95, 34);
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            this.btnTim.Name = "btnTim";
            // 
            // dgvKhach
            // 
            this.dgvKhach.AllowUserToAddRows = false;
            this.dgvKhach.AllowUserToDeleteRows = false;
            this.dgvKhach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKhach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKhach.BackgroundColor = System.Drawing.Color.White;
            this.dgvKhach.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvKhach.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvKhach.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvKhach.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvKhach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKhach.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvKhach.EnableHeadersVisualStyles = false;
            this.dgvKhach.Location = new System.Drawing.Point(6, 272);
            this.dgvKhach.MultiSelect = false;
            this.dgvKhach.ReadOnly = true;
            this.dgvKhach.RowHeadersVisible = false;
            this.dgvKhach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKhach.Size = new System.Drawing.Size(1040, 412);
            this.dgvKhach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKhach_CellClick);
            this.dgvKhach.Name = "dgvKhach";
            // 
            // tpGoiY
            // 
            this.tpGoiY.Controls.Add(this.grpGoiY);
            this.tpGoiY.Controls.Add(this.dgvLop);
            this.tpGoiY.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tpGoiY.Location = new System.Drawing.Point(4, 26);
            this.tpGoiY.Padding = new System.Windows.Forms.Padding(3);
            this.tpGoiY.Size = new System.Drawing.Size(1052, 690);
            this.tpGoiY.Text = "Gợi ý lớp";
            this.tpGoiY.UseVisualStyleBackColor = true;
            this.tpGoiY.Name = "tpGoiY";
            // 
            // grpGoiY
            // 
            this.grpGoiY.Controls.Add(this.lblKhoaGoiY);
            this.grpGoiY.Controls.Add(this.cboKhoaGoiY);
            this.grpGoiY.Controls.Add(this.chkConCho);
            this.grpGoiY.Controls.Add(this.btnXemLop);
            this.grpGoiY.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpGoiY.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpGoiY.ForeColor = System.Drawing.Color.Black;
            this.grpGoiY.Location = new System.Drawing.Point(6, 6);
            this.grpGoiY.Size = new System.Drawing.Size(1040, 70);
            this.grpGoiY.TabStop = false;
            this.grpGoiY.Text = "Lớp đang tuyển sinh";
            this.grpGoiY.Name = "grpGoiY";
            // 
            // lblKhoaGoiY
            // 
            this.lblKhoaGoiY.AutoSize = true;
            this.lblKhoaGoiY.Location = new System.Drawing.Point(12, 31);
            this.lblKhoaGoiY.Text = "Khóa học:";
            this.lblKhoaGoiY.Name = "lblKhoaGoiY";
            // 
            // cboKhoaGoiY
            // 
            this.cboKhoaGoiY.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoaGoiY.FormattingEnabled = true;
            this.cboKhoaGoiY.Location = new System.Drawing.Point(100, 28);
            this.cboKhoaGoiY.Size = new System.Drawing.Size(300, 25);
            this.cboKhoaGoiY.Name = "cboKhoaGoiY";
            // 
            // chkConCho
            // 
            this.chkConCho.AutoSize = true;
            this.chkConCho.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkConCho.Checked = true;
            this.chkConCho.Location = new System.Drawing.Point(425, 30);
            this.chkConCho.Text = "Chỉ lớp còn chỗ";
            this.chkConCho.UseVisualStyleBackColor = true;
            this.chkConCho.Name = "chkConCho";
            // 
            // btnXemLop
            // 
            this.btnXemLop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnXemLop.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemLop.ForeColor = System.Drawing.Color.White;
            this.btnXemLop.Location = new System.Drawing.Point(580, 24);
            this.btnXemLop.Size = new System.Drawing.Size(95, 34);
            this.btnXemLop.Text = "Xem";
            this.btnXemLop.UseVisualStyleBackColor = false;
            this.btnXemLop.Click += new System.EventHandler(this.btnXemLop_Click);
            this.btnXemLop.Name = "btnXemLop";
            // 
            // dgvLop
            // 
            this.dgvLop.AllowUserToAddRows = false;
            this.dgvLop.AllowUserToDeleteRows = false;
            this.dgvLop.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLop.BackgroundColor = System.Drawing.Color.White;
            this.dgvLop.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvLop.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvLop.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvLop.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvLop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLop.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvLop.EnableHeadersVisualStyles = false;
            this.dgvLop.Location = new System.Drawing.Point(6, 86);
            this.dgvLop.MultiSelect = false;
            this.dgvLop.ReadOnly = true;
            this.dgvLop.RowHeadersVisible = false;
            this.dgvLop.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLop.Size = new System.Drawing.Size(1040, 598);
            this.dgvLop.Name = "dgvLop";
            // 
            // tpThongKe
            // 
            this.tpThongKe.Controls.Add(this.grpThoiGian);
            this.tpThongKe.Controls.Add(this.grpTheoNV);
            this.tpThongKe.Controls.Add(this.grpTheoKhoa);
            this.tpThongKe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tpThongKe.Location = new System.Drawing.Point(4, 26);
            this.tpThongKe.Padding = new System.Windows.Forms.Padding(3);
            this.tpThongKe.Size = new System.Drawing.Size(1052, 690);
            this.tpThongKe.Text = "Thống kê";
            this.tpThongKe.UseVisualStyleBackColor = true;
            this.tpThongKe.Name = "tpThongKe";
            // 
            // grpThoiGian
            // 
            this.grpThoiGian.Controls.Add(this.lblTuNgay);
            this.grpThoiGian.Controls.Add(this.dtpTuNgay);
            this.grpThoiGian.Controls.Add(this.lblDenNgay);
            this.grpThoiGian.Controls.Add(this.dtpDenNgay);
            this.grpThoiGian.Controls.Add(this.btnXemTK);
            this.grpThoiGian.Controls.Add(this.lblTong);
            this.grpThoiGian.Controls.Add(this.txtTong);
            this.grpThoiGian.Controls.Add(this.lblMoi);
            this.grpThoiGian.Controls.Add(this.txtMoi);
            this.grpThoiGian.Controls.Add(this.lblDaTuVan);
            this.grpThoiGian.Controls.Add(this.txtDaTuVan);
            this.grpThoiGian.Controls.Add(this.lblDaDangKy);
            this.grpThoiGian.Controls.Add(this.txtDaDangKy);
            this.grpThoiGian.Controls.Add(this.lblTuChoi);
            this.grpThoiGian.Controls.Add(this.txtTuChoi);
            this.grpThoiGian.Controls.Add(this.lblTyLe);
            this.grpThoiGian.Controls.Add(this.txtTyLe);
            this.grpThoiGian.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThoiGian.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThoiGian.ForeColor = System.Drawing.Color.Black;
            this.grpThoiGian.Location = new System.Drawing.Point(6, 6);
            this.grpThoiGian.Size = new System.Drawing.Size(1040, 120);
            this.grpThoiGian.TabStop = false;
            this.grpThoiGian.Text = "Báo cáo chuyển đổi";
            this.grpThoiGian.Name = "grpThoiGian";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(12, 32);
            this.lblTuNgay.Text = "Từ ngày:";
            this.lblTuNgay.Name = "lblTuNgay";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(90, 28);
            this.dtpTuNgay.Size = new System.Drawing.Size(150, 25);
            this.dtpTuNgay.Name = "dtpTuNgay";
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(265, 32);
            this.lblDenNgay.Text = "Đến ngày:";
            this.lblDenNgay.Name = "lblDenNgay";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(345, 28);
            this.dtpDenNgay.Size = new System.Drawing.Size(150, 25);
            this.dtpDenNgay.Name = "dtpDenNgay";
            // 
            // btnXemTK
            // 
            this.btnXemTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnXemTK.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemTK.ForeColor = System.Drawing.Color.White;
            this.btnXemTK.Location = new System.Drawing.Point(520, 24);
            this.btnXemTK.Size = new System.Drawing.Size(95, 34);
            this.btnXemTK.Text = "Xem";
            this.btnXemTK.UseVisualStyleBackColor = false;
            this.btnXemTK.Click += new System.EventHandler(this.btnXemTK_Click);
            this.btnXemTK.Name = "btnXemTK";
            // 
            // lblTong
            // 
            this.lblTong.AutoSize = true;
            this.lblTong.Location = new System.Drawing.Point(12, 79);
            this.lblTong.Text = "Tổng khách:";
            this.lblTong.Name = "lblTong";
            // 
            // txtTong
            // 
            this.txtTong.Location = new System.Drawing.Point(94, 76);
            this.txtTong.ReadOnly = true;
            this.txtTong.Size = new System.Drawing.Size(70, 25);
            this.txtTong.Name = "txtTong";
            // 
            // lblMoi
            // 
            this.lblMoi.AutoSize = true;
            this.lblMoi.Location = new System.Drawing.Point(196, 79);
            this.lblMoi.Text = "Mới:";
            this.lblMoi.Name = "lblMoi";
            // 
            // txtMoi
            // 
            this.txtMoi.Location = new System.Drawing.Point(234, 76);
            this.txtMoi.ReadOnly = true;
            this.txtMoi.Size = new System.Drawing.Size(70, 25);
            this.txtMoi.Name = "txtMoi";
            // 
            // lblDaTuVan
            // 
            this.lblDaTuVan.AutoSize = true;
            this.lblDaTuVan.Location = new System.Drawing.Point(336, 79);
            this.lblDaTuVan.Text = "Đã tư vấn:";
            this.lblDaTuVan.Name = "lblDaTuVan";
            // 
            // txtDaTuVan
            // 
            this.txtDaTuVan.Location = new System.Drawing.Point(408, 76);
            this.txtDaTuVan.ReadOnly = true;
            this.txtDaTuVan.Size = new System.Drawing.Size(70, 25);
            this.txtDaTuVan.Name = "txtDaTuVan";
            // 
            // lblDaDangKy
            // 
            this.lblDaDangKy.AutoSize = true;
            this.lblDaDangKy.Location = new System.Drawing.Point(510, 79);
            this.lblDaDangKy.Text = "Đã đăng ký:";
            this.lblDaDangKy.Name = "lblDaDangKy";
            // 
            // txtDaDangKy
            // 
            this.txtDaDangKy.Location = new System.Drawing.Point(590, 76);
            this.txtDaDangKy.ReadOnly = true;
            this.txtDaDangKy.Size = new System.Drawing.Size(70, 25);
            this.txtDaDangKy.Name = "txtDaDangKy";
            // 
            // lblTuChoi
            // 
            this.lblTuChoi.AutoSize = true;
            this.lblTuChoi.Location = new System.Drawing.Point(692, 79);
            this.lblTuChoi.Text = "Từ chối:";
            this.lblTuChoi.Name = "lblTuChoi";
            // 
            // txtTuChoi
            // 
            this.txtTuChoi.Location = new System.Drawing.Point(750, 76);
            this.txtTuChoi.ReadOnly = true;
            this.txtTuChoi.Size = new System.Drawing.Size(70, 25);
            this.txtTuChoi.Name = "txtTuChoi";
            // 
            // lblTyLe
            // 
            this.lblTyLe.AutoSize = true;
            this.lblTyLe.Location = new System.Drawing.Point(852, 79);
            this.lblTyLe.Text = "Tỷ lệ chuyển đổi:";
            this.lblTyLe.Name = "lblTyLe";
            // 
            // txtTyLe
            // 
            this.txtTyLe.Location = new System.Drawing.Point(970, 76);
            this.txtTyLe.ReadOnly = true;
            this.txtTyLe.Size = new System.Drawing.Size(70, 25);
            this.txtTyLe.Name = "txtTyLe";
            // 
            // grpTheoNV
            // 
            this.grpTheoNV.Controls.Add(this.dgvTheoNV);
            this.grpTheoNV.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpTheoNV.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTheoNV.ForeColor = System.Drawing.Color.Black;
            this.grpTheoNV.Location = new System.Drawing.Point(6, 134);
            this.grpTheoNV.Size = new System.Drawing.Size(515, 550);
            this.grpTheoNV.TabStop = false;
            this.grpTheoNV.Text = "Theo nhân viên phụ trách";
            this.grpTheoNV.Name = "grpTheoNV";
            // 
            // dgvTheoNV
            // 
            this.dgvTheoNV.AllowUserToAddRows = false;
            this.dgvTheoNV.AllowUserToDeleteRows = false;
            this.dgvTheoNV.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTheoNV.BackgroundColor = System.Drawing.Color.White;
            this.dgvTheoNV.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvTheoNV.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvTheoNV.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvTheoNV.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvTheoNV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTheoNV.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvTheoNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTheoNV.EnableHeadersVisualStyles = false;
            this.dgvTheoNV.Location = new System.Drawing.Point(3, 21);
            this.dgvTheoNV.MultiSelect = false;
            this.dgvTheoNV.ReadOnly = true;
            this.dgvTheoNV.RowHeadersVisible = false;
            this.dgvTheoNV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTheoNV.Size = new System.Drawing.Size(509, 526);
            this.dgvTheoNV.Name = "dgvTheoNV";
            // 
            // grpTheoKhoa
            // 
            this.grpTheoKhoa.Controls.Add(this.dgvTheoKhoa);
            this.grpTheoKhoa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTheoKhoa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTheoKhoa.ForeColor = System.Drawing.Color.Black;
            this.grpTheoKhoa.Location = new System.Drawing.Point(531, 134);
            this.grpTheoKhoa.Size = new System.Drawing.Size(515, 550);
            this.grpTheoKhoa.TabStop = false;
            this.grpTheoKhoa.Text = "Theo khóa học";
            this.grpTheoKhoa.Name = "grpTheoKhoa";
            // 
            // dgvTheoKhoa
            // 
            this.dgvTheoKhoa.AllowUserToAddRows = false;
            this.dgvTheoKhoa.AllowUserToDeleteRows = false;
            this.dgvTheoKhoa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTheoKhoa.BackgroundColor = System.Drawing.Color.White;
            this.dgvTheoKhoa.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvTheoKhoa.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvTheoKhoa.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvTheoKhoa.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvTheoKhoa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTheoKhoa.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvTheoKhoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTheoKhoa.EnableHeadersVisualStyles = false;
            this.dgvTheoKhoa.Location = new System.Drawing.Point(3, 21);
            this.dgvTheoKhoa.MultiSelect = false;
            this.dgvTheoKhoa.ReadOnly = true;
            this.dgvTheoKhoa.RowHeadersVisible = false;
            this.dgvTheoKhoa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTheoKhoa.Size = new System.Drawing.Size(509, 526);
            this.dgvTheoKhoa.Name = "dgvTheoKhoa";
            // 
            // ucTuyenSinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabTuyenSinh);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ucTuyenSinh";
            this.Size = new System.Drawing.Size(1060, 720);
            this.Load += new System.EventHandler(this.ucTuyenSinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoNV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoKhoa)).EndInit();
            this.grpTheoKhoa.ResumeLayout(false);
            this.grpTheoKhoa.PerformLayout();
            this.grpTheoNV.ResumeLayout(false);
            this.grpTheoNV.PerformLayout();
            this.grpThoiGian.ResumeLayout(false);
            this.grpThoiGian.PerformLayout();
            this.tpThongKe.ResumeLayout(false);
            this.tpThongKe.PerformLayout();
            this.grpGoiY.ResumeLayout(false);
            this.grpGoiY.PerformLayout();
            this.tpGoiY.ResumeLayout(false);
            this.tpGoiY.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.tpKhach.ResumeLayout(false);
            this.tpKhach.PerformLayout();
            this.tabTuyenSinh.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabTuyenSinh;
        private System.Windows.Forms.TabPage tpKhach;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaKH;
        private System.Windows.Forms.TextBox txtMaKH;
        private System.Windows.Forms.Label lblMaHV;
        private System.Windows.Forms.TextBox txtMaHV;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label lblLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.CheckedListBox clbKhoa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnChuyenHV;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView dgvKhach;
        private System.Windows.Forms.TabPage tpGoiY;
        private System.Windows.Forms.GroupBox grpGoiY;
        private System.Windows.Forms.Label lblKhoaGoiY;
        private System.Windows.Forms.ComboBox cboKhoaGoiY;
        private System.Windows.Forms.CheckBox chkConCho;
        private System.Windows.Forms.Button btnXemLop;
        private System.Windows.Forms.DataGridView dgvLop;
        private System.Windows.Forms.TabPage tpThongKe;
        private System.Windows.Forms.GroupBox grpThoiGian;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnXemTK;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.TextBox txtTong;
        private System.Windows.Forms.Label lblMoi;
        private System.Windows.Forms.TextBox txtMoi;
        private System.Windows.Forms.Label lblDaTuVan;
        private System.Windows.Forms.TextBox txtDaTuVan;
        private System.Windows.Forms.Label lblDaDangKy;
        private System.Windows.Forms.TextBox txtDaDangKy;
        private System.Windows.Forms.Label lblTuChoi;
        private System.Windows.Forms.TextBox txtTuChoi;
        private System.Windows.Forms.Label lblTyLe;
        private System.Windows.Forms.TextBox txtTyLe;
        private System.Windows.Forms.GroupBox grpTheoNV;
        private System.Windows.Forms.DataGridView dgvTheoNV;
        private System.Windows.Forms.GroupBox grpTheoKhoa;
        private System.Windows.Forms.DataGridView dgvTheoKhoa;
    }
}
