using QLGYM.DAL;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.POS_Module
{
    public partial class frmGoiTap_AE : Form
    {
        private int _goiTapId = -1;

        public frmGoiTap_AE()
        {
            InitializeComponent();
            cboLoaiGoi.SelectedIndex = 0;
        }

        public frmGoiTap_AE(int goiTapId) : this()
        {
            _goiTapId = goiTapId;
            lblTitle.Text = "SỬA GÓI TẬP";
            LoadData();
        }

        private void LoadData()
        {
            using (var context = new GymContext())
            {
                var goiTap = context.GoiTaps.Find(_goiTapId);
                if (goiTap != null)
                {
                    txtTenGoi.Text = goiTap.TenGoi;
                    cboLoaiGoi.Text = goiTap.LoaiGoi ?? "Thường";
                    numGia.Value = goiTap.Gia;
                    numThoiHan.Value = goiTap.ThoiHanNgay;
                    numSoBuoi.Value = goiTap.SoBuoiToiDa ?? 0;
                    txtMoTa.Text = goiTap.MoTa;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtTenGoi.Text))
            {
                MessageBox.Show("Vui lòng nhập tên gói!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenGoi.Focus();
                return;
            }

            if (numGia.Value <= 0)
            {
                MessageBox.Show("Giá phải lớn hơn 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numGia.Focus();
                return;
            }

            using (var context = new GymContext())
            {
                GoiTap goiTap;

                if (_goiTapId == -1)
                {
                    // Check duplicate name
                    if (context.GoiTaps.Any(g => g.TenGoi == txtTenGoi.Text.Trim()))
                    {
                        MessageBox.Show("Tên gói đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    goiTap = new GoiTap();
                    context.GoiTaps.Add(goiTap);
                }
                else
                {
                    goiTap = context.GoiTaps.Find(_goiTapId);
                    if (goiTap == null)
                    {
                        MessageBox.Show("Không tìm thấy gói tập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Check duplicate name (exclude current)
                    if (context.GoiTaps.Any(g => g.TenGoi == txtTenGoi.Text.Trim() && g.GoiTapId != _goiTapId))
                    {
                        MessageBox.Show("Tên gói đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                goiTap.TenGoi = txtTenGoi.Text.Trim();
                goiTap.LoaiGoi = cboLoaiGoi.Text;
                goiTap.Gia = numGia.Value;
                goiTap.ThoiHanNgay = (int)numThoiHan.Value;
                goiTap.SoBuoiToiDa = numSoBuoi.Value > 0 ? (int?)numSoBuoi.Value : null;
                goiTap.MoTa = txtMoTa.Text.Trim();

                context.SaveChanges();
                
                MessageBox.Show(_goiTapId == -1 ? "Thêm gói tập thành công!" : "Cập nhật gói tập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
