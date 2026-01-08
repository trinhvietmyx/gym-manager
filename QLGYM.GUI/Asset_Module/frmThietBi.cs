using QLGYM.BUS;
using QLGYM.DAL;
using QLGYM.GUI.Controls;
using QLGYM.GUI.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLGYM.GUI.Asset_Module
{
    public partial class frmThietBi : Form
    {
        private EquipmentService _service;

        public frmThietBi()
        {
            InitializeComponent();
            _service = new EquipmentService();

            // ApplyUIStyles(); // Tắt code styling tự động để giống Designer
            LoadLoaiThietBi();
            LoadData();
            UpdateStats();
        }

        private void ApplyUIStyles()
        {
            // 1. Đồng bộ nền Form với Designer
            this.BackColor = Color.FromArgb(246, 246, 246);

            // 2. Style các nút CRUD cơ bản
            UIStyles.StyleSuccessButton(btnAdd);
            btnAdd.Text = "➕ Thêm";

            UIStyles.StyleWarningButton(btnEdit);
            btnEdit.Text = "✏️ Sửa";

            UIStyles.StyleDangerButton(btnDelete);
            btnDelete.Text = "🗑️ Xóa";

            // 3. Style nút Lọc
            UIStyles.StylePrimaryButton(btnClearFilter);
            btnClearFilter.BackColor = Color.Gray; // Màu xám cho nút xóa lọc
            btnClearFilter.Text = "Xóa lọc";

            // 4. Các nút Quy trình (Giữ nguyên màu đặc trưng đã set trong Designer)
            // Chỉ thêm hiệu ứng Hover nếu cần
            btnBaoHong.Cursor = Cursors.Hand;
            btnBaoTri.Cursor = Cursors.Hand;
            btnHoanTat.Cursor = Cursors.Hand;
            btnLichSu.Cursor = Cursors.Hand;
        }

        private void LoadLoaiThietBi()
        {
            using (var context = new GymContext())
            {
                var loaiList = context.LoaiThietBis.ToList();
                cboLoaiThietBi.DataSource = loaiList;
                cboLoaiThietBi.DisplayMember = "TenLoai";
                cboLoaiThietBi.ValueMember = "LoaiThietBiId";
                cboLoaiThietBi.SelectedIndex = -1;
            }
        }

        private void UpdateStats()
        {
            var stats = _service.GetStats();
            lblTitle.Text = $"🏋️ QUẢN LÝ THIẾT BỊ (Tổng: {stats.TotalCount} | ✅ {stats.ActiveCount} | 🔧 {stats.MaintenanceCount} | ❌ {stats.BrokenCount})";
        }

        private void LoadData()
        {
            using (var context = new GymContext())
            {
                var query = context.ChiTietThietBis.AsQueryable();

                // Filter by Loai
                if (cboLoaiThietBi.SelectedIndex >= 0 && cboLoaiThietBi.SelectedItem is LoaiThietBi selectedLoai)
                {
                    int loaiId = selectedLoai.LoaiThietBiId;
                    query = query.Where(t => t.LoaiThietBiId == loaiId);
                }

                // Filter by TinhTrang
                if (cboTinhTrang.SelectedIndex > 0)
                {
                    string tinhTrang = cboTinhTrang.Text;
                    if (tinhTrang != "Tất cả")
                    {
                        query = query.Where(t => t.TinhTrang == tinhTrang);
                    }
                }

                // Get All Data
                var rawData = query.OrderBy(t => t.ThietBiId).ToList();

                var list = rawData.Select(t => new
                {
                    t.ThietBiId,
                    t.MaThietBi,
                    LoaiThietBi = t.LoaiThietBi.TenLoai,
                    t.TinhTrang,
                    t.NgayNhap,
                    t.NgayMuaThucTe,
                    t.GhiChu
                }).ToList();

                dgvThietBi.DataSource = null; // Reset để tránh lỗi cột cũ
                dgvThietBi.DataSource = list;

                SetupGrid();
            }
        }

        private void SetupGrid()
        {
            // --- 1. Style Header Chuẩn Dark Grey (#2D2D30) ---
            dgvThietBi.EnableHeadersVisualStyles = false;
            dgvThietBi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvThietBi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvThietBi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvThietBi.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // --- 2. Style Dòng ---
            dgvThietBi.DefaultCellStyle.BackColor = Color.White;
            dgvThietBi.DefaultCellStyle.ForeColor = Color.Black;
            dgvThietBi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 123, 250); // Xanh Electric
            dgvThietBi.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvThietBi.RowTemplate.Height = 40; // Dòng cao thoáng

            // Tắt đường kẻ dọc, chỉ để kẻ ngang
            dgvThietBi.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvThietBi.GridColor = Color.FromArgb(230, 230, 230);

            // QUAN TRỌNG: Fill toàn bộ chiều ngang
            dgvThietBi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // --- 3. Cấu Hình Cột ---
            if (dgvThietBi.Columns["ThietBiId"] != null)
            {
                dgvThietBi.Columns["ThietBiId"].HeaderText = "ID";
                dgvThietBi.Columns["ThietBiId"].FillWeight = 8;
                dgvThietBi.Columns["ThietBiId"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvThietBi.Columns["MaThietBi"] != null)
            {
                dgvThietBi.Columns["MaThietBi"].HeaderText = "Mã TB";
                dgvThietBi.Columns["MaThietBi"].FillWeight = 12;
                dgvThietBi.Columns["MaThietBi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvThietBi.Columns["MaThietBi"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }

            if (dgvThietBi.Columns["LoaiThietBi"] != null)
            {
                dgvThietBi.Columns["LoaiThietBi"].HeaderText = "Loại Thiết Bị";
                dgvThietBi.Columns["LoaiThietBi"].FillWeight = 20;
            }

            if (dgvThietBi.Columns["TinhTrang"] != null)
            {
                dgvThietBi.Columns["TinhTrang"].HeaderText = "Tình Trạng";
                dgvThietBi.Columns["TinhTrang"].FillWeight = 15;
                dgvThietBi.Columns["TinhTrang"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvThietBi.Columns["TinhTrang"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }

            if (dgvThietBi.Columns["NgayNhap"] != null)
            {
                dgvThietBi.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
                dgvThietBi.Columns["NgayNhap"].FillWeight = 12;
                dgvThietBi.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvThietBi.Columns["NgayNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvThietBi.Columns["NgayMuaThucTe"] != null) dgvThietBi.Columns["NgayMuaThucTe"].Visible = false; // Ẩn bớt cho gọn

            if (dgvThietBi.Columns["GhiChu"] != null)
            {
                dgvThietBi.Columns["GhiChu"].HeaderText = "Ghi Chú";
                dgvThietBi.Columns["GhiChu"].FillWeight = 33;
            }

            // --- 4. Tô Màu Trạng Thái (Visual Formatting) ---
            foreach (DataGridViewRow row in dgvThietBi.Rows)
            {
                var tinhTrang = row.Cells["TinhTrang"].Value?.ToString();
                if (tinhTrang == "Hỏng")
                {
                    row.Cells["TinhTrang"].Style.ForeColor = Color.Red;
                }
                else if (tinhTrang == "Bảo trì" || tinhTrang == "Sửa chữa")
                {
                    row.Cells["TinhTrang"].Style.ForeColor = Color.OrangeRed;
                }
                else if (tinhTrang == "Mới" || tinhTrang == "Đang dùng")
                {
                    row.Cells["TinhTrang"].Style.ForeColor = Color.SeaGreen;
                }
                else if (tinhTrang == "Đã thanh lý")
                {
                    row.Cells["TinhTrang"].Style.ForeColor = Color.Gray;
                    row.DefaultCellStyle.BackColor = Color.WhiteSmoke; // Làm mờ cả dòng
                }
            }

            dgvThietBi.ClearSelection();
        }

        // ... (Giữ nguyên các hàm Helper GetSelectedThietBiId, GetSelectedTinhTrang, GetCurrentUser)
        private int GetSelectedThietBiId()
        {
            if (dgvThietBi.CurrentRow != null)
                return (int)dgvThietBi.CurrentRow.Cells["ThietBiId"].Value;
            return -1;
        }

        private string GetSelectedTinhTrang()
        {
            if (dgvThietBi.CurrentRow != null)
                return dgvThietBi.CurrentRow.Cells["TinhTrang"].Value?.ToString();
            return null;
        }

        private string GetCurrentUser()
        {
            // Giả lập hoặc lấy từ Session thật
            return "Admin";
        }

        // --- CÁC SỰ KIỆN NÚT BẤM (Giữ nguyên logic của bạn) ---

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmThietBi_AE frm = new frmThietBi_AE();
            if (frm.ShowDialog() == DialogResult.OK) { LoadData(); UpdateStats(); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = GetSelectedThietBiId();
            if (id > 0)
            {
                frmThietBi_AE frm = new frmThietBi_AE(id);
                if (frm.ShowDialog() == DialogResult.OK) { LoadData(); UpdateStats(); }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedThietBiId();
            if (id > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa/thanh lý thiết bị này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var result = _service.DeleteEquipment(id, GetCurrentUser(), "Xóa trực tiếp");
                    MessageBox.Show(result.Message, result.Success ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                    if (result.Success) { LoadData(); UpdateStats(); }
                }
            }
        }

        // ===== WORKFLOW BUTTONS =====

        private void btnBaoHong_Click(object sender, EventArgs e)
        {
            int id = GetSelectedThietBiId();
            if (id <= 0) return;

            string tinhTrang = GetSelectedTinhTrang();
            if (tinhTrang != "Đang dùng" && tinhTrang != "Mới")
            {
                MessageBox.Show("Chỉ có thể báo hỏng thiết bị đang hoạt động!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string lyDo = Microsoft.VisualBasic.Interaction.InputBox("Nhập lý do hỏng:", "Báo hỏng", "");
            if (!string.IsNullOrEmpty(lyDo))
            {
                var result = _service.ReportBroken(id, lyDo, GetCurrentUser());
                if (result.Success) { LoadData(); UpdateStats(); }
                MessageBox.Show(result.Message);
            }
        }

        private void btnBaoTri_Click(object sender, EventArgs e)
        {
            int id = GetSelectedThietBiId();
            if (id <= 0) return;

            string tinhTrang = GetSelectedTinhTrang();
            if (tinhTrang != "Hỏng")
            {
                MessageBox.Show("Chỉ thiết bị 'Hỏng' mới cần đưa đi bảo trì/sửa chữa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string noiDung = Microsoft.VisualBasic.Interaction.InputBox("Nhập nội dung bảo trì:", "Đưa đi bảo trì", "");
            if (!string.IsNullOrEmpty(noiDung))
            {
                var result = _service.SendToMaintenance(id, noiDung, GetCurrentUser());
                if (result.Success) { LoadData(); UpdateStats(); }
                MessageBox.Show(result.Message);
            }
        }

        private void btnHoanTat_Click(object sender, EventArgs e)
        {
            int id = GetSelectedThietBiId();
            if (id <= 0) return;

            string tinhTrang = GetSelectedTinhTrang();
            if (tinhTrang != "Bảo trì" && tinhTrang != "Sửa chữa")
            {
                MessageBox.Show("Thiết bị này không trong trạng thái bảo trì!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ketQua = Microsoft.VisualBasic.Interaction.InputBox("Kết quả (chi phí, ghi chú...):", "Hoàn tất", "Sửa thành công");
            if (!string.IsNullOrEmpty(ketQua))
            {
                var result = _service.FinishMaintenance(id, ketQua, GetCurrentUser());
                if (result.Success) { LoadData(); UpdateStats(); }
                MessageBox.Show(result.Message);
            }
        }

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            int id = GetSelectedThietBiId();
            if (id > 0)
            {
                var history = _service.GetMaintenanceHistory(id);
                string msg = history.Any() ?
                    string.Join("\n----------------\n", history.Select(h => $"{h.ThoiGian:dd/MM/yy HH:mm} - {h.HanhDong}\n{h.LyDo}")) :
                    "Chưa có lịch sử bảo trì.";

                MessageBox.Show(msg, $"Lịch sử thiết bị #{id}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // --- FILTERS ---
        private void cboLoaiThietBi_SelectedIndexChanged(object sender, EventArgs e) => LoadData();
        private void cboTinhTrang_SelectedIndexChanged(object sender, EventArgs e) => LoadData();

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            cboLoaiThietBi.SelectedIndex = -1;
            cboTinhTrang.SelectedIndex = 0; // Chọn "Tất cả"
            LoadData();
        }
    }
}
