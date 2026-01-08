using QLGYM.DAL;
using QLGYM.GUI.Controls;
using QLGYM.GUI.Helpers;
using QLGYM.GUI.POS_Module;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.Member_Module
{
    public partial class frmHoiVien_Details : Form
    {
        private int _hoiVienId;
        private HoiVien _hoiVien;
        private ContextMenuStrip cmsRegistrations;
        private ToolStripMenuItem tsmiPayNow;
        private ToolStripMenuItem tsmiEdit;
        private ToolStripMenuItem tsmiPause;
        private ToolStripMenuItem tsmiResume;
        private ToolStripMenuItem tsmiCancel;

        public frmHoiVien_Details(int hoiVienId)
        {
            InitializeComponent();
            _hoiVienId = hoiVienId;
            InitializeContextMenu();
        }

        private void frmHoiVien_Details_Load(object sender, EventArgs e)
        {
            // Add gradient paint event for header
            pnlHeader.Paint += PnlHeader_Paint;
            
            // Style DataGridView TRƯỚC khi load data để RowTemplate.Height áp dụng đúng
            UIStyles.StyleDataGridView(dgvRegistrations);
            dgvRegistrations.RowTemplate.Height = 55;
            dgvRegistrations.ColumnHeadersHeight = 50;
            
            // Override header style to dark (giống các form khác)
            dgvRegistrations.EnableHeadersVisualStyles = false;
            dgvRegistrations.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvRegistrations.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRegistrations.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            
            LoadMemberInfo();
            LoadRegistrations();
        }

        private void PnlHeader_Paint(object sender, PaintEventArgs e)
        {
            // Gradient từ đen sang xám
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                pnlHeader.ClientRectangle,
                Color.FromArgb(30, 30, 30),   // Đen
                Color.FromArgb(80, 80, 80),   // Xám
                System.Drawing.Drawing2D.LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, pnlHeader.ClientRectangle);
            }
        }

        private void InitializeContextMenu()
        {
            cmsRegistrations = new ContextMenuStrip();
            tsmiPayNow = new ToolStripMenuItem("Thanh Toán Ngay");
            tsmiEdit = new ToolStripMenuItem("Chỉnh Sửa / Nâng Cấp");
            tsmiPause = new ToolStripMenuItem("Tạm Dừng");
            tsmiResume = new ToolStripMenuItem("Kích Hoạt Lại");
            tsmiCancel = new ToolStripMenuItem("Hủy Đăng Ký");

            cmsRegistrations.Items.AddRange(new ToolStripItem[] {
                tsmiPayNow,
                new ToolStripSeparator(),
                tsmiEdit,
                tsmiPause,
                tsmiResume,
                new ToolStripSeparator(),
                tsmiCancel
            });

            tsmiPayNow.Click += TsmiPayNow_Click;
            tsmiEdit.Click += TsmiEdit_Click;
            tsmiPause.Click += TsmiPause_Click;
            tsmiResume.Click += TsmiResume_Click;
            tsmiCancel.Click += TsmiCancel_Click;

            dgvRegistrations.ContextMenuStrip = cmsRegistrations;
        }

        private void LoadMemberInfo()
        {
            using (var context = new GymContext())
            {
                _hoiVien = context.HoiViens.Find(_hoiVienId);
                if (_hoiVien != null)
                {
                    lblMemberName.Text = $"Tên: {_hoiVien.HoTen}";
                    lblMemberPhone.Text = $"SĐT: {_hoiVien.SoDienThoai ?? "N/A"}";
                    lblMemberEmail.Text = $"Email: {_hoiVien.Email ?? "N/A"}";
                    
                    // Update status display
                    if (_hoiVien.TrangThai == "Hoạt động")
                    {
                        lblMemberStatus.Text = "● HOẠT ĐỘNG";
                        lblMemberStatus.ForeColor = Color.FromArgb(0, 192, 0);
                    }
                    else
                    {
                        lblMemberStatus.Text = "● NGƯNG HOẠT ĐỘNG";
                        lblMemberStatus.ForeColor = Color.Gray;
                    }
                }
            }
        }

        private void LoadRegistrations()
        {
            using (var context = new GymContext())
            {
                var query = context.DangKies
                    .Where(d => d.HoiVienId == _hoiVienId)
                    .AsQueryable();

                // Get All Data
                var rawData = query.OrderByDescending(d => d.NgayBatDau).ToList();

                var registrations = rawData.Select(d => new
                {
                    d.DangKyId,
                    GoiTap = d.GoiTap.TenGoi,
                    d.NgayBatDau,
                    d.NgayHetHan,
                    d.TrangThai,
                    HuanLuyenVien = d.HuanLuyenVien != null ? d.HuanLuyenVien.TenHLV : "Không có",
                    SoTienGoi = d.GoiTap.Gia,
                    ThanhToan = d.ThanhToans.Any() ? "Đã thanh toán" : "Chưa thanh toán"
                }).ToList();

                dgvRegistrations.DataSource = registrations;
                SetupGrid();
                UpdateStatistics(rawData.Count);
            }
        }

        private void SetupGrid()
        {
            // Set column headers
            if (dgvRegistrations.Columns["DangKyId"] != null)
            {
                dgvRegistrations.Columns["DangKyId"].HeaderText = "Mã ĐK";
                dgvRegistrations.Columns["DangKyId"].Width = 60;
            }
            if (dgvRegistrations.Columns["GoiTap"] != null) dgvRegistrations.Columns["GoiTap"].HeaderText = "Gói Tập";
            if (dgvRegistrations.Columns["NgayBatDau"] != null) dgvRegistrations.Columns["NgayBatDau"].HeaderText = "Ngày Bắt Đầu";
            if (dgvRegistrations.Columns["NgayHetHan"] != null) dgvRegistrations.Columns["NgayHetHan"].HeaderText = "Ngày Hết Hạn";
            if (dgvRegistrations.Columns["TrangThai"] != null) dgvRegistrations.Columns["TrangThai"].HeaderText = "Trạng Thái";
            if (dgvRegistrations.Columns["HuanLuyenVien"] != null) dgvRegistrations.Columns["HuanLuyenVien"].HeaderText = "HLV";
            if (dgvRegistrations.Columns["SoTienGoi"] != null)
            {
                dgvRegistrations.Columns["SoTienGoi"].HeaderText = "Số Tiền";
                dgvRegistrations.Columns["SoTienGoi"].DefaultCellStyle.Format = "N0";
            }
            if (dgvRegistrations.Columns["ThanhToan"] != null) dgvRegistrations.Columns["ThanhToan"].HeaderText = "Thanh Toán";
        }

        private void UpdateStatistics(int totalRegs)
        {
            using (var context = new GymContext())
            {
                var stats = context.DangKies
                    .Where(d => d.HoiVienId == _hoiVienId)
                    .GroupBy(d => 1)
                    .Select(g => new
                    {
                        Total = g.Count(),
                        Active = g.Count(d => d.TrangThai == "Hoạt động"),
                        TotalSpent = g.Sum(d => (decimal?)d.GoiTap.Gia) ?? 0
                    })
                    .FirstOrDefault();

                if (stats != null)
                {
                    lblTotalRegs.Text = $"📋 Tổng đăng ký: {stats.Total}";
                    lblActivePackages.Text = $"✓ Gói đang hoạt động: {stats.Active}";
                    lblTotalSpent.Text = $"💰 Tổng chi tiêu: {stats.TotalSpent:N0}đ";
                }
            }
        }

        // Context Menu Handlers - Reusing logic from frmDangKyDichVu
        private void TsmiPayNow_Click(object sender, EventArgs e)
        {
            if (dgvRegistrations.CurrentRow == null) return;
            int dkId = (int)dgvRegistrations.CurrentRow.Cells["DangKyId"].Value;

            using (var context = new GymContext())
            {
                var dk = context.DangKies.Include("GoiTap").FirstOrDefault(d => d.DangKyId == dkId);
                if (dk != null)
                {
                    string trangThai = (dk.TrangThai ?? "").Trim();
                    
                    if (trangThai.Equals("Chưa thanh toán", StringComparison.OrdinalIgnoreCase))
                    {
                        decimal amount = dk.GoiTap.Gia;
                        frmThanhToan frmPay = new frmThanhToan(dkId, amount);
                        if (frmPay.ShowDialog() == DialogResult.OK)
                        {
                            dk.TrangThai = "Đang hiệu lực"; // Use DB's status naming
                            context.SaveChanges();
                            MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadRegistrations();
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Gói tập này đã thanh toán hoặc đã hủy.\nTrạng thái: '{trangThai}'", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void TsmiEdit_Click(object sender, EventArgs e)
        {
            if (dgvRegistrations.CurrentRow == null) return;
            int dkId = (int)dgvRegistrations.CurrentRow.Cells["DangKyId"].Value;

            frmDangKyEdit frmEdit = new frmDangKyEdit(dkId);
            if (frmEdit.ShowDialog() == DialogResult.OK)
            {
                LoadRegistrations();
            }
        }

        private void TsmiPause_Click(object sender, EventArgs e)
        {
            if (dgvRegistrations.CurrentRow == null) return;
            int dkId = (int)dgvRegistrations.CurrentRow.Cells["DangKyId"].Value;

            using (var context = new GymContext())
            {
                var dk = context.DangKies.FirstOrDefault(d => d.DangKyId == dkId);
                if (dk != null)
                {
                    string trangThai = (dk.TrangThai ?? "").Trim();
                    
                    // Accept both "Hoạt động" and "Đang hiệu lực" as active status
                    bool isActive = trangThai.Equals("Hoạt động", StringComparison.OrdinalIgnoreCase) || 
                                   trangThai.Equals("Đang hiệu lực", StringComparison.OrdinalIgnoreCase);
                    
                    if (isActive)
                    {
                        if (MessageBox.Show($"Bạn có chắc muốn TẠM DỪNG gói tập #{dkId}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            dk.TrangThai = "Tạm dừng";
                            dk.NgayBatDauTamDung = DateTime.Now;
                            context.SaveChanges();
                            LoadRegistrations();
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Chỉ có thể tạm dừng gói đang hoạt động.\nTrạng thái hiện tại: '{trangThai}'", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void TsmiResume_Click(object sender, EventArgs e)
        {
            if (dgvRegistrations.CurrentRow == null) return;
            int dkId = (int)dgvRegistrations.CurrentRow.Cells["DangKyId"].Value;

            using (var context = new GymContext())
            {
                var dk = context.DangKies.FirstOrDefault(d => d.DangKyId == dkId);
                if (dk != null)
                {
                    string trangThai = (dk.TrangThai ?? "").Trim();
                    
                    if (trangThai.Equals("Tạm dừng", StringComparison.OrdinalIgnoreCase))
                    {
                        DateTime startPause = dk.NgayBatDauTamDung ?? DateTime.Now;
                        TimeSpan pausedDuration = DateTime.Now - startPause;
                        int daysToAdd = (int)Math.Ceiling(pausedDuration.TotalDays);

                        if (MessageBox.Show($"Kích hoạt lại gói tập #{dkId}?\nThời gian tạm dừng: {daysToAdd} ngày.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            dk.TrangThai = "Đang hiệu lực"; // Use DB's status naming
                            dk.NgayHetHan = dk.NgayHetHan.AddDays(daysToAdd);
                            dk.NgayBatDauTamDung = null;
                            context.SaveChanges();
                            MessageBox.Show($"Đã kích hoạt lại! Hạn mới: {dk.NgayHetHan:dd/MM/yyyy}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadRegistrations();
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Chỉ có thể kích hoạt lại gói đang 'Tạm dừng'.\nTrạng thái hiện tại: '{trangThai}'", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void TsmiCancel_Click(object sender, EventArgs e)
        {
            if (dgvRegistrations.CurrentRow == null) return;
            int dkId = (int)dgvRegistrations.CurrentRow.Cells["DangKyId"].Value;

            if (MessageBox.Show("Bạn có chắc chắn muốn HỦY gói đăng ký này không?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (var context = new GymContext())
                {
                    var dk = context.DangKies.FirstOrDefault(d => d.DangKyId == dkId);
                    if (dk != null)
                    {
                        dk.TrangThai = "Đã hủy";
                        context.SaveChanges();
                        LoadRegistrations();
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
