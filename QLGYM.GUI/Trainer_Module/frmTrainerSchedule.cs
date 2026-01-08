using QLGYM.BUS;
using QLGYM.GUI.Helpers;
using QLGYM.GUI.Systems_Access;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;

namespace QLGYM.GUI.Trainer_Module
{
    public partial class frmTrainerSchedule : Form
    {
        private readonly int? _hlvId;
        private DateTime _currentWeekStart;
        private TableLayoutPanel _gridTable;
        
        // Constants
        private const int TIME_SLOTS = 13;  // 6AM-7PM (13 hours)
        private const int START_HOUR = 6;
        private const int CELL_HEIGHT = 60;
        private const int CELL_WIDTH = 150;
        private const int TIME_COL_WIDTH = 80;
        private const int HEADER_HEIGHT = 35;

        public frmTrainerSchedule()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            
            // Get current Monday
            _currentWeekStart = GetMondayOfWeek(DateTime.Today);
            
            if (Session.CurrentUser != null)
            {
                var trainerService = new TrainerService();
                _hlvId = trainerService.GetTrainerIdByUserId(Session.CurrentUser.NguoiDungId);
            }
        }

        private void frmTrainerSchedule_Load(object sender, EventArgs e)
        {
            if (_hlvId == null)
            {
                MessageBox.Show("Tài khoản này chưa được liên kết với hồ sơ Huấn Luyện Viên!", 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            InitializeUI();
            LoadWeekData();
        }

        private void InitializeUI()
        {
            // Form
            this.BackColor = Color.FromArgb(245, 247, 250);
            
            // Header panel
            pnlHeader.BackColor = Color.White;
            pnlHeader.Height = 60;
            
            // Header Layout - Left Aligned
            int startX = 20;
            int topY = 20; // Vertically centered in 60-80px panel
            
            // 1. Button "Tuần Hiện Tại" (Purple)
            StyleButton(btnToday, "📅 Tuần Hiện Tại");
            btnToday.BackColor = Color.FromArgb(142, 36, 170); // Purple
            btnToday.Size = new Size(160, 38);
            btnToday.Location = new Point(startX, topY);
            
            startX += btnToday.Width + 15;
            
            // 2. Button Previous "<" (Blue)
            StyleButton(btnPrevMonth, "<");
            btnPrevMonth.BackColor = Color.FromArgb(57, 73, 171); // Indigo/Blue
            btnPrevMonth.Size = new Size(45, 38);
            btnPrevMonth.Location = new Point(startX, topY);
            
            startX += btnPrevMonth.Width + 10;
            
            // 3. Label Date Range (White Box)
            lblMonthYear.Visible = true;
            lblMonthYear.AutoSize = false;
            lblMonthYear.Size = new Size(320, 38);
            lblMonthYear.Location = new Point(startX, topY);
            lblMonthYear.BackColor = Color.White;
            lblMonthYear.ForeColor = Color.Black;
            lblMonthYear.TextAlign = ContentAlignment.MiddleLeft;
            lblMonthYear.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblMonthYear.BorderStyle = BorderStyle.FixedSingle; // Box look
            
            startX += lblMonthYear.Width + 10;
            
            // 4. Button Next ">" (Blue)
            StyleButton(btnNextMonth, ">");
            btnNextMonth.BackColor = Color.FromArgb(57, 73, 171); // Indigo/Blue
            btnNextMonth.Size = new Size(45, 38);
            btnNextMonth.Location = new Point(startX, topY);
            
            // Anchors (Keep Left)
            btnToday.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnPrevMonth.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblMonthYear.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnNextMonth.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            
            // Calendar container - Direct Parent of pnlCalendar
            pnlCalendarContainer.BackColor = Color.FromArgb(245, 247, 250);
            pnlCalendarContainer.Padding = new Padding(15);
            // pnlCalendarContainer.AutoScroll = true; // Disabled, let pnlCalendar handle it
            
            // Unused header panel from designer (we build our own headers)
            pnlDayHeaders.Visible = false;
            
            // Main Calendar Panel - Disable AutoScroll to force fit
            pnlCalendar.AutoScroll = false;
            // Removed Resize handler as TableLayoutPanel with Dock=Fill handles it automatically
            
            // Create grid
            CreateGrid();
        }

        private void StyleButton(Button btn, string text)
        {
            btn.Text = text;
            btn.BackColor = UIStyles.Primary;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold); // Bolder font
            btn.Cursor = Cursors.Hand;
            btn.Size = new Size(120, 36);
        }

        private void CreateGrid()
        {
            // Clear old grid if exists
            if (_gridTable != null)
            {
                pnlCalendar.Controls.Remove(_gridTable);
                _gridTable.Dispose();
            }
            
            // Create new TableLayoutPanel
            _gridTable = new TableLayoutPanel
            {
                ColumnCount = 8,  // Time col + 7 days
                RowCount = TIME_SLOTS + 1,  // Header + 15 slots
                Dock = DockStyle.Fill, // Fill parent completely
                AutoSize = false, // Disable auto-growth to allow shrinking
                // MinimumSize removed to prevent scrollbars
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single,
                BackColor = Color.FromArgb(218, 220, 224),
                Location = new Point(0, 0)
            };
            
            // Remove manual size update
            // UpdateGridDimensions();
            
            // Column styles - Responsive
            _gridTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, TIME_COL_WIDTH));
            for (int i = 0; i < 7; i++)
            {
                // Each day gets 14.28% of the REMAINING space (after absolute cols)
                _gridTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7f)); 
            }
            
            // Row styles - Header Fixed, Slots Percent/Auto
            _gridTable.RowStyles.Add(new RowStyle(SizeType.Absolute, HEADER_HEIGHT));
            
            for (int i = 0; i < TIME_SLOTS; i++)
            {
                // Change to Percent so they stretch to fill available Height
                _gridTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            }
            
            // Build header
            BuildHeader();
            
            // Build time column
            BuildTimeColumn();
            
            // Initialize empty cells
            for (int day = 0; day < 7; day++)
            {
                for (int slot = 0; slot < TIME_SLOTS; slot++)
                {
                    Panel cell = CreateEmptyCell();
                    _gridTable.Controls.Add(cell, day + 1, slot + 1);
                }
            }
            
            // OPTIMIZATION: Enable Double Buffering on the TableLayoutPanel to fix lag!
            EnableDoubleBuffering(_gridTable);
            
            pnlCalendar.Controls.Add(_gridTable);
        }

        // Helper to enable DoubleBuffered on any control (even generic ones)
        public static void EnableDoubleBuffering(Control control)
        {
            try
            {
                System.Reflection.PropertyInfo property = typeof(Control).GetProperty("DoubleBuffered", 
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                property?.SetValue(control, true, null);
            }
            catch { }
        }

        private void BuildHeader()
        {
            // Top-left corner
            Panel corner = new Panel
            {
                BackColor = UIStyles.Primary,
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };
            _gridTable.Controls.Add(corner, 0, 0);
            
            // Day headers
            string[] days = { "THỨ 2", "THỨ 3", "THỨ 4", "THỨ 5", "THỨ 6", "THỨ 7", "CHỦ NHẬT" };
            
            for (int i = 0; i < 7; i++)
            {
                Panel headerCell = new Panel
                {
                    BackColor = UIStyles.Primary,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0)
                };
                
                Label lbl = new Label
                {
                    Text = days[i],
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill
                };
                
                headerCell.Controls.Add(lbl);
                _gridTable.Controls.Add(headerCell, i + 1, 0);
            }
        }

        private void BuildTimeColumn()
        {
            for (int i = 0; i < TIME_SLOTS; i++)
            {
                int hour = START_HOUR + i;
                string timeLabel = string.Format("Ca {0}\n{1:00}:00-{2:00}:00", 
                    i + 1, hour, hour + 1);
                
                Panel timeCell = new Panel
                {
                    BackColor = UIStyles.Primary,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0)
                };
                
                Label lbl = new Label
                {
                    Text = timeLabel,
                    Font = new Font("Segoe UI", 9F, FontStyle.Regular), // Increased font size slightly
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill
                };
                
                timeCell.Controls.Add(lbl);
                _gridTable.Controls.Add(timeCell, 0, i + 1);
            }
        }

        private Panel CreateEmptyCell()
        {
            Panel cell = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };
            return cell;
        }

        private void LoadWeekData()
        {
            // Update week label
            DateTime weekEnd = _currentWeekStart.AddDays(6);
            // Format: "  Từ ngày 29/12/2025 đến 04/01/2026   ▼"
            lblMonthYear.Text = $"  Từ ngày {_currentWeekStart:dd/MM/yyyy} đến {weekEnd:dd/MM/yyyy}    ▼";
            
            // Get sessions from DB
            var trainerService = new TrainerService();
            
            using (var db = new DAL.GymContext())
            {
                db.Database.CommandTimeout = 60;
                
                var sessions = db.LichTaps
                    .AsNoTracking()
                    .Include(l => l.DangKy.HoiVien)
                    .Include(l => l.DangKy.GoiTap)
                    .Where(l => l.DangKy.HLVId == _hlvId)
                    .Where(l => l.DangKy.TrangThai == "Đang hiệu lực")
                    .ToList();
                
                // Clear current cells
                for (int day = 0; day < 7; day++)
                {
                    for (int slot = 0; slot < TIME_SLOTS; slot++)
                    {
                        var existingCell = _gridTable.GetControlFromPosition(day + 1, slot + 1);
                        if (existingCell != null)
                        {
                            existingCell.Controls.Clear();
                            existingCell.BackColor = Color.White;
                        }
                    }
                }
                
                // Populate cells with sessions
                foreach (var session in sessions)
                {
                    int dayCol = GetDayColumn(session.ThuTrongTuan);
                    int timeRow = GetTimeSlot(session.GioBatDau);
                    
                    if (dayCol >= 0 && dayCol < 7 && timeRow >= 0 && timeRow < TIME_SLOTS)
                    {
                        var cell = _gridTable.GetControlFromPosition(dayCol + 1, timeRow + 1);
                        if (cell != null)
                        {
                            PopulateSessionCell(cell, session);
                        }
                    }
                }
            }
        }

        private void PopulateSessionCell(Control cell, DAL.LichTap session)
        {
            cell.BackColor = Color.FromArgb(237, 242, 255);  // Very light blue background
            cell.Cursor = Cursors.Hand;
            
            // Clear existing controls
            cell.Controls.Clear();
            
            // 1. Accent Strip (Left side)
            Panel pnlStrip = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = UIStyles.Primary, // Dark Blue Accent
            };
            
            // 2. Content Panel (Fill)
            Panel pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4, 2, 2, 2)
            };
            
            // Create session info label
            string memberName = session.DangKy?.HoiVien?.HoTen ?? "N/A";
            string packageName = session.DangKy?.GoiTap?.TenGoi ?? "N/A";
            // string timeRange = string.Format("{0:hh\\:mm} - {1:hh\\:mm}", session.GioBatDau, session.GioKetThuc);
            
            // Styled Content
            Label lblInfo = new Label
            {
                Text = $"{memberName}\n{packageName}", 
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138), // Dark Blue Text
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                AutoSize = false
            };
            
            // Add controls
            pnlContent.Controls.Add(lblInfo);
            cell.Controls.Add(pnlContent);
            cell.Controls.Add(pnlStrip);
            
            // Click handler (Propagate to all children)
            void AddClickHandler(Control ctrl)
            {
                ctrl.Click += (s, e) => ShowSessionDetail(session);
                foreach (Control child in ctrl.Controls) AddClickHandler(child);
            }
            AddClickHandler(cell);
        }

        private int GetDayColumn(int thuTrongTuan)
        {
            // ThuTrongTuan: 2=Mon, 3=Tue, ..., 8=Sun
            // Column: 0=Mon, 1=Tue, ..., 6=Sun
            if (thuTrongTuan == 8) return 6; // Sunday
            return thuTrongTuan - 2;
        }

        private int GetTimeSlot(TimeSpan gioBatDau)
        {
            // 6:00 → 0, 7:00 → 1, etc.
            int hour = gioBatDau.Hours;
            return hour - START_HOUR;
        }

        private DateTime GetMondayOfWeek(DateTime date)
        {
            int daysFromMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.AddDays(-daysFromMonday).Date;
        }

        private void ShowSessionDetail(DAL.LichTap session)
        {
            // Calculate actual date based on current week view
            int dayIndex = GetDayColumn(session.ThuTrongTuan);
            DateTime sessionDate = _currentWeekStart.AddDays(dayIndex);

            // Open Detail Form
            using (var frm = new frmSessionDetail(session, sessionDate))
            {
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowDialog(this);
            }
        }

        private string GetDayName(int thuTrongTuan)
        {
            switch (thuTrongTuan)
            {
                case 2: return "Thứ 2";
                case 3: return "Thứ 3";
                case 4: return "Thứ 4";
                case 5: return "Thứ 5";
                case 6: return "Thứ 6";
                case 7: return "Thứ 7";
                case 8: return "Chủ Nhật";
                default: return "N/A";
            }
        }

        private void btnPrevMonth_Click(object sender, EventArgs e)
        {
            _currentWeekStart = _currentWeekStart.AddDays(-7);
            LoadWeekData();
        }

        private void btnNextMonth_Click(object sender, EventArgs e)
        {
            _currentWeekStart = _currentWeekStart.AddDays(7);
            LoadWeekData();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            _currentWeekStart = GetMondayOfWeek(DateTime.Today);
            LoadWeekData();
        }

        private void UpdateGridDimensions()
        {
            // Method implementation removed.
            // Layout is now handled automatically by DockStyle.Fill and Percent styles.
        }
    }
}
