using QLGYM.BUS;
using QLGYM.DAL;
using QLGYM.GUI.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Data.Entity;

namespace QLGYM.GUI.Systems_Access
{
    public partial class frmDashboard : Form
    {
        private MemberService _memberService;
        private PackageService _packageService;
        private ReportService _reportService;
        private bool _isLoading = false;

        public frmDashboard()
        {
            InitializeComponent();
            _memberService = new MemberService();
            _packageService = new PackageService();
            _reportService = new ReportService();

            this.Load += FrmDashboard_Load;
        }

        private async void FrmDashboard_Load(object sender, EventArgs e)
        {
            // Apply styles first
            // Apply styles first
            // ApplyModernDashboard(); // Reverted to default theme as requested
            
            // Show loading message
            ShowLoading(true);
            
            try
            {
                // Load data asynchronously
                await Task.Run(() => LoadData());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu Dashboard.\n\n" +
                    "Vui lòng thử lại hoặc liên hệ quản trị viên.\n\n" +
                    "Lỗi: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                ShowLoading(false);
            }
        }

        private void ShowLoading(bool show)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;

            if (this.InvokeRequired)
            {
                try
                {
                    this.Invoke(new Action(() => ShowLoading(show)));
                }
                catch (ObjectDisposedException) { }
                return;
            }
            
            _isLoading = show;
            this.Cursor = show ? Cursors.WaitCursor : Cursors.Default;
            
            // You can add a loading panel/label here if needed
        }

        private void ApplyModernDashboard()
        {
            // Background - Light theme
            this.BackColor = Color.FromArgb(245, 247, 250); // Light gray background
            
            if (pnlCards != null) pnlCards.BackColor = Color.FromArgb(245, 247, 250);
            if (pnlAlertCards != null) pnlAlertCards.BackColor = Color.FromArgb(245, 247, 250);
            if (pnlBot != null) pnlBot.BackColor = Color.FromArgb(245, 247, 250);

            // Style Stat Cards (with null checks)
            if (cardMembers != null && lblMembersCount != null && lblMembersTitle != null)
                StyleStatCard(cardMembers, lblMembersCount, lblMembersTitle, UIStyles.Primary);
            
            if (cardRevenue != null && lblRevenueCount != null && lblRevenueTitle != null)
                StyleStatCard(cardRevenue, lblRevenueCount, lblRevenueTitle, UIStyles.Success);
            
            if (cardTrainers != null && lblTrainersCount != null && lblTrainersTitle != null)
                StyleStatCard(cardTrainers, lblTrainersCount, lblTrainersTitle, UIStyles.Info);
            
            if (cardEquipment != null && lblEquipmentCount != null && lblEquipmentTitle != null)
                StyleStatCard(cardEquipment, lblEquipmentCount, lblEquipmentTitle, UIStyles.Warning);

            // Style Alert Cards
            if (cardInGym != null && lblInGymCount != null && lblInGymTitle != null)
                StyleStatCard(cardInGym, lblInGymCount, lblInGymTitle, UIStyles.Primary);
            
            if (cardCheckIn != null && lblCheckInCount != null && lblCheckInTitle != null)
                StyleStatCard(cardCheckIn, lblCheckInCount, lblCheckInTitle, UIStyles.Info);
            
            if (cardBirthday != null && lblBirthdayCount != null && lblBirthdayTitle != null)
                StyleStatCard(cardBirthday, lblBirthdayCount, lblBirthdayTitle, UIStyles.Warning);
            
            if (cardExpiring != null && lblExpiringCount != null && lblExpiringTitle != null)
                StyleStatCard(cardExpiring, lblExpiringCount, lblExpiringTitle, UIStyles.Danger);

            // Style Grids - Light background
            if (dgvBirthdays != null)
            {
                UIStyles.StyleDataGridView(dgvBirthdays);
                dgvBirthdays.BackgroundColor = Color.White;
                dgvBirthdays.DefaultCellStyle.BackColor = Color.White;
            }
            
            if (dgvSapHetHan != null)
            {
                UIStyles.StyleDataGridView(dgvSapHetHan);
                dgvSapHetHan.BackgroundColor = Color.White;
                dgvSapHetHan.DefaultCellStyle.BackColor = Color.White;
            }

            // Style Chart Container
            if (pnlChart != null) 
            {
                UIStyles.StyleCard(pnlChart);
                pnlChart.BackColor = Color.White; // White background for chart
            }
            
            if (lblChartTitle != null)
            {
                lblChartTitle.Font = UIStyles.SubtitleFont;
                lblChartTitle.ForeColor = UIStyles.Primary;
            }

            // Chart Styling
            if (chartDoanhThu != null)
            {
                chartDoanhThu.BackColor = Color.White;
                chartDoanhThu.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
                chartDoanhThu.PaletteCustomColors = new Color[] { 
                    UIStyles.Primary, UIStyles.Success, UIStyles.Info, UIStyles.Warning, UIStyles.Danger 
                };
                
                if (chartDoanhThu.ChartAreas.Count > 0)
                {
                    chartDoanhThu.ChartAreas[0].BackColor = Color.White;
                    chartDoanhThu.ChartAreas[0].BorderColor = Color.Transparent;
                }
                
                if (chartDoanhThu.Legends.Count > 0)
                {
                    chartDoanhThu.Legends[0].BackColor = Color.White;
                    chartDoanhThu.Legends[0].Font = UIStyles.BodyFont;
                    chartDoanhThu.Legends[0].ForeColor = UIStyles.TextSecondary;
                }
            }
            
            // Grid Headers
            if (lblBirthdaysTitle != null)
            {
                lblBirthdaysTitle.Font = UIStyles.SubtitleFont;
                lblBirthdaysTitle.ForeColor = UIStyles.TextPrimary;
            }
            
            if (lblRecentActivity != null)
            {
                lblRecentActivity.Font = UIStyles.SubtitleFont;
                lblRecentActivity.ForeColor = UIStyles.TextPrimary;
            }
            
            // Grid Panels - White background
            if (pnlBirthdays != null) 
            {
                UIStyles.StyleCard(pnlBirthdays);
                pnlBirthdays.BackColor = Color.White;
            }
            if (pnlExpiring != null) 
            {
                UIStyles.StyleCard(pnlExpiring);
                pnlExpiring.BackColor = Color.White;
            }
        }

