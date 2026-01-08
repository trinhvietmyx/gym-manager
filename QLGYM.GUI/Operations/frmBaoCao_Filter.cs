using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QLGYM.GUI.Operations
{
    public partial class frmBaoCao_Filter : Form
    {
        // Drag Form Logic
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        // Output Properties
        public int SelectedYear { get; private set; }
        public DateTime SelectedFrom { get; private set; }
        public DateTime SelectedTo { get; private set; }

        public frmBaoCao_Filter(int currentYear, DateTime from, DateTime to)
        {
            InitializeComponent();
            
            // Populate Years
            int thisYear = DateTime.Now.Year;
            for (int i = thisYear; i >= thisYear - 10; i--)
            {
                cboYear.Items.Add(i);
            }

            // Set Initial Values
            if (cboYear.Items.Contains(currentYear))
                cboYear.SelectedItem = currentYear;
            else
                cboYear.SelectedIndex = 0;

            dtpFrom.Value = from;
            dtpTo.Value = to;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            // Gradient Background for Header - Đen sang Xám
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.pnlHeader.ClientRectangle,
                Color.FromArgb(30, 30, 30),   // Đen
                Color.FromArgb(80, 80, 80),   // Xám
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, this.pnlHeader.ClientRectangle);
            }
        }

        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Reset to current year
            cboYear.SelectedItem = DateTime.Now.Year;
            dtpFrom.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpTo.Value = DateTime.Now;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Validation
            if (dtpFrom.Value > dtpTo.Value)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Set Output
            if (cboYear.SelectedItem != null)
                SelectedYear = (int)cboYear.SelectedItem;
            else
                SelectedYear = DateTime.Now.Year;

            SelectedFrom = dtpFrom.Value;
            SelectedTo = dtpTo.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Auto update dates when year changes (optional UX improvement)
            if (cboYear.SelectedItem is int year)
            {
                // If the selected year is NOT the current custom range year part, update range
                if (dtpFrom.Value.Year != year)
                {
                    dtpFrom.Value = new DateTime(year, 1, 1);
                    dtpTo.Value = new DateTime(year, 12, 31);
                    if (dtpTo.Value > DateTime.Now) dtpTo.Value = DateTime.Now; // Cap at today
                }
            }
        }
    }
}
