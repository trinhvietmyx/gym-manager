using QLGYM.BUS;
using QLGYM.DAL;
using QLGYM.GUI.Helpers;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QLGYM.GUI.Operations
{
    public partial class frmBaoCao : Form
    {
        private ReportService _reportService;
        private int _selectedYear;
        private DateTime _selectedFrom;
        private DateTime _selectedTo;

        // Define a consistent color palette
        private readonly Color _primaryColor = Color.FromArgb(52, 152, 219); // Blue
        private readonly Color _secondaryColor = Color.FromArgb(44, 62, 80); // Dark Blue/Grey
        private readonly Color _backgroundColor = Color.FromArgb(236, 240, 241); // Light Grey
        private readonly Color _cardBackgroundColor = Color.White;
        private readonly Color _textColor = Color.FromArgb(44, 62, 80);
        private readonly Color _accentColor = Color.FromArgb(231, 76, 60); // Red

        public frmBaoCao()
        {
            InitializeComponent();
            _reportService = new ReportService();
            // ApplyModernLayout(); // Disabled to use Designer layout
            ConfigButtonIcons();
        }

        private void ApplyModernLayout()
        {
            // Form & Background
            this.BackColor = _backgroundColor;
            this.Padding = new Padding(10); // Add padding to the form

            if (pnlContent != null) pnlContent.BackColor = Color.Transparent;
            if (pnlLeft != null) pnlLeft.BackColor = Color.Transparent;
            if (pnlRight != null) pnlRight.BackColor = Color.Transparent;
            if (pnlSummary != null) pnlSummary.BackColor = Color.Transparent;

            // Header Styling
            if (pnlHeader != null)
            {
                pnlHeader.BackColor = _cardBackgroundColor;
                pnlHeader.Padding = new Padding(10);

                // Add a subtle bottom border effect if possible, or just keep flat
                // (WinForms panels don't support borders easily without custom paint)

                if (lblTitle != null)
                {
                    lblTitle.ForeColor = _primaryColor;
                    lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold); // Larger title
                    lblTitle.Text = "Báo Cáo & Thống Kê"; // Removed emoji for cleaner look
                }

                // Filter controls styling
                // StyleLabel(lblYear);
                // StyleLabel(lblFrom);
                // StyleLabel(lblTo);

                // Button Styling
                StyleButton(btnFilter, _primaryColor, Color.White);
                StyleButton(btnExportExcel, Color.FromArgb(39, 174, 96), Color.White); // Green for Excel
                StyleButton(btnExportPdf, Color.FromArgb(231, 76, 60), Color.White);   // Red for PDF
            }

            // Stat Cards - using specific colors for better visualization
            StyleStatPanel(pnlTotalRevenue, lblTotalRevenueTitle, lblTotalRevenue, Color.FromArgb(46, 204, 113)); // Green
            StyleStatPanel(pnlTotalRegs, lblTotalRegsTitle, lblTotalRegistrations, Color.FromArgb(52, 152, 219)); // Blue
            StyleStatPanel(pnlNewRegs, lblNewRegsTitle, lblNewRegistrations, Color.FromArgb(155, 89, 182)); // Purple
            StyleStatPanel(pnlRenewals, lblRenewalsTitle, lblRenewals, Color.FromArgb(241, 196, 15)); // Yellow
            StyleStatPanel(pnlRetention, lblRetentionTitle, lblRetentionRate, Color.FromArgb(230, 126, 34)); // Orange
            StyleStatPanel(pnlAvgRev, lblAvgRevTitle, lblAvgPerReg, Color.FromArgb(52, 73, 94)); // Dark Blue

            // Charts
            StyleChart(chartRevenue, lblChartTitle);
            StyleChart(chartMemberGrowth, lblMemberGrowthTitle);
            StyleChart(chartRegistrations, lblRegChartTitle);

            // Grids
            StyleDataGridView(dgvTopPackages);
            StyleDataGridView(dgvSessionStats);
            StyleDataGridView(dgvRevenueDetail);

            // Grid Labels
            StyleSectionHeader(lblTopPackagesTitle);
            StyleSectionHeader(lblSessionTitle);
            StyleSectionHeader(lblDetailTitle);
        }
        // --- HÀM CẤU HÌNH GIAO DIỆN NÚT BẤM ---
        private void ConfigButtonIcons()
        {
            // Load ảnh trực tiếp từ folder Resources (không dùng Properties.Resources)
            string resourcePath = Path.Combine(Application.StartupPath, @"..\..\Resources");
            
            // 1. Cấu hình nút LỌC (Màu Teal)
            SetButtonIcon(btnFilter, "Lọc dữ liệu", LoadIcon(resourcePath, "E257_color.png"), Color.FromArgb(155, 155, 155));

            // 2. Cấu hình nút EXCEL (Màu Xanh lá)
            SetButtonIcon(btnExportExcel, "Xuất CSV", LoadIcon(resourcePath, "icon_excel.png"), Color.FromArgb(76, 175, 80));

            // 3. Cấu hình nút PDF (Màu Teal)
            SetButtonIcon(btnExportPdf, "Xuất PDF", LoadIcon(resourcePath, "icon_pdf.png"), Color.FromArgb(231, 76, 60));
        }

        // Hàm load icon từ file và resize, trả về null nếu không tìm thấy
        private Image LoadIcon(string folder, string fileName)
        {
            try
            {
                string path = Path.Combine(folder, fileName);
                if (File.Exists(path))
                {
                    Image original = Image.FromFile(path);
                    // Resize về 20x20 pixel
                    Bitmap resized = new Bitmap(20, 20);
                    using (Graphics g = Graphics.FromImage(resized))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.DrawImage(original, 0, 0, 20, 20);
                    }
                    return resized;
                }
            }
            catch { }
            return null;
        }

        // Hàm hỗ trợ giúp code gọn gàng hơn
        private void SetButtonIcon(Button btn, string text, Image img, Color bgColor)
        {
            if (btn == null) return;

            // Màu sắc & Font
            btn.BackColor = bgColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Style
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            // Nếu có ảnh
            if (img != null)
            {
                btn.Image = img;
                btn.Text = " " + text;
                btn.TextImageRelation = TextImageRelation.ImageBeforeText;
                btn.TextAlign = ContentAlignment.MiddleCenter;
                btn.ImageAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(8, 0, 8, 0);
            }
            else
            {
                // Không có ảnh thì chỉ dùng text
                btn.Text = text;
                btn.TextAlign = ContentAlignment.MiddleCenter;
            }
        }
        private void StyleLabel(Label lbl)
        {
            if (lbl != null)
            {
                lbl.ForeColor = _textColor;
                lbl.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }
        }

        private void StyleButton(Button btn, Color backColor, Color foreColor)
        {
            if (btn != null)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = backColor;
                btn.ForeColor = foreColor;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
            }
        }

        private void StyleStatPanel(Panel pnl, Label lblTitle, Label lblValue, Color accent)
        {
            if (pnl != null)
            {
                pnl.BackColor = _cardBackgroundColor;
                // You might need a custom panel to draw a colored border or accent line
                // For standard panel, we can simulate an accent by setting the top padding or using a child panel.
                // Assuming standard panel for now.
            }
            if (lblTitle != null)
            {
                lblTitle.ForeColor = Color.Gray;
                lblTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            }
            if (lblValue != null)
            {
                lblValue.ForeColor = accent; // Use the accent color for the value
                lblValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            }
        }

        private void StyleChart(Chart chart, Label lblTitle)
        {
            if (chart != null)
            {
                chart.BackColor = _cardBackgroundColor;
                // Add a border or padding to separate charts

                if (chart.ChartAreas.Count > 0)
                {
                    var ca = chart.ChartAreas[0];
                    ca.BackColor = Color.White;

                    // Grid lines styling
                    ca.AxisX.MajorGrid.LineColor = Color.LightGray;
                    ca.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
                    ca.AxisY.MajorGrid.LineColor = Color.LightGray;
                    ca.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;

                    // Axis labels
                    ca.AxisX.LabelStyle.ForeColor = _textColor;
                    ca.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
                    ca.AxisY.LabelStyle.ForeColor = _textColor;
                    ca.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F);

                    ca.AxisX.LineColor = Color.Gray;
                    ca.AxisY.LineColor = Color.Gray;
                }

                // Legend styling
                if (chart.Legends.Count > 0)
                {
                    var lg = chart.Legends[0];
                    lg.BackColor = Color.Transparent;
                    lg.ForeColor = _textColor;
                    lg.Font = new Font("Segoe UI", 9F);
                    lg.Docking = Docking.Top;
                    lg.Alignment = StringAlignment.Center;
                }
            }
            StyleSectionHeader(lblTitle);
        }

        private void StyleSectionHeader(Label lbl)
        {
            if (lbl != null)
            {
                lbl.ForeColor = _secondaryColor;
                lbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                lbl.Padding = new Padding(0, 10, 0, 5); // Add spacing
            }
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            if (dgv == null) return;

            dgv.BackgroundColor = _cardBackgroundColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Header style
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _secondaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;

            // Row style
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = _textColor;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 240, 241); // Light grey selection
            dgv.DefaultCellStyle.SelectionForeColor = _textColor;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 35;

            // Alternating rows
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
        }

        private async void frmBaoCao_Load(object sender, EventArgs e)
        {
            // Initial defaults
            _selectedYear = DateTime.Now.Year;
            _selectedFrom = new DateTime(DateTime.Now.Year, 1, 1);
            _selectedTo = DateTime.Now;

            // Style DataGridViews với header màu đen
            StyleDataGridView(dgvTopPackages);
            StyleDataGridView(dgvSessionStats);
            StyleDataGridView(dgvRevenueDetail);

            // Show loading cursor
            this.Cursor = Cursors.WaitCursor;
            
            try
            {
                // Load data asynchronously to prevent UI freeze
                await System.Threading.Tasks.Task.Run(() => LoadAllData());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu báo cáo.\n\nLỗi: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void LoadAllData()
        {
            LoadSummaryStats();
            LoadRevenueChart();
            LoadTopPackages();
            LoadMemberGrowthChart();
            LoadRevenueByPackageType();
            LoadRegistrationStats();
            LoadSessionStats();
            LoadRetentionStats();
        }

        private void cboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Deprecated event
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            using (var frm = new frmBaoCao_Filter(_selectedYear, _selectedFrom, _selectedTo))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _selectedYear = frm.SelectedYear;
                    _selectedFrom = frm.SelectedFrom;
                    _selectedTo = frm.SelectedTo;
                    
                    // Show loading for filter refresh
                    this.Cursor = Cursors.WaitCursor;
                    try
                    {
                        LoadAllData();
                    }
                    finally
                    {
                        this.Cursor = Cursors.Default;
                    }
                }
            }
        }

        #region Summary Statistics

        private void LoadSummaryStats()
        {
            int year = _selectedYear;

            // Get YoY comparison
            var yoyComparison = _reportService.GetYearOverYearComparison(year);
            UpdateLabel(lblTotalRevenue, yoyComparison.CurrentPeriod.ToString("N0") + "đ");
            UpdateLabel(lblRevenueGrowth, (yoyComparison.IsGrowth ? "+" : "") + yoyComparison.GrowthPercent.ToString("N1") + "%");

            // Color logic based on growth
            SetLabelColor(lblRevenueGrowth, yoyComparison.IsGrowth ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60));

            // Get MoM comparison
            var momComparison = _reportService.GetMonthOverMonthComparison(DateTime.Now.Month, DateTime.Now.Year);

            using (var db = new GymContext())
            {
                // OPTIMIZATION: Set high timeout + AsNoTracking
                db.Database.CommandTimeout = 60;
                
                // Total Registrations in date range
                int totalRegs = db.DangKies.AsNoTracking()
                    .Count(d => d.NgayBatDau >= _selectedFrom && d.NgayBatDau <= _selectedTo);
                UpdateLabel(lblTotalRegistrations, totalRegs.ToString("N0"));

                // Average Revenue per Registration
                if (totalRegs > 0)
                {
                    decimal avgRevenue = db.ThanhToans.AsNoTracking()
                        .Where(t => t.NgayThanhToan >= _selectedFrom && t.NgayThanhToan <= _selectedTo)
                        .Sum(t => (decimal?)t.SoTien) ?? 0;
                    UpdateLabel(lblAvgPerReg, (avgRevenue / totalRegs).ToString("N0") + "đ");
                }
                else
                {
                    UpdateLabel(lblAvgPerReg, "0đ");
                }
            }
        }

        // Thread-safe UI update helpers
        private void UpdateLabel(Label label, string text)
        {
            if (label == null || label.IsDisposed) return;
            try
            {
                if (label.InvokeRequired)
                    label.Invoke(new Action(() => { if (!label.IsDisposed) label.Text = text; }));
                else
                    label.Text = text;
            }
            catch (Exception) { }
        }

        private void SetLabelColor(Label label, Color color)
        {
            if (label == null || label.IsDisposed) return;
            try
            {
                if (label.InvokeRequired)
                    label.Invoke(new Action(() => { if (!label.IsDisposed) label.ForeColor = color; }));
                else
                    label.ForeColor = color;
            }
            catch (Exception) { }
        }

        #endregion

        #region Revenue Charts

        private void LoadRevenueChart()
        {
            // Thread-safe chart access - Robust Fix
            if (this.IsDisposed || !this.IsHandleCreated) return;
            if (chartRevenue == null || chartRevenue.IsDisposed) return;
            
            if (chartRevenue.InvokeRequired)
            {
                try
                {
                    chartRevenue.Invoke(new Action(() => LoadRevenueChart()));
                }
                catch (ObjectDisposedException) { } // Ignore if form closes during invoke
                return;
            }
            
            // Double check after Invoke (or on main thread)
            if (chartRevenue.IsDisposed || chartRevenue.Series == null) return;
            
            try
            {
                int year = _selectedYear;

                chartRevenue.Series.Clear();

                // Current Year Series
                var seriesCurrent = new Series("Năm " + year);
                seriesCurrent.ChartType = SeriesChartType.Column;
                seriesCurrent.Color = _primaryColor;

                // Last Year Series (for comparison)
                var seriesLast = new Series("Năm " + (year - 1));
                seriesLast.ChartType = SeriesChartType.Column;
                seriesLast.Color = Color.LightGray; // Make comparison less prominent

                // Get data
                var currentYearData = _reportService.GetMonthlyRevenue(year);
                var lastYearData = _reportService.GetMonthlyRevenue(year - 1);
                string[] months = { "T1", "T2", "T3", "T4", "T5", "T6", "T7", "T8", "T9", "T10", "T11", "T12" };

                for (int i = 1; i <= 12; i++)
                {
                    var pointCurrent = seriesCurrent.Points.Add((double)currentYearData[i]);
                    pointCurrent.AxisLabel = months[i - 1];

                    var pointLast = seriesLast.Points.Add((double)lastYearData[i]);
                }

                chartRevenue.Series.Add(seriesLast);
                chartRevenue.Series.Add(seriesCurrent);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading chart: {ex.Message}");
            }
        }

        private void LoadMemberGrowthChart()
        {
            // Thread-safe chart access
            if (chartMemberGrowth == null || chartMemberGrowth.IsDisposed) return;
            
            if (chartMemberGrowth.InvokeRequired)
            {
                try
                {
                    chartMemberGrowth.Invoke(new Action(() => LoadMemberGrowthChart()));
                }
                catch (Exception) { } // Prevent crash on form close
                return;
            }
            
            if (chartMemberGrowth?.Series == null) return;
            
            chartMemberGrowth?.Series?.Clear();

            var series = new Series("Đăng ký mới");
            series.ChartType = SeriesChartType.Line; // Or Spline for smoother lines
            series.Color = _accentColor;
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;
            series.MarkerColor = Color.White;
            series.MarkerBorderColor = _accentColor;

            int year = _selectedYear;
            var registrations = _reportService.GetMonthlyRegistrations(year);
            string[] months = { "T1", "T2", "T3", "T4", "T5", "T6", "T7", "T8", "T9", "T10", "T11", "T12" };

            foreach (var reg in registrations)
            {
                var point = series.Points.Add(reg.Count);
                point.AxisLabel = months[reg.Month - 1];
                point.Label = reg.Count > 0 ? reg.Count.ToString() : "";
            }

            chartMemberGrowth.Series.Add(series);
        }

        #endregion

        #region Registration Statistics (New vs Renewal)

        private void LoadRegistrationStats()
        {
            int year = _selectedYear;
            var stats = _reportService.GetRegistrationStats(year: year);

            // Update labels if they exist
            if (lblNewRegistrations != null)
                UpdateLabel(lblNewRegistrations, stats.NewRegistrations.ToString("N0"));
            if (lblRenewals != null)
                UpdateLabel(lblRenewals, stats.Renewals.ToString("N0"));

            // Create pie chart for registrations if chart exists
            if (chartRegistrations != null)
            {
                UpdateRegistrationChart(stats);
            }
        }

        private void UpdateRegistrationChart(dynamic stats)
        {
            if (chartRegistrations == null || chartRegistrations.IsDisposed) return;

            if (chartRegistrations.InvokeRequired)
            {
                try { chartRegistrations.Invoke(new Action(() => UpdateRegistrationChart(stats))); } catch { }
                return;
            }
            
            chartRegistrations.Series?.Clear();

            var series = new Series("Registrations");
            series.ChartType = SeriesChartType.Doughnut; // Modern look

            var pointNew = series.Points.Add(stats.NewRegistrations);
            pointNew.Label = $"Đăng ký mới\n{stats.NewRegistrations}";
            pointNew.Color = _primaryColor;

            var pointRenew = series.Points.Add(stats.Renewals);
            pointRenew.Label = $"Gia hạn\n{stats.Renewals}";
            pointRenew.Color = _accentColor;

            chartRegistrations.Series?.Add(series);
        }

        #endregion

        #region Session Statistics

        private void LoadSessionStats()
        {
            var sessionStats = _reportService.GetMemberSessionStats(10);

            if (dgvSessionStats != null && !dgvSessionStats.IsDisposed && dgvSessionStats.IsHandleCreated)
            {
                UpdateDataGrid(dgvSessionStats, sessionStats);
                
                // Format on UI thread
                if (dgvSessionStats.InvokeRequired)
                {
                    try
                    {
                        dgvSessionStats.Invoke(new Action(() => { if (!dgvSessionStats.IsDisposed) FormatSessionStatsGrid(); }));
                    }
                    catch (ObjectDisposedException) { }
                }
                else
                {
                    FormatSessionStatsGrid();
                }
            }
        }

        private void FormatSessionStatsGrid()
        {
            if (dgvSessionStats == null || dgvSessionStats.IsDisposed || dgvSessionStats.Columns.Count == 0) return;

            if (dgvSessionStats.Columns["HoiVienId"] != null) 
                dgvSessionStats.Columns["HoiVienId"].Visible = false;
            if (dgvSessionStats.Columns["HoTen"] != null) 
                dgvSessionStats.Columns["HoTen"].HeaderText = "Họ Tên";
            if (dgvSessionStats.Columns["SoDienThoai"] != null) 
                dgvSessionStats.Columns["SoDienThoai"].HeaderText = "SĐT";
            if (dgvSessionStats.Columns["TongBuoiDaTap"] != null) 
                dgvSessionStats.Columns["TongBuoiDaTap"].HeaderText = "Tổng Buổi";
            if (dgvSessionStats.Columns["SoBuoiDaDung"] != null) 
                dgvSessionStats.Columns["SoBuoiDaDung"].HeaderText = "Đã Dùng";
            if (dgvSessionStats.Columns["SoBuoiConLai"] != null) 
                dgvSessionStats.Columns["SoBuoiConLai"].HeaderText = "Còn Lại";
            if (dgvSessionStats.Columns["SoLanGiaHan"] != null) 
                dgvSessionStats.Columns["SoLanGiaHan"].HeaderText = "Gia Hạn";
        }

        #endregion

        #region Retention Statistics

        private void LoadRetentionStats()
        {
            var retention = _reportService.GetRetentionStats();

            // Thread-safe UI updates using helpers
            if (lblRetentionRate != null)
            {
                UpdateLabel(lblRetentionRate, retention.RetentionRate.ToString("N1") + "%");
                SetLabelColor(lblRetentionRate, retention.RetentionRate >= 50 ? Color.FromArgb(46, 204, 113) : Color.FromArgb(243, 156, 18));
            }

            if (lblReturningMembers != null)
                UpdateLabel(lblReturningMembers, $"{retention.ReturningMembers}/{retention.TotalMembers}");
        }

        #endregion

        #region Package & Revenue Details

        private void LoadRevenueByPackageType()
        {
            using (var db = new GymContext())
            {
                db.Database.CommandTimeout = 60;
                
                var data = db.GoiTaps
                    .AsNoTracking()
                    .Select(g => new
                    {
                        TenGoi = g.TenGoi,
                        LoaiGoi = g.LoaiGoi ?? "Thường",
                        SoDangKy = g.DangKies.Count(d => d.NgayBatDau >= _selectedFrom && d.NgayBatDau <= _selectedTo),
                        DoanhThu = g.DangKies
                            .Where(d => d.NgayBatDau >= _selectedFrom && d.NgayBatDau <= _selectedTo)
                            .SelectMany(d => d.ThanhToans)
                            .Sum(t => (decimal?)t.SoTien) ?? 0
                    })
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();

                UpdateDataGrid(dgvRevenueDetail, data);
                
                // Format grid
                UpdateGridColumns();
            }
        }

        private void UpdateDataGrid(DataGridView dgv, object dataSource)
        {
            if (dgv == null || dgv.IsDisposed || this.IsDisposed || !this.IsHandleCreated) return;
            
            if (dgv.InvokeRequired)
            {
                // Must restart check inside Invoke to be safe, but outer check catches most cases
                try
                {
                    dgv.Invoke(new Action(() => 
                    {
                        if (!dgv.IsDisposed && !this.IsDisposed)
                            dgv.DataSource = dataSource;
                    }));
                }
                catch (ObjectDisposedException) { /* Ignore if disposed during invoke */ }
            }
            else
            {
                dgv.DataSource = dataSource;
            }
        }

        private void UpdateGridColumns()
        {
            if (dgvRevenueDetail == null || dgvRevenueDetail.IsDisposed || !dgvRevenueDetail.IsHandleCreated) return;

            if (dgvRevenueDetail.InvokeRequired)
            {
                try
                {
                    dgvRevenueDetail.Invoke(new Action(() => { if (!dgvRevenueDetail.IsDisposed) FormatRevenueDetailGrid(); }));
                }
                catch (ObjectDisposedException) { }
            }
            else
            {
                FormatRevenueDetailGrid();
            }
        }

        private void FormatRevenueDetailGrid()
        {
            if (dgvRevenueDetail == null || dgvRevenueDetail.IsDisposed || dgvRevenueDetail.Columns.Count == 0) return;

            if (dgvRevenueDetail.Columns["TenGoi"] != null) 
                dgvRevenueDetail.Columns["TenGoi"].HeaderText = "Tên Gói";
            if (dgvRevenueDetail.Columns["LoaiGoi"] != null) 
                dgvRevenueDetail.Columns["LoaiGoi"].HeaderText = "Loại";
            if (dgvRevenueDetail.Columns["SoDangKy"] != null) 
                dgvRevenueDetail.Columns["SoDangKy"].HeaderText = "Số ĐK";
            if (dgvRevenueDetail.Columns["DoanhThu"] != null)
            {
                dgvRevenueDetail.Columns["DoanhThu"].HeaderText = "Doanh Thu";
                dgvRevenueDetail.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
            }
        }

        private void LoadTopPackages()
        {
            var topPackages = _reportService.GetTopPackages(5);
            
            if (dgvTopPackages != null && !dgvTopPackages.IsDisposed && dgvTopPackages.IsHandleCreated)
            {
                UpdateDataGrid(dgvTopPackages, topPackages);
                
                // Format grid on UI thread
                if (dgvTopPackages.InvokeRequired)
                {
                    try
                    {
                        dgvTopPackages.Invoke(new Action(() => { if (!dgvTopPackages.IsDisposed) FormatTopPackagesGrid(); }));
                    }
                    catch (ObjectDisposedException) { }
                }
                else
                {
                    FormatTopPackagesGrid();
                }
            }
        }

        private void FormatTopPackagesGrid()
        {
            if (dgvTopPackages == null || dgvTopPackages.IsDisposed || dgvTopPackages.Columns.Count == 0) return;

            if (dgvTopPackages.Columns["TenGoi"] != null) 
                dgvTopPackages.Columns["TenGoi"].HeaderText = "Tên Gói";
            if (dgvTopPackages.Columns["SoLuongDangKy"] != null) 
                dgvTopPackages.Columns["SoLuongDangKy"].HeaderText = "Số ĐK";
            if (dgvTopPackages.Columns["DoanhThu"] != null)
            {
                dgvTopPackages.Columns["DoanhThu"].HeaderText = "Doanh Thu";
                dgvTopPackages.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
            }
        }

        #endregion

        #region Export

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files|*.csv";
                sfd.FileName = "BaoCaoDoanhThu_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    int year = _selectedYear;
                    var regStats = _reportService.GetRegistrationStats(year: year);
                    var retention = _reportService.GetRetentionStats();

                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        // Header
                        sw.WriteLine("BÁO CÁO DOANH THU PHÒNG GYM");
                        sw.WriteLine($"Từ ngày: {_selectedFrom:dd/MM/yyyy} - Đến ngày: {_selectedTo:dd/MM/yyyy}");
                        sw.WriteLine();

                        // Summary
                        sw.WriteLine("=== TỔNG KẾT ===");
                        sw.WriteLine($"Tổng doanh thu năm,{lblTotalRevenue.Text}");
                        sw.WriteLine($"Tăng trưởng YoY,{lblRevenueGrowth.Text}");
                        sw.WriteLine($"Tổng đăng ký,{lblTotalRegistrations.Text}");
                        sw.WriteLine($"Doanh thu TB/ĐK,{lblAvgPerReg.Text}");
                        sw.WriteLine();

                        // Registration Stats
                        sw.WriteLine("=== THỐNG KÊ ĐĂNG KÝ ===");
                        sw.WriteLine($"Đăng ký mới,{regStats.NewRegistrations}");
                        sw.WriteLine($"Gia hạn,{regStats.Renewals}");
                        sw.WriteLine();

                        // Retention Stats
                        sw.WriteLine("=== TỶ LỆ QUAY LẠI ===");
                        sw.WriteLine($"Tổng hội viên,{retention.TotalMembers}");
                        sw.WriteLine($"Khách quay lại,{retention.ReturningMembers}");
                        sw.WriteLine($"Tỷ lệ retention,{retention.RetentionRate:N1}%");
                        sw.WriteLine();

                        // Detail table
                        sw.WriteLine("=== CHI TIẾT THEO GÓI TẬP ===");
                        sw.WriteLine("Tên Gói,Loại,Số ĐK,Doanh Thu");
                        foreach (DataGridViewRow row in dgvRevenueDetail.Rows)
                        {
                            sw.WriteLine($"{row.Cells[0].Value},{row.Cells[1].Value},{row.Cells[2].Value},{row.Cells[3].Value}");
                        }
                    }

                    MessageBox.Show("Xuất CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "HTML Files|*.html";
                sfd.FileName = "BaoCaoDoanhThu_" + DateTime.Now.ToString("yyyyMMdd") + ".html";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    int year = _selectedYear;
                    var regStats = _reportService.GetRegistrationStats(year: year);
                    var retention = _reportService.GetRetentionStats();

                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        sw.WriteLine("<!DOCTYPE html>");
                        sw.WriteLine("<html><head><meta charset='utf-8'>");
                        sw.WriteLine("<title>Báo Cáo Doanh Thu</title>");
                        sw.WriteLine("<style>");
                        sw.WriteLine("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 40px; color: #333; }");
                        sw.WriteLine("h1 { color: #2c3e50; text-align: center; }");
                        sw.WriteLine("h2 { color: #34495e; border-bottom: 2px solid #3498db; padding-bottom: 10px; margin-top: 30px;}");
                        sw.WriteLine(".summary-box { background: #f9f9f9; padding: 20px; border-radius: 8px; margin: 20px 0; border: 1px solid #ddd; }");
                        sw.WriteLine(".stat { display: inline-block; width: 22%; text-align: center; margin: 10px; }");
                        sw.WriteLine(".stat-value { font-size: 24px; font-weight: bold; color: #2980b9; }");
                        sw.WriteLine(".stat-label { color: #7f8c8d; font-size: 14px; }");
                        sw.WriteLine("table { width: 100%; border-collapse: collapse; margin-top: 15px; }");
                        sw.WriteLine("th { background: #34495e; color: white; padding: 12px; text-align: left; }");
                        sw.WriteLine("td { padding: 10px; border-bottom: 1px solid #ddd; }");
                        sw.WriteLine("tr:nth-child(even) { background: #f2f2f2; }");
                        sw.WriteLine(".footer { margin-top: 50px; text-align: center; color: #95a5a6; font-size: 12px; border-top: 1px solid #eee; padding-top: 20px;}");
                        sw.WriteLine("</style></head><body>");

                        // Header
                        sw.WriteLine("<h1>📊 BÁO CÁO DOANH THU PHÒNG GYM</h1>");
                        sw.WriteLine($"<p style='text-align:center; color:#666;'>Từ ngày: {_selectedFrom:dd/MM/yyyy} - Đến ngày: {_selectedTo:dd/MM/yyyy} | Năm: {year}</p>");

                        // Summary Box
                        sw.WriteLine("<div class='summary-box'>");
                        sw.WriteLine("<div class='stat'><div class='stat-value'>" + lblTotalRevenue.Text + "</div><div class='stat-label'>Tổng Doanh Thu</div></div>");
                        sw.WriteLine("<div class='stat'><div class='stat-value'>" + lblRevenueGrowth.Text + "</div><div class='stat-label'>Tăng Trưởng YoY</div></div>");
                        sw.WriteLine("<div class='stat'><div class='stat-value'>" + lblTotalRegistrations.Text + "</div><div class='stat-label'>Tổng Đăng Ký</div></div>");
                        sw.WriteLine("<div class='stat'><div class='stat-value'>" + lblAvgPerReg.Text + "</div><div class='stat-label'>TB/Đăng Ký</div></div>");
                        sw.WriteLine("</div>");

                        // Registration Stats
                        sw.WriteLine("<h2>📋 Thống Kê Đăng Ký</h2>");
                        sw.WriteLine("<table><tr><th>Loại</th><th>Số lượng</th></tr>");
                        sw.WriteLine($"<tr><td>Đăng ký mới</td><td>{regStats.NewRegistrations}</td></tr>");
                        sw.WriteLine($"<tr><td>Gia hạn</td><td>{regStats.Renewals}</td></tr>");
                        sw.WriteLine("</table>");

                        // Retention Stats
                        sw.WriteLine("<h2>🔄 Tỷ Lệ Quay Lại</h2>");
                        sw.WriteLine("<table><tr><th>Chỉ số</th><th>Giá trị</th></tr>");
                        sw.WriteLine($"<tr><td>Tổng hội viên</td><td>{retention.TotalMembers}</td></tr>");
                        sw.WriteLine($"<tr><td>Khách quay lại</td><td>{retention.ReturningMembers}</td></tr>");
                        sw.WriteLine($"<tr><td>Tỷ lệ retention</td><td>{retention.RetentionRate:N1}%</td></tr>");
                        sw.WriteLine("</table>");

                        // Detail table
                        sw.WriteLine("<h2>💰 Chi Tiết Theo Gói Tập</h2>");
                        sw.WriteLine("<table><tr><th>Tên Gói</th><th>Loại</th><th>Số ĐK</th><th>Doanh Thu</th></tr>");
                        foreach (DataGridViewRow row in dgvRevenueDetail.Rows)
                        {
                            sw.WriteLine($"<tr><td>{row.Cells[0].Value}</td><td>{row.Cells[1].Value}</td><td>{row.Cells[2].Value}</td><td>{row.Cells[3].Value:N0}</td></tr>");
                        }
                        sw.WriteLine("</table>");

                        // Footer
                        sw.WriteLine($"<div class='footer'>Xuất ngày: {DateTime.Now:dd/MM/yyyy HH:mm} | Phòng Gym Management System</div>");
                        sw.WriteLine("</body></html>");
                    }

                    MessageBox.Show("Xuất HTML thành công!\n\nMở file HTML trong trình duyệt và chọn Print > Save as PDF để tạo file PDF.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Open the HTML file
                    System.Diagnostics.Process.Start(sfd.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}