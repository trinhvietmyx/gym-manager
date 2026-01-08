namespace QLGYM.GUI.Operations
{
    partial class frmCheckIn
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
            this.pnlMemberInfo = new System.Windows.Forms.Panel();
            this.pnlCardInfo = new System.Windows.Forms.Panel();
            this.lblMemberName = new System.Windows.Forms.Label();
            this.lblMemberNameTitle = new System.Windows.Forms.Label();
            this.lblMemberCode = new System.Windows.Forms.Label();
            this.lblMemberCodeTitle = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblPhoneTitle = new System.Windows.Forms.Label();
            this.lblPackage = new System.Windows.Forms.Label();
            this.lblPackageTitle = new System.Windows.Forms.Label();
            this.lblExpDate = new System.Windows.Forms.Label();
            this.lblExpDateTitle = new System.Windows.Forms.Label();
            this.lblSessionsLeft = new System.Windows.Forms.Label();
            this.lblSessionsLeftTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlCardCam = new System.Windows.Forms.Panel();
            this.pbCamera = new System.Windows.Forms.PictureBox();
            this.pbMemberFace = new System.Windows.Forms.PictureBox();
            this.btnToggleCamera = new System.Windows.Forms.Button();
            this.btnCapture = new System.Windows.Forms.Button();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchHint = new System.Windows.Forms.Label();
            this.pnlHistory = new System.Windows.Forms.Panel();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.lblHistoryTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlMemberInfo.SuspendLayout();
            this.pnlCardInfo.SuspendLayout();
            this.pnlCardCam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCamera)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMemberFace)).BeginInit();
            this.pnlSearch.SuspendLayout();
            this.pnlHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(123)))), ((int)(((byte)(250)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1200, 70);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(289, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CHECK-IN / CHECK-OUT";
            // 
            // pnlMemberInfo
            // 
            this.pnlMemberInfo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlMemberInfo.Controls.Add(this.pnlCardInfo);
            this.pnlMemberInfo.Controls.Add(this.pnlCardCam);
            this.pnlMemberInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMemberInfo.Location = new System.Drawing.Point(0, 150);
            this.pnlMemberInfo.Name = "pnlMemberInfo";
            this.pnlMemberInfo.Padding = new System.Windows.Forms.Padding(20);
            this.pnlMemberInfo.Size = new System.Drawing.Size(1200, 360);
            this.pnlMemberInfo.TabIndex = 2;
            // 
            // pnlCardInfo
            // 
            this.pnlCardInfo.BackColor = System.Drawing.Color.White;
            this.pnlCardInfo.Controls.Add(this.lblStatus);
            this.pnlCardInfo.Controls.Add(this.lblSessionsLeft);
            this.pnlCardInfo.Controls.Add(this.lblSessionsLeftTitle);
            this.pnlCardInfo.Controls.Add(this.lblExpDate);
            this.pnlCardInfo.Controls.Add(this.lblExpDateTitle);
            this.pnlCardInfo.Controls.Add(this.lblPackage);
            this.pnlCardInfo.Controls.Add(this.lblPackageTitle);
            this.pnlCardInfo.Controls.Add(this.lblPhone);
            this.pnlCardInfo.Controls.Add(this.lblPhoneTitle);
            this.pnlCardInfo.Controls.Add(this.lblMemberCode);
            this.pnlCardInfo.Controls.Add(this.lblMemberCodeTitle);
            this.pnlCardInfo.Controls.Add(this.lblMemberName);
            this.pnlCardInfo.Controls.Add(this.lblMemberNameTitle);
            this.pnlCardInfo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCardInfo.Location = new System.Drawing.Point(20, 20);
            this.pnlCardInfo.Name = "pnlCardInfo";
            this.pnlCardInfo.Size = new System.Drawing.Size(550, 320);
            this.pnlCardInfo.TabIndex = 0;
            // 
            // lblMemberName
            // 
            this.lblMemberName.AutoSize = true;
            this.lblMemberName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMemberName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblMemberName.Location = new System.Drawing.Point(25, 45);
            this.lblMemberName.Name = "lblMemberName";
            this.lblMemberName.Size = new System.Drawing.Size(33, 30);
            this.lblMemberName.TabIndex = 1;
            this.lblMemberName.Text = "...";
            // 
            // lblMemberNameTitle
            // 
            this.lblMemberNameTitle.AutoSize = true;
            this.lblMemberNameTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMemberNameTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblMemberNameTitle.Location = new System.Drawing.Point(25, 20);
            this.lblMemberNameTitle.Name = "lblMemberNameTitle";
            this.lblMemberNameTitle.Size = new System.Drawing.Size(120, 19);
            this.lblMemberNameTitle.TabIndex = 0;
            this.lblMemberNameTitle.Text = "👤 Tên Thành Viên";
            // 
            // lblMemberCode
            // 
            this.lblMemberCode.AutoSize = true;
            this.lblMemberCode.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMemberCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblMemberCode.Location = new System.Drawing.Point(300, 52);
            this.lblMemberCode.Name = "lblMemberCode";
            this.lblMemberCode.Size = new System.Drawing.Size(24, 21);
            this.lblMemberCode.TabIndex = 3;
            this.lblMemberCode.Text = "...";
            // 
            // lblMemberCodeTitle
            // 
            this.lblMemberCodeTitle.AutoSize = true;
            this.lblMemberCodeTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMemberCodeTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblMemberCodeTitle.Location = new System.Drawing.Point(300, 25);
            this.lblMemberCodeTitle.Name = "lblMemberCodeTitle";
            this.lblMemberCodeTitle.Size = new System.Drawing.Size(65, 19);
            this.lblMemberCodeTitle.TabIndex = 2;
            this.lblMemberCodeTitle.Text = "🆔 Mã HV";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPhone.Location = new System.Drawing.Point(25, 130);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(24, 21);
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text = "...";
            // 
            // lblPhoneTitle
            // 
            this.lblPhoneTitle.AutoSize = true;
            this.lblPhoneTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhoneTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblPhoneTitle.Location = new System.Drawing.Point(25, 105);
            this.lblPhoneTitle.Name = "lblPhoneTitle";
            this.lblPhoneTitle.Size = new System.Drawing.Size(60, 19);
            this.lblPhoneTitle.TabIndex = 4;
            this.lblPhoneTitle.Text = "📞 Số ĐT";
            // 
            // lblPackage
            // 
            this.lblPackage.AutoSize = true;
            this.lblPackage.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPackage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPackage.Location = new System.Drawing.Point(300, 130);
            this.lblPackage.Name = "lblPackage";
            this.lblPackage.Size = new System.Drawing.Size(24, 21);
            this.lblPackage.TabIndex = 7;
            this.lblPackage.Text = "...";
            // 
            // lblPackageTitle
            // 
            this.lblPackageTitle.AutoSize = true;
            this.lblPackageTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPackageTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblPackageTitle.Location = new System.Drawing.Point(300, 105);
            this.lblPackageTitle.Name = "lblPackageTitle";
            this.lblPackageTitle.Size = new System.Drawing.Size(71, 19);
            this.lblPackageTitle.TabIndex = 6;
            this.lblPackageTitle.Text = "📦 Gói Tập";
            // 
            // lblExpDate
            // 
            this.lblExpDate.AutoSize = true;
            this.lblExpDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblExpDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblExpDate.Location = new System.Drawing.Point(25, 210);
            this.lblExpDate.Name = "lblExpDate";
            this.lblExpDate.Size = new System.Drawing.Size(24, 21);
            this.lblExpDate.TabIndex = 9;
            this.lblExpDate.Text = "...";
            // 
            // lblExpDateTitle
            // 
            this.lblExpDateTitle.AutoSize = true;
            this.lblExpDateTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExpDateTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblExpDateTitle.Location = new System.Drawing.Point(25, 185);
            this.lblExpDateTitle.Name = "lblExpDateTitle";
            this.lblExpDateTitle.Size = new System.Drawing.Size(84, 19);
            this.lblExpDateTitle.TabIndex = 8;
            this.lblExpDateTitle.Text = "📅 Hạn Dùng";
            // 
            // lblSessionsLeft
            // 
            this.lblSessionsLeft.AutoSize = true;
            this.lblSessionsLeft.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSessionsLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblSessionsLeft.Location = new System.Drawing.Point(300, 210);
            this.lblSessionsLeft.Name = "lblSessionsLeft";
            this.lblSessionsLeft.Size = new System.Drawing.Size(24, 21);
            this.lblSessionsLeft.TabIndex = 11;
            this.lblSessionsLeft.Text = "...";
            // 
            // lblSessionsLeftTitle
            // 
            this.lblSessionsLeftTitle.AutoSize = true;
            this.lblSessionsLeftTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSessionsLeftTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSessionsLeftTitle.Location = new System.Drawing.Point(300, 185);
            this.lblSessionsLeftTitle.Name = "lblSessionsLeftTitle";
            this.lblSessionsLeftTitle.Size = new System.Drawing.Size(78, 19);
            this.lblSessionsLeftTitle.TabIndex = 10;
            this.lblSessionsLeftTitle.Text = "🔢 Buổi Còn";
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(25, 260);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(500, 40);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCardCam
            // 
            this.pnlCardCam.BackColor = System.Drawing.Color.White;
            this.pnlCardCam.Controls.Add(this.btnCapture);
            this.pnlCardCam.Controls.Add(this.btnToggleCamera);
            this.pnlCardCam.Controls.Add(this.pbMemberFace);
            this.pnlCardCam.Controls.Add(this.pbCamera);
            this.pnlCardCam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardCam.Location = new System.Drawing.Point(590, 20);
            this.pnlCardCam.Name = "pnlCardCam";
            this.pnlCardCam.Size = new System.Drawing.Size(590, 320);
            this.pnlCardCam.TabIndex = 1;
            // 
            // pbCamera
            // 
            this.pbCamera.BackColor = System.Drawing.Color.DimGray;
            this.pbCamera.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pbCamera.Location = new System.Drawing.Point(20, 20);
            this.pbCamera.Name = "pbCamera";
            this.pbCamera.Size = new System.Drawing.Size(340, 240);
            this.pbCamera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCamera.TabIndex = 14;
            this.pbCamera.TabStop = false;
            this.pbCamera.Click += new System.EventHandler(this.pbCamera_Click);
            // 
            // pbMemberFace
            // 
            this.pbMemberFace.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pbMemberFace.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbMemberFace.Location = new System.Drawing.Point(380, 20);
            this.pbMemberFace.Name = "pbMemberFace";
            this.pbMemberFace.Size = new System.Drawing.Size(190, 190);
            this.pbMemberFace.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbMemberFace.TabIndex = 15;
            this.pbMemberFace.TabStop = false;
            // 
            // btnToggleCamera
            // 
            this.btnToggleCamera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleCamera.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnToggleCamera.Location = new System.Drawing.Point(20, 275);
            this.btnToggleCamera.Name = "btnToggleCamera";
            this.btnToggleCamera.Size = new System.Drawing.Size(130, 35);
            this.btnToggleCamera.TabIndex = 16;
            this.btnToggleCamera.Text = "📷 Bật Camera";
            this.btnToggleCamera.UseVisualStyleBackColor = true;
            this.btnToggleCamera.Click += new System.EventHandler(this.btnToggleCamera_Click);
            // 
            // btnCapture
            // 
            this.btnCapture.BackColor = System.Drawing.Color.Goldenrod;
            this.btnCapture.Enabled = false;
            this.btnCapture.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapture.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCapture.ForeColor = System.Drawing.Color.White;
            this.btnCapture.Location = new System.Drawing.Point(229, 275);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(130, 35);
            this.btnCapture.TabIndex = 3;
            this.btnCapture.Text = "📸 Lưu Ảnh";
            this.btnCapture.UseVisualStyleBackColor = false;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.lblSearchHint);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(0, 70);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(20);
            this.pnlSearch.Size = new System.Drawing.Size(1200, 80);
            this.pnlSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(680, 23);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 35);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "🔍 Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSearch.Location = new System.Drawing.Point(230, 26);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(430, 29);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // lblSearchHint
            // 
            this.lblSearchHint.AutoSize = true;
            this.lblSearchHint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSearchHint.ForeColor = System.Drawing.Color.Gray;
            this.lblSearchHint.Location = new System.Drawing.Point(20, 31);
            this.lblSearchHint.Name = "lblSearchHint";
            this.lblSearchHint.Size = new System.Drawing.Size(179, 19);
            this.lblSearchHint.TabIndex = 0;
            this.lblSearchHint.Text = "Nhập mã thẻ hoặc SĐT/Tên:";
            // 
            // pnlHistory
            // 
            this.pnlHistory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlHistory.Controls.Add(this.dgvHistory);
            this.pnlHistory.Controls.Add(this.lblHistoryTitle);
            this.pnlHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistory.Location = new System.Drawing.Point(0, 510);
            this.pnlHistory.Name = "pnlHistory";
            this.pnlHistory.Padding = new System.Windows.Forms.Padding(20);
            this.pnlHistory.Size = new System.Drawing.Size(1200, 190);
            this.pnlHistory.TabIndex = 3;
            // 
            // dgvHistory
            // 
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Location = new System.Drawing.Point(20, 55);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.Size = new System.Drawing.Size(1160, 115);
            this.dgvHistory.TabIndex = 1;
            // 
            // lblHistoryTitle
            // 
            this.lblHistoryTitle.AutoSize = true;
            this.lblHistoryTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHistoryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblHistoryTitle.Location = new System.Drawing.Point(20, 20);
            this.lblHistoryTitle.Name = "lblHistoryTitle";
            this.lblHistoryTitle.Size = new System.Drawing.Size(151, 21);
            this.lblHistoryTitle.TabIndex = 0;
            this.lblHistoryTitle.Text = "LỊCH SỬ HÔM NAY";
            // 
            // frmCheckIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.pnlHistory);
            this.Controls.Add(this.pnlMemberInfo);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.pnlHeader);
            this.Name = "frmCheckIn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Check-In / Check-Out";
            this.Load += new System.EventHandler(this.frmCheckIn_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMemberInfo.ResumeLayout(false);
            this.pnlCardInfo.ResumeLayout(false);
            this.pnlCardInfo.PerformLayout();
            this.pnlCardCam.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbCamera)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMemberFace)).EndInit();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlHistory.ResumeLayout(false);
            this.pnlHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearchHint;
        private System.Windows.Forms.Panel pnlMemberInfo;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblSessionsLeft;
        private System.Windows.Forms.Label lblSessionsLeftTitle;
        private System.Windows.Forms.Label lblExpDate;
        private System.Windows.Forms.Label lblExpDateTitle;
        private System.Windows.Forms.Label lblPackage;
        private System.Windows.Forms.Label lblPackageTitle;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblPhoneTitle;
        private System.Windows.Forms.Label lblMemberCode;
        private System.Windows.Forms.Label lblMemberCodeTitle;
        private System.Windows.Forms.Label lblMemberName;
        private System.Windows.Forms.Label lblMemberNameTitle;
        private System.Windows.Forms.Panel pnlHistory;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Label lblHistoryTitle;
        private System.Windows.Forms.PictureBox pbCamera;
        private System.Windows.Forms.PictureBox pbMemberFace;
        private System.Windows.Forms.Button btnToggleCamera;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.Panel pnlCardInfo;
        private System.Windows.Forms.Panel pnlCardCam;
    }
}
