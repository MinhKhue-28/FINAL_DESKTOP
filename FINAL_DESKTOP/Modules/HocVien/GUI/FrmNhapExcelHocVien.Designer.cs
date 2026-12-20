namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    partial class FrmNhapExcelHocVien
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlChonTep = new System.Windows.Forms.Panel();
            this.txtDuongDan = new System.Windows.Forms.TextBox();
            this.btnChonTep = new System.Windows.Forms.Button();
            this.btnTaiTepMau = new System.Windows.Forms.Button();
            this.pnlBang = new System.Windows.Forms.Panel();
            this.dgvXemTruoc = new System.Windows.Forms.DataGridView();
            this.colDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDauVao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKetQua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.lblChiTietTieuDe = new System.Windows.Forms.Label();
            this.pnlCardCaNhan = new System.Windows.Forms.Panel();
            this.pnlHeadCaNhan = new System.Windows.Forms.Panel();
            this.lblHeadCaNhan = new System.Windows.Forms.Label();
            this.lblChiTietCaNhan = new System.Windows.Forms.Label();
            this.pnlCardHocTap = new System.Windows.Forms.Panel();
            this.pnlHeadHocTap = new System.Windows.Forms.Panel();
            this.lblHeadHocTap = new System.Windows.Forms.Label();
            this.lblChiTietHocTap = new System.Windows.Forms.Label();
            this.pnlCardNguoiLienHe = new System.Windows.Forms.Panel();
            this.pnlHeadNguoiLienHe = new System.Windows.Forms.Panel();
            this.lblHeadNguoiLienHe = new System.Windows.Forms.Label();
            this.lblChiTietNguoiLienHe = new System.Windows.Forms.Label();
            this.pnlCuoi = new System.Windows.Forms.Panel();
            this.lblThongKe = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnNhap = new System.Windows.Forms.Button();
            this.pnlTieuDe.SuspendLayout();
            this.pnlChonTep.SuspendLayout();
            this.pnlBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXemTruoc)).BeginInit();
            this.pnlChiTiet.SuspendLayout();
            this.pnlCardCaNhan.SuspendLayout();
            this.pnlHeadCaNhan.SuspendLayout();
            this.pnlCardHocTap.SuspendLayout();
            this.pnlHeadHocTap.SuspendLayout();
            this.pnlCardNguoiLienHe.SuspendLayout();
            this.pnlHeadNguoiLienHe.SuspendLayout();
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
            this.pnlTieuDe.Size = new System.Drawing.Size(880, 56);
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
            this.lblTieuDe.Size = new System.Drawing.Size(880, 56);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Nhập hồ sơ từ Excel";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlChonTep
            // 
            this.pnlChonTep.BackColor = System.Drawing.Color.White;
            this.pnlChonTep.Controls.Add(this.btnTaiTepMau);
            this.pnlChonTep.Controls.Add(this.btnChonTep);
            this.pnlChonTep.Controls.Add(this.txtDuongDan);
            this.pnlChonTep.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChonTep.Location = new System.Drawing.Point(0, 56);
            this.pnlChonTep.Name = "pnlChonTep";
            this.pnlChonTep.Size = new System.Drawing.Size(880, 62);
            this.pnlChonTep.TabIndex = 1;
            // 
            // txtDuongDan
            // 
            this.txtDuongDan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtDuongDan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDuongDan.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtDuongDan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.txtDuongDan.Location = new System.Drawing.Point(24, 16);
            this.txtDuongDan.Name = "txtDuongDan";
            this.txtDuongDan.ReadOnly = true;
            this.txtDuongDan.Size = new System.Drawing.Size(520, 26);
            this.txtDuongDan.TabIndex = 0;
            this.txtDuongDan.Text = "HocVien.xlsx";
            // 
            // btnChonTep
            // 
            this.btnChonTep.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.btnChonTep.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChonTep.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(212)))), ((int)(((byte)(243)))));
            this.btnChonTep.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(229)))), ((int)(((byte)(252)))));
            this.btnChonTep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonTep.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChonTep.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(72)))), ((int)(((byte)(172)))));
            this.btnChonTep.Location = new System.Drawing.Point(558, 13);
            this.btnChonTep.Name = "btnChonTep";
            this.btnChonTep.Size = new System.Drawing.Size(138, 34);
            this.btnChonTep.TabIndex = 1;
            this.btnChonTep.Text = "Chọn tệp";
            this.btnChonTep.UseVisualStyleBackColor = false;
            this.btnChonTep.Click += new System.EventHandler(this.btnChonTep_Click);
            // 
            // btnTaiTepMau
            // 
            this.btnTaiTepMau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.btnTaiTepMau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaiTepMau.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(212)))), ((int)(((byte)(243)))));
            this.btnTaiTepMau.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(229)))), ((int)(((byte)(252)))));
            this.btnTaiTepMau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaiTepMau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTaiTepMau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(72)))), ((int)(((byte)(172)))));
            this.btnTaiTepMau.Location = new System.Drawing.Point(708, 13);
            this.btnTaiTepMau.Name = "btnTaiTepMau";
            this.btnTaiTepMau.Size = new System.Drawing.Size(148, 34);
            this.btnTaiTepMau.TabIndex = 2;
            this.btnTaiTepMau.Text = "Tải tệp mẫu";
            this.btnTaiTepMau.UseVisualStyleBackColor = false;
            this.btnTaiTepMau.Click += new System.EventHandler(this.btnTaiTepMau_Click);
            // 
            // pnlBang
            // 
            this.pnlBang.BackColor = System.Drawing.Color.White;
            this.pnlBang.Controls.Add(this.dgvXemTruoc);
            this.pnlBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBang.Location = new System.Drawing.Point(0, 118);
            this.pnlBang.Name = "pnlBang";
            this.pnlBang.Padding = new System.Windows.Forms.Padding(24, 4, 24, 10);
            this.pnlBang.Size = new System.Drawing.Size(880, 210);
            this.pnlBang.TabIndex = 2;
            // 
            // dgvXemTruoc
            // 
            this.dgvXemTruoc.AllowUserToAddRows = false;
            this.dgvXemTruoc.AllowUserToDeleteRows = false;
            this.dgvXemTruoc.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.dgvXemTruoc.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvXemTruoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvXemTruoc.BackgroundColor = System.Drawing.Color.White;
            this.dgvXemTruoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvXemTruoc.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvXemTruoc.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvXemTruoc.ColumnHeadersHeight = 36;
            this.dgvXemTruoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvXemTruoc.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDong,
            this.colHoTen,
            this.colNgaySinh,
            this.colSDT,
            this.colDauVao,
            this.colKetQua});
            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            rowStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(236)))), ((int)(((byte)(252)))));
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.dgvXemTruoc.DefaultCellStyle = rowStyle;
            this.dgvXemTruoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvXemTruoc.EnableHeadersVisualStyles = false;
            this.dgvXemTruoc.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(229)))), ((int)(((byte)(241)))));
            this.dgvXemTruoc.Location = new System.Drawing.Point(24, 4);
            this.dgvXemTruoc.MultiSelect = false;
            this.dgvXemTruoc.Name = "dgvXemTruoc";
            this.dgvXemTruoc.ReadOnly = true;
            this.dgvXemTruoc.RowHeadersVisible = false;
            this.dgvXemTruoc.RowTemplate.Height = 34;
            this.dgvXemTruoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvXemTruoc.Size = new System.Drawing.Size(832, 196);
            this.dgvXemTruoc.TabIndex = 0;
            this.dgvXemTruoc.SelectionChanged += new System.EventHandler(this.dgvXemTruoc_SelectionChanged);
            // 
            // colDong
            // 
            this.colDong.FillWeight = 10F;
            this.colDong.HeaderText = "Dòng";
            this.colDong.Name = "colDong";
            this.colDong.ReadOnly = true;
            // 
            // colHoTen
            // 
            this.colHoTen.FillWeight = 24F;
            this.colHoTen.HeaderText = "Họ tên";
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;
            // 
            // colNgaySinh
            // 
            this.colNgaySinh.FillWeight = 16F;
            this.colNgaySinh.HeaderText = "Ngày sinh";
            this.colNgaySinh.Name = "colNgaySinh";
            this.colNgaySinh.ReadOnly = true;
            // 
            // colSDT
            // 
            this.colSDT.FillWeight = 18F;
            this.colSDT.HeaderText = "SĐT";
            this.colSDT.Name = "colSDT";
            this.colSDT.ReadOnly = true;
            // 
            // colDauVao
            // 
            this.colDauVao.FillWeight = 14F;
            this.colDauVao.HeaderText = "Đầu vào";
            this.colDauVao.Name = "colDauVao";
            this.colDauVao.ReadOnly = true;
            // 
            // colKetQua
            // 
            this.colKetQua.FillWeight = 18F;
            this.colKetQua.HeaderText = "Kết quả";
            this.colKetQua.Name = "colKetQua";
            this.colKetQua.ReadOnly = true;
            // 
            // pnlChiTiet
            // 
            this.pnlChiTiet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlChiTiet.Controls.Add(this.pnlCardNguoiLienHe);
            this.pnlChiTiet.Controls.Add(this.pnlCardHocTap);
            this.pnlChiTiet.Controls.Add(this.pnlCardCaNhan);
            this.pnlChiTiet.Controls.Add(this.lblChiTietTieuDe);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChiTiet.Location = new System.Drawing.Point(0, 328);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Size = new System.Drawing.Size(880, 212);
            this.pnlChiTiet.TabIndex = 3;
            // 
            // lblChiTietTieuDe
            // 
            this.lblChiTietTieuDe.AutoSize = true;
            this.lblChiTietTieuDe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChiTietTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblChiTietTieuDe.Location = new System.Drawing.Point(24, 10);
            this.lblChiTietTieuDe.Name = "lblChiTietTieuDe";
            this.lblChiTietTieuDe.Size = new System.Drawing.Size(102, 19);
            this.lblChiTietTieuDe.TabIndex = 0;
            this.lblChiTietTieuDe.Text = "Chi tiết dòng 2";
            // 
            // pnlCardCaNhan
            // 
            this.pnlCardCaNhan.BackColor = System.Drawing.Color.White;
            this.pnlCardCaNhan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardCaNhan.Controls.Add(this.lblChiTietCaNhan);
            this.pnlCardCaNhan.Controls.Add(this.pnlHeadCaNhan);
            this.pnlCardCaNhan.Location = new System.Drawing.Point(24, 34);
            this.pnlCardCaNhan.Name = "pnlCardCaNhan";
            this.pnlCardCaNhan.Size = new System.Drawing.Size(304, 162);
            this.pnlCardCaNhan.TabIndex = 1;
            // 
            // pnlHeadCaNhan
            // 
            this.pnlHeadCaNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.pnlHeadCaNhan.Controls.Add(this.lblHeadCaNhan);
            this.pnlHeadCaNhan.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeadCaNhan.Location = new System.Drawing.Point(0, 0);
            this.pnlHeadCaNhan.Name = "pnlHeadCaNhan";
            this.pnlHeadCaNhan.Size = new System.Drawing.Size(302, 28);
            this.pnlHeadCaNhan.TabIndex = 0;
            // 
            // lblHeadCaNhan
            // 
            this.lblHeadCaNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeadCaNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHeadCaNhan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblHeadCaNhan.Location = new System.Drawing.Point(0, 0);
            this.lblHeadCaNhan.Name = "lblHeadCaNhan";
            this.lblHeadCaNhan.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblHeadCaNhan.Size = new System.Drawing.Size(302, 28);
            this.lblHeadCaNhan.TabIndex = 0;
            this.lblHeadCaNhan.Text = "Thông tin cá nhân";
            this.lblHeadCaNhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChiTietCaNhan
            // 
            this.lblChiTietCaNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChiTietCaNhan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChiTietCaNhan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblChiTietCaNhan.Location = new System.Drawing.Point(0, 28);
            this.lblChiTietCaNhan.Name = "lblChiTietCaNhan";
            this.lblChiTietCaNhan.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.lblChiTietCaNhan.Size = new System.Drawing.Size(302, 132);
            this.lblChiTietCaNhan.TabIndex = 1;
            // 
            // pnlCardHocTap
            // 
            this.pnlCardHocTap.BackColor = System.Drawing.Color.White;
            this.pnlCardHocTap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardHocTap.Controls.Add(this.lblChiTietHocTap);
            this.pnlCardHocTap.Controls.Add(this.pnlHeadHocTap);
            this.pnlCardHocTap.Location = new System.Drawing.Point(342, 34);
            this.pnlCardHocTap.Name = "pnlCardHocTap";
            this.pnlCardHocTap.Size = new System.Drawing.Size(250, 162);
            this.pnlCardHocTap.TabIndex = 2;
            // 
            // pnlHeadHocTap
            // 
            this.pnlHeadHocTap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.pnlHeadHocTap.Controls.Add(this.lblHeadHocTap);
            this.pnlHeadHocTap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeadHocTap.Location = new System.Drawing.Point(0, 0);
            this.pnlHeadHocTap.Name = "pnlHeadHocTap";
            this.pnlHeadHocTap.Size = new System.Drawing.Size(248, 28);
            this.pnlHeadHocTap.TabIndex = 0;
            // 
            // lblHeadHocTap
            // 
            this.lblHeadHocTap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeadHocTap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHeadHocTap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblHeadHocTap.Location = new System.Drawing.Point(0, 0);
            this.lblHeadHocTap.Name = "lblHeadHocTap";
            this.lblHeadHocTap.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblHeadHocTap.Size = new System.Drawing.Size(248, 28);
            this.lblHeadHocTap.TabIndex = 0;
            this.lblHeadHocTap.Text = "Học tập";
            this.lblHeadHocTap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChiTietHocTap
            // 
            this.lblChiTietHocTap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChiTietHocTap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChiTietHocTap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblChiTietHocTap.Location = new System.Drawing.Point(0, 28);
            this.lblChiTietHocTap.Name = "lblChiTietHocTap";
            this.lblChiTietHocTap.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.lblChiTietHocTap.Size = new System.Drawing.Size(248, 132);
            this.lblChiTietHocTap.TabIndex = 1;
            // 
            // pnlCardNguoiLienHe
            // 
            this.pnlCardNguoiLienHe.BackColor = System.Drawing.Color.White;
            this.pnlCardNguoiLienHe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardNguoiLienHe.Controls.Add(this.lblChiTietNguoiLienHe);
            this.pnlCardNguoiLienHe.Controls.Add(this.pnlHeadNguoiLienHe);
            this.pnlCardNguoiLienHe.Location = new System.Drawing.Point(606, 34);
            this.pnlCardNguoiLienHe.Name = "pnlCardNguoiLienHe";
            this.pnlCardNguoiLienHe.Size = new System.Drawing.Size(250, 162);
            this.pnlCardNguoiLienHe.TabIndex = 3;
            // 
            // pnlHeadNguoiLienHe
            // 
            this.pnlHeadNguoiLienHe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.pnlHeadNguoiLienHe.Controls.Add(this.lblHeadNguoiLienHe);
            this.pnlHeadNguoiLienHe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeadNguoiLienHe.Location = new System.Drawing.Point(0, 0);
            this.pnlHeadNguoiLienHe.Name = "pnlHeadNguoiLienHe";
            this.pnlHeadNguoiLienHe.Size = new System.Drawing.Size(248, 28);
            this.pnlHeadNguoiLienHe.TabIndex = 0;
            // 
            // lblHeadNguoiLienHe
            // 
            this.lblHeadNguoiLienHe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeadNguoiLienHe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHeadNguoiLienHe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblHeadNguoiLienHe.Location = new System.Drawing.Point(0, 0);
            this.lblHeadNguoiLienHe.Name = "lblHeadNguoiLienHe";
            this.lblHeadNguoiLienHe.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblHeadNguoiLienHe.Size = new System.Drawing.Size(248, 28);
            this.lblHeadNguoiLienHe.TabIndex = 0;
            this.lblHeadNguoiLienHe.Text = "Người liên hệ";
            this.lblHeadNguoiLienHe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChiTietNguoiLienHe
            // 
            this.lblChiTietNguoiLienHe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChiTietNguoiLienHe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChiTietNguoiLienHe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblChiTietNguoiLienHe.Location = new System.Drawing.Point(0, 28);
            this.lblChiTietNguoiLienHe.Name = "lblChiTietNguoiLienHe";
            this.lblChiTietNguoiLienHe.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.lblChiTietNguoiLienHe.Size = new System.Drawing.Size(248, 132);
            this.lblChiTietNguoiLienHe.TabIndex = 1;
            // 
            // pnlCuoi
            // 
            this.pnlCuoi.BackColor = System.Drawing.Color.White;
            this.pnlCuoi.Controls.Add(this.btnNhap);
            this.pnlCuoi.Controls.Add(this.btnHuy);
            this.pnlCuoi.Controls.Add(this.lblThongKe);
            this.pnlCuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCuoi.Location = new System.Drawing.Point(0, 540);
            this.pnlCuoi.Name = "pnlCuoi";
            this.pnlCuoi.Size = new System.Drawing.Size(880, 62);
            this.pnlCuoi.TabIndex = 4;
            // 
            // lblThongKe
            // 
            this.lblThongKe.AutoSize = true;
            this.lblThongKe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblThongKe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblThongKe.Location = new System.Drawing.Point(24, 22);
            this.lblThongKe.Name = "lblThongKe";
            this.lblThongKe.Size = new System.Drawing.Size(112, 17);
            this.lblThongKe.TabIndex = 0;
            this.lblThongKe.Text = "1 hợp lệ • 1 lỗi";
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
            this.btnHuy.Location = new System.Drawing.Point(524, 12);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(116, 38);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnNhap
            // 
            this.btnNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhap.FlatAppearance.BorderSize = 0;
            this.btnNhap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(87)))), ((int)(((byte)(143)))));
            this.btnNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNhap.ForeColor = System.Drawing.Color.White;
            this.btnNhap.Location = new System.Drawing.Point(652, 12);
            this.btnNhap.Name = "btnNhap";
            this.btnNhap.Size = new System.Drawing.Size(204, 38);
            this.btnNhap.TabIndex = 2;
            this.btnNhap.Text = "Nhập 1 hồ sơ hợp lệ";
            this.btnNhap.UseVisualStyleBackColor = false;
            this.btnNhap.Click += new System.EventHandler(this.btnNhap_Click);
            // 
            // FrmNhapExcelHocVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(880, 602);
            this.Controls.Add(this.pnlBang);
            this.Controls.Add(this.pnlChiTiet);
            this.Controls.Add(this.pnlCuoi);
            this.Controls.Add(this.pnlChonTep);
            this.Controls.Add(this.pnlTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmNhapExcelHocVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhập hồ sơ từ Excel";
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlChonTep.ResumeLayout(false);
            this.pnlChonTep.PerformLayout();
            this.pnlBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvXemTruoc)).EndInit();
            this.pnlChiTiet.ResumeLayout(false);
            this.pnlChiTiet.PerformLayout();
            this.pnlCardCaNhan.ResumeLayout(false);
            this.pnlHeadCaNhan.ResumeLayout(false);
            this.pnlCardHocTap.ResumeLayout(false);
            this.pnlHeadHocTap.ResumeLayout(false);
            this.pnlCardNguoiLienHe.ResumeLayout(false);
            this.pnlHeadNguoiLienHe.ResumeLayout(false);
            this.pnlCuoi.ResumeLayout(false);
            this.pnlCuoi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlChonTep;
        private System.Windows.Forms.TextBox txtDuongDan;
        private System.Windows.Forms.Button btnChonTep;
        private System.Windows.Forms.Button btnTaiTepMau;
        private System.Windows.Forms.Panel pnlBang;
        private System.Windows.Forms.DataGridView dgvXemTruoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDauVao;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKetQua;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Label lblChiTietTieuDe;
        private System.Windows.Forms.Panel pnlCardCaNhan;
        private System.Windows.Forms.Panel pnlHeadCaNhan;
        private System.Windows.Forms.Label lblHeadCaNhan;
        private System.Windows.Forms.Label lblChiTietCaNhan;
        private System.Windows.Forms.Panel pnlCardHocTap;
        private System.Windows.Forms.Panel pnlHeadHocTap;
        private System.Windows.Forms.Label lblHeadHocTap;
        private System.Windows.Forms.Label lblChiTietHocTap;
        private System.Windows.Forms.Panel pnlCardNguoiLienHe;
        private System.Windows.Forms.Panel pnlHeadNguoiLienHe;
        private System.Windows.Forms.Label lblHeadNguoiLienHe;
        private System.Windows.Forms.Label lblChiTietNguoiLienHe;
        private System.Windows.Forms.Panel pnlCuoi;
        private System.Windows.Forms.Label lblThongKe;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnNhap;
    }
}
