using QLGYM.DAL;
using QLGYM.GUI.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.Member_Module
{
    public partial class frmHoiVien : Form
    {

        public frmHoiVien()
        {
            InitializeComponent();
            InitializeFilters();
            LoadData();
        }

        private void StyleComboBox(ComboBox cbo)
        {
            if (cbo == null) return;
            cbo.BackColor = Color.White;
            cbo.ForeColor = UIStyles.TextPrimary;
            cbo.Font = UIStyles.BodyFont;
            cbo.FlatStyle = FlatStyle.Flat;
        }

        private void InitializeFilters()
        {
            // LoaiTV filter
            if (cboLoaiTV != null)
            {
                cboLoaiTV.Items.Clear();
                cboLoaiTV.Items.Add("Tất cả");
                cboLoaiTV.Items.Add("VIP");
                cboLoaiTV.Items.Add("Standard");
                cboLoaiTV.Items.Add("Trial");
                cboLoaiTV.SelectedIndex = 0;
                cboLoaiTV.SelectedIndexChanged += (s, e) => ApplyFilters();
            }

            // TrangThaiGoi filter
            if (cboTrangThaiGoi != null)
            {
                cboTrangThaiGoi.Items.Clear();
                cboTrangThaiGoi.Items.Add("Tất cả");
                cboTrangThaiGoi.Items.Add("Có gói active");
                cboTrangThaiGoi.Items.Add("Không có gói");
                cboTrangThaiGoi.Items.Add("Gói sắp hết hạn");
                cboTrangThaiGoi.SelectedIndex = 0;
                cboTrangThaiGoi.SelectedIndexChanged += (s, e) => ApplyFilters();
            }
        }

        private void ApplyFilters()
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword == "Tìm kiếm theo tên hoặc SĐT...") keyword = "";
            
            string loaiTV = cboLoaiTV?.SelectedItem?.ToString() ?? "Tất cả";
            string trangThaiGoi = cboTrangThaiGoi?.SelectedItem?.ToString() ?? "Tất cả";

            LoadData(keyword, loaiTV, trangThaiGoi);
        }

        private void LoadData(string keyword = "", string loaiTV = "Tất cả", string trangThaiGoi = "Tất cả")
        {
            using (var context = new GymContext())
            {
                var query = context.HoiViens.Where(h => h.TrangThai != "DaXoa").AsQueryable();

                // Keyword filter
                if (!string.IsNullOrEmpty(keyword))
                {
                    query = query.Where(h => h.HoTen.Contains(keyword) || h.SoDienThoai.Contains(keyword));
                }

                // LoaiTV filter
                if (loaiTV != "Tất cả")
                {
                    query = query.Where(h => h.LoaiThanhVien == loaiTV);
                }

                // TrangThaiGoi filter
                var today = DateTime.Today;
                var next7Days = today.AddDays(7);

                if (trangThaiGoi == "Có gói active")
                {
                    query = query.Where(h => h.DangKies.Any(d => 
                        (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động") && d.NgayHetHan >= today));
                }
                else if (trangThaiGoi == "Không có gói")
                {
                    query = query.Where(h => !h.DangKies.Any(d => 
                        (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động") && d.NgayHetHan >= today));
                }
                else if (trangThaiGoi == "Gói sắp hết hạn")
                {
                    query = query.Where(h => h.DangKies.Any(d => 
                        (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động") 
                        && d.NgayHetHan >= today && d.NgayHetHan <= next7Days));
                }

                // Get All Data
                var rawData = query.OrderBy(h => h.HoiVienId).ToList();

                var list = rawData.Select(h => new
                {
                    h.HoiVienId,
                    h.HoTen,
                    h.SoDienThoai,
                    h.GioiTinh,
                    h.NgaySinh,
                    LoaiTV = h.LoaiThanhVien ?? "Standard",
                    GoiActive = h.DangKies
                        .Where(d => (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động") && d.NgayHetHan >= today)
                        .OrderByDescending(d => d.NgayHetHan)
                        .Select(d => d.GoiTap.TenGoi)
                        .FirstOrDefault() ?? "Không có",
                    h.TrangThai
                }).ToList();

                dgvHoiVien.DataSource = list;

                // Apply Style and Columns Setup
                SetupGrid();
                
                // Highlights
                HighlightRows();
                
                // Update count label
                if (lblCount != null)
                    lblCount.Text = $"Tổng: {list.Count} hội viên";
            }
        }

        private void SetupGrid()
        {
            // --- 1. Style Cơ Bản (Đồng bộ với HLV) ---
            UIStyles.StyleDataGridView(dgvHoiVien);

            // --- 2. ÉP MÀU SẮC ĐỒNG BỘ ---
            dgvHoiVien.EnableHeadersVisualStyles = false;
            
            // Màu Header: Xám Đen (Gym Deep)
            dgvHoiVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvHoiVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHoiVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Màu dòng được chọn: Xanh Electric Blue
            dgvHoiVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 123, 250);
            dgvHoiVien.DefaultCellStyle.SelectionForeColor = Color.White;

            // --- BUG FIX: Set màu chữ ĐEN trên nền TRẮNG cho trạng thái bình thường ---
            dgvHoiVien.DefaultCellStyle.BackColor = Color.White;
            dgvHoiVien.DefaultCellStyle.ForeColor = Color.Black;

            // Fix lỗi thừa khoảng trắng
            dgvHoiVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // --- 3. Cấu hình Cột ---
            if (dgvHoiVien.Columns["HoiVienId"] != null)
            {
                dgvHoiVien.Columns["HoiVienId"].HeaderText = "Mã";
                dgvHoiVien.Columns["HoiVienId"].FillWeight = 10;
                dgvHoiVien.Columns["HoiVienId"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvHoiVien.Columns["HoTen"] != null)
            {
                dgvHoiVien.Columns["HoTen"].HeaderText = "Họ Tên";
                dgvHoiVien.Columns["HoTen"].FillWeight = 30;
            }

            if (dgvHoiVien.Columns["SoDienThoai"] != null)
            {
                dgvHoiVien.Columns["SoDienThoai"].HeaderText = "SĐT";
                dgvHoiVien.Columns["SoDienThoai"].FillWeight = 15;
            }

            if (dgvHoiVien.Columns["GioiTinh"] != null)
            {
                dgvHoiVien.Columns["GioiTinh"].HeaderText = "Giới Tính";
                dgvHoiVien.Columns["GioiTinh"].FillWeight = 10;
            }

            if (dgvHoiVien.Columns["NgaySinh"] != null)
            {
                dgvHoiVien.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                dgvHoiVien.Columns["NgaySinh"].FillWeight = 15;
                dgvHoiVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvHoiVien.Columns["NgaySinh"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvHoiVien.Columns["LoaiTV"] != null)
            {
                dgvHoiVien.Columns["LoaiTV"].HeaderText = "Loại TV";
                dgvHoiVien.Columns["LoaiTV"].FillWeight = 15;
                dgvHoiVien.Columns["LoaiTV"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvHoiVien.Columns["GoiActive"] != null)
            {
                dgvHoiVien.Columns["GoiActive"].HeaderText = "Gói";
                dgvHoiVien.Columns["GoiActive"].FillWeight = 25;
                dgvHoiVien.Columns["GoiActive"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvHoiVien.Columns["TrangThai"] != null)
            {
                dgvHoiVien.Columns["TrangThai"].Visible = false; // Ẩn trạng thái nếu không cần thiết, hoặc làm gọn
            }
            
            dgvHoiVien.ClearSelection();
        }

        private void HighlightRows()
        {
            foreach (DataGridViewRow row in dgvHoiVien.Rows)
            {
                // VIP highlight
                var loaiTV = row.Cells["LoaiTV"].Value?.ToString();
                if (loaiTV == "VIP")
                {
                    row.Cells["LoaiTV"].Style.BackColor = Color.Gold;
                    row.Cells["LoaiTV"].Style.ForeColor = Color.Black;
                    row.Cells["LoaiTV"].Style.Font = new Font(dgvHoiVien.Font, FontStyle.Bold);
                }
                else if (loaiTV == "Trial")
                {
                    row.Cells["LoaiTV"].Style.BackColor = Color.LightBlue;
                    row.Cells["LoaiTV"].Style.ForeColor = Color.DarkBlue;
                }

                // Goi active highlight
                var goiActive = row.Cells["GoiActive"].Value?.ToString();
                if (goiActive != "Không có" && !string.IsNullOrEmpty(goiActive))
                {
                    row.Cells["GoiActive"].Style.ForeColor = Color.FromArgb(0, 150, 136); // Teal/Green
                    row.Cells["GoiActive"].Style.Font = new Font(dgvHoiVien.Font, FontStyle.Bold);
                }
                else
                {
                    row.Cells["GoiActive"].Style.ForeColor = Color.DarkGray;
                    row.Cells["GoiActive"].Style.Font = new Font(dgvHoiVien.Font, FontStyle.Italic);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Tìm kiếm theo tên hoặc SĐT...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Tìm kiếm theo tên hoặc SĐT...";
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ApplyFilters();
            }
        }

        private void dgvHoiVien_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            
            int hoiVienId = (int)dgvHoiVien.Rows[e.RowIndex].Cells["HoiVienId"].Value;
            frmHoiVien_Details frmDetails = new frmHoiVien_Details(hoiVienId);
            frmDetails.ShowDialog();
            ApplyFilters();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmHoiVien_AE frm = new frmHoiVien_AE();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ApplyFilters();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvHoiVien.CurrentRow != null)
            {
                int id = (int)dgvHoiVien.CurrentRow.Cells["HoiVienId"].Value;
                frmHoiVien_AE frm = new frmHoiVien_AE(id);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    ApplyFilters();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hội viên cần sửa!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvHoiVien.CurrentRow != null)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa hội viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        int id = (int)dgvHoiVien.CurrentRow.Cells["HoiVienId"].Value;
                        using (var context = new GymContext())
                        {
                            var hv = context.HoiViens.Find(id);
                            if (hv != null)
                            {
                                hv.TrangThai = "DaXoa"; // Soft delete
                                context.SaveChanges();
                                ApplyFilters();
                                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hội viên cần xóa!");
            }
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "Tìm kiếm theo tên hoặc SĐT...";
            txtSearch.ForeColor = Color.Gray;
            if (cboLoaiTV != null) cboLoaiTV.SelectedIndex = 0;
            if (cboTrangThaiGoi != null) cboTrangThaiGoi.SelectedIndex = 0;
            ApplyFilters();
        }
    }
}
