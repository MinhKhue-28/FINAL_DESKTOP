namespace FINAL_DESKTOP.Modules.GhiDanh.GUI
{
    partial class ucDanhSachGhiDanh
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpThongTinGhiDanh = new System.Windows.Forms.GroupBox();
            this.tlpThongTin = new System.Windows.Forms.TableLayoutPanel();
            this.lblMaHocVien = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblSoDienThoai = new System.Windows.Forms.Label();
            this.txtMaHocVien = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.lblNgayGhiDanh = new System.Windows.Forms.Label();
            this.lblNgayBatDauHoc = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.dtpNgayGhiDanh = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayBatDauHoc = new System.Windows.Forms.DateTimePicker();
            this.lblHocPhiGoc = new System.Windows.Forms.Label();
            this.lblGiamGia = new System.Windows.Forms.Label();
            this.lblHocPhiPhaiThu = new System.Windows.Forms.Label();
            this.txtHocPhiGoc = new System.Windows.Forms.TextBox();
            this.txtGiamGia = new System.Windows.Forms.TextBox();
            this.txtHocPhiPhaiThu = new System.Windows.Forms.TextBox();
            this.flpChucNang = new System.Windows.Forms.FlowLayoutPanel();
            this.btnThemGhiDanh = new System.Windows.Forms.Button();
            this.btnSuaGhiDanh = new System.Windows.Forms.Button();
            this.btnXoaGhiDanh = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgGhiDanh = new System.Windows.Forms.DataGridView();
            this.colMaGhiDanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHocVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayGhiDanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHocPhiPhaiThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiamGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThaiGhiDanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.btnXemDanhSach = new System.Windows.Forms.Button();
            this.btnTheoDoiHocPhi = new System.Windows.Forms.Button();
            this.btnBaoLuu = new System.Windows.Forms.Button();
            this.grpThongTinGhiDanh.SuspendLayout();
            this.tlpThongTin.SuspendLayout();
            this.flpChucNang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgGhiDanh)).BeginInit();
            this.pnlDuoi.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblTieuDe.Location = new System.Drawing.Point(10, 10);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(860, 40);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "DANH SÁCH GHI DANH";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpThongTinGhiDanh
            // 
            this.grpThongTinGhiDanh.Controls.Add(this.tlpThongTin);
            this.grpThongTinGhiDanh.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpThongTinGhiDanh.ForeColor = System.Drawing.Color.Black;
            this.grpThongTinGhiDanh.Location = new System.Drawing.Point(10, 50);
            this.grpThongTinGhiDanh.Name = "grpThongTinGhiDanh";
            this.grpThongTinGhiDanh.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.grpThongTinGhiDanh.Size = new System.Drawing.Size(860, 195);
            this.grpThongTinGhiDanh.TabIndex = 1;
            this.grpThongTinGhiDanh.TabStop = false;
            this.grpThongTinGhiDanh.Text = "Thông tin ghi danh";
            // 
            // tlpThongTin
            // 
            this.tlpThongTin.ColumnCount = 3;
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpThongTin.Controls.Add(this.lblMaHocVien, 0, 0);
            this.tlpThongTin.Controls.Add(this.lblHoTen, 1, 0);
            this.tlpThongTin.Controls.Add(this.lblSoDienThoai, 2, 0);
            this.tlpThongTin.Controls.Add(this.txtMaHocVien, 0, 1);
            this.tlpThongTin.Controls.Add(this.txtHoTen, 1, 1);
            this.tlpThongTin.Controls.Add(this.txtSoDienThoai, 2, 1);
            this.tlpThongTin.Controls.Add(this.lblLop, 0, 2);
            this.tlpThongTin.Controls.Add(this.lblNgayGhiDanh, 1, 2);
            this.tlpThongTin.Controls.Add(this.lblNgayBatDauHoc, 2, 2);
            this.tlpThongTin.Controls.Add(this.cboLop, 0, 3);
            this.tlpThongTin.Controls.Add(this.dtpNgayGhiDanh, 1, 3);
            this.tlpThongTin.Controls.Add(this.dtpNgayBatDauHoc, 2, 3);
            this.tlpThongTin.Controls.Add(this.lblHocPhiGoc, 0, 4);
            this.tlpThongTin.Controls.Add(this.lblGiamGia, 1, 4);
            this.tlpThongTin.Controls.Add(this.lblHocPhiPhaiThu, 2, 4);
            this.tlpThongTin.Controls.Add(this.txtHocPhiGoc, 0, 5);
            this.tlpThongTin.Controls.Add(this.txtGiamGia, 1, 5);
            this.tlpThongTin.Controls.Add(this.txtHocPhiPhaiThu, 2, 5);
            this.tlpThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpThongTin.Location = new System.Drawing.Point(8, 22);
            this.tlpThongTin.Name = "tlpThongTin";
            this.tlpThongTin.RowCount = 6;
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpThongTin.Size = new System.Drawing.Size(844, 169);
            this.tlpThongTin.TabIndex = 0;
            // 
            // lblMaHocVien
            // 
            this.lblMaHocVien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMaHocVien.AutoSize = true;
            this.lblMaHocVien.Location = new System.Drawing.Point(3, 3);
            this.lblMaHocVien.Name = "lblMaHocVien";
            this.lblMaHocVien.Size = new System.Drawing.Size(84, 19);
            this.lblMaHocVien.TabIndex = 0;
            this.lblMaHocVien.Text = "Mã học viên";
            // 
            // lblHoTen
            // 
            this.lblHoTen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(284, 3);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(51, 19);
            this.lblHoTen.TabIndex = 1;
            this.lblHoTen.Text = "Họ tên";
            // 
            // lblSoDienThoai
            // 
            this.lblSoDienThoai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Location = new System.Drawing.Point(565, 3);
            this.lblSoDienThoai.Name = "lblSoDienThoai";
            this.lblSoDienThoai.Size = new System.Drawing.Size(89, 19);
            this.lblSoDienThoai.TabIndex = 2;
            this.lblSoDienThoai.Text = "Số điện thoại";
            // 
            // txtMaHocVien
            // 
            this.txtMaHocVien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMaHocVien.Location = new System.Drawing.Point(3, 25);
            this.txtMaHocVien.Name = "txtMaHocVien";
            this.txtMaHocVien.Leave += new System.EventHandler(this.txtMaHocVien_Leave);
            this.txtMaHocVien.Size = new System.Drawing.Size(275, 25);
            this.txtMaHocVien.TabIndex = 3;
            // 
            // txtHoTen
            // 
            this.txtHoTen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHoTen.BackColor = System.Drawing.SystemColors.Window;
            this.txtHoTen.Location = new System.Drawing.Point(284, 25);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.ReadOnly = true;
            this.txtHoTen.Size = new System.Drawing.Size(275, 25);
            this.txtHoTen.TabIndex = 4;
            this.txtHoTen.TabStop = false;
            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoDienThoai.BackColor = System.Drawing.SystemColors.Window;
            this.txtSoDienThoai.Location = new System.Drawing.Point(565, 25);
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.ReadOnly = true;
            this.txtSoDienThoai.Size = new System.Drawing.Size(276, 25);
            this.txtSoDienThoai.TabIndex = 5;
            this.txtSoDienThoai.TabStop = false;
            // 
            // lblLop
            // 
            this.lblLop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLop.AutoSize = true;
            this.lblLop.Location = new System.Drawing.Point(3, 57);
            this.lblLop.Name = "lblLop";
            this.lblLop.Size = new System.Drawing.Size(92, 19);
            this.lblLop.TabIndex = 6;
            this.lblLop.Text = "Lớp (còn chỗ)";
            // 
            // lblNgayGhiDanh
            // 
            this.lblNgayGhiDanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNgayGhiDanh.AutoSize = true;
            this.lblNgayGhiDanh.Location = new System.Drawing.Point(284, 57);
            this.lblNgayGhiDanh.Name = "lblNgayGhiDanh";
            this.lblNgayGhiDanh.Size = new System.Drawing.Size(99, 19);
            this.lblNgayGhiDanh.TabIndex = 7;
            this.lblNgayGhiDanh.Text = "Ngày ghi danh";
            // 
            // lblNgayBatDauHoc
            // 
            this.lblNgayBatDauHoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNgayBatDauHoc.AutoSize = true;
            this.lblNgayBatDauHoc.Location = new System.Drawing.Point(565, 57);
            this.lblNgayBatDauHoc.Name = "lblNgayBatDauHoc";
            this.lblNgayBatDauHoc.Size = new System.Drawing.Size(118, 19);
            this.lblNgayBatDauHoc.TabIndex = 8;
            this.lblNgayBatDauHoc.Text = "Ngày bắt đầu học";
            // 
            // cboLop
            // 
            this.cboLop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLop.BackColor = System.Drawing.Color.White;
            this.cboLop.Location = new System.Drawing.Point(3, 81);
            this.cboLop.Name = "cboLop";
            this.cboLop.SelectedIndexChanged += new System.EventHandler(this.cboLop_SelectedIndexChanged);
            this.cboLop.Size = new System.Drawing.Size(275, 25);
            this.cboLop.TabIndex = 9;
            this.cboLop.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cboLop_KeyPress);
            // 
            // dtpNgayGhiDanh
            // 
            this.dtpNgayGhiDanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgayGhiDanh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayGhiDanh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayGhiDanh.Location = new System.Drawing.Point(284, 79);
            this.dtpNgayGhiDanh.Name = "dtpNgayGhiDanh";
            this.dtpNgayGhiDanh.Size = new System.Drawing.Size(275, 25);
            this.dtpNgayGhiDanh.TabIndex = 10;
            // 
            // dtpNgayBatDauHoc
            // 
            this.dtpNgayBatDauHoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgayBatDauHoc.Checked = false;
            this.dtpNgayBatDauHoc.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayBatDauHoc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayBatDauHoc.Location = new System.Drawing.Point(565, 79);
            this.dtpNgayBatDauHoc.Name = "dtpNgayBatDauHoc";
            this.dtpNgayBatDauHoc.ShowCheckBox = true;
            this.dtpNgayBatDauHoc.Size = new System.Drawing.Size(276, 25);
            this.dtpNgayBatDauHoc.TabIndex = 11;
            // 
            // lblHocPhiGoc
            // 
            this.lblHocPhiGoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblHocPhiGoc.AutoSize = true;
            this.lblHocPhiGoc.Location = new System.Drawing.Point(3, 111);
            this.lblHocPhiGoc.Name = "lblHocPhiGoc";
            this.lblHocPhiGoc.Size = new System.Drawing.Size(145, 19);
            this.lblHocPhiGoc.TabIndex = 12;
            this.lblHocPhiGoc.Text = "Học phí gốc (theo lớp)";
            // 
            // lblGiamGia
            // 
            this.lblGiamGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblGiamGia.AutoSize = true;
            this.lblGiamGia.Location = new System.Drawing.Point(284, 111);
            this.lblGiamGia.Name = "lblGiamGia";
            this.lblGiamGia.Size = new System.Drawing.Size(86, 19);
            this.lblGiamGia.TabIndex = 13;
            this.lblGiamGia.Text = "Giảm giá (%)";
            // 
            // lblHocPhiPhaiThu
            // 
            this.lblHocPhiPhaiThu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblHocPhiPhaiThu.AutoSize = true;
            this.lblHocPhiPhaiThu.Location = new System.Drawing.Point(565, 111);
            this.lblHocPhiPhaiThu.Name = "lblHocPhiPhaiThu";
            this.lblHocPhiPhaiThu.Size = new System.Drawing.Size(164, 19);
            this.lblHocPhiPhaiThu.TabIndex = 14;
            this.lblHocPhiPhaiThu.Text = "Học phí phải thu (tự tính)";
            // 
            // txtHocPhiGoc
            // 
            this.txtHocPhiGoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHocPhiGoc.BackColor = System.Drawing.Color.White;
            this.txtHocPhiGoc.Location = new System.Drawing.Point(3, 137);
            this.txtHocPhiGoc.Name = "txtHocPhiGoc";
            this.txtHocPhiGoc.ReadOnly = true;
            this.txtHocPhiGoc.Size = new System.Drawing.Size(275, 25);
            this.txtHocPhiGoc.TabIndex = 15;
            this.txtHocPhiGoc.TabStop = false;
            this.txtHocPhiGoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtGiamGia
            // 
            this.txtGiamGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGiamGia.Location = new System.Drawing.Point(284, 137);
            this.txtGiamGia.Name = "txtGiamGia";
            this.txtGiamGia.TextChanged += new System.EventHandler(this.txtGiamGia_TextChanged);
            this.txtGiamGia.Size = new System.Drawing.Size(275, 25);
            this.txtGiamGia.TabIndex = 16;
            this.txtGiamGia.Text = "0";
            this.txtGiamGia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtHocPhiPhaiThu
            // 
            this.txtHocPhiPhaiThu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHocPhiPhaiThu.BackColor = System.Drawing.Color.White;
            this.txtHocPhiPhaiThu.Location = new System.Drawing.Point(565, 137);
            this.txtHocPhiPhaiThu.Name = "txtHocPhiPhaiThu";
            this.txtHocPhiPhaiThu.ReadOnly = true;
            this.txtHocPhiPhaiThu.Size = new System.Drawing.Size(276, 25);
            this.txtHocPhiPhaiThu.TabIndex = 17;
            this.txtHocPhiPhaiThu.TabStop = false;
            this.txtHocPhiPhaiThu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // flpChucNang
            // 
            this.flpChucNang.Controls.Add(this.btnThemGhiDanh);
            this.flpChucNang.Controls.Add(this.btnSuaGhiDanh);
            this.flpChucNang.Controls.Add(this.btnXoaGhiDanh);
            this.flpChucNang.Controls.Add(this.btnLamMoi);
            this.flpChucNang.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpChucNang.Location = new System.Drawing.Point(10, 245);
            this.flpChucNang.Name = "flpChucNang";
            this.flpChucNang.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flpChucNang.Size = new System.Drawing.Size(860, 54);
            this.flpChucNang.TabIndex = 2;
            // 
            // btnThemGhiDanh
            // 
            this.btnThemGhiDanh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnThemGhiDanh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThemGhiDanh.ForeColor = System.Drawing.Color.White;
            this.btnThemGhiDanh.Location = new System.Drawing.Point(0, 8);
            this.btnThemGhiDanh.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnThemGhiDanh.Name = "btnThemGhiDanh";
            this.btnThemGhiDanh.Click += new System.EventHandler(this.btnThemGhiDanh_Click);
            this.btnThemGhiDanh.Size = new System.Drawing.Size(150, 38);
            this.btnThemGhiDanh.TabIndex = 0;
            this.btnThemGhiDanh.Text = "Thêm Ghi Danh";
            this.btnThemGhiDanh.UseVisualStyleBackColor = false;
            // 
            // btnSuaGhiDanh
            // 
            this.btnSuaGhiDanh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnSuaGhiDanh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSuaGhiDanh.ForeColor = System.Drawing.Color.White;
            this.btnSuaGhiDanh.Location = new System.Drawing.Point(162, 8);
            this.btnSuaGhiDanh.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnSuaGhiDanh.Name = "btnSuaGhiDanh";
            this.btnSuaGhiDanh.Click += new System.EventHandler(this.btnSuaGhiDanh_Click);
            this.btnSuaGhiDanh.Size = new System.Drawing.Size(150, 38);
            this.btnSuaGhiDanh.TabIndex = 1;
            this.btnSuaGhiDanh.Text = "Sửa Ghi Danh";
            this.btnSuaGhiDanh.UseVisualStyleBackColor = false;
            // 
            // btnXoaGhiDanh
            // 
            this.btnXoaGhiDanh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnXoaGhiDanh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXoaGhiDanh.ForeColor = System.Drawing.Color.White;
            this.btnXoaGhiDanh.Location = new System.Drawing.Point(324, 8);
            this.btnXoaGhiDanh.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnXoaGhiDanh.Name = "btnXoaGhiDanh";
            this.btnXoaGhiDanh.Click += new System.EventHandler(this.btnXoaGhiDanh_Click);
            this.btnXoaGhiDanh.Size = new System.Drawing.Size(150, 38);
            this.btnXoaGhiDanh.TabIndex = 2;
            this.btnXoaGhiDanh.Text = "Xóa Ghi Danh";
            this.btnXoaGhiDanh.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(486, 8);
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.btnLamMoi.Size = new System.Drawing.Size(120, 38);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "Làm Mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // dgGhiDanh
            // 
            this.dgGhiDanh.AllowUserToAddRows = false;
            this.dgGhiDanh.AllowUserToDeleteRows = false;
            this.dgGhiDanh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgGhiDanh.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgGhiDanh.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgGhiDanh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgGhiDanh.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaGhiDanh,
            this.colHocVien,
            this.colLop,
            this.colNgayGhiDanh,
            this.colHocPhiPhaiThu,
            this.colGiamGia,
            this.colTrangThaiGhiDanh});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgGhiDanh.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgGhiDanh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgGhiDanh.EnableHeadersVisualStyles = false;
            this.dgGhiDanh.Location = new System.Drawing.Point(10, 299);
            this.dgGhiDanh.MultiSelect = false;
            this.dgGhiDanh.Name = "dgGhiDanh";
            this.dgGhiDanh.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgGhiDanh_CellClick);
            this.dgGhiDanh.ReadOnly = true;
            this.dgGhiDanh.RowHeadersVisible = false;
            this.dgGhiDanh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgGhiDanh.Size = new System.Drawing.Size(860, 237);
            this.dgGhiDanh.TabIndex = 3;
            // 
            // colMaGhiDanh
            // 
            this.colMaGhiDanh.DataPropertyName = "MaGhiDanh";
            this.colMaGhiDanh.HeaderText = "Mã GD";
            this.colMaGhiDanh.Name = "colMaGhiDanh";
            this.colMaGhiDanh.ReadOnly = true;
            // 
            // colHocVien
            // 
            this.colHocVien.DataPropertyName = "HoTen";
            this.colHocVien.HeaderText = "Học viên";
            this.colHocVien.Name = "colHocVien";
            this.colHocVien.ReadOnly = true;
            // 
            // colLop
            // 
            this.colLop.DataPropertyName = "TenLop";
            this.colLop.HeaderText = "Lớp";
            this.colLop.Name = "colLop";
            this.colLop.ReadOnly = true;
            // 
            // colNgayGhiDanh
            // 
            this.colNgayGhiDanh.DataPropertyName = "NgayGhiDanh";
            dataGridViewCellStyle2.Format = "dd/MM/yyyy";
            this.colNgayGhiDanh.DefaultCellStyle = dataGridViewCellStyle2;
            this.colNgayGhiDanh.HeaderText = "Ngày GD";
            this.colNgayGhiDanh.Name = "colNgayGhiDanh";
            this.colNgayGhiDanh.ReadOnly = true;
            // 
            // colHocPhiPhaiThu
            // 
            this.colHocPhiPhaiThu.DataPropertyName = "HocPhiPhaiThu";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            this.colHocPhiPhaiThu.DefaultCellStyle = dataGridViewCellStyle3;
            this.colHocPhiPhaiThu.HeaderText = "Phải thu";
            this.colHocPhiPhaiThu.Name = "colHocPhiPhaiThu";
            this.colHocPhiPhaiThu.ReadOnly = true;
            // 
            // colGiamGia
            // 
            this.colGiamGia.DataPropertyName = "TongTienGiam";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            this.colGiamGia.DefaultCellStyle = dataGridViewCellStyle4;
            this.colGiamGia.HeaderText = "Giảm giá";
            this.colGiamGia.Name = "colGiamGia";
            this.colGiamGia.ReadOnly = true;
            // 
            // colTrangThaiGhiDanh
            // 
            this.colTrangThaiGhiDanh.DataPropertyName = "TrangThaiGhiDanh";
            this.colTrangThaiGhiDanh.HeaderText = "Trạng thái GD";
            this.colTrangThaiGhiDanh.Name = "colTrangThaiGhiDanh";
            this.colTrangThaiGhiDanh.ReadOnly = true;
            // 
            // pnlDuoi
            // 
            this.pnlDuoi.Controls.Add(this.btnXemDanhSach);
            this.pnlDuoi.Controls.Add(this.btnTheoDoiHocPhi);
            this.pnlDuoi.Controls.Add(this.btnBaoLuu);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(10, 536);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(860, 54);
            this.pnlDuoi.TabIndex = 4;
            // 
            // btnXemDanhSach
            // 
            this.btnXemDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXemDanhSach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnXemDanhSach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXemDanhSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnXemDanhSach.Location = new System.Drawing.Point(0, 8);
            this.btnXemDanhSach.Name = "btnXemDanhSach";
            this.btnXemDanhSach.Click += new System.EventHandler(this.btnXemDanhSach_Click);
            this.btnXemDanhSach.Size = new System.Drawing.Size(160, 38);
            this.btnXemDanhSach.TabIndex = 0;
            this.btnXemDanhSach.Text = "Xem Danh Sách";
            this.btnXemDanhSach.UseVisualStyleBackColor = false;
            // 
            // btnTheoDoiHocPhi
            // 
            this.btnTheoDoiHocPhi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTheoDoiHocPhi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnTheoDoiHocPhi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTheoDoiHocPhi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnTheoDoiHocPhi.Location = new System.Drawing.Point(536, 8);
            this.btnTheoDoiHocPhi.Name = "btnTheoDoiHocPhi";
            this.btnTheoDoiHocPhi.Size = new System.Drawing.Size(170, 38);
            this.btnTheoDoiHocPhi.TabIndex = 1;
            this.btnTheoDoiHocPhi.Text = "Theo Dõi Học Phí";
            this.btnTheoDoiHocPhi.UseVisualStyleBackColor = false;
            this.btnTheoDoiHocPhi.Click += new System.EventHandler(this.btnTheoDoiHocPhi_Click);
            // 
            // btnBaoLuu
            // 
            this.btnBaoLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBaoLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnBaoLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBaoLuu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnBaoLuu.Location = new System.Drawing.Point(718, 8);
            this.btnBaoLuu.Name = "btnBaoLuu";
            this.btnBaoLuu.Size = new System.Drawing.Size(142, 38);
            this.btnBaoLuu.TabIndex = 2;
            this.btnBaoLuu.Text = "⇄ Bảo Lưu";
            this.btnBaoLuu.UseVisualStyleBackColor = false;
            this.btnBaoLuu.Click += new System.EventHandler(this.btnBaoLuu_Click);
            // 
            // ucDanhSachGhiDanh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dgGhiDanh);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.flpChucNang);
            this.Controls.Add(this.grpThongTinGhiDanh);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ucDanhSachGhiDanh";
            this.Load += new System.EventHandler(this.ucDanhSachGhiDanh_Load);
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(880, 600);
            this.grpThongTinGhiDanh.ResumeLayout(false);
            this.tlpThongTin.ResumeLayout(false);
            this.tlpThongTin.PerformLayout();
            this.flpChucNang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgGhiDanh)).EndInit();
            this.pnlDuoi.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpThongTinGhiDanh;
        private System.Windows.Forms.TableLayoutPanel tlpThongTin;
        private System.Windows.Forms.Label lblMaHocVien;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtMaHocVien;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.Label lblNgayGhiDanh;
        private System.Windows.Forms.Label lblNgayBatDauHoc;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.DateTimePicker dtpNgayGhiDanh;
        private System.Windows.Forms.DateTimePicker dtpNgayBatDauHoc;
        private System.Windows.Forms.Label lblHocPhiGoc;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.Label lblHocPhiPhaiThu;
        private System.Windows.Forms.TextBox txtHocPhiGoc;
        private System.Windows.Forms.TextBox txtGiamGia;
        private System.Windows.Forms.TextBox txtHocPhiPhaiThu;
        private System.Windows.Forms.FlowLayoutPanel flpChucNang;
        private System.Windows.Forms.Button btnThemGhiDanh;
        private System.Windows.Forms.Button btnSuaGhiDanh;
        private System.Windows.Forms.Button btnXoaGhiDanh;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgGhiDanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaGhiDanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHocVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayGhiDanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHocPhiPhaiThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiamGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThaiGhiDanh;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.Button btnXemDanhSach;
        private System.Windows.Forms.Button btnTheoDoiHocPhi;
        private System.Windows.Forms.Button btnBaoLuu;
    }
}
