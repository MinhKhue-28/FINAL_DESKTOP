namespace FINAL_DESKTOP.Modules.BaoCao.R04_KetQuaHocTap
{
    partial class frmRP04KetQuaHocTap
    {
        private System.Windows.Forms.GroupBox grpLoc;
        private System.Windows.Forms.GroupBox grpNangCao;
        private System.Windows.Forms.Label lblDieuKien;
        private System.Windows.Forms.Button btnQuayLai;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cboKhoaHoc;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboCot;
        private System.Windows.Forms.ComboBox cboToanTu;
        private System.Windows.Forms.TextBox txtGiaTri;
        private System.Windows.Forms.TextBox txtGiaTri2;
        private System.Windows.Forms.Label lblKetHop;
        private System.Windows.Forms.RadioButton rdoVa;
        private System.Windows.Forms.RadioButton rdoHoac;
        private System.Windows.Forms.Button btnThemDK;
        private System.Windows.Forms.Label lblCauTruyVan;
        private System.Windows.Forms.Button btnXoaLoc;
        private System.Windows.Forms.Button btnXem;
        private Microsoft.Reporting.WinForms.ReportViewer rvKetQua;

        private void InitializeComponent()
        {
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.grpNangCao = new System.Windows.Forms.GroupBox();
            this.lblDieuKien = new System.Windows.Forms.Label();
            this.btnQuayLai = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.cboKhoaHoc = new System.Windows.Forms.ComboBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboCot = new System.Windows.Forms.ComboBox();
            this.cboToanTu = new System.Windows.Forms.ComboBox();
            this.txtGiaTri = new System.Windows.Forms.TextBox();
            this.txtGiaTri2 = new System.Windows.Forms.TextBox();
            this.lblKetHop = new System.Windows.Forms.Label();
            this.rdoVa = new System.Windows.Forms.RadioButton();
            this.rdoHoac = new System.Windows.Forms.RadioButton();
            this.btnThemDK = new System.Windows.Forms.Button();
            this.lblCauTruyVan = new System.Windows.Forms.Label();
            this.btnXoaLoc = new System.Windows.Forms.Button();
            this.btnXem = new System.Windows.Forms.Button();
            this.rvKetQua = new Microsoft.Reporting.WinForms.ReportViewer();
            this.grpLoc.SuspendLayout();
            this.grpNangCao.SuspendLayout();
            this.SuspendLayout();
            // Bố trí giống R05: khung Điều kiện lọc, khung Lọc nâng cao, bên dưới là báo cáo.
            // Tên cửa sổ và nút X đã có sẵn nên ẩn nút Quay lại và dòng tiêu đề.
            // 
            // btnQuayLai
            // 
            this.btnQuayLai.Name = "btnQuayLai";
            this.btnQuayLai.Visible = false;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "BÁO CÁO KẾT QUẢ HỌC TẬP THEO LỚP";
            this.lblTieuDe.Visible = false;
            // 
            // grpLoc
            // 
            this.grpLoc.Controls.Add(this.lblKhoa);
            this.grpLoc.Controls.Add(this.cboKhoaHoc);
            this.grpLoc.Controls.Add(this.lblLop);
            this.grpLoc.Controls.Add(this.cboLop);
            this.grpLoc.Controls.Add(this.lblTrangThai);
            this.grpLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLoc.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpLoc.ForeColor = System.Drawing.Color.Black;
            this.grpLoc.Location = new System.Drawing.Point(6, 6);
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Size = new System.Drawing.Size(1238, 66);
            this.grpLoc.TabStop = false;
            this.grpLoc.Text = "Điều kiện lọc";
            // 
            // lblKhoa
            // 
            this.lblKhoa.AutoSize = true;
            this.lblKhoa.Location = new System.Drawing.Point(12, 30);
            this.lblKhoa.Name = "lblKhoa";
            this.lblKhoa.Text = "Khóa học:";
            // 
            // cboKhoaHoc
            // 
            this.cboKhoaHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoaHoc.Location = new System.Drawing.Point(85, 27);
            this.cboKhoaHoc.Name = "cboKhoaHoc";
            this.cboKhoaHoc.Size = new System.Drawing.Size(305, 25);
            // 
            // lblLop
            // 
            this.lblLop.AutoSize = true;
            this.lblLop.Location = new System.Drawing.Point(410, 30);
            this.lblLop.Name = "lblLop";
            this.lblLop.Text = "Lớp:";
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.Location = new System.Drawing.Point(450, 27);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(300, 25);
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(770, 30);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Visible = false;
            this.lblTrangThai.Text = "Chưa chọn lớp";
            // 
            // grpNangCao
            // 
            this.grpNangCao.Controls.Add(this.lblDieuKien);
            this.grpNangCao.Controls.Add(this.cboCot);
            this.grpNangCao.Controls.Add(this.cboToanTu);
            this.grpNangCao.Controls.Add(this.txtGiaTri);
            this.grpNangCao.Controls.Add(this.txtGiaTri2);
            this.grpNangCao.Controls.Add(this.lblKetHop);
            this.grpNangCao.Controls.Add(this.rdoVa);
            this.grpNangCao.Controls.Add(this.rdoHoac);
            this.grpNangCao.Controls.Add(this.btnThemDK);
            this.grpNangCao.Controls.Add(this.lblCauTruyVan);
            this.grpNangCao.Controls.Add(this.btnXem);
            this.grpNangCao.Controls.Add(this.btnXoaLoc);
            this.grpNangCao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpNangCao.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpNangCao.ForeColor = System.Drawing.Color.Black;
            this.grpNangCao.Location = new System.Drawing.Point(6, 76);
            this.grpNangCao.Name = "grpNangCao";
            this.grpNangCao.Size = new System.Drawing.Size(1238, 100);
            this.grpNangCao.TabStop = false;
            this.grpNangCao.Text = "Lọc nâng cao";
            // 
            // lblDieuKien
            // 
            this.lblDieuKien.Name = "lblDieuKien";
            this.lblDieuKien.AutoSize = true;
            this.lblDieuKien.Location = new System.Drawing.Point(12, 30);
            this.lblDieuKien.Text = "Điều kiện:";
            // 
            // cboCot
            // 
            this.cboCot.Name = "cboCot";
            this.cboCot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCot.Items.AddRange(new object[] { "Họ tên", "Mã HV", "Điểm tổng kết", "Kết quả" });
            this.cboCot.Location = new System.Drawing.Point(100, 27);
            this.cboCot.Size = new System.Drawing.Size(170, 25);
            // 
            // cboToanTu
            // 
            this.cboToanTu.Name = "cboToanTu";
            this.cboToanTu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToanTu.Location = new System.Drawing.Point(280, 27);
            this.cboToanTu.Size = new System.Drawing.Size(80, 25);
            // 
            // txtGiaTri
            // 
            this.txtGiaTri.Name = "txtGiaTri";
            this.txtGiaTri.Location = new System.Drawing.Point(370, 27);
            this.txtGiaTri.Size = new System.Drawing.Size(110, 25);
            // 
            // txtGiaTri2
            // 
            this.txtGiaTri2.Name = "txtGiaTri2";
            this.txtGiaTri2.Location = new System.Drawing.Point(486, 27);
            this.txtGiaTri2.Size = new System.Drawing.Size(90, 25);
            this.txtGiaTri2.Visible = false;
            // 
            // lblKetHop
            // 
            this.lblKetHop.Name = "lblKetHop";
            this.lblKetHop.AutoSize = true;
            this.lblKetHop.Location = new System.Drawing.Point(590, 30);
            this.lblKetHop.Text = "Kết hợp:";
            // 
            // rdoVa
            // 
            this.rdoVa.Name = "rdoVa";
            this.rdoVa.Checked = true;
            this.rdoVa.Location = new System.Drawing.Point(655, 28);
            this.rdoVa.Size = new System.Drawing.Size(50, 24);
            this.rdoVa.TabStop = true;
            this.rdoVa.Text = "VÀ";
            // 
            // rdoHoac
            // 
            this.rdoHoac.Name = "rdoHoac";
            this.rdoHoac.Location = new System.Drawing.Point(710, 28);
            this.rdoHoac.Size = new System.Drawing.Size(75, 24);
            this.rdoHoac.Text = "HOẶC";
            // 
            // btnThemDK
            // 
            this.btnThemDK.Name = "btnThemDK";
            this.btnThemDK.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.btnThemDK.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnThemDK.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnThemDK.Location = new System.Drawing.Point(100, 59);
            this.btnThemDK.Size = new System.Drawing.Size(150, 32);
            this.btnThemDK.Text = "+ Thêm điều kiện";
            this.btnThemDK.UseVisualStyleBackColor = false;
            // 
            // lblCauTruyVan
            // 
            this.lblCauTruyVan.Name = "lblCauTruyVan";
            this.lblCauTruyVan.AutoEllipsis = true;
            this.lblCauTruyVan.Location = new System.Drawing.Point(260, 58);
            this.lblCauTruyVan.Size = new System.Drawing.Size(545, 36);
            this.lblCauTruyVan.Text = "";
            this.lblCauTruyVan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnXem
            // 
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.Location = new System.Drawing.Point(820, 24);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(140, 34);
            this.btnXem.Text = "Xem báo cáo";
            this.btnXem.UseVisualStyleBackColor = false;
            // 
            // btnXoaLoc
            // 
            this.btnXoaLoc.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.btnXoaLoc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnXoaLoc.ForeColor = System.Drawing.Color.FromArgb(33, 62, 115);
            this.btnXoaLoc.Location = new System.Drawing.Point(820, 60);
            this.btnXoaLoc.Name = "btnXoaLoc";
            this.btnXoaLoc.Size = new System.Drawing.Size(140, 34);
            this.btnXoaLoc.Text = "Xóa lọc";
            this.btnXoaLoc.UseVisualStyleBackColor = false;
            // 
            // rvKetQua
            // 
            this.rvKetQua.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.rvKetQua.Location = new System.Drawing.Point(6, 182);
            this.rvKetQua.Name = "rvKetQua";
            this.rvKetQua.Size = new System.Drawing.Size(1238, 612);
            this.rvKetQua.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            this.Controls.Add(this.btnQuayLai);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.grpLoc);
            this.Controls.Add(this.grpNangCao);
            this.Controls.Add(this.rvKetQua);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1250, 800);
            this.MinimumSize = new System.Drawing.Size(1100, 490);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo cáo kết quả học tập";
            this.cboKhoaHoc.DisplayMember = "TenKhoaHoc";
            this.cboKhoaHoc.ValueMember = "MaKhoaHoc";
            this.cboLop.DisplayMember = "TenLop";
            this.cboLop.ValueMember = "MaLop";
            this.Load += new System.EventHandler(this.frmRP04KetQuaHocTap_Load);
            this.cboKhoaHoc.SelectedIndexChanged += new System.EventHandler(this.cboKhoaHoc_SelectedIndexChanged);
            this.cboLop.SelectedIndexChanged += new System.EventHandler(this.cboLop_SelectedIndexChanged);
            this.cboCot.SelectedIndexChanged += new System.EventHandler(this.cboCot_SelectedIndexChanged);
            this.cboToanTu.SelectedIndexChanged += new System.EventHandler(this.cboToanTu_SelectedIndexChanged);
            this.btnThemDK.Click += new System.EventHandler(this.btnThemDK_Click);
            this.btnXoaLoc.Click += new System.EventHandler(this.btnXoaLoc_Click);
            this.btnQuayLai.Click += new System.EventHandler(this.btnQuayLai_Click);
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            this.grpNangCao.ResumeLayout(false);
            this.grpNangCao.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
