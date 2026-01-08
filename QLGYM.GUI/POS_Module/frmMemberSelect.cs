using QLGYM.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.POS_Module
{
    public partial class frmMemberSelect : Form
    {
        public int SelectedMemberId { get; private set; } = -1;
        public string SelectedMemberName { get; private set; } = "";

        public frmMemberSelect()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData(string keyword = "")
        {
            using (var context = new GymContext())
            {
                var query = context.HoiViens.AsQueryable();

                if (!string.IsNullOrEmpty(keyword) && keyword != "Tìm tên hoặc SĐT...")
                {
                    query = query.Where(h => h.HoTen.Contains(keyword) || h.SoDienThoai.Contains(keyword));
                }

                var list = query.Select(h => new
                {
                    h.HoiVienId,
                    h.HoTen,
                    h.SoDienThoai,
                    h.GioiTinh
                }).ToList();

                dgvHoiVien.DataSource = list;
                
                if (dgvHoiVien.Columns["HoiVienId"] != null) dgvHoiVien.Columns["HoiVienId"].HeaderText = "ID";
                if (dgvHoiVien.Columns["HoTen"] != null) dgvHoiVien.Columns["HoTen"].HeaderText = "Họ Tên";
                if (dgvHoiVien.Columns["SoDienThoai"] != null) dgvHoiVien.Columns["SoDienThoai"].HeaderText = "SĐT";
                if (dgvHoiVien.Columns["GioiTinh"] != null) dgvHoiVien.Columns["GioiTinh"].HeaderText = "Phái";
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            ConfirmSelection();
        }

        private void ConfirmSelection()
        {
            if (dgvHoiVien.SelectedRows.Count > 0)
            {
                var row = dgvHoiVien.SelectedRows[0];
                SelectedMemberId = (int)row.Cells["HoiVienId"].Value;
                SelectedMemberName = row.Cells["HoTen"].Value.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một hội viên!");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void dgvHoiVien_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ConfirmSelection();
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Tìm tên hoặc SĐT...") { txtSearch.Text = ""; txtSearch.ForeColor = Color.Black; }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Tìm tên hoặc SĐT..."; txtSearch.ForeColor = Color.Gray; }
        }
    }
}
