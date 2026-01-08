namespace QLGYM.GUI.Trainer_Module
{
    partial class frmSessionDetail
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlNotes = new System.Windows.Forms.Panel();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotesIcon = new System.Windows.Forms.Label();
            this.pnlTime = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblTimeIcon = new System.Windows.Forms.Label();
            this.pnlPackage = new System.Windows.Forms.Panel();
            this.lblPackageName = new System.Windows.Forms.Label();
            this.lblPackageIcon = new System.Windows.Forms.Label();
            this.pnlMember = new System.Windows.Forms.Panel();
            this.lblMemberName = new System.Windows.Forms.Label();
            this.lblMemberIcon = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlNotes.SuspendLayout();
            this.pnlTime.SuspendLayout();
            this.pnlPackage.SuspendLayout();
            this.pnlMember.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(338, 57);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(338, 57);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Chi Tiết Buổi Tập";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Controls.Add(this.pnlNotes);
            this.pnlContent.Controls.Add(this.pnlTime);
            this.pnlContent.Controls.Add(this.pnlPackage);
            this.pnlContent.Controls.Add(this.pnlMember);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 57);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.pnlContent.Size = new System.Drawing.Size(338, 308);
            this.pnlContent.TabIndex = 1;
            // 
            // pnlNotes
            // 
            this.pnlNotes.Controls.Add(this.txtNotes);
            this.pnlNotes.Controls.Add(this.lblNotesIcon);
            this.pnlNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNotes.Location = new System.Drawing.Point(15, 179);
            this.pnlNotes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlNotes.Name = "pnlNotes";
            this.pnlNotes.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.pnlNotes.Size = new System.Drawing.Size(308, 113);
            this.pnlNotes.TabIndex = 3;
            // 
            // txtNotes
            // 
            this.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNotes.Location = new System.Drawing.Point(30, 8);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ReadOnly = true;
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(278, 97);
            this.txtNotes.TabIndex = 1;
            // 
            // lblNotesIcon
            // 
            this.lblNotesIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblNotesIcon.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblNotesIcon.Location = new System.Drawing.Point(0, 8);
            this.lblNotesIcon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNotesIcon.Name = "lblNotesIcon";
            this.lblNotesIcon.Size = new System.Drawing.Size(30, 97);
            this.lblNotesIcon.TabIndex = 0;
            this.lblNotesIcon.Text = "📝";
            this.lblNotesIcon.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlTime
            // 
            this.pnlTime.Controls.Add(this.lblStatus);
            this.pnlTime.Controls.Add(this.lblDateTime);
            this.pnlTime.Controls.Add(this.lblTimeIcon);
            this.pnlTime.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTime.Location = new System.Drawing.Point(15, 114);
            this.pnlTime.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlTime.Name = "pnlTime";
            this.pnlTime.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.pnlTime.Size = new System.Drawing.Size(308, 65);
            this.pnlTime.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(233, 8);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(75, 49);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblDateTime
            // 
            this.lblDateTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDateTime.Location = new System.Drawing.Point(30, 8);
            this.lblDateTime.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(278, 49);
            this.lblDateTime.TabIndex = 1;
            this.lblDateTime.Text = "Date Time";
            // 
            // lblTimeIcon
            // 
            this.lblTimeIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTimeIcon.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTimeIcon.Location = new System.Drawing.Point(0, 8);
            this.lblTimeIcon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTimeIcon.Name = "lblTimeIcon";
            this.lblTimeIcon.Size = new System.Drawing.Size(30, 49);
            this.lblTimeIcon.TabIndex = 0;
            this.lblTimeIcon.Text = "⏰";
            this.lblTimeIcon.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlPackage
            // 
            this.pnlPackage.Controls.Add(this.lblPackageName);
            this.pnlPackage.Controls.Add(this.lblPackageIcon);
            this.pnlPackage.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPackage.Location = new System.Drawing.Point(15, 65);
            this.pnlPackage.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlPackage.Name = "pnlPackage";
            this.pnlPackage.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.pnlPackage.Size = new System.Drawing.Size(308, 49);
            this.pnlPackage.TabIndex = 1;
            // 
            // lblPackageName
            // 
            this.lblPackageName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPackageName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPackageName.Location = new System.Drawing.Point(30, 8);
            this.lblPackageName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPackageName.Name = "lblPackageName";
            this.lblPackageName.Size = new System.Drawing.Size(278, 33);
            this.lblPackageName.TabIndex = 1;
            this.lblPackageName.Text = "Package Name";
            this.lblPackageName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPackageIcon
            // 
            this.lblPackageIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblPackageIcon.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblPackageIcon.Location = new System.Drawing.Point(0, 8);
            this.lblPackageIcon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPackageIcon.Name = "lblPackageIcon";
            this.lblPackageIcon.Size = new System.Drawing.Size(30, 33);
            this.lblPackageIcon.TabIndex = 0;
            this.lblPackageIcon.Text = "📦";
            this.lblPackageIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMember
            // 
            this.pnlMember.Controls.Add(this.lblMemberName);
            this.pnlMember.Controls.Add(this.lblMemberIcon);
            this.pnlMember.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMember.Location = new System.Drawing.Point(15, 16);
            this.pnlMember.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlMember.Name = "pnlMember";
            this.pnlMember.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.pnlMember.Size = new System.Drawing.Size(308, 49);
            this.pnlMember.TabIndex = 0;
            // 
            // lblMemberName
            // 
            this.lblMemberName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMemberName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMemberName.Location = new System.Drawing.Point(30, 8);
            this.lblMemberName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMemberName.Name = "lblMemberName";
            this.lblMemberName.Size = new System.Drawing.Size(278, 33);
            this.lblMemberName.TabIndex = 1;
            this.lblMemberName.Text = "Member Name";
            this.lblMemberName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMemberIcon
            // 
            this.lblMemberIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblMemberIcon.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblMemberIcon.Location = new System.Drawing.Point(0, 8);
            this.lblMemberIcon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMemberIcon.Name = "lblMemberIcon";
            this.lblMemberIcon.Size = new System.Drawing.Size(30, 33);
            this.lblMemberIcon.TabIndex = 0;
            this.lblMemberIcon.Text = "👤";
            this.lblMemberIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 365);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.pnlFooter.Size = new System.Drawing.Size(338, 57);
            this.pnlFooter.TabIndex = 2;
            // 
            // btnClose
            // 
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClose.Location = new System.Drawing.Point(230, 16);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(93, 25);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmSessionDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(338, 422);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSessionDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chi Tiết Buổi Tập";
            this.Load += new System.EventHandler(this.frmSessionDetail_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlNotes.ResumeLayout(false);
            this.pnlNotes.PerformLayout();
            this.pnlTime.ResumeLayout(false);
            this.pnlPackage.ResumeLayout(false);
            this.pnlMember.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlMember;
        private System.Windows.Forms.Label lblMemberName;
        private System.Windows.Forms.Label lblMemberIcon;
        private System.Windows.Forms.Panel pnlPackage;
        private System.Windows.Forms.Label lblPackageName;
        private System.Windows.Forms.Label lblPackageIcon;
        private System.Windows.Forms.Panel pnlTime;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Label lblTimeIcon;
        private System.Windows.Forms.Panel pnlNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotesIcon;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnClose;
    }
}
