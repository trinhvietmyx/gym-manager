using QLGYM.BUS;
using QLGYM.DAL;
using QLGYM.GUI.Controls;
using QLGYM.GUI.Helpers;
using QLGYM.GUI.Member_Module;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.POS_Module
{
    public partial class frmDangKyDichVu : Form
    {
        private int _selectedHoiVienId = -1;
        private bool _isBindingData = false; // Flag to prevent event loops during binding
        private System.Windows.Forms.ContextMenuStrip cmsOptions;
        private System.Windows.Forms.ToolStripMenuItem tsmiThanhToan;
        private System.Windows.Forms.ToolStripMenuItem tsmiEdit;
        private System.Windows.Forms.ToolStripMenuItem tsmiTamDung;
        private System.Windows.Forms.ToolStripMenuItem tsmiKichHoat;
        private System.Windows.Forms.ToolStripMenuItem tsmiHuy;
        
        // New Shift Controls
        
        public frmDangKyDichVu()
        {
            InitializeComponent();
            InitializeContextMenu();
            
            LoadCaTapOptions(); // Load shifts
            LoadComboBoxes();
            LoadData(); 
        }



        private void ApplyModernLayout()
        {
            // Background
            this.BackColor = UIStyles.BackGround;
            
            // Left Panel (Registration Wizard)
            pnlLeft.BackColor = UIStyles.CardBg;
            pnlLeft.Padding = new Padding(25);
            // pnlRegInfo and pnlRegActions container
            pnlRegInfo.BackColor = Color.Transparent;
            pnlRegActions.BackColor = Color.Transparent;

            // Headers
            if (lblRegHeader != null)
            {
                lblRegHeader.Text = "📝 ĐĂNG KÝ DỊCH VỤ";
                lblRegHeader.Font = UIStyles.SubtitleFont;
                lblRegHeader.ForeColor = UIStyles.Primary;
            }
            if (lblListTitle != null)
            {
                lblListTitle.Font = UIStyles.SubtitleFont;
                lblListTitle.ForeColor = UIStyles.Primary;
            }

            // Inputs Styling
            StyleInputGroup(lblTenHoiVien, txtTenHoiVien);
            StyleInputGroup(lblGoiTap, cboGoiTap);
            StyleInputGroup(lblHLV, cboHLV);
            StyleInputGroup(lblNgayBatDau, dtpNgayBatDau);
            StyleInputGroup(lblNgayKetThuc, dtpNgayKetThuc);
            
            // Total Price - Make it huge
            if (lblThanhTien != null)
            {
                lblThanhTien.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
                lblThanhTien.ForeColor = UIStyles.TextSecondary;
            }
            if (txtThanhTien != null)
            {
                txtThanhTien.BackColor = Color.FromArgb(249, 250, 251); // Very light gray
                txtThanhTien.BorderStyle = BorderStyle.None; // Or Matte border
                txtThanhTien.Font = new Font("Segoe UI", 20F, FontStyle.Bold); // Big price
                txtThanhTien.ForeColor = UIStyles.Success; // Green for money
                txtThanhTien.TextAlign = HorizontalAlignment.Right;
            }

            // Buttons
            UIStyles.StylePrimaryButton(btnChonHoiVien, "👤");
            UIStyles.StyleSuccessButton(btnRegister, "✅");
            btnRegister.Height = 50; // Bigger CTA
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            UIStyles.StyleDangerButton(btnCancel, "❌");
            
            // Search & Grid
            UIStyles.StyleTextBox(txtSearch);
            UIStyles.AddPlaceholder(txtSearch, "Tìm kiếm đăng ký...");
            //UIStyles.StylePrimaryButton(btnSearch, "🔍");
            UIStyles.StylePrimaryButton(button1, "🔍");
            UIStyles.StylePrimaryButton(btnRefresh, "🔄");
            UIStyles.StyleCard(pnlSearch);
            
            UIStyles.StyleDataGridView(dgvDangKy);
        }

        private void StyleInputGroup(Label lbl, Control ctrl)
        {
            if (lbl != null)
            {
                lbl.Font = UIStyles.BodyFont;
                lbl.ForeColor = UIStyles.TextSecondary;
            }
            if (ctrl != null)
            {
                ctrl.Font = UIStyles.BodyFont;
                if (ctrl is TextBox txt) UIStyles.StyleTextBox(txt);
                if (ctrl is ComboBox cbo)
                {
                    cbo.FlatStyle = FlatStyle.Flat;
                    cbo.BackColor = Color.White;
                }
            }
        }

        private void LoadComboBoxes()
        {
            using (var context = new GymContext())
            {
                // Load GoiTap
                cboGoiTap.DataSource = context.GoiTaps.ToList();
                cboGoiTap.DisplayMember = "TenGoi";
                cboGoiTap.ValueMember = "GoiTapId";

                // Load HLV - Try to load active trainers first, fallback to all
                var hlvList = context.HuanLuyenViens
                    .Where(h => h.TrangThai == "Hoạt động")
                    .Select(h => new 
                    { 
                        h.HLVId, 
                        h.TenHLV, 
                        ActiveClients = h.DangKies.Count(d => d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động") 
                    })
                    .ToList();
                
                // If no active trainers found, load all
                if (hlvList.Count == 0)
                {
                    hlvList = context.HuanLuyenViens
                        .Select(h => new 
                        { 
                            h.HLVId, 
                            h.TenHLV, 
                            ActiveClients = h.DangKies.Count(d => d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động") 
                        })
                        .ToList();
                }

                // Add empty option for "No Trainer"
                var hlvWithEmpty = new System.Collections.Generic.List<object>
                {
                    new { HLVId = (int?)null, DisplayName = "(Không chọn HLV)" }
                };
                
                // Format: "Nguyen Van A - Đang dạy: 3"
                hlvWithEmpty.AddRange(hlvList.Select(h => new 
                { 
                    HLVId = (int?)h.HLVId, 
                    DisplayName = $"{h.TenHLV}  (Đang dạy: {h.ActiveClients})" 
                }));

                cboHLV.DataSource = hlvWithEmpty;
                cboHLV.DisplayMember = "DisplayName"; // Changed from TenHLV to DisplayName
                cboHLV.ValueMember = "HLVId";
                cboHLV.SelectedIndex = 0; 
                
                System.Diagnostics.Debug.WriteLine($"Loaded {hlvList.Count} trainers into dropdown");
            }
        }

        private void LoadData(string keyword = "")
        {
            using (var context = new GymContext())
            {
                var query = context.DangKies.AsQueryable();

                if (!string.IsNullOrEmpty(keyword) && keyword != "Tìm kiếm đăng ký...")
                {
                    query = query.Where(d => d.HoiVien.HoTen.Contains(keyword) || d.GoiTap.TenGoi.Contains(keyword));
                }

                // Get All Data
                var rawData = query.OrderByDescending(d => d.NgayBatDau).ToList();

                var list = rawData.Select(d => new
                {
                    d.DangKyId,
                    TenHoiVien = d.HoiVien.HoTen,
                    TenGoiTap = d.GoiTap.TenGoi,
                    d.NgayBatDau,
                    d.NgayHetHan,
                    d.TrangThai,
                    ThanhToanGanNhat = d.ThanhToans.OrderByDescending(t => t.NgayThanhToan).Select(t => t.GhiChu).FirstOrDefault()
                }).ToList();

                dgvDangKy.DataSource = list;
                SetupGrid();
            }
        }

        private void SetupGrid()
        {
            // 1. Reset & Style cơ bản
            UIStyles.StyleDataGridView(dgvDangKy);

            // 2. Ép màu sắc (Ghi đè UIStyles nếu cần)
            dgvDangKy.EnableHeadersVisualStyles = false;
            dgvDangKy.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvDangKy.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDangKy.DefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 123, 250);

            // 3. Fix lỗi khoảng trắng: Fill toàn bộ
            dgvDangKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 4. Chia tỉ lệ cột (FillWeight)
            if (dgvDangKy.Columns["DangKyId"] != null)
            {
                dgvDangKy.Columns["DangKyId"].HeaderText = "Mã";
                dgvDangKy.Columns["DangKyId"].FillWeight = 10;
                dgvDangKy.Columns["DangKyId"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvDangKy.Columns["TenHoiVien"] != null)
            {
                dgvDangKy.Columns["TenHoiVien"].HeaderText = "Hội Viên";
                dgvDangKy.Columns["TenHoiVien"].FillWeight = 30;
            }

            if (dgvDangKy.Columns["TenGoiTap"] != null)
            {
                dgvDangKy.Columns["TenGoiTap"].HeaderText = "Gói Tập";
                dgvDangKy.Columns["TenGoiTap"].FillWeight = 25;
            }

            if (dgvDangKy.Columns["NgayBatDau"] != null)
            {
                dgvDangKy.Columns["NgayBatDau"].HeaderText = "Ngày Bắt Đầu";
                dgvDangKy.Columns["NgayBatDau"].FillWeight = 15;
                dgvDangKy.Columns["NgayBatDau"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvDangKy.Columns["NgayHetHan"] != null)
            {
                dgvDangKy.Columns["NgayHetHan"].HeaderText = "Hết Hạn";
                dgvDangKy.Columns["NgayHetHan"].FillWeight = 15;
                dgvDangKy.Columns["NgayHetHan"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvDangKy.Columns["TrangThai"] != null)
            {
                dgvDangKy.Columns["TrangThai"].HeaderText = "Trạng Thái";
                dgvDangKy.Columns["TrangThai"].FillWeight = 20;
                // Tô màu trạng thái cho sinh động
                // (Lưu ý: Logic tô màu từng dòng phải làm trong sự kiện CellFormatting, ở đây chỉ chỉnh Alignment)
                dgvDangKy.Columns["TrangThai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Ẩn cột không cần thiết nếu có
            if (dgvDangKy.Columns["ThanhToanGanNhat"] != null) dgvDangKy.Columns["ThanhToanGanNhat"].Visible = false;

            dgvDangKy.ClearSelection();
            
            // Hook up CellClick for Reverse Lookup
            dgvDangKy.CellClick -= dgvDangKy_CellClick; // safe remove
            dgvDangKy.CellClick += dgvDangKy_CellClick;
        }

        private void cboGoiTap_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePriceAndDate();
        }

        private void dtpNgayBatDau_ValueChanged(object sender, EventArgs e)
        {
            UpdatePriceAndDate();
        }

        private void UpdatePriceAndDate()
        {
            if (_isBindingData) return;

            if (cboGoiTap.SelectedItem is GoiTap selectedPackage)
            {
                // Update Price
                txtThanhTien.Text = selectedPackage.Gia.ToString("N0") + " VNĐ";

                // Update End Date
                dtpNgayKetThuc.Value = dtpNgayBatDau.Value.AddDays(selectedPackage.ThoiHanNgay);

                // ALWAYS ENABLE HLV selection - customers can choose trainer for any package
                cboHLV.Enabled = true;

                // Reload Trainers based on availability
                LoadAvailableTrainers(dtpNgayBatDau.Value, dtpNgayKetThuc.Value);
            }
        }

        private void LoadAvailableTrainers(DateTime start, DateTime end)
        {
            try
            {
                var trainerService = new TrainerService();
                // Get standard list from service
                var availableTrainers = trainerService.GetAvailableTrainers(start, end);

                // Need to enrich with Active Client count. 
                // Since service result doesn't have it, we query DB or assume service update later.
                // For now, let's just create a quick mapped list.
                // Ideally, we should fetch count again, but to optimize, let's keep it simple first.
                // Actually, let's quick query the counts for these visible trainers.
                
                System.Collections.Generic.List<dynamic> trainersWithCount = new System.Collections.Generic.List<dynamic>();

                using (var context = new GymContext())
                {
                    var trainerIds = availableTrainers.Select(t => t.HLVId).ToList();
                    var counts = context.HuanLuyenViens
                        .Where(h => trainerIds.Contains(h.HLVId))
                        .Select(h => new 
                        { 
                            h.HLVId, 
                            Count = h.DangKies.Count(d => d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động") 
                        })
                        .ToDictionary(k => k.HLVId, v => v.Count);

                    foreach (var t in availableTrainers)
                    {
                        int count = counts.ContainsKey(t.HLVId) ? counts[t.HLVId] : 0;
                        trainersWithCount.Add(new 
                        { 
                            HLVId = (int?)t.HLVId, 
                            DisplayName = $"{t.TenHLV}  (Đang dạy: {count})" 
                        });
                    }
                }

                // Add "No Trainer" option
                var hlvWithEmpty = new System.Collections.Generic.List<object>
                {
                    new { HLVId = (int?)null, DisplayName = "(Không chọn HLV)" }
                };
                hlvWithEmpty.AddRange(trainersWithCount);

                // Preserve selection if possible
                var currentVal = cboHLV.SelectedValue;

                cboHLV.DataSource = hlvWithEmpty;
                cboHLV.DisplayMember = "DisplayName"; // Consistency
                cboHLV.ValueMember = "HLVId";

                if (currentVal != null && trainersWithCount.Any(t => t.HLVId == (int)currentVal))
                {
                    cboHLV.SelectedValue = currentVal;
                }
                else
                {
                    cboHLV.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                // Soft fail - just load all if filtering fails? OR show error
                System.Diagnostics.Debug.WriteLine("Error loading available trainers: " + ex.Message);
            }
        }

        private void btnChonHoiVien_Click(object sender, EventArgs e)
        {
            frmMemberSelect frm = new frmMemberSelect();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                _selectedHoiVienId = frm.SelectedMemberId;
                txtTenHoiVien.Text = frm.SelectedMemberName;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (_selectedHoiVienId == -1) { MessageBox.Show("Vui lòng chọn hội viên!"); return; }
            if (cboGoiTap.SelectedIndex == -1) { MessageBox.Show("Vui lòng chọn gói tập!"); return; }

            try
            {
                using (var context = new GymContext())
                {
                    // 1. DUPLICATE CHECK
                    var activeSub = context.DangKies
                        .Where(d => d.HoiVienId == _selectedHoiVienId && d.TrangThai == "Hoạt động" && d.NgayHetHan >= DateTime.Now)
                        .OrderByDescending(d => d.NgayHetHan)
                        .FirstOrDefault();

                    if (activeSub != null)
                    {
                        var msg = $"Hội viên '{txtTenHoiVien.Text}' đang có gói tập còn hạn đến {activeSub.NgayHetHan:dd/MM/yyyy}.\nBạn có chắc chắn muốn đăng ký thêm gói mới không?";
                        if (MessageBox.Show(msg, "Cảnh báo trùng gói", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                        {
                            return;
                        }
                    }

                    // 2.5. TRAINER SCHEDULE CONFLICT CHECK
                    if (cboHLV.Enabled && cboHLV.SelectedIndex > 0 && cboHLV.SelectedValue != null)
                    {
                        var selectedHLVId = cboHLV.SelectedValue as int?;
                        if (selectedHLVId.HasValue)
                        {
                            // Gather selected days
                            List<int> proposedDays = new List<int>();
                            if (chkT2.Checked) proposedDays.Add(2);
                            if (chkT3.Checked) proposedDays.Add(3);
                            if (chkT4.Checked) proposedDays.Add(4);
                            if (chkT5.Checked) proposedDays.Add(5);
                            if (chkT6.Checked) proposedDays.Add(6);
                            if (chkT7.Checked) proposedDays.Add(7);
                            if (chkCN.Checked) proposedDays.Add(8);

                            if (proposedDays.Count == 0)
                            {
                                MessageBox.Show("Vui lòng chọn ít nhất một ngày tập!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            var trainerService = new TrainerService();
                            var conflictResult = trainerService.CheckTrainerScheduleConflict(
                                selectedHLVId.Value,
                                dtpNgayBatDau.Value,
                                dtpNgayKetThuc.Value,
                                proposedDays,
                                dtpGioBatDau.Value.TimeOfDay,
                                dtpGioKetThuc.Value.TimeOfDay
                            );

                            if (conflictResult.HasConflict)
                            {
                                MessageBox.Show(
                                    conflictResult.Message,
                                    "Huấn luyện viên đã có lịch",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );
                                return; // Không cho đăng ký
                            }
                        }
                    }


                    // 2. CREATE REGISTRATION (Status: Chưa thanh toán)
                    var dk = new DangKy
                    {
                        HoiVienId = _selectedHoiVienId,
                        GoiTapId = (int)cboGoiTap.SelectedValue,
                        NgayBatDau = dtpNgayBatDau.Value,
                        NgayHetHan = dtpNgayKetThuc.Value,
                        TrangThai = "Chưa thanh toán"
                    };

                    if (cboHLV.Enabled && cboHLV.SelectedIndex > 0)
                        dk.HLVId = (int)cboHLV.SelectedValue;

                    context.DangKies.Add(dk);
                    context.SaveChanges();

                    // 2.1 SAVE SCHEDULE (Lich Tap)
                    // Only if Trainer is selected
                    if (dk.HLVId.HasValue)
                    {
                        var timeStart = dtpGioBatDau.Value.TimeOfDay;
                        var timeEnd = dtpGioKetThuc.Value.TimeOfDay;
                        int hlvId = dk.HLVId.Value;

                        if (chkT2.Checked) AddLichTap(context, dk.DangKyId, hlvId, 2, timeStart, timeEnd);
                        if (chkT3.Checked) AddLichTap(context, dk.DangKyId, hlvId, 3, timeStart, timeEnd);
                        if (chkT4.Checked) AddLichTap(context, dk.DangKyId, hlvId, 4, timeStart, timeEnd);
                        if (chkT5.Checked) AddLichTap(context, dk.DangKyId, hlvId, 5, timeStart, timeEnd);
                        if (chkT6.Checked) AddLichTap(context, dk.DangKyId, hlvId, 6, timeStart, timeEnd);
                        if (chkT7.Checked) AddLichTap(context, dk.DangKyId, hlvId, 7, timeStart, timeEnd);
                        if (chkCN.Checked) AddLichTap(context, dk.DangKyId, hlvId, 8, timeStart, timeEnd);
                        
                        context.SaveChanges();
                    }

                    // 3. PAYMENT PROMPT
                    if (MessageBox.Show("Đăng ký thành công! Bạn có muốn thanh toán ngay không?", "Thanh Toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (cboGoiTap.SelectedItem is GoiTap selectedPackage)
                        {
                            decimal amount = selectedPackage.Gia;
                            frmThanhToan frmPay = new frmThanhToan(dk.DangKyId, amount);

                            // IF PAID SUCCESSFULLY
                            if (frmPay.ShowDialog() == DialogResult.OK)
                            {
                                dk.TrangThai = "Đang hiệu lực"; // Use DB's status naming  
                                context.SaveChanges();
                            }
                            else
                            {
                                MessageBox.Show("Đơn đăng ký đã tạo nhưng CHƯA THANH TOÁN.\nVui lòng thanh toán sau để kích hoạt.", "Chưa thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Đơn đăng ký đã tạo nhưng CHƯA THANH TOÁN.\nVui lòng thanh toán sau để kích hoạt.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            _selectedHoiVienId = -1;
            txtTenHoiVien.Text = "";
            cboGoiTap.SelectedIndex = -1;
            cboHLV.SelectedIndex = -1;
            dtpNgayBatDau.Value = DateTime.Now;
            txtThanhTien.Text = "";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Tìm kiếm đăng ký...") { txtSearch.Text = ""; txtSearch.ForeColor = Color.Black; }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Tìm kiếm đăng ký..."; txtSearch.ForeColor = Color.Gray; }
        }
        private void InitializeContextMenu()
        {
            this.cmsOptions = new System.Windows.Forms.ContextMenuStrip();
            this.tsmiThanhToan = new System.Windows.Forms.ToolStripMenuItem("Thanh Toán Ngay");
            this.tsmiEdit = new System.Windows.Forms.ToolStripMenuItem("Chỉnh Sửa / Nâng Cấp Gói");
            this.tsmiTamDung = new System.Windows.Forms.ToolStripMenuItem("Tạm Dừng Gói");
            this.tsmiKichHoat = new System.Windows.Forms.ToolStripMenuItem("Kích Hoạt Lại / Gia Hạn");
            this.tsmiHuy = new System.Windows.Forms.ToolStripMenuItem("Hủy Đăng Ký");
            var tsmiXoa = new System.Windows.Forms.ToolStripMenuItem("🗑️ Xóa Vĩnh Viễn");
            tsmiXoa.ForeColor = Color.Red;

            this.cmsOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiThanhToan,
                new System.Windows.Forms.ToolStripSeparator(),
                this.tsmiEdit,
                this.tsmiTamDung,
                this.tsmiKichHoat,
                new System.Windows.Forms.ToolStripSeparator(),
                this.tsmiHuy,
                new System.Windows.Forms.ToolStripSeparator(),
                tsmiXoa
            });

            this.tsmiThanhToan.Click += new EventHandler(tsmiThanhToan_Click);
            this.tsmiEdit.Click += new EventHandler(tsmiEdit_Click);
            this.tsmiTamDung.Click += new EventHandler(tsmiTamDung_Click);
            this.tsmiKichHoat.Click += new EventHandler(tsmiKichHoat_Click);
            this.tsmiHuy.Click += new EventHandler(tsmiHuy_Click);
            tsmiXoa.Click += new EventHandler(tsmiXoa_Click);

            this.dgvDangKy.ContextMenuStrip = this.cmsOptions;
        }

        private void tsmiThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvDangKy.CurrentRow == null) return;
            int dkId = (int)dgvDangKy.CurrentRow.Cells["DangKyId"].Value;

            using (var context = new GymContext())
            {
                var dk = context.DangKies.Include("GoiTap").FirstOrDefault(d => d.DangKyId == dkId);
                if (dk != null && dk.TrangThai == "Chưa thanh toán")
                {
                    // Kiểm tra hội viên đã có đăng ký "Đang hiệu lực" chưa
                    var existingActive = context.DangKies
                        .FirstOrDefault(d => d.HoiVienId == dk.HoiVienId 
                                          && d.TrangThai == "Đang hiệu lực"
                                          && d.DangKyId != dkId);
                    
                    if (existingActive != null)
                    {
                        var result = MessageBox.Show(
                            $"Hội viên này đã có gói tập đang hiệu lực (Mã ĐK: {existingActive.DangKyId}).\n" +
                            "Bạn có muốn chuyển gói cũ sang 'Hết hạn' và kích hoạt gói mới không?",
                            "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        
                        if (result == DialogResult.Yes)
                        {
                            existingActive.TrangThai = "Hết hạn";
                        }
                        else
                        {
                            return;
                        }
                    }

                    decimal amount = dk.GoiTap.Gia;
                    frmThanhToan frmPay = new frmThanhToan(dkId, amount);
                    if (frmPay.ShowDialog() == DialogResult.OK)
                    {
                        dk.TrangThai = "Đang hiệu lực"; // Use DB's status naming
                        try
                        {
                            context.SaveChanges();
                            MessageBox.Show("Thanh toán thành công! Gói tập đã được kích hoạt.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        catch (Exception ex)
                        {
                            string innerMsg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                            MessageBox.Show($"Lỗi khi lưu: {innerMsg}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Gói tập này đã thanh toán hoặc đã hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void tsmiEdit_Click(object sender, EventArgs e)
        {
            if (dgvDangKy.CurrentRow == null) return;
            int dkId = (int)dgvDangKy.CurrentRow.Cells["DangKyId"].Value;

            frmDangKyEdit frmEdit = new frmDangKyEdit(dkId);
            if (frmEdit.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void tsmiTamDung_Click(object sender, EventArgs e)
        {
            if (dgvDangKy.CurrentRow == null) return;
            int dkId = (int)dgvDangKy.CurrentRow.Cells["DangKyId"].Value;

            using (var context = new GymContext())
            {
                var dk = context.DangKies.FirstOrDefault(d => d.DangKyId == dkId);
                if (dk != null)
                {
                    string trangThai = (dk.TrangThai ?? "").Trim();
                    bool isActive = trangThai.Equals("Hoạt động", StringComparison.OrdinalIgnoreCase) || 
                                   trangThai.Equals("Đang hiệu lực", StringComparison.OrdinalIgnoreCase);
                    
                    if (isActive)
                    {
                        if (MessageBox.Show($"Bạn có chắc muốn TẠM DỪNG gói tập #{dkId}?\nNgày bắt đầu tạm dừng: {DateTime.Now:dd/MM/yyyy}", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            dk.TrangThai = "Tạm dừng";
                            dk.NgayBatDauTamDung = DateTime.Now;
                            context.SaveChanges();
                            LoadData();
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Chỉ có thể tạm dừng gói đang hoạt động.\nTrạng thái: '{trangThai}'", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void tsmiKichHoat_Click(object sender, EventArgs e)
        {
            if (dgvDangKy.CurrentRow == null) return;
            int dkId = (int)dgvDangKy.CurrentRow.Cells["DangKyId"].Value;

            using (var context = new GymContext())
            {
                var dk = context.DangKies.FirstOrDefault(d => d.DangKyId == dkId);
                if (dk != null && dk.TrangThai == "Tạm dừng")
                {
                    // LOGIC BÙ NGÀY:
                    // Số ngày đã dừng = Now - NgayBatDauTamDung
                    // NgayHetHanMoi = NgayHetHanCu + SoNgayDaDung
                    
                    DateTime startPause = dk.NgayBatDauTamDung ?? DateTime.Now;
                    TimeSpan pausedDuration = DateTime.Now - startPause;
                    int daysToAdd = (int)Math.Ceiling(pausedDuration.TotalDays); // Làm tròn lên

                    if (MessageBox.Show($"Kích hoạt lại gói tập #{dkId}?\nThời gian tạm dừng: {daysToAdd} ngày.\nNgày hết hạn sẽ được cộng thêm tương ứng.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        dk.TrangThai = "Đang hiệu lực"; // Use DB's status naming
                        dk.NgayHetHan = dk.NgayHetHan.AddDays(daysToAdd);
                        dk.NgayBatDauTamDung = null; // Clear pause date
                        
                        context.SaveChanges();
                        MessageBox.Show($"Đã kích hoạt lại! Hạn mới: {dk.NgayHetHan:dd/MM/yyyy}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
                else
                {
                    MessageBox.Show("Chỉ có thể kích hoạt lại gói đang 'Tạm dừng'.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void tsmiHuy_Click(object sender, EventArgs e)
        {
            if (dgvDangKy.CurrentRow == null) return;
            int dkId = (int)dgvDangKy.CurrentRow.Cells["DangKyId"].Value;

            if (MessageBox.Show("Bạn có chắc chắn muốn HỦY gói đăng ký này không?\nHành động này không thể hoàn tác.", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (var context = new GymContext())
                {
                    var dk = context.DangKies.FirstOrDefault(d => d.DangKyId == dkId);
                    if (dk != null)
                    {
                        // Thay vì xóa, ta set trạng thái Hủy để lưu lịch sử
                        // Tuy nhiên nếu người dùng muốn xóa hẳn (ví dụ nhập sai), ta có thể xóa.
                        // Yêu cầu người dùng là "cho phép chỉnh sửa", ở đây ta cho phép Hủy.
                        // Để an toàn, set TrangThai = "Đã hủy"
                        dk.TrangThai = "Đã hủy";
                        context.SaveChanges();
                        LoadData();
                    }
                }
            }
        }

        private void tsmiXoa_Click(object sender, EventArgs e)
        {
            if (dgvDangKy.CurrentRow == null) return;
            int dkId = (int)dgvDangKy.CurrentRow.Cells["DangKyId"].Value;
            string tenHV = dgvDangKy.CurrentRow.Cells["TenHoiVien"].Value?.ToString() ?? "";

            var result = MessageBox.Show(
                $"⚠️ XÓA VĨNH VIỄN\n\n" +
                $"Bạn sắp xóa đăng ký #{dkId} của hội viên '{tenHV}'.\n\n" +
                $"Hành động này sẽ XÓA:\n" +
                $"• Bản ghi đăng ký\n" +
                $"• Lịch tập liên quan\n" +
                $"• Lịch sử thanh toán\n\n" +
                $"⛔ KHÔNG THỂ HOÀN TÁC! Tiếp tục?",
                "Xác nhận xóa vĩnh viễn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var context = new GymContext())
                    {
                        // 1. Delete related LichTap
                        var lichTaps = context.LichTaps.Where(l => l.DangKyId == dkId).ToList();
                        context.LichTaps.RemoveRange(lichTaps);

                        // 2. Delete related ThanhToan
                        var thanhToans = context.ThanhToans.Where(t => t.DangKyId == dkId).ToList();
                        context.ThanhToans.RemoveRange(thanhToans);

                        // 3. Delete DangKy
                        var dk = context.DangKies.FirstOrDefault(d => d.DangKyId == dkId);
                        if (dk != null)
                        {
                            context.DangKies.Remove(dk);
                        }

                        context.SaveChanges();
                        MessageBox.Show("✅ Đã xóa thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnChonHoiVien_Click_1(object sender, EventArgs e)
        {
            frmMemberSelect frm = new frmMemberSelect();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                _selectedHoiVienId = frm.SelectedMemberId;
                txtTenHoiVien.Text = frm.SelectedMemberName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";    
            LoadData(); 
            ClearForm();
            txtSearch_Leave(null, null); // Reset placeholder
        }


        private void cboHLV_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng có chọn HLV hợp lệ không (SelectedValue phải là số int)
            bool hasTrainer = false;
            
            try
            {
                if (cboHLV.SelectedIndex > 0 && cboHLV.SelectedValue != null)
                {
                    // Ensure it is int
                    if (int.TryParse(cboHLV.SelectedValue.ToString(), out int id))
                    {
                        hasTrainer = true;
                    }
                }
            }
            catch { }

            // 1. Hiện/Ẩn bảng chọn lịch tập
            if (grpLichTap != null) 
            {
                 grpLichTap.Visible = hasTrainer;
            }
        }

        private void AddLichTap(GymContext context, int dangKyId, int hlvId, int thu, TimeSpan start, TimeSpan end)
        {
            context.LichTaps.Add(new LichTap
            {
                DangKyId = dangKyId,
                HuanLuyenVienId = hlvId,
                ThuTrongTuan = thu,
                GioBatDau = start,
                GioKetThuc = end,
                GhiChu = ""
            });
        }
        private void dgvDangKy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore header click

            try
            {
                if (dgvDangKy.Rows[e.RowIndex].Cells["DangKyId"].Value == null) return;
                
                int dkId = (int)dgvDangKy.Rows[e.RowIndex].Cells["DangKyId"].Value;

                using (var context = new GymContext())
                {
                    // Fetch full details
                    var dk = context.DangKies
                        .Include("HoiVien")
                        .Include("GoiTap")
                        .FirstOrDefault(d => d.DangKyId == dkId);

                    if (dk != null)
                    {
                        try
                        {
                            _isBindingData = true; // Block events

                            // 0. Reset Trainer List to ensure we can see the assigned trainer
                            // (If we were previously filtering, the assigned trainer might be hidden)
                            LoadComboBoxes(); 

                            // 1. Populate Member
                            _selectedHoiVienId = dk.HoiVienId;
                            txtTenHoiVien.Text = dk.HoiVien.HoTen;

                            // 2. Populate Package
                            if (cboGoiTap.Items.Count > 0)
                            {
                                cboGoiTap.SelectedValue = dk.GoiTapId;
                                
                                // Manually set Price/EndDate since we blocked the event logic
                                if (cboGoiTap.SelectedItem is GoiTap pkg)
                                {
                                    txtThanhTien.Text = pkg.Gia.ToString("N0") + " VNĐ";
                                }
                            }

                            // 3. Populate Dates
                            dtpNgayBatDau.Value = dk.NgayBatDau;
                            dtpNgayKetThuc.Value = dk.NgayHetHan;

                            // 4. Populate Trainer (Crucial)
                            if (dk.HLVId.HasValue)
                            {
                                cboHLV.SelectedValue = dk.HLVId.Value;
                            }
                            else
                            {
                                cboHLV.SelectedIndex = 0; // (Không chọn HLV)
                            }
                        }
                        finally
                        {
                            _isBindingData = false; // Release lock
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error binding grid to inputs: " + ex.Message);
            }
        }
        
        public class ShiftItem
        {
            public int CaId { get; set; }
            public string Name { get; set; }
            public int StartH { get; set; }
            public int EndH { get; set; }
        }

        private void LoadCaTapOptions()
        {
            var shifts = new System.Collections.Generic.List<ShiftItem>();
            int startHour = 6;
            for (int i = 1; i <= 13; i++)
            {
                shifts.Add(new ShiftItem
                { 
                    CaId = i, 
                    Name = $"Ca {i} ({startHour + i - 1}:00 - {startHour + i}:00)",
                    StartH = startHour + i - 1,
                    EndH = startHour + i
                });
            }
            cboCaTap.DataSource = shifts;
            cboCaTap.DisplayMember = "Name";
            cboCaTap.ValueMember = "CaId";
            
            if (cboCaTap.Items.Count > 0)
                cboCaTap.SelectedIndex = 0; // Default Ca 1
        }

        private void cboCaTap_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCaTap.SelectedItem != null && cboCaTap.SelectedItem is ShiftItem shift)
            {
                // Update DTPs
                DateTime baseDate = DateTime.Today;
                dtpGioBatDau.Value = baseDate.AddHours(shift.StartH);
                dtpGioKetThuc.Value = baseDate.AddHours(shift.EndH);
            }
        }

        private void pnlRegInfo_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
