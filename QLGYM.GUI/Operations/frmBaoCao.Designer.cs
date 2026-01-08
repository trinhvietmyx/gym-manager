namespace QLGYM.GUI.Operations
{
    partial class frmBaoCao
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

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea10 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea11 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea12 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnExportPdf = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnFilter = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.pnlTotalRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueGrowth = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblTotalRevenueTitle = new System.Windows.Forms.Label();
            this.pnlNewRegs = new System.Windows.Forms.Panel();
            this.lblNewRegistrations = new System.Windows.Forms.Label();
            this.lblNewRegsTitle = new System.Windows.Forms.Label();
            this.pnlRenewals = new System.Windows.Forms.Panel();
            this.lblRenewals = new System.Windows.Forms.Label();
            this.lblRenewalsTitle = new System.Windows.Forms.Label();
            this.pnlRetention = new System.Windows.Forms.Panel();
            this.lblReturningMembers = new System.Windows.Forms.Label();
            this.lblRetentionRate = new System.Windows.Forms.Label();
            this.lblRetentionTitle = new System.Windows.Forms.Label();
            this.pnlTotalRegs = new System.Windows.Forms.Panel();
            this.lblTotalRegistrations = new System.Windows.Forms.Label();
            this.lblTotalRegsTitle = new System.Windows.Forms.Label();
            this.pnlAvgRev = new System.Windows.Forms.Panel();
            this.lblAvgPerReg = new System.Windows.Forms.Label();
            this.lblAvgRevTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.dgvRevenueDetail = new System.Windows.Forms.DataGridView();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.chartRegistrations = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblRegChartTitle = new System.Windows.Forms.Label();
            this.dgvSessionStats = new System.Windows.Forms.DataGridView();
            this.lblSessionTitle = new System.Windows.Forms.Label();
            this.dgvTopPackages = new System.Windows.Forms.DataGridView();
            this.lblTopPackagesTitle = new System.Windows.Forms.Label();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.chartMemberGrowth = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblMemberGrowthTitle = new System.Windows.Forms.Label();
            this.chartRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.pnlTotalRevenue.SuspendLayout();
            this.pnlNewRegs.SuspendLayout();
            this.pnlRenewals.SuspendLayout();
            this.pnlRetention.SuspendLayout();
            this.pnlTotalRegs.SuspendLayout();
            this.pnlAvgRev.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenueDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRegistrations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessionStats)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopPackages)).BeginInit();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartMemberGrowth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.pnlHeader.Controls.Add(this.btnExportPdf);
            this.pnlHeader.Controls.Add(this.btnExportExcel);
            this.pnlHeader.Controls.Add(this.btnFilter);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(27, 12, 27, 12);
            this.pnlHeader.Size = new System.Drawing.Size(1600, 86);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnExportPdf
            // 
            this.btnExportPdf.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportPdf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnExportPdf.FlatAppearance.BorderSize = 0;
            this.btnExportPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportPdf.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportPdf.ForeColor = System.Drawing.Color.White;
            this.btnExportPdf.Location = new System.Drawing.Point(1260, 21);
            this.btnExportPdf.Margin = new System.Windows.Forms.Padding(4);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(147, 44);
            this.btnExportPdf.TabIndex = 9;
            this.btnExportPdf.Text = "Xuất PDF";
            this.btnExportPdf.UseVisualStyleBackColor = false;
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnExportExcel.FlatAppearance.BorderSize = 0;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(1420, 21);
            this.btnExportExcel.Margin = new System.Windows.Forms.Padding(4);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(147, 44);
            this.btnExportExcel.TabIndex = 8;
            this.btnExportExcel.Text = "Xuất CSV";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnFilter
            // 
            this.btnFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(155)))), ((int)(((byte)(155)))));
            this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.Transparent;
            this.btnFilter.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFilter.Location = new System.Drawing.Point(1098, 21);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(4);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(154, 44);
            this.btnFilter.TabIndex = 7;
            this.btnFilter.Text = "Lọc dữ liệu";
            this.btnFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFilter.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(152)))), ((int)(((byte)(217)))));
            this.lblTitle.Location = new System.Drawing.Point(27, 25);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(286, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "BÁO CÁO & THỐNG KÊ";
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.Color.White;
            this.pnlSummary.Controls.Add(this.pnlTotalRevenue);
            this.pnlSummary.Controls.Add(this.pnlNewRegs);
            this.pnlSummary.Controls.Add(this.pnlRenewals);
            this.pnlSummary.Controls.Add(this.pnlRetention);
            this.pnlSummary.Controls.Add(this.pnlTotalRegs);
            this.pnlSummary.Controls.Add(this.pnlAvgRev);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSummary.Location = new System.Drawing.Point(0, 86);
            this.pnlSummary.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Padding = new System.Windows.Forms.Padding(27, 18, 27, 18);
            this.pnlSummary.Size = new System.Drawing.Size(1600, 135);
            this.pnlSummary.TabIndex = 1;
            // 
            // pnlTotalRevenue
            // 
            this.pnlTotalRevenue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.pnlTotalRevenue.Controls.Add(this.lblRevenueGrowth);
            this.pnlTotalRevenue.Controls.Add(this.lblTotalRevenue);
            this.pnlTotalRevenue.Controls.Add(this.lblTotalRevenueTitle);
            this.pnlTotalRevenue.Location = new System.Drawing.Point(31, 22);
            this.pnlTotalRevenue.Margin = new System.Windows.Forms.Padding(4, 4, 16, 4);
            this.pnlTotalRevenue.Name = "pnlTotalRevenue";
            this.pnlTotalRevenue.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlTotalRevenue.Size = new System.Drawing.Size(326, 92);
            this.pnlTotalRevenue.TabIndex = 0;
            // 
            // lblRevenueGrowth
            // 
            this.lblRevenueGrowth.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRevenueGrowth.ForeColor = System.Drawing.Color.White;
            this.lblRevenueGrowth.Location = new System.Drawing.Point(200, 35);
            this.lblRevenueGrowth.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRevenueGrowth.Name = "lblRevenueGrowth";
            this.lblRevenueGrowth.Size = new System.Drawing.Size(67, 31);
            this.lblRevenueGrowth.TabIndex = 2;
            this.lblRevenueGrowth.Text = "+0%";
            this.lblRevenueGrowth.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.White;
            this.lblTotalRevenue.Location = new System.Drawing.Point(11, 31);
            this.lblTotalRevenue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(290, 43);
            this.lblTotalRevenue.TabIndex = 1;
            this.lblTotalRevenue.Text = "0đ";
            // 
            // lblTotalRevenueTitle
            // 
            this.lblTotalRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotalRevenueTitle.ForeColor = System.Drawing.Color.White;
            this.lblTotalRevenueTitle.Location = new System.Drawing.Point(11, 6);
            this.lblTotalRevenueTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalRevenueTitle.Name = "lblTotalRevenueTitle";
            this.lblTotalRevenueTitle.Size = new System.Drawing.Size(227, 22);
            this.lblTotalRevenueTitle.TabIndex = 0;
            this.lblTotalRevenueTitle.Text = "💰 DOANH THU NĂM";
            // 
            // pnlNewRegs
            // 
            this.pnlNewRegs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.pnlNewRegs.Controls.Add(this.lblNewRegistrations);
            this.pnlNewRegs.Controls.Add(this.lblNewRegsTitle);
            this.pnlNewRegs.Location = new System.Drawing.Point(372, 22);
            this.pnlNewRegs.Margin = new System.Windows.Forms.Padding(4, 4, 16, 4);
            this.pnlNewRegs.Name = "pnlNewRegs";
            this.pnlNewRegs.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlNewRegs.Size = new System.Drawing.Size(218, 92);
            this.pnlNewRegs.TabIndex = 1;
            // 
            // lblNewRegistrations
            // 
            this.lblNewRegistrations.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblNewRegistrations.ForeColor = System.Drawing.Color.White;
            this.lblNewRegistrations.Location = new System.Drawing.Point(11, 31);
            this.lblNewRegistrations.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNewRegistrations.Name = "lblNewRegistrations";
            this.lblNewRegistrations.Size = new System.Drawing.Size(133, 43);
            this.lblNewRegistrations.TabIndex = 1;
            this.lblNewRegistrations.Text = "0";
            // 
            // lblNewRegsTitle
            // 
            this.lblNewRegsTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNewRegsTitle.ForeColor = System.Drawing.Color.White;
            this.lblNewRegsTitle.Location = new System.Drawing.Point(11, 6);
            this.lblNewRegsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNewRegsTitle.Name = "lblNewRegsTitle";
            this.lblNewRegsTitle.Size = new System.Drawing.Size(180, 22);
            this.lblNewRegsTitle.TabIndex = 0;
            this.lblNewRegsTitle.Text = "✨ ĐĂNG KÝ MỚI";
            // 
            // pnlRenewals
            // 
            this.pnlRenewals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.pnlRenewals.Controls.Add(this.lblRenewals);
            this.pnlRenewals.Controls.Add(this.lblRenewalsTitle);
            this.pnlRenewals.Location = new System.Drawing.Point(611, 22);
            this.pnlRenewals.Margin = new System.Windows.Forms.Padding(4, 4, 16, 4);
            this.pnlRenewals.Name = "pnlRenewals";
            this.pnlRenewals.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlRenewals.Size = new System.Drawing.Size(213, 92);
            this.pnlRenewals.TabIndex = 2;
            // 
            // lblRenewals
            // 
            this.lblRenewals.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblRenewals.ForeColor = System.Drawing.Color.White;
            this.lblRenewals.Location = new System.Drawing.Point(11, 31);
            this.lblRenewals.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRenewals.Name = "lblRenewals";
            this.lblRenewals.Size = new System.Drawing.Size(133, 43);
            this.lblRenewals.TabIndex = 1;
            this.lblRenewals.Text = "0";
            // 
            // lblRenewalsTitle
            // 
            this.lblRenewalsTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRenewalsTitle.ForeColor = System.Drawing.Color.White;
            this.lblRenewalsTitle.Location = new System.Drawing.Point(11, 6);
            this.lblRenewalsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRenewalsTitle.Name = "lblRenewalsTitle";
            this.lblRenewalsTitle.Size = new System.Drawing.Size(180, 22);
            this.lblRenewalsTitle.TabIndex = 0;
            this.lblRenewalsTitle.Text = "🔄 GIA HẠN";
            // 
            // pnlRetention
            // 
            this.pnlRetention.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.pnlRetention.Controls.Add(this.lblReturningMembers);
            this.pnlRetention.Controls.Add(this.lblRetentionRate);
            this.pnlRetention.Controls.Add(this.lblRetentionTitle);
            this.pnlRetention.Location = new System.Drawing.Point(844, 22);
            this.pnlRetention.Margin = new System.Windows.Forms.Padding(4, 4, 16, 4);
            this.pnlRetention.Name = "pnlRetention";
            this.pnlRetention.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlRetention.Size = new System.Drawing.Size(200, 92);
            this.pnlRetention.TabIndex = 3;
            // 
            // lblReturningMembers
            // 
            this.lblReturningMembers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReturningMembers.ForeColor = System.Drawing.Color.White;
            this.lblReturningMembers.Location = new System.Drawing.Point(82, 39);
            this.lblReturningMembers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReturningMembers.Name = "lblReturningMembers";
            this.lblReturningMembers.Size = new System.Drawing.Size(120, 25);
            this.lblReturningMembers.TabIndex = 2;
            this.lblReturningMembers.Text = "0/0";
            this.lblReturningMembers.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRetentionRate
            // 
            this.lblRetentionRate.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblRetentionRate.ForeColor = System.Drawing.Color.White;
            this.lblRetentionRate.Location = new System.Drawing.Point(11, 31);
            this.lblRetentionRate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRetentionRate.Name = "lblRetentionRate";
            this.lblRetentionRate.Size = new System.Drawing.Size(80, 43);
            this.lblRetentionRate.TabIndex = 1;
            this.lblRetentionRate.Text = "0%";
            // 
            // lblRetentionTitle
            // 
            this.lblRetentionTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRetentionTitle.ForeColor = System.Drawing.Color.White;
            this.lblRetentionTitle.Location = new System.Drawing.Point(11, 6);
            this.lblRetentionTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRetentionTitle.Name = "lblRetentionTitle";
            this.lblRetentionTitle.Size = new System.Drawing.Size(213, 22);
            this.lblRetentionTitle.TabIndex = 0;
            this.lblRetentionTitle.Text = "🔁 TỶ LỆ QUAY LẠI";
            // 
            // pnlTotalRegs
            // 
            this.pnlTotalRegs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(58)))), ((int)(((byte)(183)))));
            this.pnlTotalRegs.Controls.Add(this.lblTotalRegistrations);
            this.pnlTotalRegs.Controls.Add(this.lblTotalRegsTitle);
            this.pnlTotalRegs.Location = new System.Drawing.Point(1053, 22);
            this.pnlTotalRegs.Margin = new System.Windows.Forms.Padding(4, 4, 16, 4);
            this.pnlTotalRegs.Name = "pnlTotalRegs";
            this.pnlTotalRegs.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlTotalRegs.Size = new System.Drawing.Size(247, 92);
            this.pnlTotalRegs.TabIndex = 4;
            // 
            // lblTotalRegistrations
            // 
            this.lblTotalRegistrations.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalRegistrations.ForeColor = System.Drawing.Color.White;
            this.lblTotalRegistrations.Location = new System.Drawing.Point(11, 31);
            this.lblTotalRegistrations.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalRegistrations.Name = "lblTotalRegistrations";
            this.lblTotalRegistrations.Size = new System.Drawing.Size(133, 43);
            this.lblTotalRegistrations.TabIndex = 1;
            this.lblTotalRegistrations.Text = "0";
            // 
            // lblTotalRegsTitle
            // 
            this.lblTotalRegsTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotalRegsTitle.ForeColor = System.Drawing.Color.White;
            this.lblTotalRegsTitle.Location = new System.Drawing.Point(11, 6);
            this.lblTotalRegsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalRegsTitle.Name = "lblTotalRegsTitle";
            this.lblTotalRegsTitle.Size = new System.Drawing.Size(180, 22);
            this.lblTotalRegsTitle.TabIndex = 0;
            this.lblTotalRegsTitle.Text = "📋 TỔNG ĐĂNG KÝ";
            // 
            // pnlAvgRev
            // 
            this.pnlAvgRev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(30)))), ((int)(((byte)(99)))));
            this.pnlAvgRev.Controls.Add(this.lblAvgPerReg);
            this.pnlAvgRev.Controls.Add(this.lblAvgRevTitle);
            this.pnlAvgRev.Location = new System.Drawing.Point(1320, 22);
            this.pnlAvgRev.Margin = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.pnlAvgRev.Name = "pnlAvgRev";
            this.pnlAvgRev.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlAvgRev.Size = new System.Drawing.Size(247, 92);
            this.pnlAvgRev.TabIndex = 5;
            // 
            // lblAvgPerReg
            // 
            this.lblAvgPerReg.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAvgPerReg.ForeColor = System.Drawing.Color.White;
            this.lblAvgPerReg.Location = new System.Drawing.Point(11, 31);
            this.lblAvgPerReg.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAvgPerReg.Name = "lblAvgPerReg";
            this.lblAvgPerReg.Size = new System.Drawing.Size(220, 43);
            this.lblAvgPerReg.TabIndex = 1;
            this.lblAvgPerReg.Text = "0đ";
            // 
            // lblAvgRevTitle
            // 
            this.lblAvgRevTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAvgRevTitle.ForeColor = System.Drawing.Color.White;
            this.lblAvgRevTitle.Location = new System.Drawing.Point(11, 6);
            this.lblAvgRevTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAvgRevTitle.Name = "lblAvgRevTitle";
            this.lblAvgRevTitle.Size = new System.Drawing.Size(213, 22);
            this.lblAvgRevTitle.TabIndex = 0;
            this.lblAvgRevTitle.Text = "💵 TB/ĐĂNG KÝ";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.pnlContent.Controls.Add(this.pnlRight);
            this.pnlContent.Controls.Add(this.pnlLeft);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 221);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(27, 18, 27, 25);
            this.pnlContent.Size = new System.Drawing.Size(1600, 641);
            this.pnlContent.TabIndex = 2;
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.dgvRevenueDetail);
            this.pnlRight.Controls.Add(this.lblDetailTitle);
            this.pnlRight.Controls.Add(this.chartRegistrations);
            this.pnlRight.Controls.Add(this.lblRegChartTitle);
            this.pnlRight.Controls.Add(this.dgvSessionStats);
            this.pnlRight.Controls.Add(this.lblSessionTitle);
            this.pnlRight.Controls.Add(this.dgvTopPackages);
            this.pnlRight.Controls.Add(this.lblTopPackagesTitle);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(934, 18);
            this.pnlRight.Margin = new System.Windows.Forms.Padding(4);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(639, 598);
            this.pnlRight.TabIndex = 1;
            // 
            // dgvRevenueDetail
            // 
            this.dgvRevenueDetail.AllowUserToAddRows = false;
            this.dgvRevenueDetail.AllowUserToDeleteRows = false;
            this.dgvRevenueDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRevenueDetail.BackgroundColor = System.Drawing.Color.White;
            this.dgvRevenueDetail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRevenueDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRevenueDetail.Location = new System.Drawing.Point(0, 443);
            this.dgvRevenueDetail.Margin = new System.Windows.Forms.Padding(4);
            this.dgvRevenueDetail.Name = "dgvRevenueDetail";
            this.dgvRevenueDetail.ReadOnly = true;
            this.dgvRevenueDetail.RowHeadersVisible = false;
            this.dgvRevenueDetail.RowHeadersWidth = 51;
            this.dgvRevenueDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRevenueDetail.Size = new System.Drawing.Size(640, 142);
            this.dgvRevenueDetail.TabIndex = 7;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.AutoSize = true;
            this.lblDetailTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDetailTitle.Location = new System.Drawing.Point(0, 400);
            this.lblDetailTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(192, 23);
            this.lblDetailTitle.TabIndex = 6;
            this.lblDetailTitle.Text = "📋 CHI TIẾT THEO GÓI";
            // 
            // chartRegistrations
            // 
            chartArea10.Name = "ChartArea1";
            this.chartRegistrations.ChartAreas.Add(chartArea10);
            this.chartRegistrations.Location = new System.Drawing.Point(333, 43);
            this.chartRegistrations.Margin = new System.Windows.Forms.Padding(4);
            this.chartRegistrations.Name = "chartRegistrations";
            this.chartRegistrations.Size = new System.Drawing.Size(307, 148);
            this.chartRegistrations.TabIndex = 3;
            // 
            // lblRegChartTitle
            // 
            this.lblRegChartTitle.AutoSize = true;
            this.lblRegChartTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRegChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblRegChartTitle.Location = new System.Drawing.Point(333, 6);
            this.lblRegChartTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegChartTitle.Name = "lblRegChartTitle";
            this.lblRegChartTitle.Size = new System.Drawing.Size(171, 23);
            this.lblRegChartTitle.TabIndex = 2;
            this.lblRegChartTitle.Text = "📈 MỚI vs GIA HẠN";
            // 
            // dgvSessionStats
            // 
            this.dgvSessionStats.AllowUserToAddRows = false;
            this.dgvSessionStats.AllowUserToDeleteRows = false;
            this.dgvSessionStats.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSessionStats.BackgroundColor = System.Drawing.Color.White;
            this.dgvSessionStats.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSessionStats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSessionStats.Location = new System.Drawing.Point(0, 246);
            this.dgvSessionStats.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSessionStats.Name = "dgvSessionStats";
            this.dgvSessionStats.ReadOnly = true;
            this.dgvSessionStats.RowHeadersVisible = false;
            this.dgvSessionStats.RowHeadersWidth = 51;
            this.dgvSessionStats.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSessionStats.Size = new System.Drawing.Size(640, 142);
            this.dgvSessionStats.TabIndex = 5;
            // 
            // lblSessionTitle
            // 
            this.lblSessionTitle.AutoSize = true;
            this.lblSessionTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSessionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSessionTitle.Location = new System.Drawing.Point(0, 203);
            this.lblSessionTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSessionTitle.Name = "lblSessionTitle";
            this.lblSessionTitle.Size = new System.Drawing.Size(208, 23);
            this.lblSessionTitle.TabIndex = 4;
            this.lblSessionTitle.Text = "🏋️ THỐNG KÊ BUỔI TẬP";
            // 
            // dgvTopPackages
            // 
            this.dgvTopPackages.AllowUserToAddRows = false;
            this.dgvTopPackages.AllowUserToDeleteRows = false;
            this.dgvTopPackages.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopPackages.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopPackages.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTopPackages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopPackages.Location = new System.Drawing.Point(0, 43);
            this.dgvTopPackages.Margin = new System.Windows.Forms.Padding(4);
            this.dgvTopPackages.Name = "dgvTopPackages";
            this.dgvTopPackages.ReadOnly = true;
            this.dgvTopPackages.RowHeadersVisible = false;
            this.dgvTopPackages.RowHeadersWidth = 51;
            this.dgvTopPackages.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopPackages.Size = new System.Drawing.Size(640, 148);
            this.dgvTopPackages.TabIndex = 1;
            // 
            // lblTopPackagesTitle
            // 
            this.lblTopPackagesTitle.AutoSize = true;
            this.lblTopPackagesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTopPackagesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTopPackagesTitle.Location = new System.Drawing.Point(0, 6);
            this.lblTopPackagesTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTopPackagesTitle.Name = "lblTopPackagesTitle";
            this.lblTopPackagesTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblTopPackagesTitle.Size = new System.Drawing.Size(143, 33);
            this.lblTopPackagesTitle.TabIndex = 0;
            this.lblTopPackagesTitle.Text = "🏆 TOP GÓI TẬP";
            // 
            // pnlLeft
            // 
            this.pnlLeft.Controls.Add(this.chartMemberGrowth);
            this.pnlLeft.Controls.Add(this.lblMemberGrowthTitle);
            this.pnlLeft.Controls.Add(this.chartRevenue);
            this.pnlLeft.Controls.Add(this.lblChartTitle);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(27, 18);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(907, 598);
            this.pnlLeft.TabIndex = 0;
            // 
            // chartMemberGrowth
            // 
            chartArea11.Name = "ChartArea1";
            this.chartMemberGrowth.ChartAreas.Add(chartArea11);
            this.chartMemberGrowth.Location = new System.Drawing.Point(0, 369);
            this.chartMemberGrowth.Margin = new System.Windows.Forms.Padding(4);
            this.chartMemberGrowth.Name = "chartMemberGrowth";
            this.chartMemberGrowth.Size = new System.Drawing.Size(887, 246);
            this.chartMemberGrowth.TabIndex = 3;
            // 
            // lblMemberGrowthTitle
            // 
            this.lblMemberGrowthTitle.AutoSize = true;
            this.lblMemberGrowthTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMemberGrowthTitle.Location = new System.Drawing.Point(0, 332);
            this.lblMemberGrowthTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMemberGrowthTitle.Name = "lblMemberGrowthTitle";
            this.lblMemberGrowthTitle.Size = new System.Drawing.Size(230, 23);
            this.lblMemberGrowthTitle.TabIndex = 2;
            this.lblMemberGrowthTitle.Text = "👥 ĐĂNG KÝ THEO THÁNG";
            // 
            // chartRevenue
            // 
            chartArea12.Name = "ChartArea1";
            this.chartRevenue.ChartAreas.Add(chartArea12);
            this.chartRevenue.Location = new System.Drawing.Point(0, 43);
            this.chartRevenue.Margin = new System.Windows.Forms.Padding(4);
            this.chartRevenue.Name = "chartRevenue";
            this.chartRevenue.Size = new System.Drawing.Size(887, 271);
            this.chartRevenue.TabIndex = 1;
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblChartTitle.Location = new System.Drawing.Point(0, 6);
            this.lblChartTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblChartTitle.Size = new System.Drawing.Size(269, 33);
            this.lblChartTitle.TabIndex = 0;
            this.lblChartTitle.Text = "📊 SO SÁNH DOANH THU (YoY)";
            // 
            // frmBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1600, 862);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmBaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo Cáo & Thống Kê";
            this.Load += new System.EventHandler(this.frmBaoCao_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSummary.ResumeLayout(false);
            this.pnlTotalRevenue.ResumeLayout(false);
            this.pnlNewRegs.ResumeLayout(false);
            this.pnlRenewals.ResumeLayout(false);
            this.pnlRetention.ResumeLayout(false);
            this.pnlTotalRegs.ResumeLayout(false);
            this.pnlAvgRev.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenueDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRegistrations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessionStats)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopPackages)).EndInit();
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartMemberGrowth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnExportPdf;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnFilter;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Panel pnlTotalRevenue;
        private System.Windows.Forms.Label lblRevenueGrowth;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblTotalRevenueTitle;
        private System.Windows.Forms.Panel pnlTotalRegs;
        private System.Windows.Forms.Label lblTotalRegistrations;
        private System.Windows.Forms.Label lblTotalRegsTitle;
        private System.Windows.Forms.Panel pnlNewRegs;
        private System.Windows.Forms.Label lblNewRegistrations;
        private System.Windows.Forms.Label lblNewRegsTitle;
        private System.Windows.Forms.Panel pnlRenewals;
        private System.Windows.Forms.Label lblRenewals;
        private System.Windows.Forms.Label lblRenewalsTitle;
        private System.Windows.Forms.Panel pnlRetention;
        private System.Windows.Forms.Label lblReturningMembers;
        private System.Windows.Forms.Label lblRetentionRate;
        private System.Windows.Forms.Label lblRetentionTitle;
        private System.Windows.Forms.Panel pnlAvgRev;
        private System.Windows.Forms.Label lblAvgPerReg;
        private System.Windows.Forms.Label lblAvgRevTitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMemberGrowth;
        private System.Windows.Forms.Label lblMemberGrowthTitle;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.DataGridView dgvTopPackages;
        private System.Windows.Forms.Label lblTopPackagesTitle;
        private System.Windows.Forms.DataGridView dgvSessionStats;
        private System.Windows.Forms.Label lblSessionTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRegistrations;
        private System.Windows.Forms.Label lblRegChartTitle;
        private System.Windows.Forms.DataGridView dgvRevenueDetail;
        private System.Windows.Forms.Label lblDetailTitle;
    }
}