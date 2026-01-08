using QLGYM.GUI.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLGYM.GUI.Controls
{
    public partial class PaginationControl : UserControl
    {
        public event EventHandler PageChanged;
        public PaginationHelper Helper { get; private set; }

        public PaginationControl()
        {
            InitializeComponent();
            Helper = new PaginationHelper(15); // Default 15 rows per page
            UpdateUI();
        }

        public void Initialize(int totalRecords, int pageSize = 15)
        {
            Helper.PageSize = pageSize;
            Helper.TotalRecords = totalRecords;
            Helper.ResetToFirstPage();
            UpdateUI();
        }

        public void UpdateTotalRecords(int totalRecords)
        {
            Helper.TotalRecords = totalRecords;
            UpdateUI();
        }

        private void UpdateUI()
        {
            // Update buttons state
            btnFirst.Enabled = Helper.CanGoFirst;
            btnPrev.Enabled = Helper.CanGoPrevious;
            btnNext.Enabled = Helper.CanGoNext;
            btnLast.Enabled = Helper.CanGoLast;

            // Visual feedback for disabled state
            SetButtonStyle(btnFirst, Helper.CanGoFirst);
            SetButtonStyle(btnPrev, Helper.CanGoPrevious);
            SetButtonStyle(btnNext, Helper.CanGoNext);
            SetButtonStyle(btnLast, Helper.CanGoLast);

            // Update page info
            lblPageInfo.Text = Helper.GetPageInfo();
        }

        private void SetButtonStyle(Button btn, bool enabled)
        {
            if (enabled)
            {
                btn.BackColor = UIStyles.Primary; // Use Indigo instead of legacy dark blue
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = Color.FromArgb(128, 128, 128);
                btn.ForeColor = Color.FromArgb(200, 200, 200);
            }
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            Helper.FirstPage();
            UpdateUI();
            OnPageChanged();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            Helper.PreviousPage();
            UpdateUI();
            OnPageChanged();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Helper.NextPage();
            UpdateUI();
            OnPageChanged();
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            Helper.LastPage();
            UpdateUI();
            OnPageChanged();
        }

        protected virtual void OnPageChanged()
        {
            PageChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
