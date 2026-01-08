using QLGYM.BUS;
using QLGYM.DAL;
using QLGYM.GUI.Helpers;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.Operations
{
    public partial class frmCheckIn : Form
    {
        private readonly PackageService _packageService;
        private int? _selectedMemberId = null;
        private int? _selectedDangKyId = null;

        // Màu sắc chuẩn
        private readonly Color _primaryColor = Color.FromArgb(52, 152, 219);
        private readonly Color _successColor = Color.FromArgb(46, 204, 113);
        private readonly Color _warningColor = Color.FromArgb(241, 196, 15);
        private readonly Color _dangerColor = Color.FromArgb(231, 76, 60);

        public frmCheckIn()
        {
            InitializeComponent();
            _packageService = new PackageService();
            InitializeFaceRecognition();
            InitializePhotoContextMenu();
        }

        // --- GLOBAL FACE RECOGNITION START (UPGRADED with LockBits & Cache) ---
        private class FaceFingerprint
        {
            public int MemberId { get; set; }
            public byte[] Fingerprint { get; set; } // Compact grayscale fingerprint (32x32 = 1024 bytes)
        }
        private readonly System.Collections.Generic.List<FaceFingerprint> _faceDatabase = new System.Collections.Generic.List<FaceFingerprint>();
        private bool _isFaceDatabaseLoaded = false;

        private void LoadFaceDatabase()
        {
            try
            {
                using (var context = new GymContext())
                {
                    var membersWithFace = context.HoiViens
                        .Where(h => h.TrangThai != "DaXoa" && ((h.AnhDaiDien != null && h.AnhDaiDien != "") || h.ImageData != null))
                        .Select(h => new { h.HoiVienId, h.AnhDaiDien, h.ImageData })
                        .ToList();

                    foreach (var m in membersWithFace)
                    {
                        try
                        {
                            Bitmap original = null;
                            if (m.ImageData != null && m.ImageData.Length > 0)
                            {
                                using (var ms = new System.IO.MemoryStream(m.ImageData))
                                {
                                    original = new Bitmap(ms);
                                }
                            }
                            else if (System.IO.File.Exists(m.AnhDaiDien))
                            {
                                original = new Bitmap(m.AnhDaiDien);
                            }

                            if (original != null)
                            {
                                using (original)
                                {
                                    // Use optimized fingerprint generation
                                    byte[] fp = FaceRecognitionHelper.GenerateFingerprint(original, 32);
                                    if (fp != null)
                                    {
                                        _faceDatabase.Add(new FaceFingerprint
                                        {
                                            MemberId = m.HoiVienId,
                                            Fingerprint = fp
                                        });
                                    }
                                }
                            }
                        }
                        catch { } // Skip corrupt images
                    }
                }
                _isFaceDatabaseLoaded = true;
                System.Diagnostics.Debug.WriteLine($"[FaceDB] Loaded {_faceDatabase.Count} face fingerprints.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[FaceDB] Error: {ex.Message}");
            }
        }
        // --- GLOBAL FACE RECOGNITION END ---

        private void frmCheckIn_Load(object sender, EventArgs e)
        {
            ApplyModernStyles();
            SetupGrid();
            LoadTodayHistory();
            ClearMemberInfo();
            
            InitializeCenterHub(); // Create Hub controls
            ApplyModernStyles();   // Style them
            CenterCards();         // Position them

            // Load face database in background to avoid freezing UI
            System.Threading.Tasks.Task.Run(() => LoadFaceDatabase());
        }

        private void ApplyModernStyles()
        {
            // --- LIGHT & LUXURY THEME ---
            
            // 1. Main Background (Soft Gray - bright & airy)
            this.BackColor = Color.FromArgb(244, 246, 249); 

            // 2. Header (Clean White to match standard forms)
            pnlHeader.BackColor = Color.White; 
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80); // Dark Slate text

            // 3. Search Panel (Blend with background)
            pnlSearch.BackColor = Color.FromArgb(244, 246, 249);
            
            // Search Box (White & Clean)
            txtSearch.BackColor = Color.White;
            txtSearch.ForeColor = Color.FromArgb(44, 62, 80); // Dark Slate
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            lblSearchHint.ForeColor = Color.Silver;
            
            // Fix: Manual styling for Search button to avoid Icon Font conflict with Text
            // UIStyles.StylePrimaryButton(btnSearch, UIStyles.Icons.Search); 
            btnSearch.BackColor = UIStyles.Primary;
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.Text = "Tìm kiếm"; // Plain text, no emoji/icon to avoid font issues

            // 4. Member Info Containers (Transparent to show main bg)
            pnlMemberInfo.BackColor = Color.Transparent;

            // 5. CARDS - The "Luxury" part (Pure White)
            pnlCardInfo.BackColor = Color.White;
            pnlCardCam.BackColor = Color.White;

            // 6. Typography (High Contrast, Professional)
            Color textDark = Color.FromArgb(44, 62, 80);  // Dark Slate
            Color textMuted = Color.FromArgb(127, 140, 141); // Gray

            // Titles (Muted)
            lblMemberNameTitle.ForeColor = textMuted;
            lblMemberCodeTitle.ForeColor = textMuted;
            lblPhoneTitle.ForeColor = textMuted;
            lblPackageTitle.ForeColor = textMuted;
            lblExpDateTitle.ForeColor = textMuted;
            lblSessionsLeftTitle.ForeColor = textMuted;

            // Values (Dark & Sharp)
            lblMemberName.ForeColor = textDark;
            lblMemberCode.ForeColor = UIStyles.Primary; // Highlight ID
            lblPhone.ForeColor = textDark;
            lblPackage.ForeColor = textDark;
            lblExpDate.ForeColor = textDark;
            lblSessionsLeft.ForeColor = textDark;

            // Values (Dark & Sharp)
            lblMemberName.ForeColor = textDark;
            lblMemberCode.ForeColor = UIStyles.Primary; // Highlight ID
            lblPhone.ForeColor = textDark;
            lblPackage.ForeColor = textDark;
            lblExpDate.ForeColor = textDark;
            lblSessionsLeft.ForeColor = textDark;

            // Camera Buttons - Remove duplicate icons (Designer text already has em)
            // Camera Buttons - Manual Styling for "Beautiful" Flat Look
            // Toggle Camera (Primary Blue)
            btnToggleCamera.BackColor = UIStyles.Primary;
            btnToggleCamera.ForeColor = Color.White;
            btnToggleCamera.FlatStyle = FlatStyle.Flat;
            btnToggleCamera.FlatAppearance.BorderSize = 0;
            btnToggleCamera.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggleCamera.Text = "Bật Camera"; // Clean text

            // Capture (Warning Yellow/Orange)
            btnCapture.BackColor = UIStyles.Warning;
            btnCapture.ForeColor = Color.White;
            btnCapture.FlatStyle = FlatStyle.Flat;
            btnCapture.FlatAppearance.BorderSize = 0;
            btnCapture.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCapture.Text = "Lưu Ảnh"; // Clean text

            // Labels
            lblStatus.Font = UIStyles.SubtitleFont;

            // History Panel
            pnlHistory.BackColor = Color.Transparent;
            lblHistoryTitle.ForeColor = UIStyles.Primary;
            lblHistoryTitle.Font = UIStyles.SubtitleFont;

            // Center Cards Initially
            // InitializeCenterHub will be called in Load, so we just setup text color here
            if (lblTime != null) lblTime.ForeColor = Color.FromArgb(44, 62, 80);
            if (lblDate != null) lblDate.ForeColor = UIStyles.Primary;
        }

        // --- CENTER HUB CONTROLS ---
        private Panel pnlCenterHub;
        private Label lblTime;
        private Label lblDate;
        private Label lblWelcome;
        private System.Windows.Forms.Timer timerClock;

        private void InitializeCenterHub()
        {
            // 1. Panel Container
            pnlCenterHub = new Panel();
            pnlCenterHub.Size = new Size(340, 400);
            pnlCenterHub.BackColor = Color.Transparent;
            pnlCenterHub.Name = "pnlCenterHub";

            // 2. Time Label (Huge & Thin)
            lblTime = new Label();
            lblTime.AutoSize = false;
            lblTime.Size = new Size(340, 80);
            lblTime.Dock = DockStyle.Top;
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            lblTime.Font = new Font("Segoe UI Light", 48F, FontStyle.Regular);
            lblTime.ForeColor = Color.FromArgb(44, 62, 80);
            lblTime.Text = DateTime.Now.ToString("HH:mm");

            // 3. Date Label (Vietnamese)
            lblDate = new Label();
            lblDate.AutoSize = false;
            lblDate.Size = new Size(340, 35);
            lblDate.Dock = DockStyle.Top;
            lblDate.TextAlign = ContentAlignment.MiddleCenter;
            lblDate.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDate.ForeColor = UIStyles.Primary;
            var viCulture = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
            lblDate.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy", viCulture);

            // 4. Stats Panel (Today's Check-ins)
            var pnlStats = new Panel();
            pnlStats.Size = new Size(340, 70);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.BackColor = Color.Transparent;
            pnlStats.Padding = new Padding(10, 15, 10, 5);

            var lblTodayCheckins = new Label();
            lblTodayCheckins.Name = "lblTodayCheckins";
            lblTodayCheckins.AutoSize = false;
            lblTodayCheckins.Size = new Size(320, 50);
            lblTodayCheckins.TextAlign = ContentAlignment.MiddleCenter;
            lblTodayCheckins.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblTodayCheckins.ForeColor = Color.FromArgb(46, 204, 113);
            lblTodayCheckins.Text = GetTodayCheckinStats();
            pnlStats.Controls.Add(lblTodayCheckins);

            // 5. Motivational Quote Panel
            var pnlQuote = new Panel();
            pnlQuote.Size = new Size(340, 90);
            pnlQuote.Dock = DockStyle.Top;
            pnlQuote.BackColor = Color.FromArgb(240, 248, 255); // AliceBlue tint
            pnlQuote.Padding = new Padding(15, 10, 15, 10);

            var lblQuote = new Label();
            lblQuote.Name = "lblQuote";
            lblQuote.AutoSize = false;
            lblQuote.Dock = DockStyle.Fill;
            lblQuote.TextAlign = ContentAlignment.MiddleCenter;
            lblQuote.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblQuote.ForeColor = Color.FromArgb(52, 73, 94);
            lblQuote.Text = GetRandomMotivationalQuote();
            pnlQuote.Controls.Add(lblQuote);

            // 6. Welcome/Greeting Label (Time-based)
            lblWelcome = new Label();
            lblWelcome.AutoSize = false;
            lblWelcome.Size = new Size(340, 50);
            lblWelcome.Dock = DockStyle.Bottom;
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblWelcome.ForeColor = Color.FromArgb(127, 140, 141);
            lblWelcome.Text = GetTimeBasedGreeting();

            // Add controls (order matters for Dock.Top)
            pnlCenterHub.Controls.Add(lblWelcome);
            pnlCenterHub.Controls.Add(pnlQuote);
            pnlCenterHub.Controls.Add(pnlStats);
            pnlCenterHub.Controls.Add(lblDate);
            pnlCenterHub.Controls.Add(lblTime);

            pnlMemberInfo.Controls.Add(pnlCenterHub);
            pnlCenterHub.BringToFront();

            // Timer - Update every second
            timerClock = new System.Windows.Forms.Timer();
            timerClock.Interval = 1000;
            timerClock.Tick += (s, e) => {
                lblTime.Text = DateTime.Now.ToString("HH:mm");
                lblDate.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy", viCulture);
            };
            timerClock.Start();

            // Refresh stats every 30 seconds
            var statsTimer = new System.Windows.Forms.Timer();
            statsTimer.Interval = 30000;
            statsTimer.Tick += (s, e) => {
                if (pnlCenterHub.Controls.Find("lblTodayCheckins", true).FirstOrDefault() is Label lbl)
                {
                    lbl.Text = GetTodayCheckinStats();
                }
            };
            statsTimer.Start();
        }

        private string GetRandomMotivationalQuote()
        {
            var quotes = new[]
            {
                "💪 \"Cơ thể bạn có thể chịu đựng gần như mọi thứ. Chính tâm trí bạn cần thuyết phục.\"",
                "🔥 \"Đừng dừng lại khi mệt. Dừng lại khi hoàn thành!\"",
                "🏋️ \"Thành công bắt đầu bằng việc cố gắng mỗi ngày.\"",
                "⚡ \"Sức mạnh không đến từ chiến thắng. Nó đến từ nỗ lực.\"",
                "🌟 \"Hôm nay là ngày tốt nhất để trở nên mạnh mẽ hơn!\"",
                "💯 \"Mỗi buổi tập là một bước tiến. Đừng bỏ cuộc!\"",
                "🎯 \"Thay đổi cơ thể bắt đầu từ việc thay đổi suy nghĩ.\"",
                "🚀 \"Người thành công tập khi họ không muốn tập.\"",
                "💎 \"Mồ hôi là nước mắt của hạnh phúc.\"",
                "🏆 \"Bạn mạnh hơn bạn nghĩ. Tin vào chính mình!\""
            };
            var rand = new Random();
            return quotes[rand.Next(quotes.Length)];
        }

        private string GetTimeBasedGreeting()
        {
            int hour = DateTime.Now.Hour;
            if (hour >= 5 && hour < 12)
                return "☀️ Chào buổi sáng! Hãy khởi động một ngày tràn năng lượng!";
            else if (hour >= 12 && hour < 14)
                return "🌤️ Chào buổi trưa! Đừng quên nghỉ ngơi và nạp năng lượng!";
            else if (hour >= 14 && hour < 18)
                return "🌅 Chào buổi chiều! Thời điểm hoàn hảo để tập luyện!";
            else if (hour >= 18 && hour < 21)
                return "🌙 Chào buổi tối! Kết thúc ngày thật khỏe mạnh!";
            else
                return "✨ Chào mừng trở lại! Luôn sẵn sàng phục vụ bạn!";
        }

        private string GetTodayCheckinStats()
        {
            try
            {
                using (var context = new GymContext())
                {
                    var today = DateTime.Today;
                    int checkinCount = context.CheckIns
                        .Count(c => System.Data.Entity.DbFunctions.TruncateTime(c.ThoiGianVao) == today);
                    
                    int currentlyIn = context.CheckIns
                        .Count(c => System.Data.Entity.DbFunctions.TruncateTime(c.ThoiGianVao) == today && c.ThoiGianRa == null);

                    return $"📊 Hôm nay: {checkinCount} lượt check-in  |  🏃 Đang tập: {currentlyIn} người";
                }
            }
            catch
            {
                return "📊 Hôm nay: -- lượt check-in";
            }
        }

        private void CenterCards()
        {
            if (pnlMemberInfo == null || pnlCardInfo == null || pnlCardCam == null) return;
            if (pnlCenterHub == null) return;

            // USE TABLE LAYOUT PANEL FOR ROBUST FIT WINDOW - Replaces manual positioning
            if (pnlMemberInfo.Controls.OfType<TableLayoutPanel>().FirstOrDefault() == null)
            {
                // Create TLP
                var tlp = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 3,
                    RowCount = 1,
                    BackColor = Color.Transparent,
                    Padding = new Padding(0)
                };
                
                // Percentages: Info (37%), Hub (26%), Cam (37%) - Balanced
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
                
                // 1. Prepare controls (Remove from current parent to re-parent)
                pnlCardInfo.Parent = null;
                pnlCenterHub.Parent = null; 
                pnlCardCam.Parent = null;
                
                // 2. Set Dock to Fill so they stretch within TLP cells
                pnlCardInfo.Dock = DockStyle.Fill;
                pnlCenterHub.Dock = DockStyle.Fill;
                pnlCardCam.Dock = DockStyle.Fill;

                // 3. Add to TLP
                tlp.Controls.Add(pnlCardInfo, 0, 0); 
                tlp.Controls.Add(pnlCenterHub, 1, 0);
                tlp.Controls.Add(pnlCardCam, 2, 0);
                
                // 4. Add TLP to Panel
                pnlMemberInfo.Controls.Clear(); // Ensure clean slate
                pnlMemberInfo.Controls.Add(tlp);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterCards();
        }

        private void SetupGrid()
        {
            // --- LUXURY LIGHT GRID ---
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHistory.GridColor = Color.FromArgb(236, 240, 241); // Very light gray lines

            // Header (Soft Gray, not dark)
            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 241); // Soft Gray
            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(44, 62, 80); // Dark Text
            dgvHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvHistory.ColumnHeadersDefaultCellStyle.Padding = new Padding(10);
            dgvHistory.ColumnHeadersHeight = 45;

            // Rows (White & Clean)
            dgvHistory.RowTemplate.Height = 50;
            dgvHistory.DefaultCellStyle.BackColor = Color.White;
            dgvHistory.DefaultCellStyle.ForeColor = Color.FromArgb(44, 62, 80);
            dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 245, 251); // Pastel Blue selection
            dgvHistory.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80); // Keep text dark on light selection
            dgvHistory.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvHistory.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);

            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.RowHeadersVisible = false;
        }

        private void LoadTodayHistory()
        {
            try
            {
                using (var context = new GymContext())
                {
                    var today = DateTime.Today;
                    var history = context.CheckIns
                        .Where(c => c.ThoiGianVao >= today)
                        .OrderByDescending(c => c.ThoiGianVao)
                        .Select(c => new
                        {
                            GioVao = c.ThoiGianVao,
                            GioRa = c.ThoiGianRa,
                            c.HoiVien.HoTen,
                            c.HoiVien.SoDienThoai,
                            GoiTap = c.GhiChu
                        })
                        .ToList();

                    dgvHistory.DataSource = history;

                    if (dgvHistory.Columns["GioVao"] != null)
                    {
                        dgvHistory.Columns["GioVao"].HeaderText = "Giờ Vào";
                        dgvHistory.Columns["GioVao"].DefaultCellStyle.Format = "HH:mm";
                        dgvHistory.Columns["GioVao"].FillWeight = 15;
                    }

                    if (dgvHistory.Columns["GioRa"] != null)
                    {
                        dgvHistory.Columns["GioRa"].HeaderText = "Giờ Ra";
                        dgvHistory.Columns["GioRa"].DefaultCellStyle.Format = "HH:mm";
                        dgvHistory.Columns["GioRa"].FillWeight = 15;
                    }

                    if (dgvHistory.Columns["HoTen"] != null)
                    {
                        dgvHistory.Columns["HoTen"].HeaderText = "Hội Viên";
                        dgvHistory.Columns["HoTen"].FillWeight = 30;
                    }

                    if (dgvHistory.Columns["SoDienThoai"] != null)
                    {
                        dgvHistory.Columns["SoDienThoai"].HeaderText = "SĐT";
                        dgvHistory.Columns["SoDienThoai"].FillWeight = 20;
                    }

                    if (dgvHistory.Columns["GoiTap"] != null)
                    {
                        dgvHistory.Columns["GoiTap"].HeaderText = "Nhận Diện";
                        dgvHistory.Columns["GoiTap"].FillWeight = 20;
                    }

                    dgvHistory.CellFormatting += (s, ev) =>
                    {
                        if (dgvHistory.Columns[ev.ColumnIndex].Name == "GioRa" && ev.Value == null)
                        {
                            ev.Value = "Đang tập";
                            ev.FormattingApplied = true;
                        }
                    };

                    lblHistoryTitle.Text = $"LỊCH SỬ HÔM NAY ({history.Count} lượt)";
                    dgvHistory.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearMemberInfo()
        {
            _selectedMemberId = null; // FIXED: removed duplicate line
            _selectedDangKyId = null;
            _isAutoSelected = false; // Reset flag

            lblMemberName.Text = "...";
            lblMemberCode.Text = "...";
            lblPhone.Text = "...";
            lblPackage.Text = "...";
            lblExpDate.Text = "...";
            lblSessionsLeft.Text = "...";
            lblStatus.Text = "";

            // btnCheckIn Removed
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                MessageBox.Show("Vui lòng nhập mã thẻ hoặc SĐT để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SearchMember(searchText, false);
        }

        private void SearchMember(string searchText, bool isAuto = false)
        {
            try
            {
                using (var context = new GymContext())
                {
                    int searchId = -1;
                    bool isId = int.TryParse(searchText, out searchId);

                    var member = context.HoiViens
                        .Where(h => h.SoDienThoai == searchText || h.HoTen.Contains(searchText) || (isId && h.HoiVienId == searchId))
                        .Select(h => new { h.HoiVienId, h.HoTen, h.SoDienThoai, h.AnhDaiDien, h.ImageData })
                        .FirstOrDefault();

                    if (member == null)
                    {
                        if (!isAuto)
                        {
                            MessageBox.Show("Không tìm thấy hội viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        ClearMemberInfo();
                        return;
                    }

                    // Hiển thị thông tin
                    this._isAutoSelected = isAuto; // Flag this selection type
                    _selectedMemberId = member.HoiVienId;
                    lblMemberName.Text = member.HoTen;
                    lblMemberCode.Text = "HV" + member.HoiVienId.ToString("D4");
                    lblPhone.Text = member.SoDienThoai;

                    // Lấy gói tập đang hoạt động
                    var packages = _packageService.GetMemberActivePackages(member.HoiVienId);

                    if (packages == null || packages.Count == 0)
                    {
                        lblPackage.Text = "CHƯA CÓ GÓI";
                        lblExpDate.Text = "---";
                        lblSessionsLeft.Text = "---";
                        lblStatus.Text = "⛔ KHÔNG CÓ GÓI";
                        lblStatus.ForeColor = _dangerColor;

                        return;
                    }

                    var pkg = packages[0];
                    _selectedDangKyId = pkg.DangKyId;
                    lblPackage.Text = pkg.TenGoi;
                    lblExpDate.Text = pkg.NgayHetHan.ToString("dd/MM/yyyy");
                    lblSessionsLeft.Text = pkg.SoBuoiConLai?.ToString() ?? "∞";

                    // Kiểm tra trạng thái
                    CheckMemberStatus(context, member.HoiVienId);

                    // Load Avatar (New Feature: BLOB Support)
                    if (member.ImageData != null && member.ImageData.Length > 0)
                    {
                        using (var ms = new System.IO.MemoryStream(member.ImageData))
                        {
                            pbMemberFace.Image = Image.FromStream(ms);
                        }
                    }
                    else if (!string.IsNullOrEmpty(member.AnhDaiDien) && System.IO.File.Exists(member.AnhDaiDien))
                    {
                        pbMemberFace.Image = Image.FromFile(member.AnhDaiDien);
                    }
                    else
                    {
                        pbMemberFace.Image = null; // Or load default "No Image"
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CheckMemberStatus(GymContext context, int memberId)
        {
            bool inRoom = context.CheckIns.Any(c => c.HoiVienId == memberId && c.ThoiGianVao >= DateTime.Today && c.ThoiGianRa == null);

            if (inRoom)
            {
                lblStatus.Text = "ĐANG TẬP LUYỆN";
                lblStatus.ForeColor = _primaryColor;
            }
            else
            {
                lblStatus.Text = "SẴN SÀNG VÀO";
                lblStatus.ForeColor = _successColor;
            }
        }

        // Camera Variables
        private AForge.Video.DirectShow.FilterInfoCollection _videoDevices;
        private AForge.Video.DirectShow.VideoCaptureDevice _videoSource;
        private bool _isCameraRunning = false;

        private void btnToggleCamera_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isCameraRunning)
                {
                    StopCamera();
                    btnToggleCamera.Text = "Bật Camera";
                    btnCapture.Enabled = false;
                    btnToggleCamera.BackColor = UIStyles.Primary; // Blue when off (Ready to Start)
                }
                else
                {
                    StartCamera();
                    btnToggleCamera.Text = "Tắt Camera";
                    btnCapture.Enabled = true;
                    btnToggleCamera.BackColor = UIStyles.Danger; // Red when on (Ready to Stop)
                }
                _isCameraRunning = !_isCameraRunning;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khởi động Camera. Vui lòng kiểm tra lại thiết bị hoặc cài đặt thư viện AForge.\n\nLỗi: " + ex.Message, "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void StartCamera()
        {
            _videoDevices = new AForge.Video.DirectShow.FilterInfoCollection(AForge.Video.DirectShow.FilterCategory.VideoInputDevice);
            if (_videoDevices.Count == 0)
            {
                throw new Exception("Không tìm thấy thiết bị Camera nào.");
            }

            _videoSource = new AForge.Video.DirectShow.VideoCaptureDevice(_videoDevices[0].MonikerString);
            _videoSource.NewFrame += VideoSource_NewFrame;
            _videoSource.Start();
            _faceRecognitionTimer?.Start();
        }

        private void StopCamera()
        {
            _faceRecognitionTimer?.Stop();

            if (_videoSource != null && _videoSource.IsRunning)
            {
                _videoSource.SignalToStop();
                _videoSource.WaitForStop();
                _videoSource = null;
            }
            pbCamera.Image = null;
        }

        private System.Windows.Forms.Timer _faceRecognitionTimer;
        private bool _isAutoCheckInProcessing = false;
        private bool _isAutoSelected = false; // Flag to track if member was selected by Auto-Scanner

        private void InitializeFaceRecognition()
        {
            _faceRecognitionTimer = new System.Windows.Forms.Timer
            {
                Interval = 500 // Check every 0.5s
            };
            _faceRecognitionTimer.Tick += FaceRecognitionTimer_Tick;
        }

        private void FaceRecognitionTimer_Tick(object sender, EventArgs e)
        {
            if (_isAutoCheckInProcessing || pbCamera.Image == null)
                return;

            // COPY FRAME SAFELY
            Bitmap frame = null;
            try { frame = new Bitmap(pbCamera.Image); } catch { return; }

            // 1. PRE-CHECK: Is there a face? (Using optimized LockBits detection)
            double faceConfidence = FaceRecognitionHelper.DetectFaceConfidence(frame);
            if (faceConfidence < 0.15) // Less than 15% skin pixels = no face
            {
                frame.Dispose();
                return;
            }

            // Scenario 1: GLOBAL SCAN (No member selected)
            if (_selectedMemberId == null && _isFaceDatabaseLoaded)
            {
                try
                {
                    // Generate fingerprint of current frame using LockBits
                    byte[] frameFingerprint = FaceRecognitionHelper.GenerateFingerprint(frame, 32);
                    frame.Dispose();
                    
                    if (frameFingerprint == null) return;

                    foreach (var fp in _faceDatabase)
                    {
                        // Check cache first - avoid spam recognition
                        if (FaceRecognitionHelper.IsRecentlyRecognized(fp.MemberId))
                            continue;

                        // Optimized comparison using byte[] fingerprints
                        double similarity = FaceRecognitionHelper.CompareFingerprints(frameFingerprint, fp.Fingerprint);
                        
                        if (similarity > 0.82) // 82% threshold for global scan
                        {
                            // Cache this recognition
                            FaceRecognitionHelper.CacheRecognition(fp.MemberId, true);
                            
                            Invoke(new Action(() => 
                            {
                                SearchMember(fp.MemberId.ToString(), true);
                            }));
                            return; // Stop after first match
                        }
                    }
                }
                catch { }
                return;
            }

            // Scenario 2: VERIFICATION (Member selected - manual or auto)
            // Strict Threshold Enforcement as requested: 0.78 for verification
            if (_selectedMemberId != null && pbMemberFace.Image != null)
            {
                try
                {
                    using (Bitmap profile = new Bitmap(pbMemberFace.Image))
                    {
                        // Use histogram-based comparison (more robust to lighting changes)
                        double similarity = FaceRecognitionHelper.CompareFacesOptimized(frame, profile, 64);
                        frame.Dispose();
                        
                        // 78% threshold for verification (slightly lower for better UX)
                        if (similarity > 0.78) 
                        {
                            _isAutoCheckInProcessing = true;
                            
                            // Visual Feedback
                            lblStatus.Text = $"✅ NHẬN DIỆN THÀNH CÔNG ({similarity:P0})";
                            lblStatus.ForeColor = Color.SeaGreen;
                            
                            // Small delay for visual feedback
                            var t = new System.Windows.Forms.Timer { Interval = 800 };
                            int memberIdToCache = _selectedMemberId.Value; // Capture ID before PerformCheckIn clears it
                            
                            t.Tick += (s, args) =>
                            {
                                t.Stop();
                                PerformCheckIn("Tự động nhận diện khuôn mặt");
                                FaceRecognitionHelper.CacheRecognition(memberIdToCache, true);
                                _isAutoCheckInProcessing = false;
                                t.Dispose();
                            };
                            t.Start();
                        }
                    }
                }
                catch { frame?.Dispose(); }
            }
            else
            {
                frame.Dispose();
            }
        }

        // --- IMPROVED RECOGNITION ALGORITHMS ---

        // Heuristic: Check if central area has skin colors
        private bool HasProbableFace(Bitmap bmp)
        {
            try
            {
                int skinPixels = 0;
                int totalChecked = 0;
                
                // Check center 50% of image
                int startX = bmp.Width / 4;
                int endX = startX * 3;
                int startY = bmp.Height / 4;
                int endY = startY * 3;

                // Step 5 pixels for performance
                for (int x = startX; x < endX; x += 5)
                {
                    for (int y = startY; y < endY; y += 5)
                    {
                        Color c = bmp.GetPixel(x, y);
                        if (IsSkinTone(c))
                        {
                            skinPixels++;
                        }
                        totalChecked++;
                    }
                }

                // If > 15% of center is skin color, assume probable face
                return (double)skinPixels / totalChecked > 0.15;
            }
            catch { return false; }
        }

        private bool IsSkinTone(Color c)
        {
            // Simple RGB rule for skin detection
            // R > 95, G > 40, B > 20
            // Max - Min > 15
            // |R - G| > 15
            // R > G, R > B
            int r = c.R;
            int g = c.G;
            int b = c.B;

            return (r > 95 && g > 40 && b > 20 &&
                    Math.Max(Math.Max(r, g), b) - Math.Min(Math.Min(r, g), b) > 15 &&
                    Math.Abs(r - g) > 15 &&
                    r > g && r > b);
        }

        // Optimized: RGB Euclidean Distance
        private double CompareFingerprints(Bitmap bmp1, Bitmap bmp2)
        {
             double totalDiff = 0;
             for (int y = 0; y < 64; y++)
             {
                 for (int x = 0; x < 64; x++)
                 {
                     Color c1 = bmp1.GetPixel(x, y);
                     Color c2 = bmp2.GetPixel(x, y);

                     // Euclidean Distance for each pixel
                     // Max distance between 2 colors = sqrt(255^2 + 255^2 + 255^2) approx 441.67
                     double dist = Math.Sqrt(
                         Math.Pow(c1.R - c2.R, 2) + 
                         Math.Pow(c1.G - c2.G, 2) + 
                         Math.Pow(c1.B - c2.B, 2));

                     totalDiff += dist / 441.67;
                 }
             }
             // Normalize to 0-1 (1 is identical)
             return 1.0 - (totalDiff / (64 * 64)); 
        }

        private double CalculateImageSimilarity(Bitmap img1, Bitmap img2)
        {
            try
            {
                using (Bitmap bmp1 = new Bitmap(img1, new Size(64, 64)))
                using (Bitmap bmp2 = new Bitmap(img2, new Size(64, 64)))
                {
                    return CompareFingerprints(bmp1, bmp2);
                }
            }
            catch
            {
                return 0;
            }
        }

        private void VideoSource_NewFrame(object sender, AForge.Video.NewFrameEventArgs eventArgs)
        {
            pbCamera.Image = (Bitmap)eventArgs.Frame.Clone();
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            if (pbCamera.Image == null)
            {
                MessageBox.Show("Chưa có hình ảnh từ Camera!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedMemberId == null)
            {
                MessageBox.Show("Vui lòng tìm kiếm Hội viên trước khi chụp ảnh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Create Directory if not exists
                string projectPath = AppDomain.CurrentDomain.BaseDirectory;
                string folderPath = System.IO.Path.Combine(projectPath, "Images", "Avatars");
                if (!System.IO.Directory.Exists(folderPath))
                {
                    System.IO.Directory.CreateDirectory(folderPath);
                }

                // 2. Generate File Name
                string fileName = $"Member_{_selectedMemberId}_{DateTime.Now.Ticks}.jpg";
                string fullPath = System.IO.Path.Combine(folderPath, fileName);

                // 3. Save Image
                pbCamera.Image.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);

                // 4. Update Database
                using (var context = new GymContext())
                {
                    var member = context.HoiViens.Find(_selectedMemberId);
                    if (member != null)
                    {
                        member.AnhDaiDien = fullPath;
                        context.SaveChanges();
                    }
                }

                // 5. Update UI
                pbMemberFace.Image?.Dispose();
                pbMemberFace.Image = Image.FromFile(fullPath);
                
                MessageBox.Show("Đã cập nhật ảnh đại diện thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Ensure Camera stops when closing form
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopCamera();
            base.OnFormClosing(e);
        }

        // btnCheckIn_Click REMOVED as per request

        private void PerformCheckIn(string note)
        {
            if (_selectedMemberId == null || _selectedDangKyId == null)
                return;

            try
            {
                using (var context = new GymContext())
                {
                    var existingSession = context.CheckIns
                        .FirstOrDefault(c => c.HoiVienId == _selectedMemberId && c.ThoiGianVao >= DateTime.Today && c.ThoiGianRa == null);

                    if (existingSession != null)
                    {
                        // Check-out
                        existingSession.ThoiGianRa = DateTime.Now;
                        context.SaveChanges();
                        MessageBox.Show("Check-out thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Check-in
                        var newCheckIn = new CheckIn
                        {
                            HoiVienId = _selectedMemberId.Value,
                            ThoiGianVao = DateTime.Now,
                            GhiChu = note
                        };
                        context.CheckIns.Add(newCheckIn);
                        context.SaveChanges();
                        
                        // Auto-close message box for auto-checkin feel, or just show notification
                        if (note.Contains("Tự động"))
                        {
                            MessageBox.Show("✅ Đã nhận diện khuôn mặt!\nCheck-in thành công.", "Auto Check-in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Check-in thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    LoadTodayHistory();
                    
                    // Auto-clear for smoother flow as requested
                    txtSearch.Clear();
                    ClearMemberInfo(); 
                    txtSearch.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializePhotoContextMenu()
        {
            var cms = new ContextMenuStrip();
            var itemRetake = new ToolStripMenuItem("📸 Chụp Lại / Thay Ảnh");
            var itemDelete = new ToolStripMenuItem("❌ Xóa Ảnh Đại Diện") { ForeColor = Color.Red };
            var itemView = new ToolStripMenuItem("👁 Xem Ảnh Lớn");

            itemRetake.Click += (s, e) => { 
                if (_isCameraRunning) btnCapture_Click(s, e); 
                else { btnToggleCamera_Click(s, e); MessageBox.Show("Đã bật camera. Hãy căn chỉnh và nhấn 'Lưu Ảnh' hoặc click chuột phải chọn 'Chụp Lại' lần nữa.", "Hướng dẫn", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            };
            
            itemDelete.Click += (s, e) => {
                if (_selectedMemberId == null) return;
                if (MessageBox.Show("Bạn có chắc chắn muốn XÓA ảnh đại diện này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try {
                        using (var context = new GymContext()) {
                            var m = context.HoiViens.Find(_selectedMemberId);
                            if (m != null) { m.AnhDaiDien = null; context.SaveChanges(); }
                        }
                        pbMemberFace.Image = null;
                        MessageBox.Show("Đã xóa ảnh đại diện.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    } catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
                }
            };

            itemView.Click += (s, e) => {
                if (pbMemberFace.Image != null) {
                    var f = new Form { StartPosition = FormStartPosition.CenterParent, Size = new Size(500, 500), Text = "Ảnh Đại Diện" };
                    var pb = new PictureBox { Dock = DockStyle.Fill, Image = pbMemberFace.Image, SizeMode = PictureBoxSizeMode.Zoom };
                    f.Controls.Add(pb);
                    f.ShowDialog();
                }
            };

            cms.Items.AddRange(new ToolStripItem[] { itemRetake, itemDelete, new ToolStripSeparator(), itemView });
            pbMemberFace.ContextMenuStrip = cms;
        }

        private void pbCamera_Click(object sender, EventArgs e)
        {
        }
    }
}
