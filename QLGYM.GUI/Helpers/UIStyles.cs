using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QLGYM.GUI.Helpers
{
    /// <summary>
    /// Centralized UI styling helper for consistent look and feel
    /// </summary>
    public static class UIStyles
    {
        #region Color Palette (Gym Deep - Dark Mode)

        // Primary Brand Colors (Electric Blue & Red)
        public static readonly Color Primary = Color.FromArgb(62, 123, 250);       // Electric Blue (#3E7BFA)
        public static readonly Color PrimaryDark = Color.FromArgb(40, 90, 200);    // Darker Blue
        public static readonly Color PrimaryLight = Color.FromArgb(100, 160, 255); // Lighter Blue

        // Neutral / Backgrounds
        public static readonly Color BackGround = Color.FromArgb(30, 30, 30);      // Deep Charcoal (#1E1E1E)
        public static readonly Color LightBg = BackGround;                          // Alias
        public static readonly Color CardBg = Color.FromArgb(45, 45, 48);          // Lighter Charcoal (#2D2D30)
        public static readonly Color Surface = Color.FromArgb(37, 37, 38);         // Dark Grey (#252526) for Sidebar

        // Text Colors
        public static readonly Color TextPrimary = Color.White;                     // White headings
        public static readonly Color TextSecondary = Color.Gainsboro;               // Light Grey body
        public static readonly Color TextMuted = Color.Gray;                        // Muted text
        public static readonly Color TextLight = Color.White;
        public static readonly Color TextDark = TextPrimary;                        // Alias

        // Functional/Status Colors
        public static readonly Color Success = Color.FromArgb(46, 204, 113);       // Emerald
        public static readonly Color Warning = Color.FromArgb(241, 196, 15);       // Amber
        public static readonly Color Danger = Color.Tomato;                         // Tomato Red
        public static readonly Color Info = Color.FromArgb(52, 152, 219);          // Blue

        // Additional Accents
        public static readonly Color BorderColor = Color.FromArgb(60, 60, 60);     // Dark Borders

        #endregion

        #region Fonts (Modern Hierarchy)

        public static readonly Font TitleFont = new Font("Segoe UI", 20F, FontStyle.Bold);       // Page Titles
        public static readonly Font SubtitleFont = new Font("Segoe UI", 16F, FontStyle.Bold);    // Section Headers (WinForms doesn't have Semibold enum, use Bold)
        public static readonly Font HeaderFont = new Font("Segoe UI", 11F, FontStyle.Bold);      // Column Headers
        public static readonly Font BodyFont = new Font("Segoe UI", 10F, FontStyle.Regular);     // Standard Text
        public static readonly Font SmallFont = new Font("Segoe UI", 9F, FontStyle.Regular);     // Captions
        public static readonly Font ButtonFont = new Font("Segoe UI", 10F, FontStyle.Bold);      // Buttons

        #endregion

        #region Button Styling (Rounded & Soft)

        public static void StylePrimaryButton(Button btn, string icon = "")
        {
            SetupBaseButton(btn);
            btn.BackColor = Primary;
            btn.ForeColor = TextLight;
            if (!string.IsNullOrEmpty(icon)) btn.Text = icon + " " + btn.Text;
            AddButtonHoverEffect(btn, Primary, PrimaryDark);
        }

        public static void StyleSuccessButton(Button btn, string icon = "")
        {
            SetupBaseButton(btn);
            btn.BackColor = Success;
            btn.ForeColor = TextLight;
            if (!string.IsNullOrEmpty(icon)) btn.Text = icon + " " + btn.Text;
            AddButtonHoverEffect(btn, Success, Color.FromArgb(5, 150, 105));
        }

        public static void StyleDangerButton(Button btn, string icon = "")
        {
            SetupBaseButton(btn);
            btn.BackColor = Danger;
            btn.ForeColor = TextLight;
            if (!string.IsNullOrEmpty(icon)) btn.Text = icon + " " + btn.Text;
            AddButtonHoverEffect(btn, Danger, Color.FromArgb(220, 38, 38));
        }
        
        public static void StyleWarningButton(Button btn, string icon = "")
        {
            SetupBaseButton(btn);
            btn.BackColor = Warning;
            btn.ForeColor = TextLight;
            if (!string.IsNullOrEmpty(icon)) btn.Text = icon + " " + btn.Text;
            AddButtonHoverEffect(btn, Warning, Color.FromArgb(217, 119, 6));
        }

        private static void SetupBaseButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = ButtonFont;
            btn.Cursor = Cursors.Hand;
            btn.Height = 40; // Standard modern button height
            btn.Padding = new Padding(15, 0, 15, 0);
        }

        public static void AddButtonHoverEffect(Button btn, Color normal, Color hover)
        {
            btn.MouseEnter -= Button_MouseEnter;
            btn.MouseLeave -= Button_MouseLeave;
            btn.Tag = new Color[] { normal, hover };
            btn.MouseEnter += Button_MouseEnter;
            btn.MouseLeave += Button_MouseLeave;
        }

        private static void Button_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Color[] colors) btn.BackColor = colors[1];
        }

        private static void Button_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Color[] colors) btn.BackColor = colors[0];
        }

        #endregion

        #region DataGridView Styling (Clean & Minimalist)

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BorderColor; // Subtle horizontal lines only

            // Headers
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); // Light Gray
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black; // Dark Text for visibility
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 10, 12, 10);
            dgv.ColumnHeadersHeight = 50;
            dgv.EnableHeadersVisualStyles = false;

            // Rows
            dgv.RowTemplate.Height = 55; // Spacious rows
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50); // Dark Grey Text
            dgv.DefaultCellStyle.Font = BodyFont;
            dgv.DefaultCellStyle.Padding = new Padding(12, 5, 12, 5);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 255); // Very Light Indigo
            dgv.DefaultCellStyle.SelectionForeColor = Primary; // Highlight text with primary color

            // Settings
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.White; // Clean look (no zebra by default or very subtle)
        }
        
        // Removed StyleDarkDataGridView to enforce consistency
        
        #endregion

        #region Panel & Card Styling (Clean Surfaces)

        public static void StyleCard(Panel panel)
        {
            panel.BackColor = CardBg;
            panel.Padding = new Padding(20);
            // In WinForms, we can simulates a subtle border or shadow 
            // by nesting panels or using Paint event, but for now we keep it clean.
            // A simple way is to use a 1px border.
            panel.Paint -= Panel_PaintBorder;
            panel.Paint += Panel_PaintBorder;
        }

        private static void Panel_PaintBorder(object sender, PaintEventArgs e)
        {
            if (sender is Panel p)
            {
                // Draw a subtle border
                using (Pen pen = new Pen(BorderColor, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                }
            }
        }

        #endregion

        #region TextBox Styling (Modern Input)

        public static void StyleTextBox(TextBox txt)
        {
            txt.Font = BodyFont;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Surface; // Dark Grey input
            txt.ForeColor = TextPrimary; // White text
            // Add padding cheat: Embed TextBox inside a Panel if needed, but for raw TextBox:
            // Just ensure consistent font.
        }

        public static void AddPlaceholder(TextBox txt, string placeholder)
        {
            txt.Text = placeholder;
            txt.ForeColor = TextMuted;
            txt.Tag = placeholder;

            txt.Enter += (s, e) => {
                if (txt.Text == (string)txt.Tag)
                {
                    txt.Text = "";
                    txt.ForeColor = TextPrimary;
                }
            };

            txt.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = (string)txt.Tag;
                    txt.ForeColor = TextMuted;
                }
            };
        }

        #endregion

        #region Form Styling

        /// <summary>
        /// Apply base styling to a form
        /// </summary>
        public static void StyleForm(Form form)
        {
            form.BackColor = LightBg;
            form.Font = BodyFont;
        }

        #endregion

        #region Icons (Emoji-based)

        public static class Icons
        {
            // Navigation
            public const string Home = "🏠";
            public const string Settings = "⚙️";
            public const string Menu = "☰";

            // Actions
            public const string Add = "➕";
            public const string Edit = "✏️";
            public const string Delete = "🗑️";
            public const string Save = "💾";
            public const string Cancel = "❌";
            public const string Search = "🔍";
            public const string Filter = "🔧";
            public const string Export = "📊";
            public const string Print = "🖨️";
            public const string Refresh = "🔄";

            // Status
            public const string Success = "✅";
            public const string Warning = "⚠️";
            public const string Error = "❌";
            public const string Info = "ℹ️";

            // Business
            public const string Member = "👥";
            public const string Trainer = "🏋️";
            public const string Equipment = "🔧";
            public const string Package = "📦";
            public const string Money = "💰";
            public const string Calendar = "📅";
            public const string CheckIn = "📋";
            public const string Report = "📈";
            public const string Birthday = "🎂";
            public const string VIP = "⭐";
        }

        #endregion

        #region Animations

        /// <summary>
        /// Fade in effect for a control
        /// </summary>
        public static void FadeIn(Control control, int durationMs = 300)
        {
            Timer timer = new Timer();
            timer.Interval = 20;
            double step = 1.0 / (durationMs / 20.0);
            double opacity = 0;

            control.Visible = true;
            
            timer.Tick += (s, e) => {
                opacity += step;
                if (opacity >= 1)
                {
                    opacity = 1;
                    timer.Stop();
                    timer.Dispose();
                }

                // For forms only
                if (control is Form form)
                {
                    form.Opacity = opacity;
                }
            };

            if (control is Form f) f.Opacity = 0;
            timer.Start();
        }

        /// <summary>
        /// Show a toast notification
        /// </summary>
        public static void ShowToast(Form parent, string message, Color bgColor, int durationMs = 2000)
        {
            Panel toast = new Panel
            {
                BackColor = bgColor,
                Size = new Size(300, 50),
                Location = new Point((parent.Width - 300) / 2, parent.Height - 80)
            };

            Label lbl = new Label
            {
                Text = message,
                ForeColor = Color.White,
                Font = BodyFont,
                AutoSize = false,
                Size = toast.Size,
                TextAlign = ContentAlignment.MiddleCenter
            };

            toast.Controls.Add(lbl);
            parent.Controls.Add(toast);
            toast.BringToFront();

            Timer timer = new Timer { Interval = durationMs };
            timer.Tick += (s, e) => {
                parent.Controls.Remove(toast);
                toast.Dispose();
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        public static void ShowSuccessToast(Form parent, string message) 
            => ShowToast(parent, Icons.Success + " " + message, Success);

        public static void ShowErrorToast(Form parent, string message)
            => ShowToast(parent, Icons.Error + " " + message, Danger);

        public static void ShowWarningToast(Form parent, string message)
            => ShowToast(parent, Icons.Warning + " " + message, Warning);

        #endregion

        #region Session Styling (Gradient & Hover Effects)

        /// <summary>
        /// Premium gradient colors for training sessions
        /// </summary>
        public static class SessionColors
        {
            // VIP/Premium - Red-Orange gradient
            public static readonly Color VIPStart = Color.FromArgb(231, 76, 60);     // Red
            public static readonly Color VIPEnd = Color.FromArgb(255, 107, 107);     // Light Red

            // Pro - Blue-Purple gradient
            public static readonly Color ProStart = Color.FromArgb(52, 152, 219);    // Blue
            public static readonly Color ProEnd = Color.FromArgb(108, 92, 231);      // Purple

            // Yoga/Wellness - Green-Teal gradient
            public static readonly Color YogaStart = Color.FromArgb(46, 204, 113);   // Green
            public static readonly Color YogaEnd = Color.FromArgb(26, 188, 156);     // Teal

            // Basic/Standard - Gray-Blue gradient
            public static readonly Color BasicStart = Color.FromArgb(149, 165, 166);  // Gray
            public static readonly Color BasicEnd = Color.FromArgb(127, 140, 141);    // Dark Gray
        }

        /// <summary>
        /// Apply gradient background to a label/panel
        /// </summary>
        public static void ApplyGradientBackground(Control control, Color startColor, Color endColor)
        {
            // Remove previous handler if any
            control.Paint -= Control_PaintGradient;
            
            // Store gradient colors in a wrapper to avoid Tag conflicts
            var gradientData = new GradientData { StartColor = startColor, EndColor = endColor };
            control.Tag = gradientData;
            
            // Add paint handler
            control.Paint += Control_PaintGradient;
            
            // Force repaint
            control.Invalidate();
        }

        private class GradientData
        {
            public Color StartColor { get; set; }
            public Color EndColor { get; set; }
        }

        private static void Control_PaintGradient(object sender, PaintEventArgs e)
        {
            if (sender is Control ctrl && ctrl.Tag is GradientData gradientData)
            {
                // Draw gradient background
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    ctrl.ClientRectangle,
                    gradientData.StartColor,
                    gradientData.EndColor,
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(brush, ctrl.ClientRectangle);
                }

                // Redraw text if it's a label
                if (ctrl is Label lbl)
                {
                    TextRenderer.DrawText(
                        e.Graphics,
                        lbl.Text,
                        lbl.Font,
                        ctrl.ClientRectangle,
                        lbl.ForeColor,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.WordBreak
                    );
                }
            }
        }

        /// <summary>
        /// Add hover effect with scale and shadow
        /// </summary>
        public static void AddSessionHoverEffect(Control control)
        {
            Size originalSize = control.Size;
            Point originalLocation = control.Location;

            control.MouseEnter += (s, e) =>
            {
                // Scale up slightly
                control.Size = new Size(
                    (int)(originalSize.Width * 1.02),
                    (int)(originalSize.Height * 1.05)
                );
                control.Location = new Point(
                    originalLocation.X - 1,
                    originalLocation.Y - 1
                );
                control.Cursor = Cursors.Hand;
            };

            control.MouseLeave += (s, e) =>
            {
                // Reset to original size
                control.Size = originalSize;
                control.Location = originalLocation;
            };
        }

        /// <summary>
        /// Create a tooltip for session details
        /// </summary>
        public static ToolTip CreateSessionTooltip(string title, string time, string package, string notes = "")
        {
            ToolTip tooltip = new ToolTip
            {
                IsBalloon = false,
                UseAnimation = true,
                UseFading = true,
                InitialDelay = 300,
                AutoPopDelay = 5000,
                BackColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.White
            };

            string tooltipText = $"👤 {title}\n⏰ {time}\n📦 {package}";
            if (!string.IsNullOrEmpty(notes))
            {
                tooltipText += $"\n📝 {notes}";
            }

            return tooltip;
        }

        /// <summary>
        /// Animate panel slide (for month transitions)
        /// </summary>
        public static void SlidePanel(Panel panel, bool slideRight, int durationMs = 300)
        {
            int startX = panel.Location.X;
            int endX = slideRight ? startX + panel.Width : startX - panel.Width;
            int steps = durationMs / 20;
            int stepSize = (endX - startX) / steps;
            int currentStep = 0;

            Timer timer = new Timer { Interval = 20 };
            timer.Tick += (s, e) =>
            {
                currentStep++;
                panel.Location = new Point(startX + (stepSize * currentStep), panel.Location.Y);

                if (currentStep >= steps)
                {
                    panel.Location = new Point(endX, panel.Location.Y);
                    timer.Stop();
                    timer.Dispose();
                }
            };
            timer.Start();
        }

        #endregion
    }
}
