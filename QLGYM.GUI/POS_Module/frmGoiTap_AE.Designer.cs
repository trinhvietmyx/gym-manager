namespace QLGYM.GUI.POS_Module
{
    partial class frmGoiTap_AE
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
            this.pnlContent = new System.Windows.Forms.Panel();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.numSoBuoi = new System.Windows.Forms.NumericUpDown();
            this.lblSoBuoi = new System.Windows.Forms.Label();
            this.numThoiHan = new System.Windows.Forms.NumericUpDown();
            this.lblThoiHan = new System.Windows.Forms.Label();
            this.numGia = new System.Windows.Forms.NumericUpDown();
            this.lblGia = new System.Windows.Forms.Label();
            this.cboLoaiGoi = new System.Windows.Forms.ComboBox();
            this.lblLoaiGoi = new System.Windows.Forms.Label();
            this.txtTenGoi = new System.Windows.Forms.TextBox();
            this.lblTenGoi = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoBuoi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThoiHan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGia)).BeginInit();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(650, 62);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(242, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THÊM GÓI TẬP MỚI";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Controls.Add(this.txtMoTa);
            this.pnlContent.Controls.Add(this.lblMoTa);
            this.pnlContent.Controls.Add(this.numSoBuoi);
            this.pnlContent.Controls.Add(this.lblSoBuoi);
            this.pnlContent.Controls.Add(this.numThoiHan);
            this.pnlContent.Controls.Add(this.lblThoiHan);
            this.pnlContent.Controls.Add(this.numGia);
            this.pnlContent.Controls.Add(this.lblGia);
            this.pnlContent.Controls.Add(this.cboLoaiGoi);
            this.pnlContent.Controls.Add(this.lblLoaiGoi);
            this.pnlContent.Controls.Add(this.txtTenGoi);
            this.pnlContent.Controls.Add(this.lblTenGoi);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 62);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.pnlContent.Size = new System.Drawing.Size(650, 396);
            this.pnlContent.TabIndex = 1;
            // 
            // txtMoTa
            // 
            this.txtMoTa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMoTa.Location = new System.Drawing.Point(27, 279);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(600, 80);
            this.txtMoTa.TabIndex = 11;
            // 
            // lblMoTa
            // 
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblMoTa.Location = new System.Drawing.Point(27, 252);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(100, 25);
            this.lblMoTa.TabIndex = 10;
            this.lblMoTa.Text = "Mô tả";
            // 
            // numSoBuoi
            // 
            this.numSoBuoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numSoBuoi.Location = new System.Drawing.Point(343, 206);
            this.numSoBuoi.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numSoBuoi.Name = "numSoBuoi";
            this.numSoBuoi.Size = new System.Drawing.Size(280, 30);
            this.numSoBuoi.TabIndex = 9;
            // 
            // lblSoBuoi
            // 
            this.lblSoBuoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSoBuoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSoBuoi.Location = new System.Drawing.Point(343, 178);
            this.lblSoBuoi.Name = "lblSoBuoi";
            this.lblSoBuoi.Size = new System.Drawing.Size(180, 25);
            this.lblSoBuoi.TabIndex = 8;
            this.lblSoBuoi.Text = "Số buổi tối đa (0=∞)";
            // 
            // numThoiHan
            // 
            this.numThoiHan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numThoiHan.Location = new System.Drawing.Point(27, 206);
            this.numThoiHan.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.numThoiHan.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numThoiHan.Name = "numThoiHan";
            this.numThoiHan.Size = new System.Drawing.Size(280, 30);
            this.numThoiHan.TabIndex = 7;
            this.numThoiHan.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblThoiHan
            // 
            this.lblThoiHan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblThoiHan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblThoiHan.Location = new System.Drawing.Point(27, 178);
            this.lblThoiHan.Name = "lblThoiHan";
            this.lblThoiHan.Size = new System.Drawing.Size(150, 25);
            this.lblThoiHan.TabIndex = 6;
            this.lblThoiHan.Text = "Thời hạn (ngày) *";
            // 
            // numGia
            // 
            this.numGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numGia.Increment = new decimal(new int[] {
            50000,
            0,
            0,
            0});
            this.numGia.Location = new System.Drawing.Point(343, 126);
            this.numGia.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numGia.Name = "numGia";
            this.numGia.Size = new System.Drawing.Size(280, 30);
            this.numGia.TabIndex = 5;
            this.numGia.ThousandsSeparator = true;
            // 
            // lblGia
            // 
            this.lblGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblGia.Location = new System.Drawing.Point(343, 98);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(120, 25);
            this.lblGia.TabIndex = 4;
            this.lblGia.Text = "Giá (VNĐ) *";
            // 
            // cboLoaiGoi
            // 
            this.cboLoaiGoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiGoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLoaiGoi.FormattingEnabled = true;
            this.cboLoaiGoi.Items.AddRange(new object[] {
            "Thường",
            "PT",
            "VIP"});
            this.cboLoaiGoi.Location = new System.Drawing.Point(27, 126);
            this.cboLoaiGoi.Name = "cboLoaiGoi";
            this.cboLoaiGoi.Size = new System.Drawing.Size(280, 31);
            this.cboLoaiGoi.TabIndex = 3;
            // 
            // lblLoaiGoi
            // 
            this.lblLoaiGoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLoaiGoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblLoaiGoi.Location = new System.Drawing.Point(27, 98);
            this.lblLoaiGoi.Name = "lblLoaiGoi";
            this.lblLoaiGoi.Size = new System.Drawing.Size(100, 25);
            this.lblLoaiGoi.TabIndex = 2;
            this.lblLoaiGoi.Text = "Loại gói";
            // 
            // txtTenGoi
            // 
            this.txtTenGoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTenGoi.Location = new System.Drawing.Point(27, 52);
            this.txtTenGoi.Name = "txtTenGoi";
            this.txtTenGoi.Size = new System.Drawing.Size(600, 30);
            this.txtTenGoi.TabIndex = 1;
            // 
            // lblTenGoi
            // 
            this.lblTenGoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTenGoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTenGoi.Location = new System.Drawing.Point(27, 25);
            this.lblTenGoi.Name = "lblTenGoi";
            this.lblTenGoi.Size = new System.Drawing.Size(100, 25);
            this.lblTenGoi.TabIndex = 0;
            this.lblTenGoi.Text = "Tên gói *";
            // 
            // pnlButtons
            // 
            this.pnlButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.pnlButtons.Controls.Add(this.btnCancel);
            this.pnlButtons.Controls.Add(this.btnSave);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 458);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(650, 62);
            this.pnlButtons.TabIndex = 2;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(343, 6);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(147, 47);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(173, 6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(147, 47);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmGoiTap_AE
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(650, 520);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmGoiTap_AE";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm/Sửa Gói Tập";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoBuoi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThoiHan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGia)).EndInit();
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblTenGoi;
        private System.Windows.Forms.TextBox txtTenGoi;
        private System.Windows.Forms.Label lblLoaiGoi;
        private System.Windows.Forms.ComboBox cboLoaiGoi;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.NumericUpDown numGia;
        private System.Windows.Forms.Label lblThoiHan;
        private System.Windows.Forms.NumericUpDown numThoiHan;
        private System.Windows.Forms.Label lblSoBuoi;
        private System.Windows.Forms.NumericUpDown numSoBuoi;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
