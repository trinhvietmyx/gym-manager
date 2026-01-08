namespace QLGYM.GUI.Systems_Access
{
    partial class frmDashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardMembers = new System.Windows.Forms.Panel();
            this.lblMembersCount = new System.Windows.Forms.Label();
            this.lblMembersTitle = new System.Windows.Forms.Label();
            this.cardRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueCount = new System.Windows.Forms.Label();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.cardTrainers = new System.Windows.Forms.Panel();
            this.lblTrainersCount = new System.Windows.Forms.Label();
            this.lblTrainersTitle = new System.Windows.Forms.Label();
            this.cardEquipment = new System.Windows.Forms.Panel();
            this.lblEquipmentCount = new System.Windows.Forms.Label();
            this.lblEquipmentTitle = new System.Windows.Forms.Label();
            this.pnlAlertCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardInGym = new System.Windows.Forms.Panel();
            this.lblInGymCount = new System.Windows.Forms.Label();
            this.lblInGymTitle = new System.Windows.Forms.Label();
            this.cardCheckIn = new System.Windows.Forms.Panel();
            this.lblCheckInCount = new System.Windows.Forms.Label();
            this.lblCheckInTitle = new System.Windows.Forms.Label();
            this.cardBirthday = new System.Windows.Forms.Panel();
            this.lblBirthdayCount = new System.Windows.Forms.Label();
            this.lblBirthdayTitle = new System.Windows.Forms.Label();
            this.cardExpiring = new System.Windows.Forms.Panel();
            this.lblExpiringCount = new System.Windows.Forms.Label();
            this.lblExpiringTitle = new System.Windows.Forms.Label();
            this.pnlBot = new System.Windows.Forms.Panel();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.pnlBirthdays = new System.Windows.Forms.Panel();
            this.dgvBirthdays = new System.Windows.Forms.DataGridView();
            this.lblBirthdaysTitle = new System.Windows.Forms.Label();
            this.pnlExpiring = new System.Windows.Forms.Panel();
            this.dgvSapHetHan = new System.Windows.Forms.DataGridView();
            this.lblRecentActivity = new System.Windows.Forms.Label();
            this.pnlCards.SuspendLayout();
            this.cardMembers.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.cardTrainers.SuspendLayout();
            this.cardEquipment.SuspendLayout();
            this.pnlAlertCards.SuspendLayout();
            this.cardInGym.SuspendLayout();
            this.cardCheckIn.SuspendLayout();
            this.cardBirthday.SuspendLayout();
            this.cardExpiring.SuspendLayout();
            this.pnlBot.SuspendLayout();
            this.pnlChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit();
            this.pnlGrid.SuspendLayout();
            this.pnlBirthdays.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBirthdays)).BeginInit();
            this.pnlExpiring.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSapHetHan)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCards
            // 
            this.pnlCards.ColumnCount = 4;
            this.pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlCards.Controls.Add(this.cardMembers, 0, 0);
            this.pnlCards.Controls.Add(this.cardRevenue, 1, 0);
            this.pnlCards.Controls.Add(this.cardTrainers, 2, 0);
            this.pnlCards.Controls.Add(this.cardEquipment, 3, 0);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Location = new System.Drawing.Point(15, 15);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.RowCount = 1;
            this.pnlCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.pnlCards.Size = new System.Drawing.Size(970, 100);
            this.pnlCards.TabIndex = 0;
            // 
            // cardMembers
            // 
            // SYNC: Changed to Electric Blue (#3E7BFA) to match Sidebar Brand
            this.cardMembers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(123)))), ((int)(((byte)(250)))));
            this.cardMembers.Controls.Add(this.lblMembersCount);
            this.cardMembers.Controls.Add(this.lblMembersTitle);
            this.cardMembers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardMembers.Location = new System.Drawing.Point(5, 5);
            this.cardMembers.Margin = new System.Windows.Forms.Padding(5);
            this.cardMembers.Name = "cardMembers";
            this.cardMembers.Size = new System.Drawing.Size(232, 90);
            this.cardMembers.TabIndex = 0;
            // 
            // lblMembersCount
            // 
            this.lblMembersCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblMembersCount.ForeColor = System.Drawing.Color.White;
            this.lblMembersCount.Location = new System.Drawing.Point(15, 30);
            this.lblMembersCount.Name = "lblMembersCount";
            this.lblMembersCount.Size = new System.Drawing.Size(150, 50);
            this.lblMembersCount.TabIndex = 1;
            this.lblMembersCount.Text = "0";
            // 
            // lblMembersTitle
            // 
            this.lblMembersTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMembersTitle.ForeColor = System.Drawing.Color.White;
            this.lblMembersTitle.Location = new System.Drawing.Point(15, 10);
            this.lblMembersTitle.Name = "lblMembersTitle";
            this.lblMembersTitle.Size = new System.Drawing.Size(150, 20);
            this.lblMembersTitle.TabIndex = 0;
            this.lblMembersTitle.Text = "👥 TỔNG HỘI VIÊN";
            // 
            // cardRevenue
            // 
            this.cardRevenue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.cardRevenue.Controls.Add(this.lblRevenueCount);
            this.cardRevenue.Controls.Add(this.lblRevenueTitle);
            this.cardRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRevenue.Location = new System.Drawing.Point(247, 5);
            this.cardRevenue.Margin = new System.Windows.Forms.Padding(5);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Size = new System.Drawing.Size(232, 90);
            this.cardRevenue.TabIndex = 1;
            // 
            // lblRevenueCount
            // 
            this.lblRevenueCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblRevenueCount.ForeColor = System.Drawing.Color.White;
            this.lblRevenueCount.Location = new System.Drawing.Point(15, 35);
            this.lblRevenueCount.Name = "lblRevenueCount";
            this.lblRevenueCount.Size = new System.Drawing.Size(200, 40);
            this.lblRevenueCount.TabIndex = 1;
            this.lblRevenueCount.Text = "0 đ";
            // 
            // lblRevenueTitle
            // 
            this.lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.White;
            this.lblRevenueTitle.Location = new System.Drawing.Point(15, 10);
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.Size = new System.Drawing.Size(180, 20);
            this.lblRevenueTitle.TabIndex = 0;
            this.lblRevenueTitle.Text = "💰 DOANH THU THÁNG";
            // 
            // cardTrainers
            // 
            this.cardTrainers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.cardTrainers.Controls.Add(this.lblTrainersCount);
            this.cardTrainers.Controls.Add(this.lblTrainersTitle);
            this.cardTrainers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTrainers.Location = new System.Drawing.Point(489, 5);
            this.cardTrainers.Margin = new System.Windows.Forms.Padding(5);
            this.cardTrainers.Name = "cardTrainers";
            this.cardTrainers.Size = new System.Drawing.Size(232, 90);
            this.cardTrainers.TabIndex = 2;
            // 
            // lblTrainersCount
            // 
            this.lblTrainersCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTrainersCount.ForeColor = System.Drawing.Color.White;
            this.lblTrainersCount.Location = new System.Drawing.Point(15, 30);
            this.lblTrainersCount.Name = "lblTrainersCount";
            this.lblTrainersCount.Size = new System.Drawing.Size(150, 50);
            this.lblTrainersCount.TabIndex = 1;
            this.lblTrainersCount.Text = "0";
            // 
            // lblTrainersTitle
            // 
            this.lblTrainersTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTrainersTitle.ForeColor = System.Drawing.Color.White;
            this.lblTrainersTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTrainersTitle.Name = "lblTrainersTitle";
            this.lblTrainersTitle.Size = new System.Drawing.Size(150, 20);
            this.lblTrainersTitle.TabIndex = 0;
            this.lblTrainersTitle.Text = "🏋️ HUẤN LUYỆN VIÊN";
            // 
            // cardEquipment
            // 
            this.cardEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.cardEquipment.Controls.Add(this.lblEquipmentCount);
            this.cardEquipment.Controls.Add(this.lblEquipmentTitle);
            this.cardEquipment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardEquipment.Location = new System.Drawing.Point(731, 5);
            this.cardEquipment.Margin = new System.Windows.Forms.Padding(5);
            this.cardEquipment.Name = "cardEquipment";
            this.cardEquipment.Size = new System.Drawing.Size(234, 90);
            this.cardEquipment.TabIndex = 3;
            // 
            // lblEquipmentCount
            // 
            this.lblEquipmentCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblEquipmentCount.ForeColor = System.Drawing.Color.White;
            this.lblEquipmentCount.Location = new System.Drawing.Point(15, 30);
            this.lblEquipmentCount.Name = "lblEquipmentCount";
            this.lblEquipmentCount.Size = new System.Drawing.Size(150, 50);
            this.lblEquipmentCount.TabIndex = 1;
            this.lblEquipmentCount.Text = "0";
            // 
            // lblEquipmentTitle
            // 
            this.lblEquipmentTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEquipmentTitle.ForeColor = System.Drawing.Color.White;
            this.lblEquipmentTitle.Location = new System.Drawing.Point(15, 10);
            this.lblEquipmentTitle.Name = "lblEquipmentTitle";
            this.lblEquipmentTitle.Size = new System.Drawing.Size(150, 20);
            this.lblEquipmentTitle.TabIndex = 0;
            this.lblEquipmentTitle.Text = "🔧 THIẾT BỊ";
            // 
            // pnlAlertCards
            // 
            this.pnlAlertCards.ColumnCount = 4;
            this.pnlAlertCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlAlertCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlAlertCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlAlertCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlAlertCards.Controls.Add(this.cardInGym, 0, 0);
            this.pnlAlertCards.Controls.Add(this.cardCheckIn, 1, 0);
            this.pnlAlertCards.Controls.Add(this.cardBirthday, 2, 0);
            this.pnlAlertCards.Controls.Add(this.cardExpiring, 3, 0);
            this.pnlAlertCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAlertCards.Location = new System.Drawing.Point(15, 115);
            this.pnlAlertCards.Name = "pnlAlertCards";
            this.pnlAlertCards.RowCount = 1;
            this.pnlAlertCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.pnlAlertCards.Size = new System.Drawing.Size(970, 80);
            this.pnlAlertCards.TabIndex = 1;
            // 
            // cardInGym
            // 
            this.cardInGym.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.cardInGym.Controls.Add(this.lblInGymCount);
            this.cardInGym.Controls.Add(this.lblInGymTitle);
            this.cardInGym.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardInGym.Location = new System.Drawing.Point(5, 5);
            this.cardInGym.Margin = new System.Windows.Forms.Padding(5);
            this.cardInGym.Name = "cardInGym";
            this.cardInGym.Size = new System.Drawing.Size(232, 70);
            this.cardInGym.TabIndex = 0;
            // 
            // lblInGymCount
            // 
            this.lblInGymCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblInGymCount.ForeColor = System.Drawing.Color.White;
            this.lblInGymCount.Location = new System.Drawing.Point(15, 25);
            this.lblInGymCount.Name = "lblInGymCount";
            this.lblInGymCount.Size = new System.Drawing.Size(100, 40);
            this.lblInGymCount.TabIndex = 1;
            this.lblInGymCount.Text = "0";
            // 
            // lblInGymTitle
            // 
            this.lblInGymTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInGymTitle.ForeColor = System.Drawing.Color.White;
            this.lblInGymTitle.Location = new System.Drawing.Point(15, 8);
            this.lblInGymTitle.Name = "lblInGymTitle";
            this.lblInGymTitle.Size = new System.Drawing.Size(180, 18);
            this.lblInGymTitle.TabIndex = 0;
            this.lblInGymTitle.Text = "🏃 ĐANG TRONG PHÒNG";
            // 
            // cardCheckIn
            // 
            this.cardCheckIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(58)))), ((int)(((byte)(183)))));
            this.cardCheckIn.Controls.Add(this.lblCheckInCount);
            this.cardCheckIn.Controls.Add(this.lblCheckInTitle);
            this.cardCheckIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCheckIn.Location = new System.Drawing.Point(247, 5);
            this.cardCheckIn.Margin = new System.Windows.Forms.Padding(5);
            this.cardCheckIn.Name = "cardCheckIn";
            this.cardCheckIn.Size = new System.Drawing.Size(232, 70);
            this.cardCheckIn.TabIndex = 1;
            // 
            // lblCheckInCount
            // 
            this.lblCheckInCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCheckInCount.ForeColor = System.Drawing.Color.White;
            this.lblCheckInCount.Location = new System.Drawing.Point(15, 25);
            this.lblCheckInCount.Name = "lblCheckInCount";
            this.lblCheckInCount.Size = new System.Drawing.Size(100, 40);
            this.lblCheckInCount.TabIndex = 1;
            this.lblCheckInCount.Text = "0";
            // 
            // lblCheckInTitle
            // 
            this.lblCheckInTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckInTitle.ForeColor = System.Drawing.Color.White;
            this.lblCheckInTitle.Location = new System.Drawing.Point(15, 8);
            this.lblCheckInTitle.Name = "lblCheckInTitle";
            this.lblCheckInTitle.Size = new System.Drawing.Size(180, 18);
            this.lblCheckInTitle.TabIndex = 0;
            this.lblCheckInTitle.Text = "📋 CHECK-IN HÔM NAY";
            // 
            // cardBirthday
            // 
            this.cardBirthday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.cardBirthday.Controls.Add(this.lblBirthdayCount);
            this.cardBirthday.Controls.Add(this.lblBirthdayTitle);
            this.cardBirthday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardBirthday.Location = new System.Drawing.Point(489, 5);
            this.cardBirthday.Margin = new System.Windows.Forms.Padding(5);
            this.cardBirthday.Name = "cardBirthday";
            this.cardBirthday.Size = new System.Drawing.Size(232, 70);
            this.cardBirthday.TabIndex = 2;
            // 
            // lblBirthdayCount
            // 
            this.lblBirthdayCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBirthdayCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblBirthdayCount.Location = new System.Drawing.Point(15, 25);
            this.lblBirthdayCount.Name = "lblBirthdayCount";
            this.lblBirthdayCount.Size = new System.Drawing.Size(100, 40);
            this.lblBirthdayCount.TabIndex = 1;
            this.lblBirthdayCount.Text = "0";
            // 
            // lblBirthdayTitle
            // 
            this.lblBirthdayTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBirthdayTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblBirthdayTitle.Location = new System.Drawing.Point(15, 8);
            this.lblBirthdayTitle.Name = "lblBirthdayTitle";
            this.lblBirthdayTitle.Size = new System.Drawing.Size(180, 18);
            this.lblBirthdayTitle.TabIndex = 0;
            this.lblBirthdayTitle.Text = "🎂 SINH NHẬT HÔM NAY";
            // 
            // cardExpiring
            // 
            this.cardExpiring.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.cardExpiring.Controls.Add(this.lblExpiringCount);
            this.cardExpiring.Controls.Add(this.lblExpiringTitle);
            this.cardExpiring.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardExpiring.Location = new System.Drawing.Point(731, 5);
            this.cardExpiring.Margin = new System.Windows.Forms.Padding(5);
            this.cardExpiring.Name = "cardExpiring";
            this.cardExpiring.Size = new System.Drawing.Size(234, 70);
            this.cardExpiring.TabIndex = 3;
            // 
            // lblExpiringCount
            // 
            this.lblExpiringCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblExpiringCount.ForeColor = System.Drawing.Color.White;
            this.lblExpiringCount.Location = new System.Drawing.Point(15, 25);
            this.lblExpiringCount.Name = "lblExpiringCount";
            this.lblExpiringCount.Size = new System.Drawing.Size(100, 40);
            this.lblExpiringCount.TabIndex = 1;
            this.lblExpiringCount.Text = "0";
            // 
            // lblExpiringTitle
            // 
            this.lblExpiringTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblExpiringTitle.ForeColor = System.Drawing.Color.White;
            this.lblExpiringTitle.Location = new System.Drawing.Point(15, 8);
            this.lblExpiringTitle.Name = "lblExpiringTitle";
            this.lblExpiringTitle.Size = new System.Drawing.Size(180, 18);
            this.lblExpiringTitle.TabIndex = 0;
            this.lblExpiringTitle.Text = "⚠️ SẮP HẾT HẠN (7 ngày)";
            // 
            // pnlBot
            // 
            this.pnlBot.Controls.Add(this.pnlGrid);
            this.pnlBot.Controls.Add(this.pnlChart);
            this.pnlBot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBot.Location = new System.Drawing.Point(15, 195);
            this.pnlBot.Name = "pnlBot";
            this.pnlBot.Size = new System.Drawing.Size(970, 490);
            this.pnlBot.TabIndex = 2;
            // 
            // pnlChart
            // 
            // SYNC: White background for "Card" effect
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Controls.Add(this.chartDoanhThu);
            this.pnlChart.Controls.Add(this.lblChartTitle);
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlChart.Location = new System.Drawing.Point(0, 0);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Padding = new System.Windows.Forms.Padding(10);
            this.pnlChart.Size = new System.Drawing.Size(400, 490);
            this.pnlChart.TabIndex = 0;
            // 
            // chartDoanhThu
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDoanhThu.ChartAreas.Add(chartArea1);
            this.chartDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartDoanhThu.Legends.Add(legend1);
            this.chartDoanhThu.Location = new System.Drawing.Point(10, 40);
            this.chartDoanhThu.Name = "chartDoanhThu";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.Legend = "Legend1";
            series1.Name = "DoanhThu";
            this.chartDoanhThu.Series.Add(series1);
            this.chartDoanhThu.Size = new System.Drawing.Size(380, 440);
            this.chartDoanhThu.TabIndex = 1;
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblChartTitle.Location = new System.Drawing.Point(10, 10);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(380, 30);
            this.lblChartTitle.TabIndex = 0;
            this.lblChartTitle.Text = "📊 DOANH THU 6 THÁNG GẦN ĐÂY";
            // 
            // pnlGrid
            // 
            this.pnlGrid.Controls.Add(this.pnlExpiring);
            this.pnlGrid.Controls.Add(this.pnlBirthdays);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(400, 0);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Size = new System.Drawing.Size(570, 490);
            this.pnlGrid.TabIndex = 1;
            // 
            // pnlBirthdays
            // 
            // SYNC: White background for "Card" effect
            this.pnlBirthdays.BackColor = System.Drawing.Color.White;
            this.pnlBirthdays.Controls.Add(this.dgvBirthdays);
            this.pnlBirthdays.Controls.Add(this.lblBirthdaysTitle);
            this.pnlBirthdays.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBirthdays.Location = new System.Drawing.Point(0, 0);
            this.pnlBirthdays.Margin = new System.Windows.Forms.Padding(5);
            this.pnlBirthdays.Name = "pnlBirthdays";
            this.pnlBirthdays.Padding = new System.Windows.Forms.Padding(10);
            this.pnlBirthdays.Size = new System.Drawing.Size(570, 150);
            this.pnlBirthdays.TabIndex = 0;
            // 
            // dgvBirthdays
            // 
            this.dgvBirthdays.AllowUserToAddRows = false;
            this.dgvBirthdays.AllowUserToDeleteRows = false;
            this.dgvBirthdays.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBirthdays.BackgroundColor = System.Drawing.Color.White;
            this.dgvBirthdays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBirthdays.EnableHeadersVisualStyles = false;
            this.dgvBirthdays.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.dgvBirthdays.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBirthdays.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvBirthdays.ColumnHeadersHeight = 35;
            this.dgvBirthdays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBirthdays.Location = new System.Drawing.Point(10, 40);
            this.dgvBirthdays.Name = "dgvBirthdays";
            this.dgvBirthdays.ReadOnly = true;
            this.dgvBirthdays.RowHeadersVisible = false;
            this.dgvBirthdays.RowTemplate.Height = 25;
            this.dgvBirthdays.Size = new System.Drawing.Size(550, 100);
            this.dgvBirthdays.TabIndex = 1;
            // 
            // lblBirthdaysTitle
            // 
            this.lblBirthdaysTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBirthdaysTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBirthdaysTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.lblBirthdaysTitle.Location = new System.Drawing.Point(10, 10);
            this.lblBirthdaysTitle.Name = "lblBirthdaysTitle";
            this.lblBirthdaysTitle.Size = new System.Drawing.Size(550, 30);
            this.lblBirthdaysTitle.TabIndex = 0;
            this.lblBirthdaysTitle.Text = "🎂 SINH NHẬT HÔM NAY";
            // 
            // pnlExpiring
            // 
            // SYNC: White background for "Card" effect
            this.pnlExpiring.BackColor = System.Drawing.Color.White;
            this.pnlExpiring.Controls.Add(this.dgvSapHetHan);
            this.pnlExpiring.Controls.Add(this.lblRecentActivity);
            this.pnlExpiring.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlExpiring.Location = new System.Drawing.Point(0, 150);
            this.pnlExpiring.Margin = new System.Windows.Forms.Padding(5);
            this.pnlExpiring.Name = "pnlExpiring";
            this.pnlExpiring.Padding = new System.Windows.Forms.Padding(10);
            this.pnlExpiring.Size = new System.Drawing.Size(570, 340);
            this.pnlExpiring.TabIndex = 1;
            // 
            // dgvSapHetHan
            // 
            this.dgvSapHetHan.AllowUserToAddRows = false;
            this.dgvSapHetHan.AllowUserToDeleteRows = false;
            this.dgvSapHetHan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSapHetHan.BackgroundColor = System.Drawing.Color.White;
            this.dgvSapHetHan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSapHetHan.EnableHeadersVisualStyles = false;
            this.dgvSapHetHan.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.dgvSapHetHan.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSapHetHan.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvSapHetHan.ColumnHeadersHeight = 35;
            this.dgvSapHetHan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSapHetHan.Location = new System.Drawing.Point(10, 40);
            this.dgvSapHetHan.Name = "dgvSapHetHan";
            this.dgvSapHetHan.ReadOnly = true;
            this.dgvSapHetHan.RowHeadersVisible = false;
            this.dgvSapHetHan.RowTemplate.Height = 30;
            this.dgvSapHetHan.Size = new System.Drawing.Size(550, 290);
            this.dgvSapHetHan.TabIndex = 1;
            // 
            // lblRecentActivity
            // 
            this.lblRecentActivity.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentActivity.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRecentActivity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.lblRecentActivity.Location = new System.Drawing.Point(10, 10);
            this.lblRecentActivity.Name = "lblRecentActivity";
            this.lblRecentActivity.Size = new System.Drawing.Size(550, 30);
            this.lblRecentActivity.TabIndex = 0;
            this.lblRecentActivity.Text = "⚠️ GÓI SẮP HẾT HẠN (7 NGÀY)";
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            // SYNC: Matched with frmMain pnlContent (Light Grey #F6F6F6)
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pnlBot);
            this.Controls.Add(this.pnlAlertCards);
            this.Controls.Add(this.pnlCards);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDashboard";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.Text = "Dashboard";
            this.pnlCards.ResumeLayout(false);
            this.cardMembers.ResumeLayout(false);
            this.cardRevenue.ResumeLayout(false);
            this.cardTrainers.ResumeLayout(false);
            this.cardEquipment.ResumeLayout(false);
            this.pnlAlertCards.ResumeLayout(false);
            this.cardInGym.ResumeLayout(false);
            this.cardCheckIn.ResumeLayout(false);
            this.cardBirthday.ResumeLayout(false);
            this.cardExpiring.ResumeLayout(false);
            this.pnlBot.ResumeLayout(false);
            this.pnlChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            this.pnlBirthdays.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBirthdays)).EndInit();
            this.pnlExpiring.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSapHetHan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        // Main Stats Row
        private System.Windows.Forms.TableLayoutPanel pnlCards;
        private System.Windows.Forms.Panel cardMembers;
        private System.Windows.Forms.Label lblMembersCount;
        private System.Windows.Forms.Label lblMembersTitle;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Label lblRevenueCount;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Panel cardTrainers;
        private System.Windows.Forms.Label lblTrainersCount;
        private System.Windows.Forms.Label lblTrainersTitle;
        private System.Windows.Forms.Panel cardEquipment;
        private System.Windows.Forms.Label lblEquipmentCount;
        private System.Windows.Forms.Label lblEquipmentTitle;

        // Alert Stats Row
        private System.Windows.Forms.TableLayoutPanel pnlAlertCards;
        private System.Windows.Forms.Panel cardInGym;
        private System.Windows.Forms.Label lblInGymCount;
        private System.Windows.Forms.Label lblInGymTitle;
        private System.Windows.Forms.Panel cardCheckIn;
        private System.Windows.Forms.Label lblCheckInCount;
        private System.Windows.Forms.Label lblCheckInTitle;
        private System.Windows.Forms.Panel cardBirthday;
        private System.Windows.Forms.Label lblBirthdayCount;
        private System.Windows.Forms.Label lblBirthdayTitle;
        private System.Windows.Forms.Panel cardExpiring;
        private System.Windows.Forms.Label lblExpiringCount;
        private System.Windows.Forms.Label lblExpiringTitle;

        // Bottom Section
        private System.Windows.Forms.Panel pnlBot;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.Panel pnlBirthdays;
        private System.Windows.Forms.DataGridView dgvBirthdays;
        private System.Windows.Forms.Label lblBirthdaysTitle;
        private System.Windows.Forms.Panel pnlExpiring;
        private System.Windows.Forms.DataGridView dgvSapHetHan;
        private System.Windows.Forms.Label lblRecentActivity;
    }
}