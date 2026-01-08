using QLGYM.DAL;
using QLGYM.GUI.Helpers;
using System;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLGYM.GUI.POS_Module
{
    public partial class frmThanhToan : Form
    {
        // 1. KHAI BÁO BIẾN
        private int _dangKyId;
        private decimal _soTien;

        // Cấu hình chung cho VietQR
        private const string TEMPLATE = "compact2";

        public frmThanhToan(int dangKyId, decimal soTien)
        {
            InitializeComponent();
            _dangKyId = dangKyId;
            _soTien = soTien;
            ApplyUIStyles();
        }

        private void ApplyUIStyles()
        {
            this.BackColor = UIStyles.LightBg;

            // Style buttons
            UIStyles.StyleSuccessButton(btnXacNhan);
            btnXacNhan.Text = UIStyles.Icons.Success + " Xác Nhận";

            UIStyles.StyleDangerButton(btnHuy);
            btnHuy.Text = UIStyles.Icons.Cancel + " Hủy";

            // Title styling
            if (lblTitle != null)
            {
                lblTitle.Font = UIStyles.SubtitleFont;
                lblTitle.ForeColor = UIStyles.TextDark;
            }
        }

        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            lblTitle.Text = $"Thanh Toán Đơn #{_dangKyId}";
            lblSoTien.Text = $"{_soTien:N0} VNĐ";

            // Cấu hình 3 phương thức thanh toán
            cboPhuongThuc.Items.Clear();
            cboPhuongThuc.Items.Add("Tiền mặt");
            cboPhuongThuc.Items.Add("Chuyển khoản");
            cboPhuongThuc.Items.Add("Ví Momo");

            cboPhuongThuc.SelectedIndex = 0;
        }

        private void cboPhuongThuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhuongThuc.SelectedItem == null) return;

            string selectedMethod = cboPhuongThuc.SelectedItem.ToString();

            // Reset trạng thái ảnh
            picQR.Image = null;
            picQR.Visible = false;

            switch (selectedMethod)
            {
                case "Tiền mặt":
                    // Không hiện QR
                    break;

                case "Chuyển khoản":
                    picQR.Visible = true;
                    // THAY THÔNG TIN CỦA BẠN VÀO ĐÂY: (Mã NH, Số TK, Tên Chủ TK)
                    // Ví dụ: Ngân hàng MB, STK: 0367194272
                    HienThiQRDong_VietQR("MB", "0367194272", "PHONG GYM");
                    break;

                case "Ví Momo":
                    picQR.Visible = true;
                    // Momo dùng mã BIN 971025. Số TK chính là Số điện thoại Momo của bạn.
                    HienThiQRDong_VietQR("971025", "0367194272", "PHONG GYM");
                    break;
            }
        }

        // --- HÀM TẠO QR ĐỘNG (Dùng chung cho cả Ngân hàng & Momo) ---
        private void HienThiQRDong_VietQR(string bankId, string accNo, string accName)
        {
            try
            {
                // 1. Tạo nội dung thanh toán chuẩn (Không dấu, không ký tự lạ)
                string noiDungGoc = $"Thanh toan don {_dangKyId}";
                string noiDungChuan = XuLyNoiDung(noiDungGoc);

                if (_soTien <= 0) return;

                // 2. Tạo link API VietQR
                string apiUrl = $"https://img.vietqr.io/image/{bankId}-{accNo}-{TEMPLATE}.png";
                apiUrl += $"?amount={_soTien}";
                apiUrl += $"&addInfo={noiDungChuan}";
                apiUrl += $"&accountName={accName}";

                // 3. Tải ảnh về
                picQR.Load(apiUrl);
            }
            catch (Exception)
            {
                // Silent fail or minimal user feedback for logic errors (like internet)
                // MessageBox.Show("Lỗi tải mã QR: " + ex.Message); 
            }
        }

        // Hàm xử lý chuỗi tiếng Việt
        private string XuLyNoiDung(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string khongDau = s.Normalize(NormalizationForm.FormD);
            Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            string temp = regex.Replace(khongDau, String.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
            Regex keepOnlyAlphaNum = new Regex("[^a-zA-Z0-9 ]");
            string cleanString = keepOnlyAlphaNum.Replace(temp, "");
            if (cleanString.Length > 50) cleanString = cleanString.Substring(0, 50);
            return cleanString.Trim().Replace(" ", "%20"); // URL Encode space just in case
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new GymContext())
                {
                    // Build detailed transaction note with user role
                    string transactionNote = "Thu bởi: ";
                    if (Session.CurrentUser != null)
                    {
                        string role = Session.CurrentUser.VaiTro ?? "Staff";
                        transactionNote += $"{Session.CurrentUser.HoTen} ({role})";
                    }
                    else
                    {
                        transactionNote += "System/Unknown";
                    }

                    var tt = new ThanhToan
                    {
                        DangKyId = _dangKyId,
                        SoTien = _soTien,
                        HinhThuc = cboPhuongThuc.Text,
                        GhiChu = transactionNote,
                        NgayThanhToan = DateTime.Now,
                        NguoiDungId = Session.CurrentNguoiDungId > 0 ? (int?)Session.CurrentNguoiDungId : null
                    };

                    db.ThanhToans.Add(tt);
                    db.SaveChanges();

                    MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            // BẮT LỖI CHI TIẾT ENTITY VALIDATION
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                string msg = "";
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        msg += $"Lỗi tại '{validationError.PropertyName}': {validationError.ErrorMessage}\n";
                    }
                }
                MessageBox.Show("Lỗi dữ liệu:\n" + msg, "Lỗi Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khác: " + ex.Message);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e) => this.Close();
    }
}
