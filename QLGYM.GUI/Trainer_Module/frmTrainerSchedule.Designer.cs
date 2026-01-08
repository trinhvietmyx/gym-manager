namespace QLGYM.GUI.Trainer_Module
{
    partial class frmTrainerSchedule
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnNextMonth = new System.Windows.Forms.Button();
            this.btnPrevMonth = new System.Windows.Forms.Button();
            this.lblMonthYear = new System.Windows.Forms.Label();
            this.pnlCalendarContainer = new System.Windows.Forms.Panel();
            this.pnlCalendar = new System.Windows.Forms.Panel();
            this.pnlDayHeaders = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlCalendarContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.btnToday);
            this.pnlHeader.Controls.Add(this.btnNextMonth);
            this.pnlHeader.Controls.Add(this.btnPrevMonth);
            this.pnlHeader.Controls.Add(this.lblMonthYear);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnToday
            // 
            this.btnToday.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnToday.Location = new System.Drawing.Point(540, 20);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(100, 40);
            this.btnToday.TabIndex = 3;
            this.btnToday.Text = "Hôm Nay";
            this.btnToday.UseVisualStyleBackColor = true;
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);
            // 
            // btnNextMonth
            // 
            this.btnNextMonth.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnNextMonth.Location = new System.Drawing.Point(480, 20);
            this.btnNextMonth.Name = "btnNextMonth";
            this.btnNextMonth.Size = new System.Drawing.Size(50, 40);
            this.btnNextMonth.TabIndex = 2;
            this.btnNextMonth.Text = "→";
            this.btnNextMonth.UseVisualStyleBackColor = true;
            this.btnNextMonth.Click += new System.EventHandler(this.btnNextMonth_Click);
            // 
            // btnPrevMonth
            // 
            this.btnPrevMonth.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnPrevMonth.Location = new System.Drawing.Point(360, 20);
            this.btnPrevMonth.Name = "btnPrevMonth";
            this.btnPrevMonth.Size = new System.Drawing.Size(50, 40);
            this.btnPrevMonth.TabIndex = 1;
            this.btnPrevMonth.Text = "←";
            this.btnPrevMonth.UseVisualStyleBackColor = true;
            this.btnPrevMonth.Click += new System.EventHandler(this.btnPrevMonth_Click);
            // 
            // lblMonthYear
            // 
            this.lblMonthYear.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblMonthYear.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMonthYear.Location = new System.Drawing.Point(420, 20);
            this.lblMonthYear.Name = "lblMonthYear";
            this.lblMonthYear.Size = new System.Drawing.Size(200, 40);
            this.lblMonthYear.TabIndex = 0;
            this.lblMonthYear.Text = "Tháng";
            this.lblMonthYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMonthYear.Visible = false;
            // 
            // pnlCalendarContainer
            // 
            this.pnlCalendarContainer.BackColor = System.Drawing.Color.White;
            this.pnlCalendarContainer.Controls.Add(this.pnlCalendar);
            this.pnlCalendarContainer.Controls.Add(this.pnlDayHeaders);
            this.pnlCalendarContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCalendarContainer.Location = new System.Drawing.Point(0, 80);
            this.pnlCalendarContainer.Name = "pnlCalendarContainer";
            this.pnlCalendarContainer.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCalendarContainer.Size = new System.Drawing.Size(1000, 620);
            this.pnlCalendarContainer.TabIndex = 1;
            // 
            // pnlCalendar
            // 
            this.pnlCalendar.BackColor = System.Drawing.Color.White;
            this.pnlCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCalendar.Location = new System.Drawing.Point(10, 50);
            this.pnlCalendar.Name = "pnlCalendar";
            this.pnlCalendar.Size = new System.Drawing.Size(980, 560);
            this.pnlCalendar.TabIndex = 1;
            // 
            // pnlDayHeaders
            // 
            this.pnlDayHeaders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.pnlDayHeaders.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDayHeaders.Location = new System.Drawing.Point(10, 10);
            this.pnlDayHeaders.Name = "pnlDayHeaders";
            this.pnlDayHeaders.Size = new System.Drawing.Size(980, 40);
            this.pnlDayHeaders.TabIndex = 0;
            // 
            // frmTrainerSchedule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pnlCalendarContainer);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmTrainerSchedule";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lịch Tập Tháng";
            this.Load += new System.EventHandler(this.frmTrainerSchedule_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlCalendarContainer.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMonthYear;
        private System.Windows.Forms.Button btnPrevMonth;
        private System.Windows.Forms.Button btnNextMonth;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Panel pnlCalendarContainer;
        private System.Windows.Forms.Panel pnlDayHeaders;
        private System.Windows.Forms.Panel pnlCalendar;
    }
}
