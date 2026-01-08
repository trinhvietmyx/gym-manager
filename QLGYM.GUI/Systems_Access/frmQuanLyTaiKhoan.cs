using QLGYM.DAL;
using QLGYM.GUI.Helpers;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.Systems_Access
{
    public partial class frmQuanLyTaiKhoan : Form
    {
        private int _selectedUserId = -1;
        private PictureBox picAvatar;
        private Button btnUploadAvatar;
        private string _selectedImagePath = null;

        public frmQuanLyTaiKhoan()
        {
            InitializeComponent();
            InitializeAvatarControls();
            ApplyUIStyles();
            LoadData();
            InitializeFilters();
        }

        private void ApplyUIStyles()
        {
            // === MODERN LIGHT & LUXURY THEME ===
            this.BackColor = Color.FromArgb(244, 246, 249); // Soft gray background

            // --- PANEL LEFT (pnlLeft) - Card Style ---
            if (pnlLeft != null)
            {
                pnlLeft.BackColor = Color.White;
            }

            // --- PANEL RIGHT (Grid) - Card Style ---
            if (pnlRight != null)
            {
                pnlRight.BackColor = Color.FromArgb(248, 249, 250);
            }

            // --- TITLE LABEL ---
            if (lblDetailHeader != null)
            {
                lblDetailHeader.ForeColor = Color.FromArgb(44, 62, 80);
                lblDetailHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                lblDetailHeader.Text = "📋 Thông tin chi tiết";
            }

            // --- STYLE LABELS - Keep visible with bold style ---
            StyleLabel(lblHoTen, "Họ và tên:");
            StyleLabel(lblTenDangNhap, "Tên đăng nhập:");
            StyleLabel(lblMatKhau, "Mật khẩu (mới):");
            StyleLabel(lblNhapLaiMK, "Nhập lại mật khẩu:");
            StyleLabel(lblLoaiTK, "Loại tài khoản:");

            // --- TEXTBOXES - Modern Style ---
            StyleTextBox(txtHoTen);
            StyleTextBox(txtTenDangNhap);
            StyleTextBox(txtMatKhau);
            StyleTextBox(txtNhapLaiMK);
            StyleTextBox(txtSearch);

            // --- COMBOBOXES ---
            StyleComboBox(cboLoaiTK);
            StyleComboBox(cboVaiTro);
            StyleComboBox(cboTrangThai);

            // --- BUTTONS - Icon style, side by side ---
            UIStyles.StylePrimaryButton(btnRefresh);
            btnRefresh.Text = "🔄";
            btnRefresh.Size = new Size(55, 40);
            btnRefresh.Font = new Font("Segoe UI", 14F);

            UIStyles.StyleDangerButton(btnLock);
            btnLock.Text = "🔒";
            btnLock.Size = new Size(55, 40);
            btnLock.Font = new Font("Segoe UI", 14F);

            UIStyles.StyleSuccessButton(btnSave);
            btnSave.Text = "💾";
            btnSave.Size = new Size(55, 40);
            btnSave.Font = new Font("Segoe UI", 14F);

            // Search button
            UIStyles.StylePrimaryButton(btnSearch);
            btnSearch.Text = "Tìm";
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // --- GRID - Premium Look ---
            UIStyles.StyleDataGridView(dgvUsers);
        }

        private void StyleLabel(Label lbl, string text)
        {
            if (lbl == null) return;
            lbl.Text = text;
            lbl.ForeColor = Color.FromArgb(44, 62, 80);
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void StyleTextBox(TextBox txt)
        {
            if (txt == null) return;
            txt.BackColor = Color.FromArgb(250, 250, 252);
            txt.ForeColor = Color.FromArgb(44, 62, 80);
            txt.Font = new Font("Segoe UI", 10F);
            txt.BorderStyle = BorderStyle.FixedSingle;
        }

        private void StyleComboBox(ComboBox cbo)
        {
            if (cbo == null) return;
            cbo.BackColor = Color.FromArgb(250, 250, 252);
            cbo.ForeColor = Color.FromArgb(44, 62, 80);
            cbo.Font = new Font("Segoe UI", 10F);
            cbo.FlatStyle = FlatStyle.Flat;
        }

        private void InitializeFilters()
        {
            cboVaiTro.Items.Clear();
            cboVaiTro.Items.Add("Tất cả");
            cboVaiTro.Items.Add("Admin");
            cboVaiTro.Items.Add("Staff");
            cboVaiTro.Items.Add("HuanLuyenVien");
            cboVaiTro.SelectedIndex = 0;
            cboVaiTro.SelectedIndexChanged += (s, e) => LoadData();

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Tất cả");
            cboTrangThai.Items.Add("Hoạt động");
            cboTrangThai.Items.Add("Đã khóa");
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.SelectedIndexChanged += (s, e) => LoadData();

            // Detail form dropdown
            cboLoaiTK.Items.Clear();
            cboLoaiTK.Items.Add("Admin");
            cboLoaiTK.Items.Add("Staff");
            cboLoaiTK.Items.Add("HuanLuyenVien");
            cboLoaiTK.SelectedIndex = 1;
        }

        private void InitializeAvatarControls()
        {
            // Create PictureBox for avatar - Centered below combo
            picAvatar = new PictureBox
            {
                Size = new Size(100, 100),
                Location = new Point(85, 320),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(240, 242, 245)
            };
            // Add rounded corners effect via region
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, picAvatar.Width, picAvatar.Height);
            picAvatar.Region = new Region(path);

            // Create Upload button - Modern style
            btnUploadAvatar = new Button
            {
                Text = "📷 Chọn ảnh",
                Size = new Size(100, 32),
                Location = new Point(85, 425),
                BackColor = Color.FromArgb(108, 117, 125), // Gray
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUploadAvatar.FlatAppearance.BorderSize = 0;
            btnUploadAvatar.Click += BtnUploadAvatar_Click;

            // Add to panel
            pnlDetailInfo.Controls.Add(picAvatar);
            pnlDetailInfo.Controls.Add(btnUploadAvatar);

            // Set default image
            LoadDefaultAvatar();
        }

        private void LoadDefaultAvatar()
        {
            // Create a modern default avatar with gradient
            Bitmap defaultImg = new Bitmap(100, 100);
            using (Graphics g = Graphics.FromImage(defaultImg))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                // Gradient background
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Rectangle(0, 0, 100, 100),
                    Color.FromArgb(200, 200, 210),
                    Color.FromArgb(160, 160, 170),
                    45F))
                {
                    g.FillEllipse(brush, 0, 0, 99, 99);
                }
                // Head
                g.FillEllipse(new SolidBrush(Color.FromArgb(120, 120, 130)), 30, 18, 40, 40);
                // Body
                g.FillEllipse(new SolidBrush(Color.FromArgb(120, 120, 130)), 18, 55, 64, 48);
            }
            picAvatar.Image = defaultImg;
        }

        private void BtnUploadAvatar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Chọn ảnh đại diện";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _selectedImagePath = ofd.FileName;
                        picAvatar.Image = Image.FromFile(_selectedImagePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi tải ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadData()
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword == "Tìm kiếm tài khoản...") keyword = "";

            string vaiTroFilter = cboVaiTro?.SelectedItem?.ToString() ?? "Tất cả";
            string trangThaiFilter = cboTrangThai?.SelectedItem?.ToString() ?? "Tất cả";

            using (var context = new GymContext())
            {
                var query = context.NguoiDungs.AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    query = query.Where(u => u.HoTen.Contains(keyword) || u.TenDangNhap.Contains(keyword));
                }

                if (vaiTroFilter != "Tất cả")
                {
                    query = query.Where(u => u.VaiTro == vaiTroFilter);
                }

                if (trangThaiFilter == "Hoạt động")
                {
                    query = query.Where(u => u.TrangThai == "Hoạt động" || u.TrangThai == null);
                }
                else if (trangThaiFilter == "Đã khóa")
                {
                    query = query.Where(u => u.TrangThai == "Đã khóa");
                }

                var list = query.Select(u => new
                {
                    u.NguoiDungId,
                    u.HoTen,
                    u.TenDangNhap,
                    u.VaiTro,
                    TrangThai = u.TrangThai ?? "Hoạt động",
                    u.NgayTao
                }).ToList();

                dgvUsers.DataSource = list;
                SetupGrid();
            }
        }

        private void SetupGrid()
        {
            // --- 1. Style Header Chuẩn Dark Grey (#2D2D30) ---
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48); // Xám Đen
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUsers.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // --- 2. Style Dòng ---
            dgvUsers.DefaultCellStyle.BackColor = Color.White;
            dgvUsers.DefaultCellStyle.ForeColor = Color.Black;
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 123, 250); // Xanh Electric
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUsers.RowTemplate.Height = 45; // Dòng cao thoáng

            // Tắt lưới dọc
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.GridColor = Color.FromArgb(230, 230, 230);

            // Fix lỗi khoảng trắng
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // --- 3. Cấu Hình Cột ---
            if (dgvUsers.Columns["NguoiDungId"] != null) dgvUsers.Columns["NguoiDungId"].Visible = false;

            if (dgvUsers.Columns["HoTen"] != null)
            {
                dgvUsers.Columns["HoTen"].HeaderText = "👤 Họ tên";
                dgvUsers.Columns["HoTen"].FillWeight = 30;
            }
            if (dgvUsers.Columns["TenDangNhap"] != null)
            {
                dgvUsers.Columns["TenDangNhap"].HeaderText = "🔑 Tên đăng nhập";
                dgvUsers.Columns["TenDangNhap"].FillWeight = 25;
            }
            if (dgvUsers.Columns["VaiTro"] != null)
            {
                dgvUsers.Columns["VaiTro"].HeaderText = "🎭 Vai trò";
                dgvUsers.Columns["VaiTro"].FillWeight = 15;
            }
            if (dgvUsers.Columns["TrangThai"] != null)
            {
                dgvUsers.Columns["TrangThai"].HeaderText = "📊 Trạng thái";
                dgvUsers.Columns["TrangThai"].FillWeight = 15;
                dgvUsers.Columns["TrangThai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvUsers.Columns["NgayTao"] != null)
            {
                dgvUsers.Columns["NgayTao"].HeaderText = "📅 Ngày tạo";
                dgvUsers.Columns["NgayTao"].FillWeight = 15;
                dgvUsers.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvUsers.Columns["NgayTao"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // --- 4. Tô Màu Vai Trò và Trạng Thái ---
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                // Add role icons
                var role = row.Cells["VaiTro"].Value?.ToString();
                if (!string.IsNullOrEmpty(role))
                {
                    string roleIcon;
                    Color roleColor;

                    switch (role)
                    {
                        case "Admin":
                            roleIcon = "👑";
                            roleColor = Color.FromArgb(220, 53, 69); // Đỏ - Quyền lực cao nhất
                            break;
                        case "Staff":
                            roleIcon = "💼";
                            roleColor = Color.FromArgb(0, 123, 255); // Xanh dương - Nhân viên
                            break;
                        case "Reception":
                            roleIcon = "📞";
                            roleColor = Color.FromArgb(40, 167, 69); // Xanh lá - Lễ tân
                            break;
                        case "Manager":
                            roleIcon = "🎯";
                            roleColor = Color.FromArgb(255, 193, 7); // Vàng - Quản lý
                            break;
                        case "Trainer":
                        case "HuanLuyenVien":
                            roleIcon = "💪";
                            roleColor = Color.FromArgb(111, 66, 193); // Tím - HLV
                            break;
                        default:
                            roleIcon = "👤";
                            roleColor = Color.Gray;
                            break;
                    }

                    row.Cells["VaiTro"].Value = $"{roleIcon} {role}";
                    row.Cells["VaiTro"].Style.ForeColor = roleColor;
                    row.Cells["VaiTro"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    row.Cells["VaiTro"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // Status coloring
                var status = row.Cells["TrangThai"].Value?.ToString();
                if (status == "Đã khóa")
                {
                    row.Cells["TrangThai"].Style.ForeColor = Color.Red;
                    row.Cells["TrangThai"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    row.DefaultCellStyle.BackColor = Color.WhiteSmoke; // Làm mờ cả dòng
                }
                else
                {
                    row.Cells["TrangThai"].Style.ForeColor = Color.SeaGreen;
                    row.Cells["TrangThai"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
            }

            dgvUsers.ClearSelection();
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvUsers.Rows[e.RowIndex];
                _selectedUserId = (int)row.Cells["NguoiDungId"].Value;

                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
                txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value?.ToString();
                cboLoaiTK.Text = row.Cells["VaiTro"].Value?.ToString();

                string status = row.Cells["TrangThai"].Value?.ToString();
                if (status == "Đã khóa")
                {
                    btnLock.Text = "🔓 Mở khóa";
                    UIStyles.StyleSuccessButton(btnLock);
                }
                else
                {
                    btnLock.Text = "🔒 Khóa TK";
                    UIStyles.StyleDangerButton(btnLock);
                }

                // Load user avatar
                LoadUserAvatar(_selectedUserId);

                // Clear password fields
                txtMatKhau.Clear();
                txtNhapLaiMK.Clear();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == -1)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Password validation (only if changing password)
            if (!string.IsNullOrEmpty(txtMatKhau.Text))
            {
                if (txtMatKhau.Text != txtNhapLaiMK.Text)
                {
                    MessageBox.Show("Mật khẩu nhập lại không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtMatKhau.Text.Length < 4)
                {
                    MessageBox.Show("Mật khẩu phải có ít nhất 4 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                using (var context = new GymContext())
                {
                    var user = context.NguoiDungs.Find(_selectedUserId);
                    if (user == null) return;

                    user.HoTen = txtHoTen.Text.Trim();
                    user.VaiTro = cboLoaiTK.Text;

                    // Update password only if new one is provided
                    if (!string.IsNullOrEmpty(txtMatKhau.Text))
                    {
                        user.MatKhau = txtMatKhau.Text; // In production: should hash password
                    }

                    // Update avatar path if new image selected
                    if (!string.IsNullOrEmpty(_selectedImagePath))
                    {
                        // Copy image to application folder
                        string avatarFolder = System.IO.Path.Combine(Application.StartupPath, "Avatars");
                        if (!System.IO.Directory.Exists(avatarFolder))
                        {
                            System.IO.Directory.CreateDirectory(avatarFolder);
                        }

                        string fileName = $"user_{_selectedUserId}_{System.IO.Path.GetFileName(_selectedImagePath)}";
                        string destPath = System.IO.Path.Combine(avatarFolder, fileName);

                        System.IO.File.Copy(_selectedImagePath, destPath, true);
                        user.AnhDaiDien = destPath;

                        // Save to Database as BLOB
                        user.ImageData = System.IO.File.ReadAllBytes(destPath);
                    }

                    if (user.VaiTro == "HuanLuyenVien" || user.VaiTro == "Trainer")
                    {
                        var existingTrainer = context.HuanLuyenViens.FirstOrDefault(h => h.NguoiDungId == user.NguoiDungId);
                        if (existingTrainer == null)
                        {
                            var newTrainer = new HuanLuyenVien
                            {
                                TenHLV = user.HoTen,
                                ChuyenMonChinh = "Chưa cập nhật",
                                SoDienThoai = "0000000000",
                                TrangThai = "Hoạt động",
                                NguoiDungId = user.NguoiDungId,
                                GioiTinh = "Khác"
                            };
                            context.HuanLuyenViens.Add(newTrainer);
                        }
                    }

                    context.SaveChanges();
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLock_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == -1)
            {
                MessageBox.Show("Vui lòng chọn tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Prevent locking own account
            if (_selectedUserId == Session.CurrentNguoiDungId)
            {
                MessageBox.Show("Không thể khóa tài khoản của chính mình!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new GymContext())
                {
                    var user = context.NguoiDungs.Find(_selectedUserId);
                    if (user == null) return;

                    bool isCurrentlyLocked = user.TrangThai == "Đã khóa";
                    string action = isCurrentlyLocked ? "mở khóa" : "khóa";

                    var result = MessageBox.Show($"Bạn có chắc muốn {action} tài khoản '{user.TenDangNhap}'?",
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        user.TrangThai = isCurrentlyLocked ? "Hoạt động" : "Đã khóa";
                        context.SaveChanges();

                        MessageBox.Show($"Đã {action} tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadData();
        }

        private void LoadUserAvatar(int userId)
        {
            try
            {
                using (var context = new GymContext())
                {
                    var user = context.NguoiDungs.Find(userId);
                    if (user != null && user.ImageData != null && user.ImageData.Length > 0)
                    {
                        using (var ms = new System.IO.MemoryStream(user.ImageData))
                        {
                            picAvatar.Image = Image.FromStream(ms);
                        }
                        _selectedImagePath = null;
                    }
                    else if (user != null && !string.IsNullOrEmpty(user.AnhDaiDien) && System.IO.File.Exists(user.AnhDaiDien))
                    {
                        picAvatar.Image = Image.FromFile(user.AnhDaiDien);
                        _selectedImagePath = null; // Reset selected path since we're viewing existing
                    }
                    else
                    {
                        LoadDefaultAvatar();
                        _selectedImagePath = null;
                    }
                }
            }
            catch
            {
                LoadDefaultAvatar();
            }
        }

        private void ClearForm()
        {
            _selectedUserId = -1;
            _selectedImagePath = null;
            txtHoTen.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtNhapLaiMK.Clear();
            cboLoaiTK.SelectedIndex = 1;
            btnLock.Text = "🔒 Khóa TK";
            UIStyles.StyleDangerButton(btnLock);
            LoadDefaultAvatar();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Tìm kiếm tài khoản...") txtSearch.Text = "";
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) txtSearch.Text = "Tìm kiếm tài khoản...";
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadData();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
