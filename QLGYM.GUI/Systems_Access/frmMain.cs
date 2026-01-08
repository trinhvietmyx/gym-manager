using QLGYM.BUS;
using QLGYM.DAL;
using QLGYM.GUI.Helpers;
using ReaLTaiizor.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;

using QLGYM.GUI.Member_Module;
using QLGYM.GUI.POS_Module;
using QLGYM.GUI.Trainer_Module;

namespace QLGYM.GUI.Systems_Access
{
    public partial class frmMain : Form
    {
        private readonly NguoiDung _currentUser;

        public frmMain(NguoiDung user = null)
        {
            InitializeComponent();
            _currentUser = user;
            this.Text = "QUẢN LÝ PHÒNG GYM - DASHBOARD";

            // Set user display name
            UpdateUserDisplay();

            // Initial Load
            OpenChildForm(new frmDashboard());
        }

        private void UpdateUserDisplay()
        {
            // Try to get user from parameter first, then from Session
            var currentUser = _currentUser ?? Session.CurrentUser;

            if (currentUser != null)
            {
                // Format Role for display
                string displayRole = currentUser.VaiTro;
                switch (displayRole)
                {
                    case "HuanLuyenVien": displayRole = "Huấn Luyện Viên"; break;
                    case "Admin": displayRole = "Quản Trị Viên"; break;
                    case "Staff": displayRole = "Nhân Viên"; break;
                }
                
                // Display username and role
                lblUserName.Text = $"{currentUser.HoTen ?? currentUser.TenDangNhap}\n{displayRole}";

                // Load avatar if exists (wrapped in try-catch for safety if migration not run yet)
                try
                {
                    if (!string.IsNullOrEmpty(currentUser.AnhDaiDien) && System.IO.File.Exists(currentUser.AnhDaiDien))
                    {
                        try
                        {
                            pictureBoxUser.Image = Image.FromFile(currentUser.AnhDaiDien);
                            pictureBoxUser.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                        catch
                        {
                            // If error loading image, use default
                            LoadDefaultUserAvatar();
                        }
                    }
                    else
                    {
                        LoadDefaultUserAvatar();
                    }
                }
                catch
                {
                    // If AnhDaiDien property doesn't exist (migration not run), just use default
                    LoadDefaultUserAvatar();
                }
            }
            else
            {
                // Fallback if no user info available
                lblUserName.Text = "Guest";
                LoadDefaultUserAvatar();
            }
        }

        private void LoadDefaultUserAvatar()
        {
            // Create a simple default avatar
            Bitmap defaultImg = new Bitmap(63, 63);
            using (Graphics g = Graphics.FromImage(defaultImg))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(52, 73, 94));

                // Draw user icon
                using (Brush brush = new SolidBrush(Color.FromArgb(149, 165, 166)))
                {
                    // Head
                    g.FillEllipse(brush, 18, 10, 27, 27);
                    // Body
                    g.FillEllipse(brush, 10, 32, 43, 35);
                }
            }
            pictureBoxUser.Image = defaultImg;
            pictureBoxUser.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDashboard());
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoiVien());
        }



        private void btnTrainer_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHuanLuyenVien());
        }

        private bool _isSidebarExpanded = true;
        private const int ExpandedWidth = 220;
        private const int CollapsedWidth = 60;

        // Lưu text gốc của mỗi button để khôi phục khi expand
        private readonly System.Collections.Generic.Dictionary<string, string> _buttonTexts = new System.Collections.Generic.Dictionary<string, string>()
        {
            { "btnDashboard", "Trang Chủ" },
            { "btnMembers", "Hội Viên" },
            { "btnTrainer", "Huấn Luyện Viên" },
            { "btnPOS", "Đăng Ký" },
            { "btnGoiTap", "Gói Tập" },
            { "btnBaoCao", "Báo Cáo" },
            { "btnThietBi", "Thiết Bị" },
            { "btnCheckIn", "Check-In" },
            { "btnLogout", "Đăng Xuất" },
            { "btnQuanLyTK", "Tài Khoản" }
        };

        // Icon Mapping (Segoe MDL2 Assets)
        private const string Icon_Dashboard = "\uE80F"; // Home
        private const string Icon_Members = "\uE77B"; // Users
        private const string Icon_Trainer = "\uE779"; // Contact
        private const string Icon_POS = "\uE7BF"; // ShoppingCart
        private const string Icon_GoiTap = "\uE7B8"; // Package
        private const string Icon_BaoCao = "\uE9F9"; // BarChart
        private const string Icon_ThietBi = "\uE90F"; // Settings/Repair
        private const string Icon_CheckIn = "\uE762"; // CheckList
        private const string Icon_Logout = "\uE7E8"; // Power
        private const string Icon_Menu = "\uE700"; // GlobalNavButton

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Apply Modern Styling
            // InitializeModernLayout(); // Disabled for manual control

            // Setup Hamburger Button Icon
            btnMenu.Text = "";
            btnMenu.Image = CreateIconBitmap(Icon_Menu, UIStyles.TextSecondary, 20);
            btnMenu.ImageAlign = ContentAlignment.MiddleCenter;

            // Setup Sidebar Buttons
            UpdateButtonStyles();

            // Add Admin-only button for Account Management
            if (Session.CurrentVaiTro == "Admin")
            {
                Button btnQuanLyTK = new Button
                {
                    Name = "btnQuanLyTK",
                    Text = "  Tài Khoản",
                    Dock = DockStyle.Top,
                    Height = 55,
                    FlatStyle = FlatStyle.Flat,
                    Font = UIStyles.ButtonFont,
                    ForeColor = Color.FromArgb(255, 180, 0),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(20, 0, 0, 0),
                    Image = CreateIconBitmap("\uE77B", Color.FromArgb(255, 180, 0), 20),
                    ImageAlign = ContentAlignment.MiddleLeft,
                    TextImageRelation = TextImageRelation.ImageBeforeText
                };
                btnQuanLyTK.FlatAppearance.BorderSize = 0;

                btnQuanLyTK.Click += (s, ev) => OpenChildForm(new frmQuanLyTaiKhoan());
                pnlSidebar.Controls.Add(btnQuanLyTK);
                btnQuanLyTK.BringToFront();

                // Hook up hover effects
                btnQuanLyTK.MouseEnter += Btn_MouseEnter;
                btnQuanLyTK.MouseLeave += Btn_MouseLeave;
            }

            // --- TRAINER ROLE SPECIAL MENU ---
            if (Session.CurrentVaiTro == "HuanLuyenVien")
            {
                // 1. Hide Admin/Reception specific buttons
                btnMembers.Visible = false;
                btnPOS.Visible = false;
                btnGoiTap.Visible = false;
                btnBaoCao.Visible = false;
                btnThietBi.Visible = false;

                // 2. Create Trainer Schedule Button
                Button btnLichLamViec = new Button
                {
                    Name = "btnLichLamViec",
                    Text = "  Lịch Làm Việc",
                    Dock = DockStyle.Top,
                    Height = 55,
                    FlatStyle = FlatStyle.Flat,
                    Font = UIStyles.ButtonFont,
                    ForeColor = Color.FromArgb(74, 222, 128), // Emerald Green
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(20, 0, 0, 0),
                    Image = CreateIconBitmap("\uE787", Color.FromArgb(74, 222, 128), 20), // Calendar icon
                    ImageAlign = ContentAlignment.MiddleLeft,
                    TextImageRelation = TextImageRelation.ImageBeforeText
                };
                btnLichLamViec.FlatAppearance.BorderSize = 0;

                btnLichLamViec.Click += (s, ev) => OpenChildForm(new QLGYM.GUI.Trainer_Module.frmTrainerSchedule());
                pnlSidebar.Controls.Add(btnLichLamViec);
                btnLichLamViec.BringToFront();

                // Add hover effects
                btnLichLamViec.MouseEnter += Btn_MouseEnter;
                btnLichLamViec.MouseLeave += Btn_MouseLeave;

                // Update Dashboard for Trainer (Optional: could create a specific trainer dashboard later)
                lblTitle.Text = "LỊCH TRÌNH HUẤN LUYỆN VIÊN";
            }
        }

        private void InitializeModernLayout()
        {
            // Sidebar
            pnlSidebar.BackColor = UIStyles.PrimaryDark; // Deep Indigo
            pnlUser.BackColor = UIStyles.PrimaryDark;
            lblUserName.ForeColor = UIStyles.TextLight;
            lblUserName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Header - Clean White
            pnlHeader.BackColor = UIStyles.CardBg;
            lblTitle.ForeColor = UIStyles.Primary; // Brand Color Title
            lblTitle.Font = UIStyles.SubtitleFont;

            // Standardize Control Buttons in Header
            btnClose.ForeColor = UIStyles.TextSecondary;
            btnMaximize.ForeColor = UIStyles.TextSecondary;
            btnMinimize.ForeColor = UIStyles.TextSecondary;
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            _isSidebarExpanded = !_isSidebarExpanded;

            if (_isSidebarExpanded)
            {
                pnlSidebar.Width = ExpandedWidth;
                pnlUser.Visible = true;
            }
            else
            {
                pnlSidebar.Width = CollapsedWidth;
                pnlUser.Visible = false;
            }

            UpdateButtonStyles();
        }

        private void UpdateButtonStyles()
        {
            // Update all buttons in sidebar (including dynamic ones)
            foreach (Control c in pnlSidebar.Controls)
            {
                if (c is Button btn && c.Name != "btnMenu")
                {
                    ApplySidebarButtonStyle(btn);
                }
            }
        }

        private void ApplySidebarButtonStyle(Button btn)
        {
            // 1. Determine Colors based on button type
            Color baseColor = UIStyles.Surface; // Dark Grey (Matches Sidebar)
            Color hoverColor = UIStyles.Primary; // Electric Blue Hover
            Color foreColor = UIStyles.TextSecondary; // Gainsboro

            // Special handling for Admin Account button
            if (btn.Name == "btnQuanLyTK")
            {
                foreColor = Color.FromArgb(255, 180, 0); // Amber
            }

            // 2. Base Style
            btn.BackColor = baseColor;
            btn.ForeColor = foreColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular);
            btn.Height = 55;

            // 3. Alignment
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;

            // 4. Determine Icon
            string iconChar = "❓";
            if (btn.Name == "btnDashboard") iconChar = Icon_Dashboard;
            else if (btn.Name == "btnMembers") iconChar = Icon_Members;
            else if (btn.Name == "btnTrainer") iconChar = Icon_Trainer;
            else if (btn.Name == "btnPOS") iconChar = Icon_POS;
            else if (btn.Name == "btnGoiTap") iconChar = Icon_GoiTap;
            else if (btn.Name == "btnBaoCao") iconChar = Icon_BaoCao;
            else if (btn.Name == "btnThietBi") iconChar = Icon_ThietBi;
            else if (btn.Name == "btnCheckIn") iconChar = Icon_CheckIn;
            else if (btn.Name == "btnLogout") iconChar = Icon_Logout;
            else if (btn.Name == "btnQuanLyTK") iconChar = "\uE77B"; // UserShield

            // 5. Lấy text gốc từ dictionary
            string buttonText = "";
            if (_buttonTexts.ContainsKey(btn.Name))
            {
                buttonText = _buttonTexts[btn.Name];
            }

            // 6. Expanded vs Collapsed
            if (_isSidebarExpanded)
            {
                btn.Text = "  " + buttonText;
                // For Admin button, use Amber icon
                Color iconColor = (btn.Name == "btnQuanLyTK") ? foreColor : Color.FromArgb(199, 210, 254);
                btn.Image = CreateIconBitmap(iconChar, iconColor, 22);

                btn.Padding = new Padding(20, 0, 0, 0);
                btn.Width = ExpandedWidth;
            }
            else
            {
                btn.Text = "";
                // Icon only
                Color iconColor = (btn.Name == "btnQuanLyTK") ? foreColor : Color.White;
                btn.Image = CreateIconBitmap(iconChar, iconColor, 24);

                btn.ImageAlign = ContentAlignment.MiddleCenter;
                btn.Padding = new Padding(0);
                btn.Width = CollapsedWidth;
            }

            // 7. Events
            btn.MouseEnter -= Btn_MouseEnter;
            btn.MouseLeave -= Btn_MouseLeave;
            btn.MouseEnter += Btn_MouseEnter;
            btn.MouseLeave += Btn_MouseLeave;
        }

        private void Btn_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = UIStyles.Primary; // Electric Blue highlight
                btn.Cursor = Cursors.Hand;
            }
        }

        private void Btn_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = UIStyles.Surface; // Return to Dark Grey
                btn.Cursor = Cursors.Default;
            }
        }

        private Bitmap CreateIconBitmap(string iconChar, Color color, int size)
        {
            // Create a bitmap to draw the icon
            Bitmap bmp = new Bitmap(size + 10, size + 10); // Add padding
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Smooth rendering
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                // Segoe MDL2 Assets is built-in Win10/11
                using (Font font = new Font("Segoe MDL2 Assets", size * 0.75f, FontStyle.Regular))
                using (Brush brush = new SolidBrush(color))
                {
                    // Center the character
                    SizeF stringSize = g.MeasureString(iconChar, font);
                    float x = (bmp.Width - stringSize.Width) / 2;
                    float y = (bmp.Height - stringSize.Height) / 2;

                    g.DrawString(iconChar, font, brush, x, y);
                }
            }
            return bmp;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }

        }

        private void btnCloseApp_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                this.btnMaximize.Text = "\uE922"; // Restore icon (Box)
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                this.btnMaximize.Text = "\uE923"; // Maximize icon (Double Box)
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }


        private void OpenChildForm(Form childForm)
        {
            // Clear previous form
            if (pnlContent.Controls.Count > 0)
            {
                if (pnlContent.Controls[0] is Form oldForm)
                {
                    oldForm.Visible = false;
                    oldForm.Close();
                }
            }

            pnlContent.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Start with full opacity (no fade for performance)
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.Show();
        }

        private void btnMembers_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoiVien());
        }

        private void btnTrainer_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmHuanLuyenVien());
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDangKyDichVu());
        }

        private void btnGoiTap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmGoiTap());
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Operations.frmBaoCao());
        }

        private void btnThietBi_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Asset_Module.frmThietBi());
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Operations.frmCheckIn());
        }

        private void pictureBoxUser_Click(object sender, EventArgs e)
        {

        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }
    }
}
