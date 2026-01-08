using QLGYM.DAL;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.Asset_Module
{
    public partial class frmThietBi_AE : Form
    {
        private int _thietBiId = -1;

        public frmThietBi_AE()
        {
            InitializeComponent();
            LoadLoaiThietBi();
            cboTinhTrang.SelectedIndex = 0;
            dtpNgayNhap.Value = DateTime.Now;
        }

        public frmThietBi_AE(int thietBiId) : this()
        {
            _thietBiId = thietBiId;
            lblTitle.Text = "SỬA THIẾT BỊ";
            LoadData();
        }

        private void LoadLoaiThietBi()
        {
            using (var context = new GymContext())
            {
                var loaiList = context.LoaiThietBis.ToList();
                cboLoaiThietBi.DataSource = loaiList;
                cboLoaiThietBi.DisplayMember = "TenLoai";
                cboLoaiThietBi.ValueMember = "LoaiThietBiId";
            }
        }

        private void LoadData()
        {
            using (var context = new GymContext())
            {
                var thietBi = context.ChiTietThietBis.Find(_thietBiId);
                if (thietBi != null)
                {
                    // Find the matching LoaiThietBi in the ComboBox
                    for (int i = 0; i < cboLoaiThietBi.Items.Count; i++)
                    {
                        if (cboLoaiThietBi.Items[i] is LoaiThietBi item && item.LoaiThietBiId == thietBi.LoaiThietBiId)
                        {
                            cboLoaiThietBi.SelectedIndex = i;
                            break;
                        }
                    }
                    cboTinhTrang.Text = thietBi.TinhTrang;
                    dtpNgayNhap.Value = thietBi.NgayNhap;
                    if (thietBi.NgayMuaThucTe.HasValue)
                    {
                        chkNgayMua.Checked = true;
                        dtpNgayMua.Value = thietBi.NgayMuaThucTe.Value;
                    }
                    txtGhiChu.Text = thietBi.GhiChu;
                }
            }
        }

        private void chkNgayMua_CheckedChanged(object sender, EventArgs e)
        {
            dtpNgayMua.Enabled = chkNgayMua.Checked;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (cboLoaiThietBi.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn loại thiết bị!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLoaiThietBi.Focus();
                return;
            }

            using (var context = new GymContext())
            {
                ChiTietThietBi thietBi;

                if (_thietBiId == -1)
                {
                    thietBi = new ChiTietThietBi();
                    context.ChiTietThietBis.Add(thietBi);
                }
                else
                {
                    thietBi = context.ChiTietThietBis.Find(_thietBiId);
                    if (thietBi == null)
                    {
                        MessageBox.Show("Không tìm thấy thiết bị!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                if (!(cboLoaiThietBi.SelectedItem is LoaiThietBi selectedLoai))
                {
                    MessageBox.Show("Vui lòng chọn loại thiết bị!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                thietBi.LoaiThietBiId = selectedLoai.LoaiThietBiId;
                thietBi.TinhTrang = cboTinhTrang.Text;
                thietBi.NgayNhap = dtpNgayNhap.Value;
                thietBi.NgayMuaThucTe = chkNgayMua.Checked ? dtpNgayMua.Value : (DateTime?)null;
                thietBi.GhiChu = txtGhiChu.Text.Trim();

                context.SaveChanges();

                MessageBox.Show(_thietBiId == -1 ? "Thêm thiết bị thành công!" : "Cập nhật thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
