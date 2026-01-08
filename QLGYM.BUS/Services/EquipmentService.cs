using QLGYM.DAL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLGYM.BUS
{
    public class EquipmentService
    {
        // ===== EQUIPMENT STATUS CONSTANTS (Phải khớp với CHECK constraint trong DB) =====
        public const string STATUS_NEW = "Mới";
        public const string STATUS_ACTIVE = "Đang dùng";
        public const string STATUS_BROKEN = "Hỏng";
        public const string STATUS_MAINTENANCE = "Sửa chữa";
        public const string STATUS_LIQUIDATED = "Đã thanh lý";

        // ===== ACTION CONSTANTS FOR HISTORY (Khớp với CHECK constraint trong DB) =====
        public const string ACTION_ADD = "Nhập kho";
        public const string ACTION_REPORT_BROKEN = "Báo hỏng";
        public const string ACTION_SEND_MAINTENANCE = "Bảo trì";
        public const string ACTION_FINISH_MAINTENANCE = "Hoàn tất";
        public const string ACTION_LIQUIDATE = "Thanh lý";
        public const string ACTION_UPDATE = "Cập nhật";

        #region CRUD Operations

        /// <summary>
        /// Thêm thiết bị mới với validation
        /// </summary>
        public ResultModel AddEquipment(int loaiThietBiId, DateTime ngayNhap, DateTime? ngayMua, string ghiChu, string nguoiThucHien)
        {
            // Validation
            if (loaiThietBiId <= 0)
                return new ResultModel(false, "Vui lòng chọn loại thiết bị!");

            if (ngayNhap > DateTime.Now)
                return new ResultModel(false, "Ngày nhập không được lớn hơn ngày hiện tại!");

            using (var context = new GymContext())
            {
                // Create new equipment with default Active status
                var thietBi = new ChiTietThietBi
                {
                    LoaiThietBiId = loaiThietBiId,
                    NgayNhap = ngayNhap,
                    NgayMuaThucTe = ngayMua,
                    TinhTrang = STATUS_ACTIVE, // Default: Active
                    GhiChu = ghiChu
                };

                context.ChiTietThietBis.Add(thietBi);
                context.SaveChanges();

                // Log history
                LogHistory(context, thietBi.ThietBiId, thietBi.MaThietBi, loaiThietBiId,
                    ACTION_ADD, null, STATUS_ACTIVE, "Thêm thiết bị mới", nguoiThucHien);

                return new ResultModel(true, "Thêm thiết bị thành công!", thietBi.ThietBiId);
            }
        }

        /// <summary>
        /// Cập nhật thiết bị
        /// </summary>
        public ResultModel UpdateEquipment(int thietBiId, int loaiThietBiId, DateTime ngayNhap, DateTime? ngayMua, string tinhTrang, string ghiChu, string nguoiThucHien)
        {
            using (var context = new GymContext())
            {
                var thietBi = context.ChiTietThietBis.Find(thietBiId);
                if (thietBi == null)
                    return new ResultModel(false, "Không tìm thấy thiết bị!");

                string oldStatus = thietBi.TinhTrang;

                thietBi.LoaiThietBiId = loaiThietBiId;
                thietBi.NgayNhap = ngayNhap;
                thietBi.NgayMuaThucTe = ngayMua;
                thietBi.TinhTrang = tinhTrang;
                thietBi.GhiChu = ghiChu;

                // Log if status changed
                if (oldStatus != tinhTrang)
                {
                    LogHistory(context, thietBi.ThietBiId, thietBi.MaThietBi, loaiThietBiId,
                        ACTION_UPDATE, oldStatus, tinhTrang, "Cập nhật thông tin", nguoiThucHien);
                }

                context.SaveChanges();
                return new ResultModel(true, "Cập nhật thành công!");
            }
        }

        /// <summary>
        /// Xóa mềm (Soft Delete) - Chuyển sang trạng thái Đã thanh lý
        /// </summary>
        public ResultModel DeleteEquipment(int thietBiId, string nguoiThucHien, string lyDo)
        {
            using (var context = new GymContext())
            {
                var thietBi = context.ChiTietThietBis.Find(thietBiId);
                if (thietBi == null)
                    return new ResultModel(false, "Không tìm thấy thiết bị!");

                // Check if has maintenance history
                bool hasHistory = context.LichSuThietBis.Any(l => l.ThietBiId == thietBiId);

                if (hasHistory)
                {
                    // Soft delete - change to Liquidated
                    string oldStatus = thietBi.TinhTrang;
                    thietBi.TinhTrang = STATUS_LIQUIDATED;

                    LogHistory(context, thietBi.ThietBiId, thietBi.MaThietBi, thietBi.LoaiThietBiId,
                        ACTION_LIQUIDATE, oldStatus, STATUS_LIQUIDATED, lyDo, nguoiThucHien);

                    context.SaveChanges();
                    return new ResultModel(true, "Thiết bị đã được chuyển sang trạng thái Đã thanh lý!");
                }
                else
                {
                    // Hard delete - no history
                    context.ChiTietThietBis.Remove(thietBi);
                    context.SaveChanges();
                    return new ResultModel(true, "Xóa thiết bị thành công!");
                }
            }
        }

        #endregion

        #region Maintenance Workflow

        /// <summary>
        /// Báo hỏng thiết bị (Active → Broken)
        /// </summary>
        public ResultModel ReportBroken(int thietBiId, string lyDo, string nguoiThucHien)
        {
            using (var context = new GymContext())
            {
                var thietBi = context.ChiTietThietBis.Find(thietBiId);
                if (thietBi == null)
                    return new ResultModel(false, "Không tìm thấy thiết bị!");

                if (thietBi.TinhTrang != STATUS_ACTIVE && thietBi.TinhTrang != STATUS_NEW)
                    return new ResultModel(false, $"Chỉ có thể báo hỏng thiết bị {STATUS_NEW} hoặc {STATUS_ACTIVE}! Trạng thái hiện tại: {thietBi.TinhTrang}");

                string oldStatus = thietBi.TinhTrang;
                thietBi.TinhTrang = STATUS_BROKEN;

                LogHistory(context, thietBi.ThietBiId, thietBi.MaThietBi, thietBi.LoaiThietBiId,
                    ACTION_REPORT_BROKEN, oldStatus, STATUS_BROKEN, lyDo, nguoiThucHien);

                context.SaveChanges();
                return new ResultModel(true, "Đã báo hỏng thiết bị!");
            }
        }

        /// <summary>
        /// Đưa đi bảo trì (Broken → Maintenance)
        /// </summary>
        public ResultModel SendToMaintenance(int thietBiId, string noiDung, string nguoiThucHien)
        {
            using (var context = new GymContext())
            {
                var thietBi = context.ChiTietThietBis.Find(thietBiId);
                if (thietBi == null)
                    return new ResultModel(false, "Không tìm thấy thiết bị!");

                if (thietBi.TinhTrang != STATUS_BROKEN)
                    return new ResultModel(false, $"Chỉ có thể đưa thiết bị {STATUS_BROKEN} đi bảo trì! Trạng thái hiện tại: {thietBi.TinhTrang}");

                string oldStatus = thietBi.TinhTrang;
                thietBi.TinhTrang = STATUS_MAINTENANCE;

                LogHistory(context, thietBi.ThietBiId, thietBi.MaThietBi, thietBi.LoaiThietBiId,
                    ACTION_SEND_MAINTENANCE, oldStatus, STATUS_MAINTENANCE, noiDung, nguoiThucHien);

                context.SaveChanges();
                return new ResultModel(true, "Thiết bị đã được đưa đi bảo trì!");
            }
        }

        /// <summary>
        /// Hoàn tất bảo trì (Maintenance → Active)
        /// </summary>
        public ResultModel FinishMaintenance(int thietBiId, string ketQua, string nguoiThucHien)
        {
            using (var context = new GymContext())
            {
                var thietBi = context.ChiTietThietBis.Find(thietBiId);
                if (thietBi == null)
                    return new ResultModel(false, "Không tìm thấy thiết bị!");

                if (thietBi.TinhTrang != STATUS_MAINTENANCE)
                    return new ResultModel(false, $"Thiết bị không đang trong trạng thái bảo trì! Trạng thái hiện tại: {thietBi.TinhTrang}");

                string oldStatus = thietBi.TinhTrang;
                thietBi.TinhTrang = STATUS_ACTIVE;

                LogHistory(context, thietBi.ThietBiId, thietBi.MaThietBi, thietBi.LoaiThietBiId,
                    ACTION_FINISH_MAINTENANCE, oldStatus, STATUS_ACTIVE, ketQua, nguoiThucHien);

                context.SaveChanges();
                return new ResultModel(true, "Bảo trì hoàn tất! Thiết bị đã trở lại hoạt động.");
            }
        }

        #endregion

        #region Query Methods

        /// <summary>
        /// Lấy overview theo loại thiết bị
        /// </summary>
        public List<vw_ThietBi_TongHop> GetOverview()
        {
            using (var context = new GymContext())
            {
                return context.vw_ThietBi_TongHop.ToList();
            }
        }

        /// <summary>
        /// Lấy danh sách thiết bị theo loại
        /// </summary>
        public List<ChiTietThietBi> GetByType(int loaiThietBiId)
        {
            using (var context = new GymContext())
            {
                return context.ChiTietThietBis
                    .Where(x => x.LoaiThietBiId == loaiThietBiId)
                    .ToList();
            }
        }

        /// <summary>
        /// Lấy danh sách thiết bị theo trạng thái
        /// </summary>
        public List<ChiTietThietBi> GetByStatus(string tinhTrang)
        {
            using (var context = new GymContext())
            {
                return context.ChiTietThietBis
                    .Where(x => x.TinhTrang == tinhTrang)
                    .ToList();
            }
        }

        /// <summary>
        /// Lấy thiết bị cần bảo trì (Hỏng hoặc Đang bảo trì)
        /// </summary>
        public List<vw_ThietBi_CanBaoTri> GetNeedsMaintenance()
        {
            using (var context = new GymContext())
            {
                return context.vw_ThietBi_CanBaoTri.ToList();
            }
        }

        /// <summary>
        /// Lấy lịch sử bảo trì của thiết bị
        /// </summary>
        public List<LichSuThietBi> GetMaintenanceHistory(int thietBiId)
        {
            using (var context = new GymContext())
            {
                return context.LichSuThietBis
                    .Where(l => l.ThietBiId == thietBiId)
                    .OrderByDescending(l => l.ThoiGian)
                    .ToList();
            }
        }

        /// <summary>
        /// Lấy thống kê tổng quan
        /// </summary>
        public EquipmentStats GetStats()
        {
            using (var context = new GymContext())
            {
                var all = context.ChiTietThietBis.ToList();
                return new EquipmentStats
                {
                    TotalCount = all.Count,
                    ActiveCount = all.Count(x => x.TinhTrang == STATUS_ACTIVE),
                    BrokenCount = all.Count(x => x.TinhTrang == STATUS_BROKEN),
                    MaintenanceCount = all.Count(x => x.TinhTrang == STATUS_MAINTENANCE),
                    LiquidatedCount = all.Count(x => x.TinhTrang == STATUS_LIQUIDATED)
                };
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Ghi lịch sử thiết bị
        /// </summary>
        private void LogHistory(GymContext context, int thietBiId, string maThietBi, int loaiThietBiId,
            string hanhDong, string trangThaiCu, string trangThaiMoi, string lyDo, string nguoiThucHien)
        {
            var history = new LichSuThietBi
            {
                ThietBiId = thietBiId,
                MaThietBi = maThietBi ?? "N/A",
                LoaiThietBiId = loaiThietBiId,
                HanhDong = hanhDong,
                TrangThaiCu = trangThaiCu,
                TrangThaiMoi = trangThaiMoi,
                SoLuong = 1,
                LyDo = lyDo,
                NguoiThucHien = nguoiThucHien ?? "System",
                ThoiGian = DateTime.Now
            };

            context.LichSuThietBis.Add(history);
        }

        #endregion
    }

    #region Models

    /// <summary>
    /// Kết quả trả về từ các operation
    /// </summary>
    public class ResultModel
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public ResultModel(bool success, string message, object data = null)
        {
            Success = success;
            Message = message;
            Data = data;
        }
    }

    /// <summary>
    /// Thống kê thiết bị
    /// </summary>
    public class EquipmentStats
    {
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int BrokenCount { get; set; }
        public int MaintenanceCount { get; set; }
        public int LiquidatedCount { get; set; }
    }

    #endregion
}
