namespace FINAL_DESKTOP.Modules.HocVien.GUI
{
    partial class FrmXuatExcelHocVien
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlPhamVi = new System.Windows.Forms.Panel();
            this.lblTrangThaiLoc = new System.Windows.Forms.Label();
            this.rdoTatCa = new System.Windows.Forms.RadioButton();
            this.rdoTheoBoLoc = new System.Windows.Forms.RadioButton();
            this.pnlBang = new System.Windows.Forms.Panel();
            this.dgvDanhSachXuat = new System.Windows.Forms.DataGridView();
            this.colMaHV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDanhSachXuat = new System.Windows.Forms.Label();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.pnlCardNguoiLienHe = new System.Windows.Forms.Panel();
            this.lblChiTietNguoiLienHe = new System.Windows.Forms.Label();
            this.pnlHeadNguoiLienHe = new System.Windows.Forms.Panel();
            this.lblHeadNguoiLienHe = new System.Windows.Forms.Label();
            this.pnlCardHocTap = new System.Windows.Forms.Panel();
            this.lblChiTietHocTap = new System.Windows.Forms.Label();
            this.pnlHeadHocTap = new System.Windows.Forms.Panel();
            this.lblHeadHocTap = new System.Windows.Forms.Label();
            this.pnlCardCaNhan = new System.Windows.Forms.Panel();
            this.lblChiTietCaNhan = new System.Windows.Forms.Label();
            this.pnlHeadCaNhan = new System.Windows.Forms.Panel();
            this.lblHeadCaNhan = new System.Windows.Forms.Label();
            this.lblChiTietTieuDe = new System.Windows.Forms.Label();
            this.pnlCuoi = new System.Windows.Forms.Panel();
            this.btnLuuExcel = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblTongXuat = new System.Windows.Forms.Label();
            this.pnlTieuDe.SuspendLayout();
            this.pnlPhamVi.SuspendLayout();
            this.pnlBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachXuat)).BeginInit();
            this.pnlChiTiet.SuspendLayout();
            this.pnlCardNguoiLienHe.SuspendLayout();
            this.pnlHeadNguoiLienHe.SuspendLayout();
            this.pnlCardHocTap.SuspendLayout();
            this.pnlHeadHocTap.SuspendLayout();
            this.pnlCardCaNhan.SuspendLayout();
            this.pnlHeadCaNhan.SuspendLayout();
            this.pnlCuoi.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTieuDe
            // 
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1100, 70);
            this.pnlTieuDe.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(30, 0, 30, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(1100, 70);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "XUẤT HỒ SƠ HỌC VIÊN RA EXCEL";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPhamVi
            // 
            this.pnlPhamVi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.pnlPhamVi.Controls.Add(this.lblTrangThaiLoc);
            this.pnlPhamVi.Controls.Add(this.rdoTatCa);
            this.pnlPhamVi.Controls.Add(this.rdoTheoBoLoc);
            this.pnlPhamVi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPhamVi.Location = new System.Drawing.Point(0, 70);
            this.pnlPhamVi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlPhamVi.Name = "pnlPhamVi";
            this.pnlPhamVi.Size = new System.Drawing.Size(1100, 65);
            this.pnlPhamVi.TabIndex = 1;
            // 
            // lblTrangThaiLoc
            // 
            this.lblTrangThaiLoc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTrangThaiLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(108)))), ((int)(((byte)(138)))));
            this.lblTrangThaiLoc.Location = new System.Drawing.Point(435, 19);
            this.lblTrangThaiLoc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTrangThaiLoc.Name = "lblTrangThaiLoc";
            this.lblTrangThaiLoc.Size = new System.Drawing.Size(635, 28);
            this.lblTrangThaiLoc.TabIndex = 2;
            this.lblTrangThaiLoc.Text = "Trạng thái hồ sơ: Tất cả trạng thái";
            this.lblTrangThaiLoc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // rdoTatCa
            // 
            this.rdoTatCa.AutoSize = true;
            this.rdoTatCa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdoTatCa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.rdoTatCa.Location = new System.Drawing.Point(260, 19);
            this.rdoTatCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdoTatCa.Name = "rdoTatCa";
            this.rdoTatCa.Size = new System.Drawing.Size(127, 27);
            this.rdoTatCa.TabIndex = 1;
            this.rdoTatCa.Text = "Tất cả hồ sơ";
            this.rdoTatCa.UseVisualStyleBackColor = true;
            this.rdoTatCa.CheckedChanged += new System.EventHandler(this.PhamVi_CheckedChanged);
            // 
            // rdoTheoBoLoc
            // 
            this.rdoTheoBoLoc.AutoSize = true;
            this.rdoTheoBoLoc.Checked = true;
            this.rdoTheoBoLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdoTheoBoLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.rdoTheoBoLoc.Location = new System.Drawing.Point(30, 19);
            this.rdoTheoBoLoc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdoTheoBoLoc.Name = "rdoTheoBoLoc";
            this.rdoTheoBoLoc.Size = new System.Drawing.Size(189, 27);
            this.rdoTheoBoLoc.TabIndex = 0;
            this.rdoTheoBoLoc.TabStop = true;
            this.rdoTheoBoLoc.Text = "Theo bộ lọc hiện tại";
            this.rdoTheoBoLoc.UseVisualStyleBackColor = true;
            this.rdoTheoBoLoc.CheckedChanged += new System.EventHandler(this.PhamVi_CheckedChanged);
            // 
            // pnlBang
            // 
            this.pnlBang.BackColor = System.Drawing.Color.White;
            this.pnlBang.Controls.Add(this.dgvDanhSachXuat);
            this.pnlBang.Controls.Add(this.lblDanhSachXuat);
            this.pnlBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBang.Location = new System.Drawing.Point(0, 135);
            this.pnlBang.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBang.Name = "pnlBang";
            this.pnlBang.Padding = new System.Windows.Forms.Padding(30, 12, 30, 12);
            this.pnlBang.Size = new System.Drawing.Size(1100, 274);
            this.pnlBang.TabIndex = 2;
            // 
            // dgvDanhSachXuat
            // 
            this.dgvDanhSachXuat.AllowUserToAddRows = false;
            this.dgvDanhSachXuat.AllowUserToDeleteRows = false;
            this.dgvDanhSachXuat.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.dgvDanhSachXuat.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDanhSachXuat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSachXuat.BackgroundColor = System.Drawing.Color.White;
            this.dgvDanhSachXuat.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDanhSachXuat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvDanhSachXuat.ColumnHeadersHeight = 36;
            this.dgvDanhSachXuat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDanhSachXuat.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaHV,
            this.colHoTen,
            this.colNgaySinh,
            this.colSDT,
            this.colTrangThai});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(236)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDanhSachXuat.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvDanhSachXuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDanhSachXuat.EnableHeadersVisualStyles = false;
            this.dgvDanhSachXuat.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(229)))), ((int)(((byte)(241)))));
            this.dgvDanhSachXuat.Location = new System.Drawing.Point(30, 42);
            this.dgvDanhSachXuat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvDanhSachXuat.MultiSelect = false;
            this.dgvDanhSachXuat.Name = "dgvDanhSachXuat";
            this.dgvDanhSachXuat.ReadOnly = true;
            this.dgvDanhSachXuat.RowHeadersVisible = false;
            this.dgvDanhSachXuat.RowHeadersWidth = 51;
            this.dgvDanhSachXuat.RowTemplate.Height = 34;
            this.dgvDanhSachXuat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSachXuat.Size = new System.Drawing.Size(1040, 220);
            this.dgvDanhSachXuat.TabIndex = 1;
            this.dgvDanhSachXuat.SelectionChanged += new System.EventHandler(this.dgvDanhSachXuat_SelectionChanged);
            // 
            // colMaHV
            // 
            this.colMaHV.FillWeight = 16F;
            this.colMaHV.HeaderText = "Mã HV";
            this.colMaHV.MinimumWidth = 6;
            this.colMaHV.Name = "colMaHV";
            this.colMaHV.ReadOnly = true;
            // 
            // colHoTen
            // 
            this.colHoTen.FillWeight = 28F;
            this.colHoTen.HeaderText = "Họ tên";
            this.colHoTen.MinimumWidth = 6;
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;
            // 
            // colNgaySinh
            // 
            this.colNgaySinh.FillWeight = 18F;
            this.colNgaySinh.HeaderText = "Ngày sinh";
            this.colNgaySinh.MinimumWidth = 6;
            this.colNgaySinh.Name = "colNgaySinh";
            this.colNgaySinh.ReadOnly = true;
            // 
            // colSDT
            // 
            this.colSDT.FillWeight = 18F;
            this.colSDT.HeaderText = "SĐT";
            this.colSDT.MinimumWidth = 6;
            this.colSDT.Name = "colSDT";
            this.colSDT.ReadOnly = true;
            // 
            // colTrangThai
            // 
            this.colTrangThai.FillWeight = 20F;
            this.colTrangThai.HeaderText = "Trạng thái hồ sơ";
            this.colTrangThai.MinimumWidth = 6;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // lblDanhSachXuat
            // 
            this.lblDanhSachXuat.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDanhSachXuat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDanhSachXuat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblDanhSachXuat.Location = new System.Drawing.Point(30, 12);
            this.lblDanhSachXuat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDanhSachXuat.Name = "lblDanhSachXuat";
            this.lblDanhSachXuat.Size = new System.Drawing.Size(1040, 30);
            this.lblDanhSachXuat.TabIndex = 0;
            this.lblDanhSachXuat.Text = "Danh sách sẽ xuất";
            // 
            // pnlChiTiet
            // 
            this.pnlChiTiet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlChiTiet.Controls.Add(this.pnlCardNguoiLienHe);
            this.pnlChiTiet.Controls.Add(this.pnlCardHocTap);
            this.pnlChiTiet.Controls.Add(this.pnlCardCaNhan);
            this.pnlChiTiet.Controls.Add(this.lblChiTietTieuDe);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChiTiet.Location = new System.Drawing.Point(0, 409);
            this.pnlChiTiet.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Size = new System.Drawing.Size(1100, 265);
            this.pnlChiTiet.TabIndex = 3;
            // 
            // pnlCardNguoiLienHe
            // 
            this.pnlCardNguoiLienHe.BackColor = System.Drawing.Color.White;
            this.pnlCardNguoiLienHe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardNguoiLienHe.Controls.Add(this.lblChiTietNguoiLienHe);
            this.pnlCardNguoiLienHe.Controls.Add(this.pnlHeadNguoiLienHe);
            this.pnlCardNguoiLienHe.Location = new System.Drawing.Point(758, 42);
            this.pnlCardNguoiLienHe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCardNguoiLienHe.Name = "pnlCardNguoiLienHe";
            this.pnlCardNguoiLienHe.Size = new System.Drawing.Size(312, 202);
            this.pnlCardNguoiLienHe.TabIndex = 3;
            // 
            // lblChiTietNguoiLienHe
            // 
            this.lblChiTietNguoiLienHe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChiTietNguoiLienHe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChiTietNguoiLienHe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblChiTietNguoiLienHe.Location = new System.Drawing.Point(0, 35);
            this.lblChiTietNguoiLienHe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChiTietNguoiLienHe.Name = "lblChiTietNguoiLienHe";
            this.lblChiTietNguoiLienHe.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.lblChiTietNguoiLienHe.Size = new System.Drawing.Size(310, 165);
            this.lblChiTietNguoiLienHe.TabIndex = 1;
            // 
            // pnlHeadNguoiLienHe
            // 
            this.pnlHeadNguoiLienHe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.pnlHeadNguoiLienHe.Controls.Add(this.lblHeadNguoiLienHe);
            this.pnlHeadNguoiLienHe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeadNguoiLienHe.Location = new System.Drawing.Point(0, 0);
            this.pnlHeadNguoiLienHe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeadNguoiLienHe.Name = "pnlHeadNguoiLienHe";
            this.pnlHeadNguoiLienHe.Size = new System.Drawing.Size(310, 35);
            this.pnlHeadNguoiLienHe.TabIndex = 0;
            // 
            // lblHeadNguoiLienHe
            // 
            this.lblHeadNguoiLienHe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeadNguoiLienHe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHeadNguoiLienHe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblHeadNguoiLienHe.Location = new System.Drawing.Point(0, 0);
            this.lblHeadNguoiLienHe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeadNguoiLienHe.Name = "lblHeadNguoiLienHe";
            this.lblHeadNguoiLienHe.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHeadNguoiLienHe.Size = new System.Drawing.Size(310, 35);
            this.lblHeadNguoiLienHe.TabIndex = 0;
            this.lblHeadNguoiLienHe.Text = "Người liên hệ";
            this.lblHeadNguoiLienHe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardHocTap
            // 
            this.pnlCardHocTap.BackColor = System.Drawing.Color.White;
            this.pnlCardHocTap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardHocTap.Controls.Add(this.lblChiTietHocTap);
            this.pnlCardHocTap.Controls.Add(this.pnlHeadHocTap);
            this.pnlCardHocTap.Location = new System.Drawing.Point(428, 42);
            this.pnlCardHocTap.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCardHocTap.Name = "pnlCardHocTap";
            this.pnlCardHocTap.Size = new System.Drawing.Size(312, 202);
            this.pnlCardHocTap.TabIndex = 2;
            // 
            // lblChiTietHocTap
            // 
            this.lblChiTietHocTap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChiTietHocTap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChiTietHocTap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblChiTietHocTap.Location = new System.Drawing.Point(0, 35);
            this.lblChiTietHocTap.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChiTietHocTap.Name = "lblChiTietHocTap";
            this.lblChiTietHocTap.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.lblChiTietHocTap.Size = new System.Drawing.Size(310, 165);
            this.lblChiTietHocTap.TabIndex = 1;
            // 
            // pnlHeadHocTap
            // 
            this.pnlHeadHocTap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.pnlHeadHocTap.Controls.Add(this.lblHeadHocTap);
            this.pnlHeadHocTap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeadHocTap.Location = new System.Drawing.Point(0, 0);
            this.pnlHeadHocTap.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeadHocTap.Name = "pnlHeadHocTap";
            this.pnlHeadHocTap.Size = new System.Drawing.Size(310, 35);
            this.pnlHeadHocTap.TabIndex = 0;
            // 
            // lblHeadHocTap
            // 
            this.lblHeadHocTap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeadHocTap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHeadHocTap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblHeadHocTap.Location = new System.Drawing.Point(0, 0);
            this.lblHeadHocTap.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeadHocTap.Name = "lblHeadHocTap";
            this.lblHeadHocTap.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHeadHocTap.Size = new System.Drawing.Size(310, 35);
            this.lblHeadHocTap.TabIndex = 0;
            this.lblHeadHocTap.Text = "Học tập";
            this.lblHeadHocTap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardCaNhan
            // 
            this.pnlCardCaNhan.BackColor = System.Drawing.Color.White;
            this.pnlCardCaNhan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardCaNhan.Controls.Add(this.lblChiTietCaNhan);
            this.pnlCardCaNhan.Controls.Add(this.pnlHeadCaNhan);
            this.pnlCardCaNhan.Location = new System.Drawing.Point(30, 42);
            this.pnlCardCaNhan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCardCaNhan.Name = "pnlCardCaNhan";
            this.pnlCardCaNhan.Size = new System.Drawing.Size(380, 202);
            this.pnlCardCaNhan.TabIndex = 1;
            // 
            // lblChiTietCaNhan
            // 
            this.lblChiTietCaNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChiTietCaNhan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChiTietCaNhan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(41)))), ((int)(((byte)(83)))));
            this.lblChiTietCaNhan.Location = new System.Drawing.Point(0, 35);
            this.lblChiTietCaNhan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChiTietCaNhan.Name = "lblChiTietCaNhan";
            this.lblChiTietCaNhan.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.lblChiTietCaNhan.Size = new System.Drawing.Size(378, 165);
            this.lblChiTietCaNhan.TabIndex = 1;
            // 
            // pnlHeadCaNhan
            // 
            this.pnlHeadCaNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.pnlHeadCaNhan.Controls.Add(this.lblHeadCaNhan);
            this.pnlHeadCaNhan.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeadCaNhan.Location = new System.Drawing.Point(0, 0);
            this.pnlHeadCaNhan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeadCaNhan.Name = "pnlHeadCaNhan";
            this.pnlHeadCaNhan.Size = new System.Drawing.Size(378, 35);
            this.pnlHeadCaNhan.TabIndex = 0;
            // 
            // lblHeadCaNhan
            // 
            this.lblHeadCaNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeadCaNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHeadCaNhan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblHeadCaNhan.Location = new System.Drawing.Point(0, 0);
            this.lblHeadCaNhan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeadCaNhan.Name = "lblHeadCaNhan";
            this.lblHeadCaNhan.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHeadCaNhan.Size = new System.Drawing.Size(378, 35);
            this.lblHeadCaNhan.TabIndex = 0;
            this.lblHeadCaNhan.Text = "Thông tin cá nhân";
            this.lblHeadCaNhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChiTietTieuDe
            // 
            this.lblChiTietTieuDe.AutoSize = true;
            this.lblChiTietTieuDe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChiTietTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblChiTietTieuDe.Location = new System.Drawing.Point(30, 12);
            this.lblChiTietTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChiTietTieuDe.Name = "lblChiTietTieuDe";
            this.lblChiTietTieuDe.Size = new System.Drawing.Size(140, 23);
            this.lblChiTietTieuDe.TabIndex = 0;
            this.lblChiTietTieuDe.Text = "Chi tiết học viên";
            // 
            // pnlCuoi
            // 
            this.pnlCuoi.BackColor = System.Drawing.Color.White;
            this.pnlCuoi.Controls.Add(this.btnLuuExcel);
            this.pnlCuoi.Controls.Add(this.btnHuy);
            this.pnlCuoi.Controls.Add(this.lblTongXuat);
            this.pnlCuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCuoi.Location = new System.Drawing.Point(0, 674);
            this.pnlCuoi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCuoi.Name = "pnlCuoi";
            this.pnlCuoi.Size = new System.Drawing.Size(1100, 78);
            this.pnlCuoi.TabIndex = 4;
            // 
            // btnLuuExcel
            // 
            this.btnLuuExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnLuuExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuExcel.FlatAppearance.BorderSize = 0;
            this.btnLuuExcel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(87)))), ((int)(((byte)(143)))));
            this.btnLuuExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuExcel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLuuExcel.ForeColor = System.Drawing.Color.White;
            this.btnLuuExcel.Location = new System.Drawing.Point(852, 15);
            this.btnLuuExcel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLuuExcel.Name = "btnLuuExcel";
            this.btnLuuExcel.Size = new System.Drawing.Size(218, 48);
            this.btnLuuExcel.TabIndex = 2;
            this.btnLuuExcel.Text = "Lưu tệp Excel";
            this.btnLuuExcel.UseVisualStyleBackColor = false;
            this.btnLuuExcel.Click += new System.EventHandler(this.btnLuuExcel_Click);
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
            this.btnHuy.Location = new System.Drawing.Point(692, 15);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(145, 48);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // lblTongXuat
            // 
            this.lblTongXuat.AutoSize = true;
            this.lblTongXuat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTongXuat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(108)))), ((int)(((byte)(138)))));
            this.lblTongXuat.Location = new System.Drawing.Point(30, 28);
            this.lblTongXuat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTongXuat.Name = "lblTongXuat";
            this.lblTongXuat.Size = new System.Drawing.Size(139, 21);
            this.lblTongXuat.TabIndex = 0;
            this.lblTongXuat.Text = "Số hồ sơ sẽ xuất: 0";
            // 
            // FrmXuatExcelHocVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 752);
            this.Controls.Add(this.pnlBang);
            this.Controls.Add(this.pnlChiTiet);
            this.Controls.Add(this.pnlCuoi);
            this.Controls.Add(this.pnlPhamVi);
            this.Controls.Add(this.pnlTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "FrmXuatExcelHocVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Xuất hồ sơ học viên ra Excel";
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlPhamVi.ResumeLayout(false);
            this.pnlPhamVi.PerformLayout();
            this.pnlBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachXuat)).EndInit();
            this.pnlChiTiet.ResumeLayout(false);
            this.pnlChiTiet.PerformLayout();
            this.pnlCardNguoiLienHe.ResumeLayout(false);
            this.pnlHeadNguoiLienHe.ResumeLayout(false);
            this.pnlCardHocTap.ResumeLayout(false);
            this.pnlHeadHocTap.ResumeLayout(false);
            this.pnlCardCaNhan.ResumeLayout(false);
            this.pnlHeadCaNhan.ResumeLayout(false);
            this.pnlCuoi.ResumeLayout(false);
            this.pnlCuoi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlPhamVi;
        private System.Windows.Forms.RadioButton rdoTheoBoLoc;
        private System.Windows.Forms.RadioButton rdoTatCa;
        private System.Windows.Forms.Label lblTrangThaiLoc;
        private System.Windows.Forms.Panel pnlBang;
        private System.Windows.Forms.Label lblDanhSachXuat;
        private System.Windows.Forms.DataGridView dgvDanhSachXuat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaHV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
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
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuuExcel;
        private System.Windows.Forms.Label lblTongXuat;
    }
}
