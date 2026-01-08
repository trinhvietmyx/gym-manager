namespace QLGYM.GUI.POS_Module
{
    partial class frmDangKyDichVu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlRegInfo = new System.Windows.Forms.Panel();
            this.btnChonHoiVien = new System.Windows.Forms.Button();
            this.dtpNgayKetThuc = new System.Windows.Forms.DateTimePicker();
            this.lblNgayKetThuc = new System.Windows.Forms.Label();
            this.dtpNgayBatDau = new System.Windows.Forms.DateTimePicker();
            this.lblNgayBatDau = new System.Windows.Forms.Label();
            this.cboHLV = new System.Windows.Forms.ComboBox();
            this.lblHLV = new System.Windows.Forms.Label();
            this.txtThanhTien = new System.Windows.Forms.TextBox();
            this.lblThanhTien = new System.Windows.Forms.Label();
            this.cboGoiTap = new System.Windows.Forms.ComboBox();
            this.lblGoiTap = new System.Windows.Forms.Label();
            this.txtTenHoiVien = new System.Windows.Forms.TextBox();
            this.lblTenHoiVien = new System.Windows.Forms.Label();
            this.grpLichTap = new System.Windows.Forms.GroupBox();
            this.lblCaTap = new System.Windows.Forms.Label();
            this.cboCaTap = new System.Windows.Forms.ComboBox();
            this.lblGioTap = new System.Windows.Forms.Label();
            this.dtpGioBatDau = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpGioKetThuc = new System.Windows.Forms.DateTimePicker();
            this.chkT2 = new System.Windows.Forms.CheckBox();
            this.chkT3 = new System.Windows.Forms.CheckBox();
            this.chkT4 = new System.Windows.Forms.CheckBox();
            this.chkT5 = new System.Windows.Forms.CheckBox();
            this.chkT6 = new System.Windows.Forms.CheckBox();
            this.chkT7 = new System.Windows.Forms.CheckBox();
            this.chkCN = new System.Windows.Forms.CheckBox();
            this.lblRegHeader = new System.Windows.Forms.Label();
            this.panelDivider = new System.Windows.Forms.Panel();
            this.pnlRegActions = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.dgvDangKy = new System.Windows.Forms.DataGridView();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.pnlLeft.SuspendLayout();
            this.pnlRegInfo.SuspendLayout();
            this.grpLichTap.SuspendLayout();
            this.pnlRegActions.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDangKy)).BeginInit();
            this.pnlSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Controls.Add(this.pnlRegInfo);
            this.pnlLeft.Controls.Add(this.lblRegHeader);
            this.pnlLeft.Controls.Add(this.panelDivider);
            this.pnlLeft.Controls.Add(this.pnlRegActions);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(15);
            this.pnlLeft.Size = new System.Drawing.Size(380, 700);
            this.pnlLeft.TabIndex = 0;
            // 
            // pnlRegInfo
            // 
            this.pnlRegInfo.Controls.Add(this.btnChonHoiVien);
            this.pnlRegInfo.Controls.Add(this.dtpNgayKetThuc);
            this.pnlRegInfo.Controls.Add(this.lblNgayKetThuc);
            this.pnlRegInfo.Controls.Add(this.dtpNgayBatDau);
            this.pnlRegInfo.Controls.Add(this.lblNgayBatDau);
            this.pnlRegInfo.Controls.Add(this.cboHLV);
            this.pnlRegInfo.Controls.Add(this.lblHLV);
            this.pnlRegInfo.Controls.Add(this.txtThanhTien);
            this.pnlRegInfo.Controls.Add(this.lblThanhTien);
            this.pnlRegInfo.Controls.Add(this.cboGoiTap);
            this.pnlRegInfo.Controls.Add(this.lblGoiTap);
            this.pnlRegInfo.Controls.Add(this.txtTenHoiVien);
            this.pnlRegInfo.Controls.Add(this.lblTenHoiVien);
            this.pnlRegInfo.Controls.Add(this.grpLichTap);
            this.pnlRegInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRegInfo.Location = new System.Drawing.Point(15, 65);
            this.pnlRegInfo.Name = "pnlRegInfo";
            this.pnlRegInfo.Size = new System.Drawing.Size(350, 560);
            this.pnlRegInfo.TabIndex = 1;
            this.pnlRegInfo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRegInfo_Paint);
            // 
            // btnChonHoiVien
            // 
            this.btnChonHoiVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(123)))), ((int)(((byte)(250)))));
            this.btnChonHoiVien.FlatAppearance.BorderSize = 0;
            this.btnChonHoiVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonHoiVien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnChonHoiVien.ForeColor = System.Drawing.Color.White;
            this.btnChonHoiVien.Location = new System.Drawing.Point(300, 35);
            this.btnChonHoiVien.Name = "btnChonHoiVien";
            this.btnChonHoiVien.Size = new System.Drawing.Size(47, 26);
            this.btnChonHoiVien.TabIndex = 4;
            this.btnChonHoiVien.Text = "Tìm";
            this.btnChonHoiVien.UseVisualStyleBackColor = false;
            this.btnChonHoiVien.Click += new System.EventHandler(this.btnChonHoiVien_Click_1);
            // 
            // dtpNgayKetThuc
            // 
            this.dtpNgayKetThuc.Enabled = false;
            this.dtpNgayKetThuc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpNgayKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayKetThuc.Location = new System.Drawing.Point(10, 530);
            this.dtpNgayKetThuc.Name = "dtpNgayKetThuc";
            this.dtpNgayKetThuc.Size = new System.Drawing.Size(320, 27);
            this.dtpNgayKetThuc.TabIndex = 12;
            // 
            // lblNgayKetThuc
            // 
            this.lblNgayKetThuc.AutoSize = true;
            this.lblNgayKetThuc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNgayKetThuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblNgayKetThuc.Location = new System.Drawing.Point(10, 510);
            this.lblNgayKetThuc.Name = "lblNgayKetThuc";
            this.lblNgayKetThuc.Size = new System.Drawing.Size(101, 15);
            this.lblNgayKetThuc.TabIndex = 11;
            this.lblNgayKetThuc.Text = "📅 Ngày kết thúc";
            // 
            // dtpNgayBatDau
            // 
            this.dtpNgayBatDau.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpNgayBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayBatDau.Location = new System.Drawing.Point(10, 460);
            this.dtpNgayBatDau.Name = "dtpNgayBatDau";
            this.dtpNgayBatDau.Size = new System.Drawing.Size(320, 27);
            this.dtpNgayBatDau.TabIndex = 10;
            this.dtpNgayBatDau.ValueChanged += new System.EventHandler(this.dtpNgayBatDau_ValueChanged);
            // 
            // lblNgayBatDau
            // 
            this.lblNgayBatDau.AutoSize = true;
            this.lblNgayBatDau.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNgayBatDau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblNgayBatDau.Location = new System.Drawing.Point(10, 440);
            this.lblNgayBatDau.Name = "lblNgayBatDau";
            this.lblNgayBatDau.Size = new System.Drawing.Size(96, 15);
            this.lblNgayBatDau.TabIndex = 9;
            this.lblNgayBatDau.Text = "📅 Ngày bắt đầu";
            // 
            // cboHLV
            // 
            this.cboHLV.BackColor = System.Drawing.Color.White;
            this.cboHLV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHLV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboHLV.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboHLV.FormattingEnabled = true;
            this.cboHLV.Location = new System.Drawing.Point(10, 165);
            this.cboHLV.Name = "cboHLV";
            this.cboHLV.Size = new System.Drawing.Size(320, 28);
            this.cboHLV.TabIndex = 8;
            this.cboHLV.SelectedIndexChanged += new System.EventHandler(this.cboHLV_SelectedIndexChanged);
            // 
            // lblHLV
            // 
            this.lblHLV.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHLV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblHLV.Location = new System.Drawing.Point(10, 145);
            this.lblHLV.Name = "lblHLV";
            this.lblHLV.Size = new System.Drawing.Size(135, 15);
            this.lblHLV.TabIndex = 7;
            this.lblHLV.Text = "💪 Huấn Luyện Viên";
            // 
            // txtThanhTien
            // 
            this.txtThanhTien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtThanhTien.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.txtThanhTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.txtThanhTien.Location = new System.Drawing.Point(10, 380);
            this.txtThanhTien.Name = "txtThanhTien";
            this.txtThanhTien.ReadOnly = true;
            this.txtThanhTien.Size = new System.Drawing.Size(320, 32);
            this.txtThanhTien.TabIndex = 6;
            this.txtThanhTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblThanhTien
            // 
            this.lblThanhTien.AutoSize = true;
            this.lblThanhTien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblThanhTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblThanhTien.Location = new System.Drawing.Point(10, 360);
            this.lblThanhTien.Name = "lblThanhTien";
            this.lblThanhTien.Size = new System.Drawing.Size(80, 15);
            this.lblThanhTien.TabIndex = 5;
            this.lblThanhTien.Text = "💰 Thành tiền";
            // 
            // cboGoiTap
            // 
            this.cboGoiTap.BackColor = System.Drawing.Color.White;
            this.cboGoiTap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGoiTap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboGoiTap.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboGoiTap.FormattingEnabled = true;
            this.cboGoiTap.Location = new System.Drawing.Point(10, 100);
            this.cboGoiTap.Name = "cboGoiTap";
            this.cboGoiTap.Size = new System.Drawing.Size(320, 28);
            this.cboGoiTap.TabIndex = 4;
            this.cboGoiTap.SelectedIndexChanged += new System.EventHandler(this.cboGoiTap_SelectedIndexChanged);
            // 
            // lblGoiTap
            // 
            this.lblGoiTap.AutoSize = true;
            this.lblGoiTap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGoiTap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblGoiTap.Location = new System.Drawing.Point(10, 80);
            this.lblGoiTap.Name = "lblGoiTap";
            this.lblGoiTap.Size = new System.Drawing.Size(92, 15);
            this.lblGoiTap.TabIndex = 3;
            this.lblGoiTap.Text = "📦 Chọn gói tập";
            // 
            // txtTenHoiVien
            // 
            this.txtTenHoiVien.BackColor = System.Drawing.Color.White;
            this.txtTenHoiVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenHoiVien.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTenHoiVien.Location = new System.Drawing.Point(10, 35);
            this.txtTenHoiVien.Name = "txtTenHoiVien";
            this.txtTenHoiVien.ReadOnly = true;
            this.txtTenHoiVien.Size = new System.Drawing.Size(285, 27);
            this.txtTenHoiVien.TabIndex = 1;
            // 
            // lblTenHoiVien
            // 
            this.lblTenHoiVien.AutoSize = true;
            this.lblTenHoiVien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenHoiVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTenHoiVien.Location = new System.Drawing.Point(10, 15);
            this.lblTenHoiVien.Name = "lblTenHoiVien";
            this.lblTenHoiVien.Size = new System.Drawing.Size(67, 15);
            this.lblTenHoiVien.TabIndex = 0;
            this.lblTenHoiVien.Text = "👤 Hội viên";
            // 
            // grpLichTap
            // 
            this.grpLichTap.Controls.Add(this.lblCaTap);
            this.grpLichTap.Controls.Add(this.cboCaTap);
            this.grpLichTap.Controls.Add(this.lblGioTap);
            this.grpLichTap.Controls.Add(this.dtpGioBatDau);
            this.grpLichTap.Controls.Add(this.lblDen);
            this.grpLichTap.Controls.Add(this.dtpGioKetThuc);
            this.grpLichTap.Controls.Add(this.chkT2);
            this.grpLichTap.Controls.Add(this.chkT3);
            this.grpLichTap.Controls.Add(this.chkT4);
            this.grpLichTap.Controls.Add(this.chkT5);
            this.grpLichTap.Controls.Add(this.chkT6);
            this.grpLichTap.Controls.Add(this.chkT7);
            this.grpLichTap.Controls.Add(this.chkCN);
            this.grpLichTap.Location = new System.Drawing.Point(10, 200);
            this.grpLichTap.Margin = new System.Windows.Forms.Padding(2);
            this.grpLichTap.Name = "grpLichTap";
            this.grpLichTap.Padding = new System.Windows.Forms.Padding(2);
            this.grpLichTap.Size = new System.Drawing.Size(330, 130);
            this.grpLichTap.TabIndex = 10;
            this.grpLichTap.TabStop = false;
            this.grpLichTap.Text = "📅 Lịch Tập (chọn ngày và giờ)";
            this.grpLichTap.Visible = false;
            // 
            // lblCaTap
            // 
            this.lblCaTap.AutoSize = true;
            this.lblCaTap.Location = new System.Drawing.Point(20, 60);
            this.lblCaTap.Name = "lblCaTap";
            this.lblCaTap.Size = new System.Drawing.Size(41, 13);
            this.lblCaTap.TabIndex = 0;
            this.lblCaTap.Text = "Ca tập:";
            // 
            // cboCaTap
            // 
            this.cboCaTap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCaTap.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cboCaTap.Location = new System.Drawing.Point(80, 57);
            this.cboCaTap.Name = "cboCaTap";
            this.cboCaTap.Size = new System.Drawing.Size(200, 21);
            this.cboCaTap.TabIndex = 1;
            this.cboCaTap.SelectedIndexChanged += new System.EventHandler(this.cboCaTap_SelectedIndexChanged);
            // 
            // lblGioTap
            // 
            this.lblGioTap.AutoSize = true;
            this.lblGioTap.Location = new System.Drawing.Point(20, 95);
            this.lblGioTap.Name = "lblGioTap";
            this.lblGioTap.Size = new System.Drawing.Size(26, 13);
            this.lblGioTap.TabIndex = 2;
            this.lblGioTap.Text = "Giờ:";
            // 
            // dtpGioBatDau
            // 
            this.dtpGioBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpGioBatDau.Location = new System.Drawing.Point(55, 92);
            this.dtpGioBatDau.Name = "dtpGioBatDau";
            this.dtpGioBatDau.ShowUpDown = true;
            this.dtpGioBatDau.Size = new System.Drawing.Size(80, 20);
            this.dtpGioBatDau.TabIndex = 3;
            // 
            // lblDen
            // 
            this.lblDen.AutoSize = true;
            this.lblDen.Location = new System.Drawing.Point(140, 95);
            this.lblDen.Name = "lblDen";
            this.lblDen.Size = new System.Drawing.Size(18, 13);
            this.lblDen.TabIndex = 4;
            this.lblDen.Text = "→";
            // 
            // dtpGioKetThuc
            // 
            this.dtpGioKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpGioKetThuc.Location = new System.Drawing.Point(160, 92);
            this.dtpGioKetThuc.Name = "dtpGioKetThuc";
            this.dtpGioKetThuc.ShowUpDown = true;
            this.dtpGioKetThuc.Size = new System.Drawing.Size(80, 20);
            this.dtpGioKetThuc.TabIndex = 5;
            // 
            // chkT2
            // 
            this.chkT2.AutoSize = true;
            this.chkT2.Location = new System.Drawing.Point(20, 25);
            this.chkT2.Margin = new System.Windows.Forms.Padding(2);
            this.chkT2.Name = "chkT2";
            this.chkT2.Size = new System.Drawing.Size(39, 17);
            this.chkT2.TabIndex = 0;
            this.chkT2.Text = "T2";
            // 
            // chkT3
            // 
            this.chkT3.AutoSize = true;
            this.chkT3.Location = new System.Drawing.Point(60, 25);
            this.chkT3.Margin = new System.Windows.Forms.Padding(2);
            this.chkT3.Name = "chkT3";
            this.chkT3.Size = new System.Drawing.Size(39, 17);
            this.chkT3.TabIndex = 1;
            this.chkT3.Text = "T3";
            // 
            // chkT4
            // 
            this.chkT4.AutoSize = true;
            this.chkT4.Location = new System.Drawing.Point(100, 25);
            this.chkT4.Margin = new System.Windows.Forms.Padding(2);
            this.chkT4.Name = "chkT4";
            this.chkT4.Size = new System.Drawing.Size(39, 17);
            this.chkT4.TabIndex = 2;
            this.chkT4.Text = "T4";
            // 
            // chkT5
            // 
            this.chkT5.AutoSize = true;
            this.chkT5.Location = new System.Drawing.Point(140, 25);
            this.chkT5.Margin = new System.Windows.Forms.Padding(2);
            this.chkT5.Name = "chkT5";
            this.chkT5.Size = new System.Drawing.Size(39, 17);
            this.chkT5.TabIndex = 3;
            this.chkT5.Text = "T5";
            // 
            // chkT6
            // 
            this.chkT6.AutoSize = true;
            this.chkT6.Location = new System.Drawing.Point(180, 25);
            this.chkT6.Margin = new System.Windows.Forms.Padding(2);
            this.chkT6.Name = "chkT6";
            this.chkT6.Size = new System.Drawing.Size(39, 17);
            this.chkT6.TabIndex = 4;
            this.chkT6.Text = "T6";
            // 
            // chkT7
            // 
            this.chkT7.AutoSize = true;
            this.chkT7.Location = new System.Drawing.Point(220, 25);
            this.chkT7.Margin = new System.Windows.Forms.Padding(2);
            this.chkT7.Name = "chkT7";
            this.chkT7.Size = new System.Drawing.Size(39, 17);
            this.chkT7.TabIndex = 5;
            this.chkT7.Text = "T7";
            // 
            // chkCN
            // 
            this.chkCN.AutoSize = true;
            this.chkCN.Location = new System.Drawing.Point(260, 25);
            this.chkCN.Margin = new System.Windows.Forms.Padding(2);
            this.chkCN.Name = "chkCN";
            this.chkCN.Size = new System.Drawing.Size(41, 17);
            this.chkCN.TabIndex = 6;
            this.chkCN.Text = "CN";
            // 
            // lblRegHeader
            // 
            this.lblRegHeader.AutoSize = true;
            this.lblRegHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRegHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblRegHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(152)))), ((int)(((byte)(217)))));
            this.lblRegHeader.Location = new System.Drawing.Point(15, 15);
            this.lblRegHeader.Name = "lblRegHeader";
            this.lblRegHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.lblRegHeader.Size = new System.Drawing.Size(244, 50);
            this.lblRegHeader.TabIndex = 0;
            this.lblRegHeader.Text = "📝 ĐĂNG KÝ DỊCH VỤ";
            // 
            // panelDivider
            // 
            this.panelDivider.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDivider.Location = new System.Drawing.Point(15, 625);
            this.panelDivider.Name = "panelDivider";
            this.panelDivider.Size = new System.Drawing.Size(350, 0);
            this.panelDivider.TabIndex = 3;
            // 
            // pnlRegActions
            // 
            this.pnlRegActions.Controls.Add(this.btnCancel);
            this.pnlRegActions.Controls.Add(this.btnRegister);
            this.pnlRegActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRegActions.Location = new System.Drawing.Point(15, 625);
            this.pnlRegActions.Name = "pnlRegActions";
            this.pnlRegActions.Size = new System.Drawing.Size(350, 60);
            this.pnlRegActions.TabIndex = 2;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(180, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "❌ Hủy bỏ";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(10, 10);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(150, 40);
            this.btnRegister.TabIndex = 0;
            this.btnRegister.Text = "✅ Đăng Ký Dịch Vụ";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.pnlRight.Controls.Add(this.dgvDangKy);
            this.pnlRight.Controls.Add(this.pnlSearch);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(380, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(20);
            this.pnlRight.Size = new System.Drawing.Size(620, 700);
            this.pnlRight.TabIndex = 1;
            // 
            // dgvDangKy
            // 
            this.dgvDangKy.AllowUserToAddRows = false;
            this.dgvDangKy.AllowUserToDeleteRows = false;
            this.dgvDangKy.AllowUserToResizeRows = false;
            this.dgvDangKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDangKy.BackgroundColor = System.Drawing.Color.White;
            this.dgvDangKy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDangKy.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDangKy.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDangKy.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDangKy.ColumnHeadersHeight = 45;
            this.dgvDangKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDangKy.EnableHeadersVisualStyles = false;
            this.dgvDangKy.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvDangKy.Location = new System.Drawing.Point(20, 110);
            this.dgvDangKy.Name = "dgvDangKy";
            this.dgvDangKy.ReadOnly = true;
            this.dgvDangKy.RowHeadersVisible = false;
            this.dgvDangKy.RowHeadersWidth = 51;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(123)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDangKy.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDangKy.RowTemplate.Height = 50;
            this.dgvDangKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDangKy.Size = new System.Drawing.Size(580, 570);
            this.dgvDangKy.TabIndex = 1;
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.Transparent;
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.button1);
            this.pnlSearch.Controls.Add(this.btnRefresh);
            this.pnlSearch.Controls.Add(this.lblListTitle);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(20, 20);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(580, 90);
            this.pnlSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSearch.ForeColor = System.Drawing.Color.Gray;
            this.txtSearch.Location = new System.Drawing.Point(5, 50);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(350, 22);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.Text = "Tìm kiếm đăng ký...";
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(123)))), ((int)(((byte)(250)))));
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(362, 50);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(58, 22);
            this.button1.TabIndex = 13;
            this.button1.Text = "Tìm";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(426, 50);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(99, 22);
            this.btnRefresh.TabIndex = 14;
            this.btnRefresh.Text = "🔄 Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblListTitle
            // 
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblListTitle.Location = new System.Drawing.Point(5, 10);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(246, 25);
            this.lblListTitle.TabIndex = 0;
            this.lblListTitle.Text = "📜 Lịch sử đăng ký dịch vụ";
            // 
            // frmDangKyDichVu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDangKyDichVu";
            this.Text = "Đăng Ký Dịch Vụ";
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlRegInfo.ResumeLayout(false);
            this.pnlRegInfo.PerformLayout();
            this.grpLichTap.ResumeLayout(false);
            this.grpLichTap.PerformLayout();
            this.pnlRegActions.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDangKy)).EndInit();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.ResumeLayout(false);

        }


        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRegInfo;
        private System.Windows.Forms.Label lblRegHeader;
        private System.Windows.Forms.Panel panelDivider;
        private System.Windows.Forms.Panel pnlRegActions;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblTenHoiVien;
        private System.Windows.Forms.TextBox txtTenHoiVien;
        private System.Windows.Forms.Label lblGoiTap;
        private System.Windows.Forms.ComboBox cboGoiTap;
        private System.Windows.Forms.Label lblThanhTien;
        private System.Windows.Forms.TextBox txtThanhTien;
        private System.Windows.Forms.Label lblHLV;
        private System.Windows.Forms.ComboBox cboHLV;
        private System.Windows.Forms.Label lblNgayBatDau;
        private System.Windows.Forms.DateTimePicker dtpNgayBatDau;
        private System.Windows.Forms.Label lblNgayKetThuc;
        private System.Windows.Forms.DateTimePicker dtpNgayKetThuc;
        private System.Windows.Forms.DateTimePicker dtpGioBatDau;
        private System.Windows.Forms.DateTimePicker dtpGioKetThuc;
        private System.Windows.Forms.Label lblGioTap;
        private System.Windows.Forms.Label lblDen;

        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.DataGridView dgvDangKy;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.Button btnChonHoiVien;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpLichTap;
        private System.Windows.Forms.CheckBox chkT2;
        private System.Windows.Forms.CheckBox chkT3;
        private System.Windows.Forms.CheckBox chkT4;
        private System.Windows.Forms.CheckBox chkT5;
        private System.Windows.Forms.CheckBox chkT6;
        private System.Windows.Forms.CheckBox chkT7;
        private System.Windows.Forms.CheckBox chkCN;
        private System.Windows.Forms.Label lblCaTap;
        private System.Windows.Forms.ComboBox cboCaTap;
    }
}



