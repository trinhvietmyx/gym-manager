using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QLGYM.GUI.Controls
{
    /// <summary>
    /// Loading overlay control with spinning animation
    /// </summary>
    public class LoadingOverlay : Control
    {
        private Timer _animationTimer;
        private int _angle = 0;
        private string _message = "Đang tải...";

        public string Message
        {
            get => _message;
            set { _message = value; Invalidate(); }
        }

        public LoadingOverlay()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.UserPaint, true);

            BackColor = Color.FromArgb(180, 0, 0, 0);
            Visible = false;

            _animationTimer = new Timer();
            _animationTimer.Interval = 50;
            _animationTimer.Tick += (s, e) =>
            {
                _angle = (_angle + 30) % 360;
                Invalidate();
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Center point
            int centerX = Width / 2;
            int centerY = Height / 2;

            // Draw spinning circle
            int radius = 30;
            int thickness = 4;

            using (Pen pen = new Pen(Color.FromArgb(100, 255, 255, 255), thickness))
            {
                g.DrawArc(pen, centerX - radius, centerY - radius - 20, radius * 2, radius * 2, 0, 360);
            }

            using (Pen pen = new Pen(Color.FromArgb(33, 150, 243), thickness))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawArc(pen, centerX - radius, centerY - radius - 20, radius * 2, radius * 2, _angle, 90);
            }

            // Draw message
            using (Font font = new Font("Segoe UI", 11, FontStyle.Regular))
            using (Brush brush = new SolidBrush(Color.White))
            {
                SizeF textSize = g.MeasureString(_message, font);
                g.DrawString(_message, font, brush, centerX - textSize.Width / 2, centerY + radius);
            }
        }

        public void Show(Control parent, string message = "Đang tải...")
        {
            if (parent == null) return;

            _message = message;
            this.Size = parent.ClientSize;
            this.Location = new Point(0, 0);

            if (!parent.Controls.Contains(this))
            {
                parent.Controls.Add(this);
            }

            this.BringToFront();
            this.Visible = true;
            _animationTimer.Start();
            Application.DoEvents();
        }

        public void CloseOverlay ()
        {
            //_animationTimer.Stop();
            //this.Visible = false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animationTimer?.Stop();
                _animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
