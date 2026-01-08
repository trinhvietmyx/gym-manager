using QLGYM.DAL;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.Member_Module
{
    public partial class frmHoiVien_AE : Form
    {
        private int? _hoiVienId;
        private PictureBox picFace;
        private Button btnUpload;
        private string _tempImagePath = null;

        public frmHoiVien_AE(int? hoiVienId = null)
        {
            InitializeComponent();
            InitializeAvatarControls();
            _hoiVienId = hoiVienId;
        }

        private void InitializeAvatarControls()
        {
            picFace = new PictureBox
            {
                Size = new Size(120, 120),
                Location = new Point(540, 180), // Positioned next to address/note
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(240, 242, 245)
            };
            picFace.Paint += (s, e) => {
                System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
                gp.AddEllipse(0, 0, picFace.Width - 1, picFace.Height - 1);
                picFace.Region = new Region(gp);
            };

            btnUpload = new Button
            {
                Text = "📷 Chụp/Chọn ảnh",
                Size = new Size(120, 30),
                Location = new Point(540, 310),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpload.FlatAppearance.BorderSize = 0;
            btnUpload.Click += (s, e) => {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        _tempImagePath = ofd.FileName;
                        picFace.Image = Image.FromFile(_tempImagePath);
                    }
                }
            };

            this.pnlContent.Controls.Add(picFace);
            this.pnlContent.Controls.Add(btnUpload);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (_hoiVienId.HasValue)
            {
                lblTitle.Text = "CẬP NHẬT HỘI VIÊN";
                LoadData();
            }
            else
            {
                lblTitle.Text = "THÊM MỚI HỘI VIÊN";
                cboGioiTinh.SelectedIndex = 0;
                cboLoaiThanhVien.SelectedIndex = 1; // Default: Standard
            }
        }

        private void LoadData()
        {
            using (var context = new GymContext())
            {
                var hv = context.HoiViens.Find(_hoiVienId.Value);
                if (hv != null)
                {
                    // Basic fields
                    txtHoTen.Text = hv.HoTen;
                    txtSDT.Text = hv.SoDienThoai;
                    txtEmail.Text = hv.Email;
                    if (hv.NgaySinh.HasValue) dtpNgaySinh.Value = hv.NgaySinh.Value;
                    cboGioiTinh.Text = hv.GioiTinh;

                    // New fields
                    txtDiaChi.Text = hv.DiaChi;
                    txtNgheNghiep.Text = hv.NgheNghiep;
                    if (!string.IsNullOrEmpty(hv.LoaiThanhVien))
                        cboLoaiThanhVien.Text = hv.LoaiThanhVien;
                    txtMaVanTay.Text = hv.MaVanTay;
                    txtGhiChu.Text = hv.GhiChu;

                    // Load Face Image
                    if (hv.ImageData != null && hv.ImageData.Length > 0)
                    {
                        using (var ms = new System.IO.MemoryStream(hv.ImageData))
                        {
                            picFace.Image = Image.FromStream(ms);
                        }
                    }
                    else if (!string.IsNullOrEmpty(hv.AnhDaiDien) && System.IO.File.Exists(hv.AnhDaiDien))
                    {
                        picFace.Image = Image.FromFile(hv.AnhDaiDien);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                SaveData();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ Tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập Số Điện Thoại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }
            return true;
        }

        private void SaveData()
        {
            try
            {
                using (var context = new GymContext())
                {
                    HoiVien hv;
                    if (_hoiVienId.HasValue)
                    {
                        hv = context.HoiViens.Find(_hoiVienId.Value);
                        if (hv == null)
                        {
                            MessageBox.Show("Không tìm thấy hội viên này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        hv = new HoiVien();
                        hv.NgayDangKy = DateTime.Now;
                        hv.TrangThai = "Hoạt động";
                        context.HoiViens.Add(hv);
                    }

                    // Basic fields
                    hv.HoTen = txtHoTen.Text.Trim();
                    hv.SoDienThoai = txtSDT.Text.Trim();
                    hv.Email = txtEmail.Text.Trim();
                    hv.GioiTinh = cboGioiTinh.Text;
                    hv.NgaySinh = dtpNgaySinh.Value;

                    // New fields
                    hv.DiaChi = txtDiaChi.Text.Trim();
                    hv.NgheNghiep = txtNgheNghiep.Text.Trim();
                    hv.LoaiThanhVien = cboLoaiThanhVien.Text;
                    hv.MaVanTay = txtMaVanTay.Text.Trim();
                    hv.GhiChu = txtGhiChu.Text.Trim();

                    // Save Image Data
                    if (!string.IsNullOrEmpty(_tempImagePath))
                    {
                        hv.ImageData = System.IO.File.ReadAllBytes(_tempImagePath);
                        hv.AnhDaiDien = _tempImagePath; // Still keep path for reference
                    }

                    context.SaveChanges();
                    MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
