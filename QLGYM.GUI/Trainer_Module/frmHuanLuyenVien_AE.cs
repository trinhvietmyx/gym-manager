using QLGYM.DAL;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.Trainer_Module
{
    public partial class frmHuanLuyenVien_AE : Form
    {
        private int? _hlvId;

        public frmHuanLuyenVien_AE(int? hlvId = null)
        {
            InitializeComponent();
            _hlvId = hlvId;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (_hlvId.HasValue)
            {
                lblTitle.Text = "CẬP NHẬT HUẤN LUYỆN VIÊN";
                LoadData();
            }
            else
            {
                lblTitle.Text = "THÊM MỚI HUẤN LUYỆN VIÊN";
                cboGioiTinh.SelectedIndex = 0; // Default Nam
            }
        }

        private void LoadData()
        {
            using (var context = new GymContext())
            {
                var hlv = context.HuanLuyenViens.Find(_hlvId.Value);
                if (hlv != null)
                {
                    txtTenHLV.Text = hlv.TenHLV;
                    txtChuyenMon.Text = hlv.ChuyenMonChinh;
                    txtSDT.Text = hlv.SoDienThoai;
                    if (hlv.LuongTheoGio.HasValue)
                        txtLuong.Text = hlv.LuongTheoGio.Value.ToString("0");
                    cboGioiTinh.Text = hlv.GioiTinh;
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
            if (string.IsNullOrWhiteSpace(txtTenHLV.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên HLV!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtChuyenMon.Text))
            {
                MessageBox.Show("Vui lòng nhập Chuyên Môn!");
                return false;
            }
             if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập Số Điện Thoại!");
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
                    HuanLuyenVien hlv;
                    if (_hlvId.HasValue)
                    {
                        // Update
                        hlv = context.HuanLuyenViens.Find(_hlvId.Value);
                        if (hlv == null)
                        {
                            MessageBox.Show("Không tìm thấy HLV này!");
                            return;
                        }
                    }
                    else
                    {
                        // Add
                        hlv = new HuanLuyenVien();
                        hlv.TrangThai = "Hoạt động"; // Default
                        context.HuanLuyenViens.Add(hlv);
                    }

                    // Map fields
                    hlv.TenHLV = txtTenHLV.Text.Trim();
                    hlv.ChuyenMonChinh = txtChuyenMon.Text.Trim();
                    hlv.SoDienThoai = txtSDT.Text.Trim();
                    hlv.GioiTinh = cboGioiTinh.Text;
                    
                    if(decimal.TryParse(txtLuong.Text.Trim(), out decimal luong))
                    {
                         hlv.LuongTheoGio = luong;
                    }
                    else
                    {
                        hlv.LuongTheoGio = 0;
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
