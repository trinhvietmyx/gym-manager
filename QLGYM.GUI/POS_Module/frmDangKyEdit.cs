using QLGYM.DAL;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.POS_Module
{
    public partial class frmDangKyEdit : Form
    {
        private int _dangKyId;
        private DangKy _dangKy;

        public frmDangKyEdit(int dangKyId)
        {
            InitializeComponent();
            _dangKyId = dangKyId;
        }

        private void frmDangKyEdit_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            using (var context = new GymContext())
            {
                // Load packages
                cboGoiTap.DataSource = context.GoiTaps.ToList();
                cboGoiTap.DisplayMember = "TenGoi";
                cboGoiTap.ValueMember = "GoiTapId";

                // Load trainers
                var hlvList = context.HuanLuyenViens.Where(h => h.TrangThai == "Hoạt động").ToList();
                if (hlvList.Count == 0)
                {
                    hlvList = context.HuanLuyenViens.ToList();
                }

                cboHLV.DataSource = hlvList;
                cboHLV.DisplayMember = "TenHLV";
                cboHLV.ValueMember = "HLVId";
                cboHLV.SelectedIndex = -1;
            }
        }

        private void LoadData()
        {
            using (var context = new GymContext())
            {
                _dangKy = context.DangKies
                    .Include("HoiVien")
                    .Include("GoiTap")
                    .Include("HuanLuyenVien")
                    .FirstOrDefault(d => d.DangKyId == _dangKyId);

                if (_dangKy != null)
                {
                    txtHoiVien.Text = _dangKy.HoiVien.HoTen;
                    cboGoiTap.SelectedValue = _dangKy.GoiTapId;
                    
                    if (_dangKy.HLVId.HasValue)
                    {
                        cboHLV.SelectedValue = _dangKy.HLVId.Value;
                    }

                    dtpNgayBatDau.Value = _dangKy.NgayBatDau;
                    dtpNgayKetThuc.Value = _dangKy.NgayHetHan;
                    
                    UpdatePriceDisplay();
                }
            }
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
            if (cboGoiTap.SelectedItem is GoiTap selectedPackage)
            {
                // Update price
                txtThanhTien.Text = selectedPackage.Gia.ToString("N0") + " VNĐ";
                
                // Update end date based on start date + package duration
                dtpNgayKetThuc.Value = dtpNgayBatDau.Value.AddDays(selectedPackage.ThoiHanNgay);

                // Check if PT trainer needed
                bool needsPT = false;
                if (!string.IsNullOrEmpty(selectedPackage.TenGoi) && selectedPackage.TenGoi.ToUpper().Contains("PT")) needsPT = true;
                if (!string.IsNullOrEmpty(selectedPackage.LoaiGoi) && selectedPackage.LoaiGoi.ToUpper().Contains("PT")) needsPT = true;
                if (!string.IsNullOrEmpty(selectedPackage.TenGoi) && selectedPackage.TenGoi.ToLower().Contains("kèm")) needsPT = true;

                cboHLV.Enabled = needsPT;
                if (!needsPT) cboHLV.SelectedIndex = -1;
            }
        }

        private void UpdatePriceDisplay()
        {
            if (cboGoiTap.SelectedItem is GoiTap selectedPackage)
            {
                txtThanhTien.Text = selectedPackage.Gia.ToString("N0") + " VNĐ";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboGoiTap.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn gói tập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new GymContext())
                {
                    var dk = context.DangKies.FirstOrDefault(d => d.DangKyId == _dangKyId);
                    
                    if (dk != null)
                    {
                        // Track if package changed (for potential upgrade fee)
                        int oldPackageId = dk.GoiTapId;
                        int newPackageId = (int)cboGoiTap.SelectedValue;
                        
                        dk.GoiTapId = newPackageId;
                        dk.NgayBatDau = dtpNgayBatDau.Value;
                        dk.NgayHetHan = dtpNgayKetThuc.Value;
                        
                        if (cboHLV.Enabled && cboHLV.SelectedIndex != -1)
                            dk.HLVId = (int)cboHLV.SelectedValue;
                        else
                            dk.HLVId = null;

                        // If package changed, add note
                        if (oldPackageId != newPackageId)
                        {
                            var oldPkg = context.GoiTaps.Find(oldPackageId);
                            var newPkg = context.GoiTaps.Find(newPackageId);
                            dk.GhiChu = $"Nâng cấp từ '{oldPkg?.TenGoi}' lên '{newPkg?.TenGoi}' vào {DateTime.Now:dd/MM/yyyy}";
                        }

                        context.SaveChanges();
                        
                        MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
