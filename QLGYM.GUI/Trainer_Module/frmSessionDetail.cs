using QLGYM.BUS;
using QLGYM.GUI.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLGYM.GUI.Trainer_Module
{
    public partial class frmSessionDetail : Form
    {
        private readonly TrainerMonthlySession _session;
        private readonly DAL.LichTap _efSession;
        private readonly DateTime _efDate;

        public frmSessionDetail(TrainerMonthlySession session)
        {
            InitializeComponent();
            _session = session;
        }

        public frmSessionDetail(DAL.LichTap session, DateTime date)
        {
            InitializeComponent();
            _efSession = session;
            _efDate = date;
        }

        private void frmSessionDetail_Load(object sender, EventArgs e)
        {
            ApplyStyles();
            LoadSessionDetails();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.White;
            
            // Header with gradient
            UIStyles.ApplyGradientBackground(pnlHeader, UIStyles.Primary, UIStyles.PrimaryLight);
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = UIStyles.TitleFont;

            // Sections
            lblMemberIcon.Font = new Font("Segoe UI", 14F);
            lblPackageIcon.Font = new Font("Segoe UI", 14F);
            lblTimeIcon.Font = new Font("Segoe UI", 14F);
            lblNotesIcon.Font = new Font("Segoe UI", 14F);

            lblMemberIcon.Text = "👤";
            lblPackageIcon.Text = "📦";
            lblTimeIcon.Text = "⏰";
            lblNotesIcon.Text = "📝";

            // Buttons
            UIStyles.StylePrimaryButton(btnClose);
        }

        private void LoadSessionDetails()
        {
            if (_session != null)
            {
                // Title
                lblTitle.Text = "Chi Tiết Buổi Tập";

                // Member info
                lblMemberName.Text = _session.HoiVienTen;
                lblMemberName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

                // Package info
                lblPackageName.Text = _session.TenGoi;
                lblPackageName.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

                // Time info
                string dateStr = _session.NgayBatDau.ToString("dddd, dd/MM/yyyy");
                string timeStr = $"{_session.GioBatDau:hh\\:mm} - {_session.GioKetThuc:hh\\:mm}";
                lblDateTime.Text = $"{dateStr}\n{timeStr}";
                lblDateTime.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

                // Status
                lblStatus.Text = _session.TrangThai;
                lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                lblStatus.ForeColor = _session.TrangThai == "Hoạt động" 
                    ? UIStyles.Success 
                    : UIStyles.TextMuted;

                // Notes
                txtNotes.Text = string.IsNullOrEmpty(_session.GhiChu) 
                    ? "(Không có ghi chú)" 
                    : _session.GhiChu;
                txtNotes.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
                txtNotes.ForeColor = string.IsNullOrEmpty(_session.GhiChu) 
                    ? Color.Gray 
                    : Color.Black;
            }
            else if (_efSession != null)
            {
                // Title
                lblTitle.Text = "Chi Tiết Buổi Tập";

                // Member info
                lblMemberName.Text = _efSession.DangKy?.HoiVien?.HoTen ?? "N/A";
                lblMemberName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

                // Package info
                lblPackageName.Text = _efSession.DangKy?.GoiTap?.TenGoi ?? "N/A";
                lblPackageName.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

                // Time info
                string dateStr = _efDate.ToString("dddd, dd/MM/yyyy");
                string timeStr = $"{_efSession.GioBatDau:hh\\:mm} - {_efSession.GioKetThuc:hh\\:mm}";
                lblDateTime.Text = $"{dateStr}\n{timeStr}";
                lblDateTime.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

                // Status
                // Assuming EF session implies Active/Schedule context. 
                // Or check _efSession.DangKy.TrangThai
                string status = _efSession.DangKy?.TrangThai ?? "N/A";
                lblStatus.Text = status;
                lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                lblStatus.ForeColor = status == "Đang hiệu lực" || status == "Hoạt động"
                    ? UIStyles.Success 
                    : UIStyles.TextMuted;

                // Notes
                txtNotes.Text = string.IsNullOrEmpty(_efSession.GhiChu) 
                    ? "(Không có ghi chú)" 
                    : _efSession.GhiChu;
                txtNotes.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
                txtNotes.ForeColor = string.IsNullOrEmpty(_efSession.GhiChu) 
                    ? Color.Gray 
                    : Color.Black;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
