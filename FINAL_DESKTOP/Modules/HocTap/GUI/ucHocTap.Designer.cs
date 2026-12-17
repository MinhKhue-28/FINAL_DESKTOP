namespace FINAL_DESKTOP.Modules.HocTap.GUI
{
    partial class ucHocTap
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
            this.tabHocTap = new System.Windows.Forms.TabControl();
            this.tpDiemDanh = new System.Windows.Forms.TabPage();
            this.grpBuoiHoc = new System.Windows.Forms.GroupBox();
            this.lblLopDD = new System.Windows.Forms.Label();
            this.cboLopDD = new System.Windows.Forms.ComboBox();
            this.lblBuoi = new System.Windows.Forms.Label();
            this.cboBuoi = new System.Windows.Forms.ComboBox();
            this.lblPhong = new System.Windows.Forms.Label();
            this.txtPhong = new System.Windows.Forms.TextBox();
            this.lblGiaoVien = new System.Windows.Forms.Label();
            this.txtGiaoVien = new System.Windows.Forms.TextBox();
            this.lblTrangThaiDD = new System.Windows.Forms.Label();
            this.txtTrangThaiDD = new System.Windows.Forms.TextBox();
            this.lblSiSo = new System.Windows.Forms.Label();
            this.txtSiSo = new System.Windows.Forms.TextBox();
            this.lblCoMat = new System.Windows.Forms.Label();
            this.txtCoMat = new System.Windows.Forms.TextBox();
            this.lblDiTre = new System.Windows.Forms.Label();
            this.txtDiTre = new System.Windows.Forms.TextBox();
            this.lblVang = new System.Windows.Forms.Label();
            this.txtVang = new System.Windows.Forms.TextBox();
            this.btnLuuDiemDanh = new System.Windows.Forms.Button();
            this.btnTatCaCoMat = new System.Windows.Forms.Button();
            this.dgvDiemDanh = new System.Windows.Forms.DataGridView();
            this.tpChuyenCan = new System.Windows.Forms.TabPage();
            this.grpChuyenCan = new System.Windows.Forms.GroupBox();
            this.lblLopCC = new System.Windows.Forms.Label();
            this.cboLopCC = new System.Windows.Forms.ComboBox();
            this.chkChiCanhBao = new System.Windows.Forms.CheckBox();
            this.lblBuoiDaDienRa = new System.Windows.Forms.Label();
            this.txtBuoiDaDienRa = new System.Windows.Forms.TextBox();
            this.lblDuoi80 = new System.Windows.Forms.Label();
            this.txtDuoi80 = new System.Windows.Forms.TextBox();
            this.lblVang3 = new System.Windows.Forms.Label();
            this.txtVang3 = new System.Windows.Forms.TextBox();
            this.dgvChuyenCan = new System.Windows.Forms.DataGridView();
            this.tpKetQua = new System.Windows.Forms.TabPage();
            this.grpBangDiem = new System.Windows.Forms.GroupBox();
            this.lblLopKQ = new System.Windows.Forms.Label();
            this.cboLopKQ = new System.Windows.Forms.ComboBox();
            this.lblTrangThaiBD = new System.Windows.Forms.Label();
            this.txtTrangThaiBD = new System.Windows.Forms.TextBox();
            this.lblKhoaKQ = new System.Windows.Forms.Label();
            this.txtKhoaKQ = new System.Windows.Forms.TextBox();
            this.btnLuuDiem = new System.Windows.Forms.Button();
            this.btnChotBangDiem = new System.Windows.Forms.Button();
            this.btnMoKhoa = new System.Windows.Forms.Button();
            this.dgvDiem = new System.Windows.Forms.DataGridView();
            this.grpNhanXet = new System.Windows.Forms.GroupBox();
            this.lblHocVienNX = new System.Windows.Forms.Label();
            this.txtHocVienNX = new System.Windows.Forms.TextBox();
            this.lblKetQuaNX = new System.Windows.Forms.Label();
            this.txtKetQuaNX = new System.Windows.Forms.TextBox();
            this.lblDiemManh = new System.Windows.Forms.Label();
            this.txtDiemManh = new System.Windows.Forms.TextBox();
            this.lblDiemYeu = new System.Windows.Forms.Label();
            this.txtDiemYeu = new System.Windows.Forms.TextBox();
            this.lblKhoaDeXuat = new System.Windows.Forms.Label();
            this.cboKhoaDeXuat = new System.Windows.Forms.ComboBox();
            this.btnLuuNhanXet = new System.Windows.Forms.Button();
            this.tabHocTap.SuspendLayout();
            this.tpDiemDanh.SuspendLayout();
            this.grpBuoiHoc.SuspendLayout();
            this.tpChuyenCan.SuspendLayout();
            this.grpChuyenCan.SuspendLayout();
            this.tpKetQua.SuspendLayout();
            this.grpBangDiem.SuspendLayout();
            this.grpNhanXet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiemDanh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChuyenCan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).BeginInit();
            this.SuspendLayout();
            // 
            // tabHocTap
            // 
            this.tabHocTap.Controls.Add(this.tpDiemDanh);
            this.tabHocTap.Controls.Add(this.tpChuyenCan);
            this.tabHocTap.Controls.Add(this.tpKetQua);
            this.tabHocTap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabHocTap.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabHocTap.Location = new System.Drawing.Point(0, 0);
            this.tabHocTap.SelectedIndex = 0;
            this.tabHocTap.Size = new System.Drawing.Size(1060, 720);
            this.tabHocTap.SelectedIndexChanged += new System.EventHandler(this.tabHocTap_SelectedIndexChanged);
            this.tabHocTap.Name = "tabHocTap";
            // 
            // tpDiemDanh
            // 
            this.tpDiemDanh.Controls.Add(this.grpBuoiHoc);
            this.tpDiemDanh.Controls.Add(this.btnLuuDiemDanh);
            this.tpDiemDanh.Controls.Add(this.btnTatCaCoMat);
            this.tpDiemDanh.Controls.Add(this.dgvDiemDanh);
            this.tpDiemDanh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tpDiemDanh.Location = new System.Drawing.Point(4, 26);
            this.tpDiemDanh.Padding = new System.Windows.Forms.Padding(3);
            this.tpDiemDanh.Size = new System.Drawing.Size(1052, 690);
            this.tpDiemDanh.Text = "Điểm danh";
            this.tpDiemDanh.UseVisualStyleBackColor = true;
            this.tpDiemDanh.Name = "tpDiemDanh";
            // 
            // grpBuoiHoc
            // 
            this.grpBuoiHoc.Controls.Add(this.lblLopDD);
            this.grpBuoiHoc.Controls.Add(this.cboLopDD);
            this.grpBuoiHoc.Controls.Add(this.lblBuoi);
            this.grpBuoiHoc.Controls.Add(this.cboBuoi);
            this.grpBuoiHoc.Controls.Add(this.lblPhong);
            this.grpBuoiHoc.Controls.Add(this.txtPhong);
            this.grpBuoiHoc.Controls.Add(this.lblGiaoVien);
            this.grpBuoiHoc.Controls.Add(this.txtGiaoVien);
            this.grpBuoiHoc.Controls.Add(this.lblTrangThaiDD);
            this.grpBuoiHoc.Controls.Add(this.txtTrangThaiDD);
            this.grpBuoiHoc.Controls.Add(this.lblSiSo);
            this.grpBuoiHoc.Controls.Add(this.txtSiSo);
            this.grpBuoiHoc.Controls.Add(this.lblCoMat);
            this.grpBuoiHoc.Controls.Add(this.txtCoMat);
            this.grpBuoiHoc.Controls.Add(this.lblDiTre);
            this.grpBuoiHoc.Controls.Add(this.txtDiTre);
            this.grpBuoiHoc.Controls.Add(this.lblVang);
            this.grpBuoiHoc.Controls.Add(this.txtVang);
            this.grpBuoiHoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBuoiHoc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBuoiHoc.ForeColor = System.Drawing.Color.Black;
            this.grpBuoiHoc.Location = new System.Drawing.Point(6, 6);
            this.grpBuoiHoc.Size = new System.Drawing.Size(1040, 130);
            this.grpBuoiHoc.TabStop = false;
            this.grpBuoiHoc.Text = "Thông tin buổi học";
            this.grpBuoiHoc.Name = "grpBuoiHoc";
            // 
            // lblLopDD
            // 
            this.lblLopDD.AutoSize = true;
            this.lblLopDD.Location = new System.Drawing.Point(12, 31);
            this.lblLopDD.Text = "Lớp:";
            this.lblLopDD.Name = "lblLopDD";
            // 
            // cboLopDD
            // 
            this.cboLopDD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLopDD.FormattingEnabled = true;
            this.cboLopDD.Location = new System.Drawing.Point(100, 28);
            this.cboLopDD.Size = new System.Drawing.Size(330, 25);
            this.cboLopDD.SelectedIndexChanged += new System.EventHandler(this.cboLopDD_SelectedIndexChanged);
            this.cboLopDD.Name = "cboLopDD";
            // 
            // lblBuoi
            // 
            this.lblBuoi.AutoSize = true;
            this.lblBuoi.Location = new System.Drawing.Point(455, 31);
            this.lblBuoi.Text = "Buổi học:";
            this.lblBuoi.Name = "lblBuoi";
            // 
            // cboBuoi
            // 
            this.cboBuoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuoi.FormattingEnabled = true;
            this.cboBuoi.Location = new System.Drawing.Point(530, 28);
            this.cboBuoi.Size = new System.Drawing.Size(495, 25);
            this.cboBuoi.SelectedIndexChanged += new System.EventHandler(this.cboBuoi_SelectedIndexChanged);
            this.cboBuoi.Name = "cboBuoi";
            // 
            // lblPhong
            // 
            this.lblPhong.AutoSize = true;
            this.lblPhong.Location = new System.Drawing.Point(12, 65);
            this.lblPhong.Text = "Phòng:";
            this.lblPhong.Name = "lblPhong";
            // 
            // txtPhong
            // 
            this.txtPhong.Location = new System.Drawing.Point(100, 62);
            this.txtPhong.ReadOnly = true;
            this.txtPhong.Size = new System.Drawing.Size(150, 25);
            this.txtPhong.Name = "txtPhong";
            // 
            // lblGiaoVien
            // 
            this.lblGiaoVien.AutoSize = true;
            this.lblGiaoVien.Location = new System.Drawing.Point(270, 65);
            this.lblGiaoVien.Text = "Giáo viên:";
            this.lblGiaoVien.Name = "lblGiaoVien";
            // 
            // txtGiaoVien
            // 
            this.txtGiaoVien.Location = new System.Drawing.Point(345, 62);
            this.txtGiaoVien.ReadOnly = true;
            this.txtGiaoVien.Size = new System.Drawing.Size(200, 25);
            this.txtGiaoVien.Name = "txtGiaoVien";
            // 
            // lblTrangThaiDD
            // 
            this.lblTrangThaiDD.AutoSize = true;
            this.lblTrangThaiDD.Location = new System.Drawing.Point(565, 65);
            this.lblTrangThaiDD.Text = "Trạng thái:";
            this.lblTrangThaiDD.Name = "lblTrangThaiDD";
            // 
            // txtTrangThaiDD
            // 
            this.txtTrangThaiDD.Location = new System.Drawing.Point(645, 62);
            this.txtTrangThaiDD.ReadOnly = true;
            this.txtTrangThaiDD.Size = new System.Drawing.Size(380, 25);
            this.txtTrangThaiDD.Name = "txtTrangThaiDD";
            // 
            // lblSiSo
            // 
            this.lblSiSo.AutoSize = true;
            this.lblSiSo.Location = new System.Drawing.Point(12, 99);
            this.lblSiSo.Text = "Sĩ số:";
            this.lblSiSo.Name = "lblSiSo";
            // 
            // txtSiSo
            // 
            this.txtSiSo.Location = new System.Drawing.Point(100, 96);
            this.txtSiSo.ReadOnly = true;
            this.txtSiSo.Size = new System.Drawing.Size(60, 25);
            this.txtSiSo.Name = "txtSiSo";
            // 
            // lblCoMat
            // 
            this.lblCoMat.AutoSize = true;
            this.lblCoMat.Location = new System.Drawing.Point(185, 99);
            this.lblCoMat.Text = "Có mặt:";
            this.lblCoMat.Name = "lblCoMat";
            // 
            // txtCoMat
            // 
            this.txtCoMat.Location = new System.Drawing.Point(245, 96);
            this.txtCoMat.ReadOnly = true;
            this.txtCoMat.Size = new System.Drawing.Size(60, 25);
            this.txtCoMat.Name = "txtCoMat";
            // 
            // lblDiTre
            // 
            this.lblDiTre.AutoSize = true;
            this.lblDiTre.Location = new System.Drawing.Point(330, 99);
            this.lblDiTre.Text = "Đi trễ:";
            this.lblDiTre.Name = "lblDiTre";
            // 
            // txtDiTre
            // 
            this.txtDiTre.Location = new System.Drawing.Point(385, 96);
            this.txtDiTre.ReadOnly = true;
            this.txtDiTre.Size = new System.Drawing.Size(60, 25);
            this.txtDiTre.Name = "txtDiTre";
            // 
            // lblVang
            // 
            this.lblVang.AutoSize = true;
            this.lblVang.Location = new System.Drawing.Point(470, 99);
            this.lblVang.Text = "Vắng:";
            this.lblVang.Name = "lblVang";
            // 
            // txtVang
            // 
            this.txtVang.Location = new System.Drawing.Point(520, 96);
            this.txtVang.ReadOnly = true;
            this.txtVang.Size = new System.Drawing.Size(60, 25);
            this.txtVang.Name = "txtVang";
            // 
            // btnLuuDiemDanh
            // 
            this.btnLuuDiemDanh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnLuuDiemDanh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuDiemDanh.ForeColor = System.Drawing.Color.White;
            this.btnLuuDiemDanh.Location = new System.Drawing.Point(6, 144);
            this.btnLuuDiemDanh.Size = new System.Drawing.Size(104, 34);
            this.btnLuuDiemDanh.Text = "Lưu";
            this.btnLuuDiemDanh.UseVisualStyleBackColor = false;
            this.btnLuuDiemDanh.Click += new System.EventHandler(this.btnLuuDiemDanh_Click);
            this.btnLuuDiemDanh.Name = "btnLuuDiemDanh";
            // 
            // btnTatCaCoMat
            // 
            this.btnTatCaCoMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnTatCaCoMat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTatCaCoMat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnTatCaCoMat.Location = new System.Drawing.Point(116, 144);
            this.btnTatCaCoMat.Size = new System.Drawing.Size(140, 34);
            this.btnTatCaCoMat.Text = "Tất cả có mặt";
            this.btnTatCaCoMat.UseVisualStyleBackColor = false;
            this.btnTatCaCoMat.Click += new System.EventHandler(this.btnTatCaCoMat_Click);
            this.btnTatCaCoMat.Name = "btnTatCaCoMat";
            // 
            // dgvDiemDanh
            // 
            this.dgvDiemDanh.AllowUserToAddRows = false;
            this.dgvDiemDanh.AllowUserToDeleteRows = false;
            this.dgvDiemDanh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDiemDanh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiemDanh.BackgroundColor = System.Drawing.Color.White;
            this.dgvDiemDanh.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvDiemDanh.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvDiemDanh.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvDiemDanh.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvDiemDanh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiemDanh.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvDiemDanh.EnableHeadersVisualStyles = false;
            this.dgvDiemDanh.Location = new System.Drawing.Point(6, 186);
            this.dgvDiemDanh.MultiSelect = false;
            this.dgvDiemDanh.RowHeadersVisible = false;
            this.dgvDiemDanh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiemDanh.Size = new System.Drawing.Size(1040, 498);
            this.dgvDiemDanh.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiemDanh_CellValueChanged);
            this.dgvDiemDanh.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvDiemDanh_CurrentCellDirtyStateChanged);
            this.dgvDiemDanh.Name = "dgvDiemDanh";
            // 
            // tpChuyenCan
            // 
            this.tpChuyenCan.Controls.Add(this.grpChuyenCan);
            this.tpChuyenCan.Controls.Add(this.dgvChuyenCan);
            this.tpChuyenCan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tpChuyenCan.Location = new System.Drawing.Point(4, 26);
            this.tpChuyenCan.Padding = new System.Windows.Forms.Padding(3);
            this.tpChuyenCan.Size = new System.Drawing.Size(1052, 690);
            this.tpChuyenCan.Text = "Theo dõi chuyên cần";
            this.tpChuyenCan.UseVisualStyleBackColor = true;
            this.tpChuyenCan.Name = "tpChuyenCan";
            // 
            // grpChuyenCan
            // 
            this.grpChuyenCan.Controls.Add(this.lblLopCC);
            this.grpChuyenCan.Controls.Add(this.cboLopCC);
            this.grpChuyenCan.Controls.Add(this.chkChiCanhBao);
            this.grpChuyenCan.Controls.Add(this.lblBuoiDaDienRa);
            this.grpChuyenCan.Controls.Add(this.txtBuoiDaDienRa);
            this.grpChuyenCan.Controls.Add(this.lblDuoi80);
            this.grpChuyenCan.Controls.Add(this.txtDuoi80);
            this.grpChuyenCan.Controls.Add(this.lblVang3);
            this.grpChuyenCan.Controls.Add(this.txtVang3);
            this.grpChuyenCan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpChuyenCan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpChuyenCan.ForeColor = System.Drawing.Color.Black;
            this.grpChuyenCan.Location = new System.Drawing.Point(6, 6);
            this.grpChuyenCan.Size = new System.Drawing.Size(1040, 110);
            this.grpChuyenCan.TabStop = false;
            this.grpChuyenCan.Text = "Chuyên cần của lớp";
            this.grpChuyenCan.Name = "grpChuyenCan";
            // 
            // lblLopCC
            // 
            this.lblLopCC.AutoSize = true;
            this.lblLopCC.Location = new System.Drawing.Point(12, 31);
            this.lblLopCC.Text = "Lớp:";
            this.lblLopCC.Name = "lblLopCC";
            // 
            // cboLopCC
            // 
            this.cboLopCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLopCC.FormattingEnabled = true;
            this.cboLopCC.Location = new System.Drawing.Point(100, 28);
            this.cboLopCC.Size = new System.Drawing.Size(330, 25);
            this.cboLopCC.SelectedIndexChanged += new System.EventHandler(this.cboLopCC_SelectedIndexChanged);
            this.cboLopCC.Name = "cboLopCC";
            // 
            // chkChiCanhBao
            // 
            this.chkChiCanhBao.AutoSize = true;
            this.chkChiCanhBao.Location = new System.Drawing.Point(455, 30);
            this.chkChiCanhBao.Text = "Chỉ hiện học viên bị cảnh báo";
            this.chkChiCanhBao.UseVisualStyleBackColor = true;
            this.chkChiCanhBao.CheckedChanged += new System.EventHandler(this.chkChiCanhBao_CheckedChanged);
            this.chkChiCanhBao.Name = "chkChiCanhBao";
            // 
            // lblBuoiDaDienRa
            // 
            this.lblBuoiDaDienRa.AutoSize = true;
            this.lblBuoiDaDienRa.Location = new System.Drawing.Point(12, 75);
            this.lblBuoiDaDienRa.Text = "Buổi đã diễn ra:";
            this.lblBuoiDaDienRa.Name = "lblBuoiDaDienRa";
            // 
            // txtBuoiDaDienRa
            // 
            this.txtBuoiDaDienRa.Location = new System.Drawing.Point(130, 72);
            this.txtBuoiDaDienRa.ReadOnly = true;
            this.txtBuoiDaDienRa.Size = new System.Drawing.Size(80, 25);
            this.txtBuoiDaDienRa.Name = "txtBuoiDaDienRa";
            // 
            // lblDuoi80
            // 
            this.lblDuoi80.AutoSize = true;
            this.lblDuoi80.Location = new System.Drawing.Point(240, 75);
            this.lblDuoi80.Text = "Chuyên cần dưới 80%:";
            this.lblDuoi80.Name = "lblDuoi80";
            // 
            // txtDuoi80
            // 
            this.txtDuoi80.Location = new System.Drawing.Point(390, 72);
            this.txtDuoi80.ReadOnly = true;
            this.txtDuoi80.Size = new System.Drawing.Size(60, 25);
            this.txtDuoi80.Name = "txtDuoi80";
            // 
            // lblVang3
            // 
            this.lblVang3.AutoSize = true;
            this.lblVang3.Location = new System.Drawing.Point(480, 75);
            this.lblVang3.Text = "Vắng từ 3 buổi liên tiếp:";
            this.lblVang3.Name = "lblVang3";
            // 
            // txtVang3
            // 
            this.txtVang3.Location = new System.Drawing.Point(650, 72);
            this.txtVang3.ReadOnly = true;
            this.txtVang3.Size = new System.Drawing.Size(60, 25);
            this.txtVang3.Name = "txtVang3";
            // 
            // dgvChuyenCan
            // 
            this.dgvChuyenCan.AllowUserToAddRows = false;
            this.dgvChuyenCan.AllowUserToDeleteRows = false;
            this.dgvChuyenCan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvChuyenCan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChuyenCan.BackgroundColor = System.Drawing.Color.White;
            this.dgvChuyenCan.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvChuyenCan.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvChuyenCan.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvChuyenCan.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvChuyenCan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChuyenCan.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvChuyenCan.EnableHeadersVisualStyles = false;
            this.dgvChuyenCan.Location = new System.Drawing.Point(6, 124);
            this.dgvChuyenCan.MultiSelect = false;
            this.dgvChuyenCan.ReadOnly = true;
            this.dgvChuyenCan.RowHeadersVisible = false;
            this.dgvChuyenCan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChuyenCan.Size = new System.Drawing.Size(1040, 560);
            this.dgvChuyenCan.Name = "dgvChuyenCan";
            // 
            // tpKetQua
            // 
            this.tpKetQua.Controls.Add(this.grpBangDiem);
            this.tpKetQua.Controls.Add(this.btnLuuDiem);
            this.tpKetQua.Controls.Add(this.btnChotBangDiem);
            this.tpKetQua.Controls.Add(this.btnMoKhoa);
            this.tpKetQua.Controls.Add(this.dgvDiem);
            this.tpKetQua.Controls.Add(this.grpNhanXet);
            this.tpKetQua.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tpKetQua.Location = new System.Drawing.Point(4, 26);
            this.tpKetQua.Padding = new System.Windows.Forms.Padding(3);
            this.tpKetQua.Size = new System.Drawing.Size(1052, 690);
            this.tpKetQua.Text = "Kết quả học tập";
            this.tpKetQua.UseVisualStyleBackColor = true;
            this.tpKetQua.Name = "tpKetQua";
            // 
            // grpBangDiem
            // 
            this.grpBangDiem.Controls.Add(this.lblLopKQ);
            this.grpBangDiem.Controls.Add(this.cboLopKQ);
            this.grpBangDiem.Controls.Add(this.lblTrangThaiBD);
            this.grpBangDiem.Controls.Add(this.txtTrangThaiBD);
            this.grpBangDiem.Controls.Add(this.lblKhoaKQ);
            this.grpBangDiem.Controls.Add(this.txtKhoaKQ);
            this.grpBangDiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBangDiem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBangDiem.ForeColor = System.Drawing.Color.Black;
            this.grpBangDiem.Location = new System.Drawing.Point(6, 6);
            this.grpBangDiem.Size = new System.Drawing.Size(1040, 70);
            this.grpBangDiem.TabStop = false;
            this.grpBangDiem.Text = "Bảng điểm";
            this.grpBangDiem.Name = "grpBangDiem";
            // 
            // lblLopKQ
            // 
            this.lblLopKQ.AutoSize = true;
            this.lblLopKQ.Location = new System.Drawing.Point(12, 31);
            this.lblLopKQ.Text = "Lớp:";
            this.lblLopKQ.Name = "lblLopKQ";
            // 
            // cboLopKQ
            // 
            this.cboLopKQ.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLopKQ.FormattingEnabled = true;
            this.cboLopKQ.Location = new System.Drawing.Point(100, 28);
            this.cboLopKQ.Size = new System.Drawing.Size(330, 25);
            this.cboLopKQ.SelectedIndexChanged += new System.EventHandler(this.cboLopKQ_SelectedIndexChanged);
            this.cboLopKQ.Name = "cboLopKQ";
            // 
            // lblTrangThaiBD
            // 
            this.lblTrangThaiBD.AutoSize = true;
            this.lblTrangThaiBD.Location = new System.Drawing.Point(455, 31);
            this.lblTrangThaiBD.Text = "Trạng thái bảng điểm:";
            this.lblTrangThaiBD.Name = "lblTrangThaiBD";
            // 
            // txtTrangThaiBD
            // 
            this.txtTrangThaiBD.Location = new System.Drawing.Point(605, 28);
            this.txtTrangThaiBD.ReadOnly = true;
            this.txtTrangThaiBD.Size = new System.Drawing.Size(120, 25);
            this.txtTrangThaiBD.Name = "txtTrangThaiBD";
            // 
            // lblKhoaKQ
            // 
            this.lblKhoaKQ.AutoSize = true;
            this.lblKhoaKQ.Location = new System.Drawing.Point(745, 31);
            this.lblKhoaKQ.Text = "Khóa học:";
            this.lblKhoaKQ.Name = "lblKhoaKQ";
            // 
            // txtKhoaKQ
            // 
            this.txtKhoaKQ.Location = new System.Drawing.Point(820, 28);
            this.txtKhoaKQ.ReadOnly = true;
            this.txtKhoaKQ.Size = new System.Drawing.Size(205, 25);
            this.txtKhoaKQ.Name = "txtKhoaKQ";
            // 
            // btnLuuDiem
            // 
            this.btnLuuDiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnLuuDiem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuDiem.ForeColor = System.Drawing.Color.White;
            this.btnLuuDiem.Location = new System.Drawing.Point(6, 84);
            this.btnLuuDiem.Size = new System.Drawing.Size(104, 34);
            this.btnLuuDiem.Text = "Lưu điểm";
            this.btnLuuDiem.UseVisualStyleBackColor = false;
            this.btnLuuDiem.Click += new System.EventHandler(this.btnLuuDiem_Click);
            this.btnLuuDiem.Name = "btnLuuDiem";
            // 
            // btnChotBangDiem
            // 
            this.btnChotBangDiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnChotBangDiem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChotBangDiem.ForeColor = System.Drawing.Color.White;
            this.btnChotBangDiem.Location = new System.Drawing.Point(116, 84);
            this.btnChotBangDiem.Size = new System.Drawing.Size(140, 34);
            this.btnChotBangDiem.Text = "Chốt bảng điểm";
            this.btnChotBangDiem.UseVisualStyleBackColor = false;
            this.btnChotBangDiem.Click += new System.EventHandler(this.btnChotBangDiem_Click);
            this.btnChotBangDiem.Name = "btnChotBangDiem";
            // 
            // btnMoKhoa
            // 
            this.btnMoKhoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnMoKhoa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMoKhoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnMoKhoa.Location = new System.Drawing.Point(262, 84);
            this.btnMoKhoa.Size = new System.Drawing.Size(104, 34);
            this.btnMoKhoa.Text = "Mở khóa";
            this.btnMoKhoa.UseVisualStyleBackColor = false;
            this.btnMoKhoa.Click += new System.EventHandler(this.btnMoKhoa_Click);
            this.btnMoKhoa.Name = "btnMoKhoa";
            // 
            // dgvDiem
            // 
            this.dgvDiem.AllowUserToAddRows = false;
            this.dgvDiem.AllowUserToDeleteRows = false;
            this.dgvDiem.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiem.BackgroundColor = System.Drawing.Color.White;
            this.dgvDiem.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvDiem.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvDiem.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.dgvDiem.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.dgvDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiem.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvDiem.EnableHeadersVisualStyles = false;
            this.dgvDiem.Location = new System.Drawing.Point(6, 126);
            this.dgvDiem.MultiSelect = false;
            this.dgvDiem.RowHeadersVisible = false;
            this.dgvDiem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiem.Size = new System.Drawing.Size(1040, 340);
            this.dgvDiem.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiem_CellClick);
            this.dgvDiem.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiem_CellEndEdit);
            this.dgvDiem.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvDiem_CellValidating);
            this.dgvDiem.Name = "dgvDiem";
            // 
            // grpNhanXet
            // 
            this.grpNhanXet.Controls.Add(this.lblHocVienNX);
            this.grpNhanXet.Controls.Add(this.txtHocVienNX);
            this.grpNhanXet.Controls.Add(this.lblKetQuaNX);
            this.grpNhanXet.Controls.Add(this.txtKetQuaNX);
            this.grpNhanXet.Controls.Add(this.lblDiemManh);
            this.grpNhanXet.Controls.Add(this.txtDiemManh);
            this.grpNhanXet.Controls.Add(this.lblDiemYeu);
            this.grpNhanXet.Controls.Add(this.txtDiemYeu);
            this.grpNhanXet.Controls.Add(this.lblKhoaDeXuat);
            this.grpNhanXet.Controls.Add(this.cboKhoaDeXuat);
            this.grpNhanXet.Controls.Add(this.btnLuuNhanXet);
            this.grpNhanXet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpNhanXet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpNhanXet.ForeColor = System.Drawing.Color.Black;
            this.grpNhanXet.Location = new System.Drawing.Point(6, 474);
            this.grpNhanXet.Size = new System.Drawing.Size(1040, 210);
            this.grpNhanXet.TabStop = false;
            this.grpNhanXet.Text = "Nhận xét học viên";
            this.grpNhanXet.Name = "grpNhanXet";
            // 
            // lblHocVienNX
            // 
            this.lblHocVienNX.AutoSize = true;
            this.lblHocVienNX.Location = new System.Drawing.Point(12, 31);
            this.lblHocVienNX.Text = "Học viên:";
            this.lblHocVienNX.Name = "lblHocVienNX";
            // 
            // txtHocVienNX
            // 
            this.txtHocVienNX.Location = new System.Drawing.Point(110, 28);
            this.txtHocVienNX.ReadOnly = true;
            this.txtHocVienNX.Size = new System.Drawing.Size(400, 25);
            this.txtHocVienNX.Name = "txtHocVienNX";
            // 
            // lblKetQuaNX
            // 
            this.lblKetQuaNX.AutoSize = true;
            this.lblKetQuaNX.Location = new System.Drawing.Point(530, 31);
            this.lblKetQuaNX.Text = "Kết quả:";
            this.lblKetQuaNX.Name = "lblKetQuaNX";
            // 
            // txtKetQuaNX
            // 
            this.txtKetQuaNX.Location = new System.Drawing.Point(620, 28);
            this.txtKetQuaNX.ReadOnly = true;
            this.txtKetQuaNX.Size = new System.Drawing.Size(200, 25);
            this.txtKetQuaNX.Name = "txtKetQuaNX";
            // 
            // lblDiemManh
            // 
            this.lblDiemManh.AutoSize = true;
            this.lblDiemManh.Location = new System.Drawing.Point(12, 65);
            this.lblDiemManh.Text = "Điểm mạnh:";
            this.lblDiemManh.Name = "lblDiemManh";
            // 
            // txtDiemManh
            // 
            this.txtDiemManh.Location = new System.Drawing.Point(110, 62);
            this.txtDiemManh.Multiline = true;
            this.txtDiemManh.Size = new System.Drawing.Size(400, 70);
            this.txtDiemManh.Name = "txtDiemManh";
            // 
            // lblDiemYeu
            // 
            this.lblDiemYeu.AutoSize = true;
            this.lblDiemYeu.Location = new System.Drawing.Point(530, 65);
            this.lblDiemYeu.Text = "Điểm yếu:";
            this.lblDiemYeu.Name = "lblDiemYeu";
            // 
            // txtDiemYeu
            // 
            this.txtDiemYeu.Location = new System.Drawing.Point(620, 62);
            this.txtDiemYeu.Multiline = true;
            this.txtDiemYeu.Size = new System.Drawing.Size(405, 70);
            this.txtDiemYeu.Name = "txtDiemYeu";
            // 
            // lblKhoaDeXuat
            // 
            this.lblKhoaDeXuat.AutoSize = true;
            this.lblKhoaDeXuat.Location = new System.Drawing.Point(12, 153);
            this.lblKhoaDeXuat.Text = "Đề xuất khóa:";
            this.lblKhoaDeXuat.Name = "lblKhoaDeXuat";
            // 
            // cboKhoaDeXuat
            // 
            this.cboKhoaDeXuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoaDeXuat.FormattingEnabled = true;
            this.cboKhoaDeXuat.Location = new System.Drawing.Point(110, 150);
            this.cboKhoaDeXuat.Size = new System.Drawing.Size(400, 25);
            this.cboKhoaDeXuat.Name = "cboKhoaDeXuat";
            // 
            // btnLuuNhanXet
            // 
            this.btnLuuNhanXet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnLuuNhanXet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuNhanXet.ForeColor = System.Drawing.Color.White;
            this.btnLuuNhanXet.Location = new System.Drawing.Point(530, 145);
            this.btnLuuNhanXet.Size = new System.Drawing.Size(140, 34);
            this.btnLuuNhanXet.Text = "Lưu nhận xét";
            this.btnLuuNhanXet.UseVisualStyleBackColor = false;
            this.btnLuuNhanXet.Click += new System.EventHandler(this.btnLuuNhanXet_Click);
            this.btnLuuNhanXet.Name = "btnLuuNhanXet";
            // 
            // ucHocTap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabHocTap);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ucHocTap";
            this.Size = new System.Drawing.Size(1060, 720);
            this.Load += new System.EventHandler(this.ucHocTap_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiemDanh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChuyenCan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).EndInit();
            this.grpNhanXet.ResumeLayout(false);
            this.grpNhanXet.PerformLayout();
            this.grpBangDiem.ResumeLayout(false);
            this.grpBangDiem.PerformLayout();
            this.tpKetQua.ResumeLayout(false);
            this.tpKetQua.PerformLayout();
            this.grpChuyenCan.ResumeLayout(false);
            this.grpChuyenCan.PerformLayout();
            this.tpChuyenCan.ResumeLayout(false);
            this.tpChuyenCan.PerformLayout();
            this.grpBuoiHoc.ResumeLayout(false);
            this.grpBuoiHoc.PerformLayout();
            this.tpDiemDanh.ResumeLayout(false);
            this.tpDiemDanh.PerformLayout();
            this.tabHocTap.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabHocTap;
        private System.Windows.Forms.TabPage tpDiemDanh;
        private System.Windows.Forms.GroupBox grpBuoiHoc;
        private System.Windows.Forms.Label lblLopDD;
        private System.Windows.Forms.ComboBox cboLopDD;
        private System.Windows.Forms.Label lblBuoi;
        private System.Windows.Forms.ComboBox cboBuoi;
        private System.Windows.Forms.Label lblPhong;
        private System.Windows.Forms.TextBox txtPhong;
        private System.Windows.Forms.Label lblGiaoVien;
        private System.Windows.Forms.TextBox txtGiaoVien;
        private System.Windows.Forms.Label lblTrangThaiDD;
        private System.Windows.Forms.TextBox txtTrangThaiDD;
        private System.Windows.Forms.Label lblSiSo;
        private System.Windows.Forms.TextBox txtSiSo;
        private System.Windows.Forms.Label lblCoMat;
        private System.Windows.Forms.TextBox txtCoMat;
        private System.Windows.Forms.Label lblDiTre;
        private System.Windows.Forms.TextBox txtDiTre;
        private System.Windows.Forms.Label lblVang;
        private System.Windows.Forms.TextBox txtVang;
        private System.Windows.Forms.Button btnLuuDiemDanh;
        private System.Windows.Forms.Button btnTatCaCoMat;
        private System.Windows.Forms.DataGridView dgvDiemDanh;
        private System.Windows.Forms.TabPage tpChuyenCan;
        private System.Windows.Forms.GroupBox grpChuyenCan;
        private System.Windows.Forms.Label lblLopCC;
        private System.Windows.Forms.ComboBox cboLopCC;
        private System.Windows.Forms.CheckBox chkChiCanhBao;
        private System.Windows.Forms.Label lblBuoiDaDienRa;
        private System.Windows.Forms.TextBox txtBuoiDaDienRa;
        private System.Windows.Forms.Label lblDuoi80;
        private System.Windows.Forms.TextBox txtDuoi80;
        private System.Windows.Forms.Label lblVang3;
        private System.Windows.Forms.TextBox txtVang3;
        private System.Windows.Forms.DataGridView dgvChuyenCan;
        private System.Windows.Forms.TabPage tpKetQua;
        private System.Windows.Forms.GroupBox grpBangDiem;
        private System.Windows.Forms.Label lblLopKQ;
        private System.Windows.Forms.ComboBox cboLopKQ;
        private System.Windows.Forms.Label lblTrangThaiBD;
        private System.Windows.Forms.TextBox txtTrangThaiBD;
        private System.Windows.Forms.Label lblKhoaKQ;
        private System.Windows.Forms.TextBox txtKhoaKQ;
        private System.Windows.Forms.Button btnLuuDiem;
        private System.Windows.Forms.Button btnChotBangDiem;
        private System.Windows.Forms.Button btnMoKhoa;
        private System.Windows.Forms.DataGridView dgvDiem;
        private System.Windows.Forms.GroupBox grpNhanXet;
        private System.Windows.Forms.Label lblHocVienNX;
        private System.Windows.Forms.TextBox txtHocVienNX;
        private System.Windows.Forms.Label lblKetQuaNX;
        private System.Windows.Forms.TextBox txtKetQuaNX;
        private System.Windows.Forms.Label lblDiemManh;
        private System.Windows.Forms.TextBox txtDiemManh;
        private System.Windows.Forms.Label lblDiemYeu;
        private System.Windows.Forms.TextBox txtDiemYeu;
        private System.Windows.Forms.Label lblKhoaDeXuat;
        private System.Windows.Forms.ComboBox cboKhoaDeXuat;
        private System.Windows.Forms.Button btnLuuNhanXet;
    }
}
