namespace QLGYM.GUI.Member_Module
{
    partial class frmHoiVien_Details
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

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlMemberInfo = new System.Windows.Forms.Panel();
            this.lblMemberName = new System.Windows.Forms.Label();
            this.lblMemberPhone = new System.Windows.Forms.Label();
            this.lblMemberEmail = new System.Windows.Forms.Label();
            this.lblMemberStatus = new System.Windows.Forms.Label();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.lblTotalRegs = new System.Windows.Forms.Label();
            this.lblActivePackages = new System.Windows.Forms.Label();
            this.lblTotalSpent = new System.Windows.Forms.Label();
            this.pnlRegistrations = new System.Windows.Forms.Panel();
            this.dgvRegistrations = new System.Windows.Forms.DataGridView();
            this.lblRegistrationsTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlMemberInfo.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlRegistrations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistrations)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            // SYNC: Dark Header (#2D2D30)
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CHI TIẾT HỘI VIÊN";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(920, 15);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(60, 30);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "ĐÓNG";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlMemberInfo
            // 
            // SYNC: White Card
            this.pnlMemberInfo.BackColor = System.Drawing.Color.White;
            this.pnlMemberInfo.Controls.Add(this.lblMemberStatus);
            this.pnlMemberInfo.Controls.Add(this.lblMemberEmail);
            this.pnlMemberInfo.Controls.Add(this.lblMemberPhone);
            this.pnlMemberInfo.Controls.Add(this.lblMemberName);
            this.pnlMemberInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMemberInfo.Location = new System.Drawing.Point(0, 60);
            this.pnlMemberInfo.Name = "pnlMemberInfo";
            this.pnlMemberInfo.Padding = new System.Windows.Forms.Padding(20);
            this.pnlMemberInfo.Size = new System.Drawing.Size(1000, 100);
            this.pnlMemberInfo.TabIndex = 1;
            // 
            // lblMemberName
            // 
            this.lblMemberName.AutoSize = true;
            this.lblMemberName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            // SYNC: Electric Blue for Name to make it pop
            this.lblMemberName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(123)))), ((int)(((byte)(250)))));
            this.lblMemberName.Location = new System.Drawing.Point(20, 20);
            this.lblMemberName.Name = "lblMemberName";
            this.lblMemberName.Size = new System.Drawing.Size(183, 25);
            this.lblMemberName.TabIndex = 0;
            this.lblMemberName.Text = "Tên: Nguyễn Văn A";
            // 
            // lblMemberPhone
            // 
            this.lblMemberPhone.AutoSize = true;
            this.lblMemberPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            // SYNC: Dark Grey Text
            this.lblMemberPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblMemberPhone.Location = new System.Drawing.Point(20, 50);
            this.lblMemberPhone.Name = "lblMemberPhone";
            this.lblMemberPhone.Size = new System.Drawing.Size(120, 19);
            this.lblMemberPhone.TabIndex = 1;
            this.lblMemberPhone.Text = "SĐT: 0123456789";
            // 
            // lblMemberEmail
            // 
            this.lblMemberEmail.AutoSize = true;
            this.lblMemberEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            // SYNC: Dark Grey Text
            this.lblMemberEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblMemberEmail.Location = new System.Drawing.Point(250, 50);
            this.lblMemberEmail.Name = "lblMemberEmail";
            this.lblMemberEmail.Size = new System.Drawing.Size(180, 19);
            this.lblMemberEmail.TabIndex = 2;
            this.lblMemberEmail.Text = "Email: example@gmail.com";
            // 
            // lblMemberStatus
            // 
            this.lblMemberStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMemberStatus.AutoSize = true;
            this.lblMemberStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMemberStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblMemberStatus.Location = new System.Drawing.Point(850, 20);
            this.lblMemberStatus.Name = "lblMemberStatus";
            this.lblMemberStatus.Size = new System.Drawing.Size(130, 20);
            this.lblMemberStatus.TabIndex = 3;
            this.lblMemberStatus.Text = "● HOẠT ĐỘNG";
            // 
            // pnlStats
            // 
            // SYNC: White Card
            this.pnlStats.BackColor = System.Drawing.Color.White;
            this.pnlStats.Controls.Add(this.lblTotalSpent);
            this.pnlStats.Controls.Add(this.lblActivePackages);
            this.pnlStats.Controls.Add(this.lblTotalRegs);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStats.Location = new System.Drawing.Point(0, 160);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlStats.Size = new System.Drawing.Size(1000, 60);
            this.pnlStats.TabIndex = 2;
            // 
            // lblTotalRegs
            // 
            this.lblTotalRegs.AutoSize = true;
            this.lblTotalRegs.Font = new System.Drawing.Font("Segoe UI", 10F);
            // SYNC: Dark Text
            this.lblTotalRegs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTotalRegs.Location = new System.Drawing.Point(20, 20);
            this.lblTotalRegs.Name = "lblTotalRegs";
            this.lblTotalRegs.Size = new System.Drawing.Size(150, 19);
            this.lblTotalRegs.TabIndex = 0;
            this.lblTotalRegs.Text = "📋 Tổng đăng ký: 0";
            // 
            // lblActivePackages
            // 
            this.lblActivePackages.AutoSize = true;
            this.lblActivePackages.Font = new System.Drawing.Font("Segoe UI", 10F);
            // SYNC: Dark Text
            this.lblActivePackages.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblActivePackages.Location = new System.Drawing.Point(250, 20);
            this.lblActivePackages.Name = "lblActivePackages";
            this.lblActivePackages.Size = new System.Drawing.Size(180, 19);
            this.lblActivePackages.TabIndex = 1;
            this.lblActivePackages.Text = "✓ Gói đang hoạt động: 0";
            // 
            // lblTotalSpent
            // 
            this.lblTotalSpent.AutoSize = true;
            this.lblTotalSpent.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            // SYNC: Green for Money remains good
            this.lblTotalSpent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblTotalSpent.Location = new System.Drawing.Point(500, 20);
            this.lblTotalSpent.Name = "lblTotalSpent";
            this.lblTotalSpent.Size = new System.Drawing.Size(150, 19);
            this.lblTotalSpent.TabIndex = 2;
            this.lblTotalSpent.Text = "💰 Tổng chi tiêu: 0đ";
            // 
            // pnlRegistrations
            // 
            // SYNC: White Card Background
            this.pnlRegistrations.BackColor = System.Drawing.Color.White;
            this.pnlRegistrations.Controls.Add(this.dgvRegistrations);
            this.pnlRegistrations.Controls.Add(this.lblRegistrationsTitle);
            this.pnlRegistrations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRegistrations.Location = new System.Drawing.Point(0, 220);
            this.pnlRegistrations.Name = "pnlRegistrations";
            this.pnlRegistrations.Padding = new System.Windows.Forms.Padding(20);
            this.pnlRegistrations.Size = new System.Drawing.Size(1000, 380);
            this.pnlRegistrations.TabIndex = 3;
            // dgvRegistrations
            // 
            this.dgvRegistrations.AllowUserToAddRows = false;
            this.dgvRegistrations.AllowUserToDeleteRows = false;
            this.dgvRegistrations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRegistrations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRegistrations.BackgroundColor = System.Drawing.Color.White;
            this.dgvRegistrations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRegistrations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRegistrations.Location = new System.Drawing.Point(20, 50);
            this.dgvRegistrations.Name = "dgvRegistrations";
            this.dgvRegistrations.ReadOnly = true;
            this.dgvRegistrations.AllowUserToResizeRows = false;
            this.dgvRegistrations.RowHeadersVisible = false;
            this.dgvRegistrations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRegistrations.Size = new System.Drawing.Size(960, 310);
            this.dgvRegistrations.TabIndex = 1;
            // 
            // lblRegistrationsTitle
            // 
            this.lblRegistrationsTitle.AutoSize = true;
            this.lblRegistrationsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            // SYNC: Electric Blue Section Title
            this.lblRegistrationsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(123)))), ((int)(((byte)(250)))));
            this.lblRegistrationsTitle.Location = new System.Drawing.Point(20, 20);
            this.lblRegistrationsTitle.Name = "lblRegistrationsTitle";
            this.lblRegistrationsTitle.Size = new System.Drawing.Size(180, 20);
            this.lblRegistrationsTitle.TabIndex = 0;
            this.lblRegistrationsTitle.Text = "LỊCH SỬ ĐĂNG KÝ";
            // 
            // frmHoiVien_Details
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            // SYNC: Form background Light Grey (#F6F6F6) to match Dashboard
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlRegistrations);
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.pnlMemberInfo);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmHoiVien_Details";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chi Tiết Hội Viên";
            this.Load += new System.EventHandler(this.frmHoiVien_Details_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMemberInfo.ResumeLayout(false);
            this.pnlMemberInfo.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.pnlStats.PerformLayout();
            this.pnlRegistrations.ResumeLayout(false);
            this.pnlRegistrations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistrations)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlMemberInfo;
        private System.Windows.Forms.Label lblMemberName;
        private System.Windows.Forms.Label lblMemberPhone;
        private System.Windows.Forms.Label lblMemberEmail;
        private System.Windows.Forms.Label lblMemberStatus;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label lblTotalRegs;
        private System.Windows.Forms.Label lblActivePackages;
        private System.Windows.Forms.Label lblTotalSpent;
        private System.Windows.Forms.Panel pnlRegistrations;
        private System.Windows.Forms.Label lblRegistrationsTitle;
        private System.Windows.Forms.DataGridView dgvRegistrations;
    }
}