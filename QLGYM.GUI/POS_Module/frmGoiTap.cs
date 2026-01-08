using QLGYM.DAL;
using QLGYM.GUI.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.POS_Module
{
    public partial class frmGoiTap : Form
    {
        public frmGoiTap()
        {
            InitializeComponent();

            // Đăng ký sự kiện format dữ liệu (để xử lý ô trống)
            dgvGoiTap.CellFormatting += dgvGoiTap_CellFormatting;
            dgvGoiTap.DataError += dgvGoiTap_DataError;

            LoadData();
        }

        private void LoadData(string keyword = "")
        {
            try
            {
                using (var context = new GymContext())
                {
                    var query = context.GoiTaps.AsQueryable();

                    if (!string.IsNullOrEmpty(keyword) && keyword != "Tìm kiếm gói tập...")
                    {
                        query = query.Where(g => g.TenGoi.Contains(keyword) || g.LoaiGoi.Contains(keyword));
                    }

                    var list = query.OrderBy(g => g.GoiTapId).Select(g => new
                    {
                        g.GoiTapId,
                        g.TenGoi,
                        g.LoaiGoi,
                        g.Gia,
                        g.ThoiHanNgay,
                        g.SoBuoiToiDa,
                        // Cột ẩn để logic
                        SoNguoiDangKy = g.DangKies.Count(d => d.TrangThai == "Đang hiệu lực")
                    }).ToList();

                    dgvGoiTap.DataSource = list;
                    SetupGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void SetupGrid()
        {
            // --- 1. Style Chung ---
            dgvGoiTap.EnableHeadersVisualStyles = false;
            dgvGoiTap.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvGoiTap.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvGoiTap.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Dòng
            dgvGoiTap.DefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 123, 250);
            dgvGoiTap.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvGoiTap.RowTemplate.Height = 45;

            dgvGoiTap.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvGoiTap.GridColor = Color.FromArgb(240, 240, 240); // Màu kẻ nhạt hơn cho đỡ rối
            dgvGoiTap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // --- 2. Cấu Hình Cột (QUAN TRỌNG: CĂN LỀ CHUẨN) ---

            // Cột Mã: Nhỏ, Căn Giữa
            if (dgvGoiTap.Columns["GoiTapId"] != null)
            {
                dgvGoiTap.Columns["GoiTapId"].HeaderText = "Mã";
                dgvGoiTap.Columns["GoiTapId"].FillWeight = 8;
                dgvGoiTap.Columns["GoiTapId"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvGoiTap.Columns["GoiTapId"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Cột Tên Gói: Rộng, Căn Trái (Header cũng Trái) -> Dễ đọc
            if (dgvGoiTap.Columns["TenGoi"] != null)
            {
                dgvGoiTap.Columns["TenGoi"].HeaderText = "Tên Gói Tập";
                dgvGoiTap.Columns["TenGoi"].FillWeight = 35;
                dgvGoiTap.Columns["TenGoi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvGoiTap.Columns["TenGoi"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            // Cột Loại: Căn Trái
            if (dgvGoiTap.Columns["LoaiGoi"] != null)
            {
                dgvGoiTap.Columns["LoaiGoi"].HeaderText = "Loại";
                dgvGoiTap.Columns["LoaiGoi"].FillWeight = 15;
                dgvGoiTap.Columns["LoaiGoi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvGoiTap.Columns["LoaiGoi"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            // Cột Giá: Căn Phải
            if (dgvGoiTap.Columns["Gia"] != null)
            {
                dgvGoiTap.Columns["Gia"].HeaderText = "Giá (VNĐ)";
                dgvGoiTap.Columns["Gia"].FillWeight = 15;
                dgvGoiTap.Columns["Gia"].DefaultCellStyle.Format = "N0";
                dgvGoiTap.Columns["Gia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvGoiTap.Columns["Gia"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvGoiTap.Columns["Gia"].DefaultCellStyle.ForeColor = Color.SeaGreen;
                dgvGoiTap.Columns["Gia"].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }

            // Cột Thời Hạn: Căn Giữa
            if (dgvGoiTap.Columns["ThoiHanNgay"] != null)
            {
                dgvGoiTap.Columns["ThoiHanNgay"].HeaderText = "Thời Hạn";
                dgvGoiTap.Columns["ThoiHanNgay"].FillWeight = 12;
                dgvGoiTap.Columns["ThoiHanNgay"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvGoiTap.Columns["ThoiHanNgay"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Cột Giới Hạn: Căn Giữa
            if (dgvGoiTap.Columns["SoBuoiToiDa"] != null)
            {
                dgvGoiTap.Columns["SoBuoiToiDa"].HeaderText = "Số Buổi";
                dgvGoiTap.Columns["SoBuoiToiDa"].FillWeight = 10;
                dgvGoiTap.Columns["SoBuoiToiDa"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvGoiTap.Columns["SoBuoiToiDa"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvGoiTap.Columns["SoNguoiDangKy"] != null) dgvGoiTap.Columns["SoNguoiDangKy"].Visible = false;

            dgvGoiTap.ClearSelection();
        }

        // --- XỬ LÝ HIỂN THỊ ĐẸP HƠN ---
        private void dgvGoiTap_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Xử lý cột "Thời Hạn" -> Thêm chữ "ngày"
            if (dgvGoiTap.Columns[e.ColumnIndex].Name == "ThoiHanNgay" && e.Value != null)
            {
                e.Value = e.Value + " ngày";
                e.FormattingApplied = true;
            }

            // Xử lý cột "Số Buổi" -> Nếu null hoặc 0 thì hiện dấu gạch ngang "-" cho đỡ trống
            if (dgvGoiTap.Columns[e.ColumnIndex].Name == "SoBuoiToiDa")
            {
                if (e.Value == null || (e.Value is int val && val == 0))
                {
                    e.Value = "-"; // Hoặc "Không GH"
                    e.CellStyle.ForeColor = Color.Gray;
                    e.FormattingApplied = true;
                }
            }
        }

        private void dgvGoiTap_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception is FormatException)
            {
                e.ThrowException = false; // Suppress FormatException
            }
        }

        // --- Event Handlers ---

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmGoiTap_AE frm = new frmGoiTap_AE();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvGoiTap.CurrentRow != null)
            {
                int id = (int)dgvGoiTap.CurrentRow.Cells["GoiTapId"].Value;
                frmGoiTap_AE frm = new frmGoiTap_AE(id);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn gói tập cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvGoiTap.CurrentRow != null)
            {
                int id = (int)dgvGoiTap.CurrentRow.Cells["GoiTapId"].Value;
                int activeCount = (int)dgvGoiTap.CurrentRow.Cells["SoNguoiDangKy"].Value;

                if (activeCount > 0)
                {
                    MessageBox.Show($"Không thể xóa! Gói này đang có {activeCount} người đăng ký.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (MessageBox.Show("Bạn có chắc chắn muốn xóa gói tập này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        using (var context = new GymContext())
                        {
                            var item = context.GoiTaps.Find(id);
                            if (item != null)
                            {
                                context.GoiTaps.Remove(item);
                                context.SaveChanges();
                                LoadData();
                                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                    catch (System.Data.Entity.Infrastructure.DbUpdateException)
                    {
                        MessageBox.Show("Không thể xóa gói tập này vì đã có dữ liệu đăng ký trong lịch sử.\nHãy đổi trạng thái gói sang 'Ngưng hoạt động' hoặc ẩn đi thay vì xóa.", "Lỗi ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn gói tập cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Tìm kiếm gói tập...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Tìm kiếm gói tập...";
                txtSearch.ForeColor = Color.Gray;
            }
        }
    }
}