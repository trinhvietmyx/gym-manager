using QLGYM.GUI.Helpers;
using QLGYM.BUS;
using QLGYM.DAL;

using ReaLTaiizor.Forms;
using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices; // Import for DLL calls
using System.Windows.Forms;

namespace QLGYM.GUI.Systems_Access
{
    public partial class frmLogin : Form
    {
        private readonly AuthService _authService;

        // Rounded Corners DLL Import
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,     // x-coordinate of upper-left corner
            int nTopRect,      // y-coordinate of upper-left corner
            int nRightRect,    // x-coordinate of lower-right corner
            int nBottomRect,   // y-coordinate of lower-right corner
            int nWidthEllipse, // width of ellipse
            int nHeightEllipse // height of ellipse
        );

        // Drag Form Imports
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        public frmLogin()
        {
            InitializeComponent();
            _authService = new AuthService();

            // Apply Rounded Corners
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 25, 25));

            // Apply Modern Branding
            // ApplyBranding(); // Disabled for manual control

            // Setup Password Toggle Icon
            InitializePasswordToggle();
        }

        private void InitializePasswordToggle()
        {
            // --- CẤU HÌNH BAN ĐẦU CHO MẮT ---
            // 1. Mặc định ẩn con mắt đi (vì chưa gõ gì)
            picEye.Visible = false;

            // 2. Gán sẵn hình "Mắt đóng" - Load trực tiếp từ file để tránh lỗi System.Memory
            picEye.Image = LoadEyeIcon("eye_closed.png");

            // 3. Đăng ký sự kiện - Dùng KeyUp thay vì TextChanged cho HopeTextBox
            txtPassword.TextChanged += TxtPassword_TextChanged;
            txtPassword.KeyUp += (s, e) => UpdateEyeVisibility();
            txtPassword.Enter += (s, e) => UpdateEyeVisibility();
            txtPassword.Leave += (s, e) => UpdateEyeVisibility();

            // Đặt cursor hover cho icon
            picEye.Cursor = Cursors.Hand;
            picEye.BringToFront();
        }

        // Load icon từ file thay vì Properties.Resources để tránh lỗi System.Memory
        private Image LoadEyeIcon(string fileName)
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string[] possiblePaths = new[]
                {
                    System.IO.Path.Combine(basePath, "Resources", fileName),
                    System.IO.Path.Combine(basePath, "..", "..", "Resources", fileName),
                    System.IO.Path.Combine(basePath, fileName)
                };

                foreach (var path in possiblePaths)
                {
                    if (System.IO.File.Exists(path))
                        return Image.FromFile(path);
                }
            }
            catch { }
            return null;
        }

        private void UpdateEyeVisibility()
        {
            bool hasText = !string.IsNullOrEmpty(txtPassword.Text);
            picEye.Visible = hasText;
            if (hasText) picEye.BringToFront();
        }

        // --- SỰ KIỆN MỚI: KHI GÕ MẬT KHẨU ---
        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            // Nếu có chữ thì hiện mắt, không có chữ thì ẩn mắt
            // HopeTextBox trả về empty string khi chỉ có placeholder
            bool hasText = !string.IsNullOrEmpty(txtPassword.Text);
            picEye.Visible = hasText;
            if (hasText) picEye.BringToFront();
        }

        // --- SỰ KIỆN CLICK VÀO MẮT (ẨN/HIỆN) ---
        private void picEye_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '●') // Đang ẩn -> Chuyển sang HIỆN
            {
                txtPassword.PasswordChar = '\0'; // Hiện chữ thường
                txtPassword.UseSystemPasswordChar = false; // Cần thiết cho HopeTextBox
                picEye.Image = LoadEyeIcon("eye_open.png"); // Đổi icon mắt mở
            }
            else // Đang hiện -> Chuyển sang ẨN
            {
                txtPassword.PasswordChar = '●'; // Hiện dấu chấm tròn
                txtPassword.UseSystemPasswordChar = true; // Cần thiết cho HopeTextBox
                picEye.Image = LoadEyeIcon("eye_closed.png"); // Đổi icon mắt đóng
            }
        }

        private void ApplyBranding()
        {
            // Left Branding Panel
            pnlLeft.BackColor = UIStyles.PrimaryDark; // Deep Indigo
            lblBrand.ForeColor = UIStyles.TextLight;
            lblBrandSub.ForeColor = Color.FromArgb(199, 210, 254); // Light Indigo

            // Right Login Panel
            pnlRight.BackColor = UIStyles.CardBg;
            lblLoginTitle.ForeColor = UIStyles.PrimaryDark;

            // Button Styling
            // If using HopeButton or standard Button, try broad compatibility
            btnLogin.BackColor = UIStyles.Primary;
            btnLogin.ForeColor = UIStyles.TextLight;

            // If it is a custom control that uses specific properties, 
            // we set standard ones first as fallbacks.
        }

        private void pnl_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- SUPER DEBUG MODE ---
            using (var db = new GymContext())
            {
                // 1. Connectivity Check & 2. Find User (With Retry Logic)
                int maxRetries = 3;
                NguoiDung user = null;

                for (int i = 0; i < maxRetries; i++)
                {
                    try
                    {
                        if (i > 0) System.Threading.Thread.Sleep(500); // Small delay before retry

                        // Check connection first (Optional but good for fast fail)
                        if (!db.Database.Exists())
                        {
                             if (i == maxRetries - 1) // Last attempt
                             {
                                 MessageBox.Show("Không thể kết nối đến Database! Vui lòng xoá bớt seed hoặc kiểm tra Connection String.", "Lỗi Kết Nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                 return;
                             }
                             continue; // Retry
                        }

                        // Try to find user
                        user = db.NguoiDungs.FirstOrDefault(u => u.TenDangNhap == username);
                        
                        // If we got here without exception, break the loop
                        break; 
                    }
                    catch (Exception ex)
                    {
                        if (i == maxRetries - 1) // Last attempt failed
                        {
                            MessageBox.Show($"Lỗi kết nối (Sau {maxRetries} lần thử): {ex.Message}", "Lỗi Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        // Otherwise loop continues...
                        System.Diagnostics.Debug.WriteLine($"Retry {i+1} failed: {ex.Message}");
                    }
                }

                if (user == null)
                {
                    // Dump first 3 users to verify data
                    var usersList = db.NguoiDungs.Take(3).Select(u => u.TenDangNhap).ToList();
                    var existingUsers = string.Join(", ", usersList.Select(u => $"'{u}'"));
                    MessageBox.Show($"Không tìm thấy User '{username}' trong DB.\nCác User đang có trong DB: {existingUsers}", "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. Password Check
                // Trim DB password because CHAR(50) pads with spaces
                string dbPass = user.MatKhau?.Trim();
                if (dbPass != password)
                {
                    MessageBox.Show($"SAI MẬT KHẨU!\n" +
                                    $"- Nhập vào: '{password}' (Len: {password.Length})\n" +
                                    $"- Trong DB: '{dbPass}' (Len: {dbPass?.Length})\n" +
                                    $"Hãy kiểm tra kỹ CapsLock hoặc dấu cách thừa.",
                                    "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 4. Status Check
                string dbStatus = user.TrangThai?.Trim();
                // Compare with both common variations to be helpful
                if (dbStatus != "Hoạt động" && dbStatus != "HoatDong")
                {
                    MessageBox.Show($"TRẠNG THÁI KHÔNG HỢP LỆ!\n" +
                                    $"- Trong DB: '{dbStatus}'\n" +
                                    $"- Yêu cầu: 'Hoạt động' hoặc 'HoatDong'\n" +
                                    $"\n(Hệ thống sẽ tạm thời cho phép đăng nhập để bạn vào sửa DB)",
                                    "Status Mismatch (Bypassed)", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    // BYPASS: Allow login anyway to verify it works, but warn user
                }

                // 5. Success - Set Session first!
                Session.CurrentUser = user;

                MessageBox.Show($"Đăng nhập thành công! (Role: {user.VaiTro})", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmMain main = new frmMain(user);
                this.Hide();
                if (main.ShowDialog() == DialogResult.OK)
                {
                    this.Show();
                    txtPassword.Clear();
                }
                else
                {
                    this.Close();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