        private void StyleStatCard(Panel panel, Label lblCount, Label lblTitle, Color accent)
        {
            UIStyles.StyleCard(panel);
            
            lblCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblCount.ForeColor = accent;
            
            lblTitle.Font = UIStyles.BodyFont;
            lblTitle.ForeColor = UIStyles.TextSecondary;
        }

        private void StyleDarkHeader(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
        }

        private void LoadData()
        {
            try
            {
                // Smart timeout - start low, increase if needed
                int timeout = GetOptimalTimeout();
                
                LoadMainCards(timeout);
                LoadAlertCards(timeout);
                LoadExpiringList();
                LoadRevenueChart(timeout);
                LoadBirthdaysList();
            }
            catch (System.Data.SqlClient.SqlException sqlEx)
            {
                throw new Exception("Lỗi kết nối database: " + sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi tải dữ liệu: " + ex.Message, ex);
            }
        }

        private int GetOptimalTimeout()
        {
            // Check if database is already populated
            try
            {
                using (var db = new GymContext())
                {
                    db.Database.CommandTimeout = 5; // Quick check - 5 seconds only
                    int memberCount = db.HoiViens.AsNoTracking().Take(1).Count();
                    
                    // Database has data → use normal timeout
                    return 60; // 1 minute - fast enough
                }
            }
            catch
            {
                // First run or seeding → use higher timeout
                return 180; // 3 minutes for first run
            }
        }

        private void LoadMainCards(int timeout)
        {
            using (var db = new GymContext())
            {
                db.Database.CommandTimeout = timeout;
                
                // Parallel execution for speed
                int totalMembers = 0, totalTrainers = 0, totalEquipment = 0;
                decimal totalRevenue = 0;
                
                // Use AsNoTracking for all read-only queries
                totalMembers = db.HoiViens.AsNoTracking()
                    .Count(h => h.TrangThai != "DaXoa");
                
                // Revenue (This Month) - optimized query
                var now = DateTime.Now;
                var monthStart = new DateTime(now.Year, now.Month, 1);
                var monthEnd = monthStart.AddMonths(1);
                
                totalRevenue = db.ThanhToans.AsNoTracking()
                    .Where(t => t.NgayThanhToan >= monthStart && t.NgayThanhToan < monthEnd)
                    .Sum(t => (decimal?)t.SoTien) ?? 0;

                totalTrainers = db.HuanLuyenViens.AsNoTracking().Count();
                totalEquipment = db.ChiTietThietBis.AsNoTracking().Count();
                
                // Update UI
                UpdateLabel(lblMembersCount, totalMembers.ToString());
                UpdateLabel(lblRevenueCount, totalRevenue.ToString("N0") + " đ");
                UpdateLabel(lblTrainersCount, totalTrainers.ToString());
                UpdateLabel(lblEquipmentCount, totalEquipment.ToString());
            }
        }

        private void LoadAlertCards(int timeout)
        {
            try
            {
                var alerts = _packageService.GetDashboardAlerts();
                var memberStats = _memberService.GetMemberStats();

                // Currently in Gym
                UpdateLabel(lblInGymCount, alerts.CurrentlyInGym.ToString());

                // Today Check-ins - optimized
                using (var db = new GymContext())
                {
                    db.Database.CommandTimeout = timeout;
                    var today = DateTime.Today;
                    var tomorrow = today.AddDays(1);
                    
                    int checkIns = db.CheckIns.AsNoTracking()
                        .Count(c => c.ThoiGianVao >= today && c.ThoiGianVao < tomorrow);
                    UpdateLabel(lblCheckInCount, checkIns.ToString());
                }

                // Birthdays Today
                UpdateLabel(lblBirthdayCount, memberStats.BirthdaysToday.ToString());
                
                // Expiring Soon
                UpdateLabel(lblExpiringCount, alerts.ExpiringIn7Days.ToString());
            }
            catch
            {
                // Silent fail for alert cards - not critical
                UpdateLabel(lblInGymCount, "0");
                UpdateLabel(lblCheckInCount, "0");
                UpdateLabel(lblBirthdayCount, "0");
                UpdateLabel(lblExpiringCount, "0");
            }
        }

        private void LoadExpiringList()
        {
            try
            {
                var expiringPackages = _packageService.GetExpiringPackages(7);

                var combined = expiringPackages.Select(e => new
                {
                    HoiVien = e.HoTen,
                    GoiTap = e.TenGoi,
                    CanhBao = string.Format("Hết hạn {0} ngày", e.SoNgayConLai),
                    NgayHetHan = e.NgayHetHan
                }).ToList();

                UpdateDataGrid(dgvSapHetHan, combined);
                
                // Format Grid (invoke required)
                // Format Grid (invoke required)
                if (dgvSapHetHan.InvokeRequired)
                {
                    try
                    {
                        dgvSapHetHan.Invoke(new Action(() => {
                             if (!dgvSapHetHan.IsDisposed) FormatExpiringGrid();
                        }));
                    }
                    catch (ObjectDisposedException) { }
                }
                else
                {
                    FormatExpiringGrid();
                }
            }
            catch
            {
                // Silent fail
            }
        }

        private void FormatExpiringGrid()
        {
            if (dgvSapHetHan.Columns["HoiVien"] != null) 
                dgvSapHetHan.Columns["HoiVien"].HeaderText = "Hội Viên";
            
            if (dgvSapHetHan.Columns["GoiTap"] != null) 
                dgvSapHetHan.Columns["GoiTap"].HeaderText = "Gói Tập";
            
            if (dgvSapHetHan.Columns["CanhBao"] != null)
            {
                dgvSapHetHan.Columns["CanhBao"].HeaderText = "Cảnh Báo";
                dgvSapHetHan.Columns["CanhBao"].DefaultCellStyle.ForeColor = Color.OrangeRed;
            }
            
            if (dgvSapHetHan.Columns["NgayHetHan"] != null)
            {
                dgvSapHetHan.Columns["NgayHetHan"].HeaderText = "Hết Hạn";
                dgvSapHetHan.Columns["NgayHetHan"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void LoadRevenueChart(int timeout)
        {
            try
            {
                // Fix: Check for null/disposed and handle cross-thread access safely
                if (chartDoanhThu == null || chartDoanhThu.IsDisposed) return;
                
                bool shouldProceed = false;

                // Wrapper actions for UI thread
                Action prepareChart = () => 
                {
                    var series = chartDoanhThu.Series.FindByName("DoanhThu");
                    if (series == null)
                    {
                        series = chartDoanhThu.Series.Add("DoanhThu");
                        series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
                    }
                    else
                    {
                        series.Points.Clear();
                    }
                    shouldProceed = true;
                };

                if (chartDoanhThu.InvokeRequired)
                    chartDoanhThu.Invoke(prepareChart);
                else
                    prepareChart();
                
                if (!shouldProceed) return;
                
                var now = DateTime.Now;

                using (var db = new GymContext())
                {
                    db.Database.CommandTimeout = timeout;
                    
                    for (int i = 5; i >= 0; i--)
                    {
                        var month = now.AddMonths(-i);
                        var monthStart = new DateTime(month.Year, month.Month, 1);
                        var monthEnd = monthStart.AddMonths(1);
                        
                        // Optimized date range query
                        var rev = db.ThanhToans.AsNoTracking()
                            .Where(t => t.NgayThanhToan >= monthStart && t.NgayThanhToan < monthEnd)
                            .Sum(t => (decimal?)t.SoTien) ?? 0;

                        string label = "T" + month.Month;
                        
                        Action addPoint = () => {
                             if (!chartDoanhThu.IsDisposed) {
                                 var s = chartDoanhThu.Series.FindByName("DoanhThu"); // Get fresh ref safely
                                 s?.Points.AddXY(label, rev);
                             }
                        };

                        if (chartDoanhThu.InvokeRequired)
                            chartDoanhThu.Invoke(addPoint);
                        else
                            addPoint();
                    }
                }

                // Style chart
                if (chartDoanhThu.InvokeRequired)
                {
                    try
                    {
                        chartDoanhThu.Invoke(new Action(() => {
                            if (!chartDoanhThu.IsDisposed) StyleChart();
                        }));
                    }
                    catch (ObjectDisposedException) { }
                }
                else
                {
                    if (!chartDoanhThu.IsDisposed) StyleChart();
                }
            }
            catch (Exception ex)
            {
                // Silent fail or log if needed
                Console.WriteLine(ex.Message);
            }
        }


        private void StyleChart()
        {
            if (chartDoanhThu.Series.Count > 0)
            {
                chartDoanhThu.Series["DoanhThu"].Color = Color.FromArgb(0, 150, 136);
                chartDoanhThu.Series["DoanhThu"].BorderWidth = 3;
            }
        }

        private void LoadBirthdaysList()
        {
            try
            {
                var birthdays = _memberService.GetBirthdayMembersToday();
                
                if (birthdays.Count > 0 && dgvBirthdays != null)
                {
                    var data = birthdays.Select(b => new
                    {
                        HoTen = b.HoTen,
                        SoDienThoai = b.SoDienThoai,
                        Tuoi = b.Age,
                        Loai = b.LoaiThanhVien ?? "Standard"
                    }).ToList();
                    
                    UpdateDataGrid(dgvBirthdays, data);
                    
                    // Format
                    if (dgvBirthdays.InvokeRequired)
                    {
                        try
                        {
                            dgvBirthdays.Invoke(new Action(() => {
                                if (!dgvBirthdays.IsDisposed) FormatBirthdayGrid();
                            }));
                        }
                        catch (ObjectDisposedException) { }
                    }
                    else
                    {
                        FormatBirthdayGrid();
                    }
                }
            }
            catch
            {
                // Silent fail
            }
        }

        private void FormatBirthdayGrid()
        {
            if (dgvBirthdays.Columns["HoTen"] != null) 
                dgvBirthdays.Columns["HoTen"].HeaderText = "Họ Tên";
            
            if (dgvBirthdays.Columns["SoDienThoai"] != null) 
                dgvBirthdays.Columns["SoDienThoai"].HeaderText = "SĐT";
            
            if (dgvBirthdays.Columns["Tuoi"] != null) 
                dgvBirthdays.Columns["Tuoi"].HeaderText = "Tuổi";
            
            if (dgvBirthdays.Columns["Loai"] != null) 
                dgvBirthdays.Columns["Loai"].HeaderText = "Loại TV";
        }

        // Helper methods for thread-safe UI updates
        private void UpdateLabel(Label label, string text)
        {
            if (label == null || label.IsDisposed || this.IsDisposed || !this.IsHandleCreated) return;
            
            if (label.InvokeRequired)
            {
                try
                {
                    label.Invoke(new Action(() => {
                        if (!label.IsDisposed && !this.IsDisposed) label.Text = text;
                    }));
                }
                catch (ObjectDisposedException) { }
            }
            else
            {
                label.Text = text;
            }
        }

        private void UpdateDataGrid(DataGridView dgv, object dataSource)
        {
            if (dgv == null || dgv.IsDisposed || this.IsDisposed || !this.IsHandleCreated) return;
            
            if (dgv.InvokeRequired)
            {
                try
                {
                    dgv.Invoke(new Action(() => {
                        if (!dgv.IsDisposed && !this.IsDisposed) dgv.DataSource = dataSource;
                    }));
                }
                catch (ObjectDisposedException) { }
            }
            else
            {
                dgv.DataSource = dataSource;
            }
        }
    }
}
