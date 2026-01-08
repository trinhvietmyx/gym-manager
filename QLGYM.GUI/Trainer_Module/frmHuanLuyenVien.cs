using QLGYM.DAL;
using QLGYM.GUI.Helpers;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.Trainer_Module
{
    public partial class frmHuanLuyenVien : Form
    {
        private int _selectedId = -1;
        private string _currentAvatarPath = "";

        public frmHuanLuyenVien()
        {
            InitializeComponent();
            cboGioiTinh.SelectedIndex = 0;

            // Subscribe to Paint event for Circular Avatar
            picAvatar.Paint += PicAvatar_Paint;

            LoadData();
        }

        private void ApplyUIStyles()
        {
            // Form Background
            this.BackColor = UIStyles.BackGround;

            // Panel Styling
            // Left Panel (Profile) - Make it a clean card
            pnlLeft.BackColor = UIStyles.CardBg;
            pnlLeft.Padding = new Padding(20);
            // If it's a card, maybe we don't need StyleCard border if it takes full height?
            // But let's keep it clean white.

            // Right Panel (Grid area)
            pnlRight.BackColor = UIStyles.BackGround; // Transparent or background color

            // Search Panel - Floating Card
            if (pnlSearch != null) UIStyles.StyleCard(pnlSearch);

            // Headers
            if (lblProfileHeader != null)
            {
                lblProfileHeader.Font = UIStyles.SubtitleFont;
                lblProfileHeader.ForeColor = UIStyles.Primary;
            }
            if (lblListTitle != null)
            {
                lblListTitle.Font = UIStyles.SubtitleFont;
                lblListTitle.ForeColor = UIStyles.Primary;
            }

            // Inputs
            UIStyles.StyleTextBox(txtTenHLV);
            UIStyles.StyleTextBox(txtSDT);
            UIStyles.StyleTextBox(txtChuyenMon);
            UIStyles.StyleTextBox(txtLuong);
            UIStyles.StyleTextBox(txtSearch);
            UIStyles.AddPlaceholder(txtSearch, "Tìm kiếm HLV...");

            // Style buttons
            UIStyles.StyleSuccessButton(btnSave, "💾");
            UIStyles.StyleDangerButton(btnDelete, "🗑️");
            UIStyles.StylePrimaryButton(btnRefresh, "🔄");
            UIStyles.StylePrimaryButton(btnSearch, "🔍");

            // Setup Combobox
            cboGioiTinh.BackColor = Color.White;
            cboGioiTinh.FlatStyle = FlatStyle.Flat;
            cboGioiTinh.Font = UIStyles.BodyFont;
        }

        private void PicAvatar_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, picAvatar.Width - 1, picAvatar.Height - 1);
            Region rg = new Region(gp);
            picAvatar.Region = rg;
        }

        private void LoadData(string keyword = "")
        {
            using (var context = new GymContext())
            {
                var query = context.HuanLuyenViens.AsQueryable();

                if (!string.IsNullOrEmpty(keyword) && keyword != "Tìm kiếm HLV...")
                {
                    query = query.Where(h => h.TenHLV.Contains(keyword) || h.SoDienThoai.Contains(keyword) || h.ChuyenMonChinh.Contains(keyword));
                }

                var list = query.Select(h => new
                {
                    h.HLVId,
                    h.TenHLV,
                    h.GioiTinh,
                    h.SoDienThoai,
                    h.ChuyenMonChinh,
                    h.LuongTheoGio,
                    h.AnhDaiDien
                }).ToList();

                dgvHLV.DataSource = list;
                SetupGrid();
            }
        }

        private void SetupGrid()
        {
            // 1. Reset và Style cơ bản (Giữ nguyên)
            UIStyles.StyleDataGridView(dgvHLV);

            // 2. ÉP MÀU SẮC ĐỒNG BỘ VỚI HỘI VIÊN (Quan trọng)
            // Tắt style mặc định của Windows để nhận màu custom
            dgvHLV.EnableHeadersVisualStyles = false;

            // Màu Header: Xám Đen (Gym Deep)
            dgvHLV.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvHLV.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHLV.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Màu dòng được chọn: Xanh Electric Blue
            dgvHLV.DefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 123, 250);
            dgvHLV.DefaultCellStyle.SelectionForeColor = Color.White;

            // Fix lỗi thừa khoảng trắng bên phải
            dgvHLV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 3. Ẩn cột không cần thiết
            if (dgvHLV.Columns["AnhDaiDien"] != null)
                dgvHLV.Columns["AnhDaiDien"].Visible = false;

            // 4. Cấu hình tiêu đề và độ rộng cột
            if (dgvHLV.Columns["HLVId"] != null)
            {
                dgvHLV.Columns["HLVId"].HeaderText = "Mã";
                dgvHLV.Columns["HLVId"].FillWeight = 15; // Nhỏ
                dgvHLV.Columns["HLVId"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvHLV.Columns["TenHLV"] != null)
            {
                dgvHLV.Columns["TenHLV"].HeaderText = "Họ Tên";
                dgvHLV.Columns["TenHLV"].FillWeight = 50;
            }

            if (dgvHLV.Columns["GioiTinh"] != null)
            {
                dgvHLV.Columns["GioiTinh"].HeaderText = "Giới tính";
                dgvHLV.Columns["GioiTinh"].FillWeight = 20;
            }

            if (dgvHLV.Columns["SoDienThoai"] != null)
            {
                dgvHLV.Columns["SoDienThoai"].HeaderText = "SĐT";
                dgvHLV.Columns["SoDienThoai"].FillWeight = 30;
            }

            if (dgvHLV.Columns["ChuyenMonChinh"] != null)
            {
                dgvHLV.Columns["ChuyenMonChinh"].HeaderText = "Chuyên Môn";
                dgvHLV.Columns["ChuyenMonChinh"].FillWeight = 40;
            }

            if (dgvHLV.Columns["LuongTheoGio"] != null)
            {
                dgvHLV.Columns["LuongTheoGio"].HeaderText = "Lương/Giờ";
                dgvHLV.Columns["LuongTheoGio"].FillWeight = 30;
                dgvHLV.Columns["LuongTheoGio"].DefaultCellStyle.Format = "N0";
                dgvHLV.Columns["LuongTheoGio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvHLV.Columns["LuongTheoGio"].DefaultCellStyle.ForeColor = Color.SeaGreen;
                dgvHLV.Columns["LuongTheoGio"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }

            // Xóa lựa chọn mặc định để bảng nhìn sạch hơn
            dgvHLV.ClearSelection();
        }

        private void dgvHLV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvHLV.Rows[e.RowIndex];
                _selectedId = (int)row.Cells["HLVId"].Value;

                txtTenHLV.Text = row.Cells["TenHLV"].Value?.ToString();
                txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString();
                txtChuyenMon.Text = row.Cells["ChuyenMonChinh"].Value?.ToString();
                txtLuong.Text = row.Cells["LuongTheoGio"].Value != null ? double.Parse(row.Cells["LuongTheoGio"].Value.ToString()).ToString("0") : "";
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();

                // Load Image (New Feature: BLOB Support)
                string avatarPath = row.Cells["AnhDaiDien"].Value?.ToString();
                using (var context = new GymContext())
                {
                    var hlv = context.HuanLuyenViens.Find(_selectedId);
                    if (hlv != null && hlv.ImageData != null && hlv.ImageData.Length > 0)
                    {
                        using (var ms = new System.IO.MemoryStream(hlv.ImageData))
                        {
                            picAvatar.Image = Image.FromStream(ms);
                        }
                        _currentAvatarPath = hlv.AnhDaiDien;
                    }
                    else if (!string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath))
                    {
                        picAvatar.Image = Image.FromFile(avatarPath);
                        _currentAvatarPath = avatarPath;
                    }
                    else
                    {
                        picAvatar.Image = null;
                        _currentAvatarPath = "";
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (var context = new GymContext())
                {
                    HuanLuyenVien hlv;
                    if (_selectedId > 0)
                    {
                        // Update
                        hlv = context.HuanLuyenViens.Find(_selectedId);
                        if (hlv == null) return;
                    }
                    else
                    {
                        // Add
                        hlv = new HuanLuyenVien
                        {
                            TrangThai = "Hoạt động"
                        };
                        context.HuanLuyenViens.Add(hlv);
                    }

                    hlv.TenHLV = txtTenHLV.Text.Trim();
                    hlv.SoDienThoai = txtSDT.Text.Trim();
                    hlv.ChuyenMonChinh = txtChuyenMon.Text.Trim();
                    hlv.GioiTinh = cboGioiTinh.Text;
                    hlv.AnhDaiDien = _currentAvatarPath;

                    // Save Image Data as BLOB
                    if (!string.IsNullOrEmpty(_currentAvatarPath) && System.IO.File.Exists(_currentAvatarPath))
                    {
                        hlv.ImageData = System.IO.File.ReadAllBytes(_currentAvatarPath);
                    }

                    if (decimal.TryParse(txtLuong.Text.Trim(), out decimal luong))
                        hlv.LuongTheoGio = luong;
                    else
                        hlv.LuongTheoGio = 0;

                    context.SaveChanges();
                    MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTenHLV.Text)) { MessageBox.Show("Nhập tên HLV"); return false; }
            if (string.IsNullOrWhiteSpace(txtSDT.Text)) { MessageBox.Show("Nhập SĐT"); return false; }
            return true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa HLV này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        using (var context = new GymContext())
                        {
                            var hlv = context.HuanLuyenViens.Find(_selectedId);
                            if (hlv != null)
                            {
                                // Check for dependencies manually (optional but good for UX)
                                // Note: Lazy loading might not be enabled, so we rely on db exception or explicit check.
                                // For now, the try-catch is the most robust fix for the crash.

                                context.HuanLuyenViens.Remove(hlv);
                                context.SaveChanges();

                                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                RefreshForm();
                            }
                        }
                    }
                    catch (System.Data.Entity.Infrastructure.DbUpdateException)
                    {
                        MessageBox.Show("Không thể xóa Huấn Luyện Viên này vì đang có dữ liệu liên quan (Lớp học, Lịch tập, hoặc Đăng ký).\nVui lòng xóa các dữ liệu liên quan trước hoặc chuyển trạng thái sang 'Ngưng hoạt động'.", "Lỗi ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn HLV cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshForm();
        }

        private void RefreshForm()
        {
            _selectedId = -1;
            txtTenHLV.Text = "";
            txtSDT.Text = "";
            txtChuyenMon.Text = "";
            txtLuong.Text = "";
            picAvatar.Image = null;
            _currentAvatarPath = "";

            txtSearch.Text = "Tìm kiếm HLV...";
            txtSearch.ForeColor = Color.Gray;

            LoadData();
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    picAvatar.Image = Image.FromFile(dlg.FileName);
                    _currentAvatarPath = dlg.FileName;
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Tìm kiếm HLV...") { txtSearch.Text = ""; txtSearch.ForeColor = Color.Black; }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Tìm kiếm HLV..."; txtSearch.ForeColor = Color.Gray; }
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {

        }
    }
}
