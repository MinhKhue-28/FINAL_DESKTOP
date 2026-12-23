namespace FINAL_DESKTOP.Modules.BaoCao
{
    partial class FormReportMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series7 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series8 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series9 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title5 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series10 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title6 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea7 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series11 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title7 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea8 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.StripLine stripLine2 = new System.Windows.Forms.DataVisualization.Charting.StripLine();
            System.Windows.Forms.DataVisualization.Charting.Series series12 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title8 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTu = new System.Windows.Forms.Label();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.cboKhoa = new System.Windows.Forms.ComboBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.btnLoc = new System.Windows.Forms.Button();
            this.tlpChart = new System.Windows.Forms.TableLayoutPanel();
            this.chartHocVien = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartLapDay = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartKetQua = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartChuyenCan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tlpNut = new System.Windows.Forms.TableLayoutPanel();
            this.btnBangHocVien = new System.Windows.Forms.Button();
            this.btnBangSiSo = new System.Windows.Forms.Button();
            this.btnBangKetQua = new System.Windows.Forms.Button();
            this.btnBangChuyenCan = new System.Windows.Forms.Button();
            this.tlpChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHocVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLapDay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKetQua)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartChuyenCan)).BeginInit();
            this.tlpNut.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblTieuDe.Location = new System.Drawing.Point(18, 16);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(234, 240, 252);
            this.lblTieuDe.Size = new System.Drawing.Size(1214, 40);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ BÁO CÁO";
            // 
            // lblTu
            // 
            this.lblTu.AutoSize = true;
            this.lblTu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblTu.Location = new System.Drawing.Point(25, 85);
            this.lblTu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTu.Name = "lblTu";
            this.lblTu.Size = new System.Drawing.Size(79, 23);
            this.lblTu.TabIndex = 1;
            this.lblTu.Text = "Từ tháng";
            // 
            // dtpTu
            // 
            this.dtpTu.CustomFormat = "MM/yyyy";
            this.dtpTu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTu.Location = new System.Drawing.Point(112, 80);
            this.dtpTu.Margin = new System.Windows.Forms.Padding(4);
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.ShowUpDown = true;
            this.dtpTu.Size = new System.Drawing.Size(124, 30);
            this.dtpTu.TabIndex = 2;
            this.dtpTu.Value = new System.DateTime(2026, 9, 1, 0, 0, 0, 0);
            // 
            // lblDen
            // 
            this.lblDen.AutoSize = true;
            this.lblDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblDen.Location = new System.Drawing.Point(258, 85);
            this.lblDen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDen.Name = "lblDen";
            this.lblDen.Size = new System.Drawing.Size(41, 23);
            this.lblDen.TabIndex = 3;
            this.lblDen.Text = "Đến";
            // 
            // dtpDen
            // 
            this.dtpDen.CustomFormat = "MM/yyyy";
            this.dtpDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDen.Location = new System.Drawing.Point(305, 80);
            this.dtpDen.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.ShowUpDown = true;
            this.dtpDen.Size = new System.Drawing.Size(124, 30);
            this.dtpDen.TabIndex = 4;
            this.dtpDen.Value = new System.DateTime(2026, 11, 1, 0, 0, 0, 0);
            // 
            // lblKhoa
            // 
            this.lblKhoa.AutoSize = true;
            this.lblKhoa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKhoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblKhoa.Location = new System.Drawing.Point(455, 85);
            this.lblKhoa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKhoa.Name = "lblKhoa";
            this.lblKhoa.Size = new System.Drawing.Size(49, 23);
            this.lblKhoa.TabIndex = 5;
            this.lblKhoa.Text = "Khóa";
            // 
            // cboKhoa
            // 
            this.cboKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboKhoa.Items.AddRange(new object[] {
            "Tiếng Anh A1"});
            this.cboKhoa.Location = new System.Drawing.Point(510, 80);
            this.cboKhoa.Margin = new System.Windows.Forms.Padding(4);
            this.cboKhoa.Name = "cboKhoa";
            this.cboKhoa.Size = new System.Drawing.Size(186, 31);
            this.cboKhoa.TabIndex = 6;
            // 
            // lblLop
            // 
            this.lblLop.AutoSize = true;
            this.lblLop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.lblLop.Location = new System.Drawing.Point(720, 85);
            this.lblLop.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLop.Name = "lblLop";
            this.lblLop.Size = new System.Drawing.Size(38, 23);
            this.lblLop.TabIndex = 7;
            this.lblLop.Text = "Lớp";
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLop.Items.AddRange(new object[] {
            "A1-01",
            "A1-02",
            "A1-03"});
            this.cboLop.Location = new System.Drawing.Point(765, 80);
            this.cboLop.Margin = new System.Windows.Forms.Padding(4);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(124, 31);
            this.cboLop.TabIndex = 8;
            // 
            // btnLoc
            // 
            this.btnLoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoc.FlatAppearance.BorderSize = 0;
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoc.ForeColor = System.Drawing.Color.White;
            this.btnLoc.Location = new System.Drawing.Point(1102, 74);
            this.btnLoc.Margin = new System.Windows.Forms.Padding(4);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(125, 42);
            this.btnLoc.TabIndex = 9;
            this.btnLoc.Text = "Lọc";
            this.btnLoc.UseVisualStyleBackColor = false;
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // 
            // tlpChart
            // 
            this.tlpChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpChart.ColumnCount = 2;
            this.tlpChart.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpChart.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpChart.Controls.Add(this.chartHocVien, 0, 0);
            this.tlpChart.Controls.Add(this.chartLapDay, 1, 0);
            this.tlpChart.Controls.Add(this.chartKetQua, 0, 1);
            this.tlpChart.Controls.Add(this.chartChuyenCan, 1, 1);
            this.tlpChart.Location = new System.Drawing.Point(18, 130);
            this.tlpChart.Margin = new System.Windows.Forms.Padding(4);
            this.tlpChart.Name = "tlpChart";
            this.tlpChart.RowCount = 2;
            this.tlpChart.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpChart.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpChart.Size = new System.Drawing.Size(1215, 675);
            this.tlpChart.TabIndex = 10;
            // 
            // chartHocVien
            // 
            this.chartHocVien.BorderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.chartHocVien.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea5.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            chartArea5.AxisX.MajorGrid.Enabled = false;
            chartArea5.AxisX.MajorTickMark.Enabled = false;
            chartArea5.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
            chartArea5.AxisY.MajorGrid.Enabled = false;
            chartArea5.Name = "main";
            this.chartHocVien.ChartAreas.Add(chartArea5);
            this.chartHocVien.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Alignment = System.Drawing.StringAlignment.Far;
            legend2.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend2.Name = "legendHV";
            this.chartHocVien.Legends.Add(legend2);
            this.chartHocVien.Location = new System.Drawing.Point(8, 8);
            this.chartHocVien.Margin = new System.Windows.Forms.Padding(8);
            this.chartHocVien.Name = "chartHocVien";
            series7.ChartArea = "main";
            series7.Color = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series7.IsValueShownAsLabel = true;
            series7.LabelForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series7.Legend = "legendHV";
            series7.Name = "Mới";
            series8.ChartArea = "main";
            series8.Color = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series8.IsValueShownAsLabel = true;
            series8.LabelForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series8.Legend = "legendHV";
            series8.Name = "Đang học";
            series9.ChartArea = "main";
            series9.Color = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series9.IsValueShownAsLabel = true;
            series9.LabelForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series9.Legend = "legendHV";
            series9.Name = "Nghỉ";
            this.chartHocVien.Series.Add(series7);
            this.chartHocVien.Series.Add(series8);
            this.chartHocVien.Series.Add(series9);
            this.chartHocVien.Size = new System.Drawing.Size(591, 321);
            this.chartHocVien.TabIndex = 0;
            title5.Alignment = System.Drawing.ContentAlignment.TopLeft;
            title5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            title5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            title5.Name = "Title1";
            title5.Text = "Học viên theo tháng";
            this.chartHocVien.Titles.Add(title5);
            // 
            // chartLapDay
            // 
            this.chartLapDay.BorderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.chartLapDay.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea6.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            chartArea6.AxisX.MajorGrid.Enabled = false;
            chartArea6.AxisX.MajorTickMark.Enabled = false;
            chartArea6.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
            chartArea6.AxisY.MajorGrid.Enabled = false;
            chartArea6.AxisY.Maximum = 115D;
            chartArea6.AxisY.Minimum = 0D;
            chartArea6.Name = "main";
            this.chartLapDay.ChartAreas.Add(chartArea6);
            this.chartLapDay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLapDay.Location = new System.Drawing.Point(615, 8);
            this.chartLapDay.Margin = new System.Windows.Forms.Padding(8);
            this.chartLapDay.Name = "chartLapDay";
            series10.ChartArea = "main";
            series10.Color = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series10.IsValueShownAsLabel = true;
            series10.LabelForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series10.LabelFormat = "0\'%\'";
            series10.Name = "Lấp đầy";
            this.chartLapDay.Series.Add(series10);
            this.chartLapDay.Size = new System.Drawing.Size(592, 321);
            this.chartLapDay.TabIndex = 1;
            title6.Alignment = System.Drawing.ContentAlignment.TopLeft;
            title6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            title6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            title6.Name = "Title1";
            title6.Text = "Tỷ lệ lấp đầy lớp";
            this.chartLapDay.Titles.Add(title6);
            // 
            // chartKetQua
            // 
            this.chartKetQua.BorderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.chartKetQua.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea7.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            chartArea7.AxisX.MajorGrid.Enabled = false;
            chartArea7.AxisX.MajorTickMark.Enabled = false;
            chartArea7.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
            chartArea7.AxisY.MajorGrid.Enabled = false;
            chartArea7.Name = "main";
            this.chartKetQua.ChartAreas.Add(chartArea7);
            this.chartKetQua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartKetQua.Location = new System.Drawing.Point(8, 345);
            this.chartKetQua.Margin = new System.Windows.Forms.Padding(8);
            this.chartKetQua.Name = "chartKetQua";
            series11.ChartArea = "main";
            series11.Color = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series11.IsValueShownAsLabel = true;
            series11.LabelForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series11.Name = "Số HV";
            this.chartKetQua.Series.Add(series11);
            this.chartKetQua.Size = new System.Drawing.Size(591, 322);
            this.chartKetQua.TabIndex = 2;
            title7.Alignment = System.Drawing.ContentAlignment.TopLeft;
            title7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            title7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            title7.Name = "Title1";
            title7.Text = "Kết quả học tập lớp A1-01 (số HV)";
            this.chartKetQua.Titles.Add(title7);
            // 
            // chartChuyenCan
            // 
            this.chartChuyenCan.BorderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.chartChuyenCan.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea8.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            chartArea8.AxisX.MajorGrid.Enabled = false;
            chartArea8.AxisX.MajorTickMark.Enabled = false;
            chartArea8.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
            chartArea8.AxisY.MajorGrid.Enabled = false;
            chartArea8.AxisY.Maximum = 115D;
            chartArea8.AxisY.Minimum = 0D;
            stripLine2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            stripLine2.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            stripLine2.BorderWidth = 2;
            stripLine2.IntervalOffset = 80D;
            chartArea8.AxisY.StripLines.Add(stripLine2);
            chartArea8.Name = "main";
            this.chartChuyenCan.ChartAreas.Add(chartArea8);
            this.chartChuyenCan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartChuyenCan.Location = new System.Drawing.Point(615, 345);
            this.chartChuyenCan.Margin = new System.Windows.Forms.Padding(8);
            this.chartChuyenCan.Name = "chartChuyenCan";
            series12.ChartArea = "main";
            series12.Color = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series12.IsValueShownAsLabel = true;
            series12.LabelForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            series12.LabelFormat = "0\'%\'";
            series12.Name = "Chuyên cần";
            this.chartChuyenCan.Series.Add(series12);
            this.chartChuyenCan.Size = new System.Drawing.Size(592, 322);
            this.chartChuyenCan.TabIndex = 3;
            title8.Alignment = System.Drawing.ContentAlignment.TopLeft;
            title8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            title8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            title8.Name = "Title1";
            title8.Text = "Chuyên cần lớp A1-01 (ngưỡng 80%)";
            this.chartChuyenCan.Titles.Add(title8);
            // 
            // tlpNut
            // 
            this.tlpNut.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpNut.ColumnCount = 4;
            this.tlpNut.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNut.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNut.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNut.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNut.Controls.Add(this.btnBangHocVien, 0, 0);
            this.tlpNut.Controls.Add(this.btnBangSiSo, 1, 0);
            this.tlpNut.Controls.Add(this.btnBangKetQua, 2, 0);
            this.tlpNut.Controls.Add(this.btnBangChuyenCan, 3, 0);
            this.tlpNut.Location = new System.Drawing.Point(18, 812);
            this.tlpNut.Margin = new System.Windows.Forms.Padding(4);
            this.tlpNut.Name = "tlpNut";
            this.tlpNut.RowCount = 1;
            this.tlpNut.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNut.Size = new System.Drawing.Size(1215, 70);
            this.tlpNut.TabIndex = 11;
            // 
            // btnBangHocVien
            // 
            this.btnBangHocVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnBangHocVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBangHocVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBangHocVien.FlatAppearance.BorderSize = 0;
            this.btnBangHocVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBangHocVien.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBangHocVien.ForeColor = System.Drawing.Color.White;
            this.btnBangHocVien.Location = new System.Drawing.Point(8, 8);
            this.btnBangHocVien.Margin = new System.Windows.Forms.Padding(8);
            this.btnBangHocVien.Name = "btnBangHocVien";
            this.btnBangHocVien.Size = new System.Drawing.Size(287, 54);
            this.btnBangHocVien.TabIndex = 0;
            this.btnBangHocVien.Text = "Bảng học viên  →";
            this.btnBangHocVien.UseVisualStyleBackColor = false;
            this.btnBangHocVien.Click += new System.EventHandler(this.btnBangHocVien_Click);
            // 
            // btnBangSiSo
            // 
            this.btnBangSiSo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnBangSiSo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBangSiSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBangSiSo.FlatAppearance.BorderSize = 0;
            this.btnBangSiSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBangSiSo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBangSiSo.ForeColor = System.Drawing.Color.White;
            this.btnBangSiSo.Location = new System.Drawing.Point(311, 8);
            this.btnBangSiSo.Margin = new System.Windows.Forms.Padding(8);
            this.btnBangSiSo.Name = "btnBangSiSo";
            this.btnBangSiSo.Size = new System.Drawing.Size(287, 54);
            this.btnBangSiSo.TabIndex = 1;
            this.btnBangSiSo.Text = "Bảng sĩ số lớp  →";
            this.btnBangSiSo.UseVisualStyleBackColor = false;
            this.btnBangSiSo.Click += new System.EventHandler(this.btnBangSiSo_Click);
            // 
            // btnBangKetQua
            // 
            this.btnBangKetQua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnBangKetQua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBangKetQua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBangKetQua.FlatAppearance.BorderSize = 0;
            this.btnBangKetQua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBangKetQua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBangKetQua.ForeColor = System.Drawing.Color.White;
            this.btnBangKetQua.Location = new System.Drawing.Point(614, 8);
            this.btnBangKetQua.Margin = new System.Windows.Forms.Padding(8);
            this.btnBangKetQua.Name = "btnBangKetQua";
            this.btnBangKetQua.Size = new System.Drawing.Size(287, 54);
            this.btnBangKetQua.TabIndex = 2;
            this.btnBangKetQua.Text = "Bảng kết quả  →";
            this.btnBangKetQua.UseVisualStyleBackColor = false;
            this.btnBangKetQua.Click += new System.EventHandler(this.btnBangKetQua_Click);
            // 
            // btnBangChuyenCan
            // 
            this.btnBangChuyenCan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(115)))));
            this.btnBangChuyenCan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBangChuyenCan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBangChuyenCan.FlatAppearance.BorderSize = 0;
            this.btnBangChuyenCan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBangChuyenCan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBangChuyenCan.ForeColor = System.Drawing.Color.White;
            this.btnBangChuyenCan.Location = new System.Drawing.Point(917, 8);
            this.btnBangChuyenCan.Margin = new System.Windows.Forms.Padding(8);
            this.btnBangChuyenCan.Name = "btnBangChuyenCan";
            this.btnBangChuyenCan.Size = new System.Drawing.Size(290, 54);
            this.btnBangChuyenCan.TabIndex = 3;
            this.btnBangChuyenCan.Text = "Bảng chuyên cần  →";
            this.btnBangChuyenCan.UseVisualStyleBackColor = false;
            this.btnBangChuyenCan.Click += new System.EventHandler(this.btnBangChuyenCan_Click);
            // 
            // FormReportMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1250, 900);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblTu);
            this.Controls.Add(this.dtpTu);
            this.Controls.Add(this.lblDen);
            this.Controls.Add(this.dtpDen);
            this.Controls.Add(this.lblKhoa);
            this.Controls.Add(this.cboKhoa);
            this.Controls.Add(this.lblLop);
            this.Controls.Add(this.cboLop);
            this.Controls.Add(this.btnLoc);
            this.Controls.Add(this.tlpChart);
            this.Controls.Add(this.tlpNut);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormReportMenu";
            this.tlpChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartHocVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLapDay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKetQua)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartChuyenCan)).EndInit();
            this.tlpNut.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.TableLayoutPanel tlpChart;
        private System.Windows.Forms.TableLayoutPanel tlpNut;
        private System.Windows.Forms.Button btnBangHocVien;
        private System.Windows.Forms.Button btnBangSiSo;
        private System.Windows.Forms.Button btnBangKetQua;
        private System.Windows.Forms.Button btnBangChuyenCan;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHocVien;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLapDay;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKetQua;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartChuyenCan;
    }
}