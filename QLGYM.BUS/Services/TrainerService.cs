using QLGYM.DAL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLGYM.BUS
{
    public class TrainerService
    {
        // FIXED: Removed private _context field to prevent resource leak

        public List<LichTap> GetScheduleByTrainerId(int hlvId)
        {
            using (var context = new GymContext())
            {
                // Sử dụng EF để query, có thể Include thêm thông tin Hội viên nếu cần hiển thị tên người tập
                return context.LichTaps
                    .Include("DangKy")
                    .Include("DangKy.HoiVien")
                    .Where(l => l.HuanLuyenVienId == hlvId)
                    .OrderBy(p => p.ThuTrongTuan)
                    .ThenBy(p => p.GioBatDau)
                    .ToList();
            }
        }

        /// <summary>
        /// Kiểm tra xung đột lịch của huấn luyện viên trong khoảng thời gian
        /// </summary>
        /// <param name="hlvId">ID của huấn luyện viên</param>
        /// <param name="startDate">Ngày bắt đầu</param>
        /// <param name="endDate">Ngày kết thúc</param>
        /// <param name="excludeDangKyId">ID đăng ký cần loại trừ (dùng khi edit)</param>
        /// <returns>Kết quả kiểm tra xung đột</returns>
        /// <summary>
        /// Kiểm tra xung đột lịch của huấn luyện viên trong khoảng thời gian cụ thể (theo ca tập)
        /// </summary>
        public TrainerConflictResult CheckTrainerScheduleConflict(
            int hlvId, 
            DateTime startDate, 
            DateTime endDate, 
            List<int> proposedDays, 
            TimeSpan startTime, 
            TimeSpan endTime,
            int? excludeDangKyId = null)
        {
            using (var context = new GymContext())
            {
                // 1. Find all active registrations for this trainer in the date range
                var potentialConflicts = context.LichTaps
                    .Include("DangKy")
                    .Include("DangKy.HoiVien")
                    .Where(l => l.HuanLuyenVienId == hlvId)
                    .Where(l => l.DangKy.TrangThai == "Hoạt động" || l.DangKy.TrangThai == "Chưa thanh toán" || l.DangKy.TrangThai == "Đang hiệu lực")
                    // Registration date overlap
                    .Where(l => l.DangKy.NgayBatDau <= endDate && l.DangKy.NgayHetHan >= startDate)
                    // Exclude current if editing
                    .Where(l => !excludeDangKyId.HasValue || l.DangKyId != excludeDangKyId.Value)
                    // Filter by Day of Week
                    .Where(l => proposedDays.Contains(l.ThuTrongTuan))
                    .ToList();

                // 2. Filter by Time Overlap (in memory)
                var actualConflicts = potentialConflicts
                    .Where(l => IsTimeOverlapping(l.GioBatDau, l.GioKetThuc, startTime, endTime))
                    .Select(l => new ConflictingRegistrationInfo
                    {
                        DangKyId = l.DangKyId,
                        HoiVienTen = l.DangKy.HoiVien?.HoTen ?? "N/A",
                        NgayBatDau = l.DangKy.NgayBatDau,
                        NgayHetHan = l.DangKy.NgayHetHan,
                        TrangThai = l.DangKy.TrangThai
                    })
                    .ToList();

                if (actualConflicts.Count == 0)
                {
                    return new TrainerConflictResult { HasConflict = false, Message = "OK", Conflicts = new List<ConflictingRegistrationInfo>() };
                }

                // Build message
                var first = actualConflicts.First();
                string msg = $"❌ HLV đã có lịch dạy vào khung giờ này!\n\n" +
                             $"📅 Trùng với: {first.HoiVienTen}\n" +
                             $"⏰ Thời gian: {first.NgayBatDau:dd/MM} - {first.NgayHetHan:dd/MM}";

                return new TrainerConflictResult
                {
                    HasConflict = true,
                    Message = msg,
                    Conflicts = actualConflicts
                };
            }
        }

        private bool IsTimeOverlapping(TimeSpan start1, TimeSpan end1, TimeSpan start2, TimeSpan end2)
        {
            return start1 < end2 && start2 < end1;
        }
        /// <summary>
        /// Lấy danh sách huấn luyện viên đang hoạt động
        /// (Không lọc theo lịch trùng ở đây, việc kiểm tra sẽ thực hiện khi chọn giờ chi tiết)
        /// </summary>
        public List<HuanLuyenVien> GetAvailableTrainers(DateTime startDate, DateTime endDate)
        {
            using (var context = new GymContext())
            {
                // Chỉ lấy danh sách HLV đang làm việc
                return context.HuanLuyenViens
                    .Where(h => h.TrangThai == "Hoạt động" || h.TrangThai == "Đang làm")
                    .ToList();
            }
        }

        /// <summary>
        /// Lấy lịch tuần của huấn luyện viên
        /// </summary>
        public List<TrainerWeeklySchedule> GetTrainerWeeklySchedule(int hlvId, DateTime weekStart)
        {
            using (var context = new GymContext())
            {
                // Ensure weekStart is Monday
                while (weekStart.DayOfWeek != DayOfWeek.Monday)
                {
                    weekStart = weekStart.AddDays(-1);
                }

                DateTime weekEnd = weekStart.AddDays(7);

                // Get all active registrations for this trainer
                var registrations = context.DangKies
                    .Where(d => d.HLVId == hlvId)
                    .Where(d => d.TrangThai == "Hoạt động" || d.TrangThai == "Đang hiệu lực")
                    .Where(d => d.NgayBatDau <= weekEnd && d.NgayHetHan >= weekStart)
                    .ToList();

                // Build weekly schedule
                var weeklySchedule = new List<TrainerWeeklySchedule>();

                for (int dayOffset = 0; dayOffset < 7; dayOffset++)
                {
                    DateTime currentDate = weekStart.AddDays(dayOffset);
                    int thuTrongTuan = (int)currentDate.DayOfWeek;
                    if (thuTrongTuan == 0) thuTrongTuan = 8; // Sunday = 8
                    else thuTrongTuan += 1; // Monday = 2, Tuesday = 3, etc.

                    var daySessions = new List<TrainerSession>();

                    foreach (var reg in registrations)
                    {
                        // Check if registration covers this date
                        if (reg.NgayBatDau <= currentDate && reg.NgayHetHan >= currentDate)
                        {
                            // Get schedule for this day
                            var lichTaps = context.LichTaps
                                .Where(l => l.DangKyId == reg.DangKyId && l.ThuTrongTuan == thuTrongTuan)
                                .ToList();

                            foreach (var lich in lichTaps)
                            {
                                daySessions.Add(new TrainerSession
                                {
                                    DangKyId = reg.DangKyId,
                                    GioBatDau = lich.GioBatDau,
                                    GioKetThuc = lich.GioKetThuc,
                                    HoiVienTen = reg.HoiVien?.HoTen ?? "N/A",
                                    TenGoi = reg.GoiTap?.TenGoi ?? "N/A",
                                    TrangThai = reg.TrangThai,
                                    GhiChu = lich.GhiChu
                                });
                            }
                        }
                    }

                    weeklySchedule.Add(new TrainerWeeklySchedule
                    {
                        Date = currentDate,
                        ThuTrongTuan = thuTrongTuan,
                        Sessions = daySessions.OrderBy(s => s.GioBatDau).ToList()
                    });
                }

                return weeklySchedule;
            }
        }

        /// <summary>
        /// Lấy lịch tháng của huấn luyện viên (cho Calendar view)
        /// </summary>
        public List<TrainerMonthlySession> GetTrainerMonthlySchedule(int hlvId, DateTime monthStart, DateTime monthEnd)
        {
            using (var context = new GymContext())
            {
                // Get all active registrations for this trainer in the month
                var registrations = context.DangKies
                    .Where(d => d.HLVId == hlvId)
                    .Where(d => d.TrangThai == "Hoạt động" || d.TrangThai == "Đang hiệu lực")
                    .Where(d => d.NgayBatDau <= monthEnd && d.NgayHetHan >= monthStart)
                    .ToList();

                var sessions = new List<TrainerMonthlySession>();

                foreach (var reg in registrations)
                {
                    // Get all LichTap for this registration
                    var lichTaps = context.LichTaps
                        .Where(l => l.DangKyId == reg.DangKyId)
                        .ToList();

                    // For each day in the registration period (within the month)
                    DateTime startDate = reg.NgayBatDau > monthStart ? reg.NgayBatDau : monthStart;
                    DateTime endDate = reg.NgayHetHan < monthEnd ? reg.NgayHetHan : monthEnd;

                    for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
                    {
                        int thuTrongTuan = (int)date.DayOfWeek;
                        if (thuTrongTuan == 0) thuTrongTuan = 8; // Sunday = 8
                        else thuTrongTuan += 1; // Monday = 2, etc.

                        // Check if there's a session scheduled for this day
                        var daySchedules = lichTaps.Where(l => l.ThuTrongTuan == thuTrongTuan).ToList();

                        foreach (var lich in daySchedules)
                        {
                            sessions.Add(new TrainerMonthlySession
                            {
                                DangKyId = reg.DangKyId,
                                NgayBatDau = date.Date.Add(lich.GioBatDau),
                                NgayKetThuc = date.Date.Add(lich.GioKetThuc),
                                GioBatDau = lich.GioBatDau,
                                GioKetThuc = lich.GioKetThuc,
                                HoiVienTen = reg.HoiVien?.HoTen ?? "N/A",
                                TenGoi = reg.GoiTap?.TenGoi ?? "N/A",
                                TrangThai = reg.TrangThai,
                                GhiChu = lich.GhiChu
                            });
                        }
                    }
                }

                return sessions.OrderBy(s => s.NgayBatDau).ToList();
            }
        }

        /// <summary>
        /// Lấy HLVId từ NguoiDungId
        /// </summary>
        public int? GetTrainerIdByUserId(int nguoiDungId)
        {
            using (var context = new GymContext())
            {
                var trainer = context.HuanLuyenViens.FirstOrDefault(h => h.NguoiDungId == nguoiDungId);
                return trainer?.HLVId;
            }
        }
    }

    #region Result Models

    /// <summary>
    /// Kết quả kiểm tra xung đột lịch huấn luyện viên
    /// </summary>
    public class TrainerConflictResult
    {
        public bool HasConflict { get; set; }
        public string Message { get; set; }
        public List<ConflictingRegistrationInfo> Conflicts { get; set; }
    }

    /// <summary>
    /// Thông tin đăng ký bị trùng lịch
    /// </summary>
    public class ConflictingRegistrationInfo
    {
        public int DangKyId { get; set; }
        public string HoiVienTen { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayHetHan { get; set; }
        public string TrangThai { get; set; }
    }

    /// <summary>
    /// Lịch tuần của huấn luyện viên
    /// </summary>
    public class TrainerWeeklySchedule
    {
        public DateTime Date { get; set; }
        public int ThuTrongTuan { get; set; }
        public List<TrainerSession> Sessions { get; set; }

        public string DayName
        {
            get
            {
                switch (ThuTrongTuan)
                {
                    case 2: return "Thứ 2";
                    case 3: return "Thứ 3";
                    case 4: return "Thứ 4";
                    case 5: return "Thứ 5";
                    case 6: return "Thứ 6";
                    case 7: return "Thứ 7";
                    case 8: return "Chủ nhật";
                    default: return "";
                }
            }
        }
    }

    /// <summary>
    /// Thông tin buổi tập của huấn luyện viên
    /// </summary>
    public class TrainerSession
    {
        public int DangKyId { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public string HoiVienTen { get; set; }
        public string TenGoi { get; set; }
        public string TrangThai { get; set; }
        public string GhiChu { get; set; }

        public string TimeDisplay => $"{GioBatDau:hh\\:mm} - {GioKetThuc:hh\\:mm}";
    }

    /// <summary>
    /// Thông tin lịch tháng của huấn luyện viên (cho Calendar view)
    /// </summary>
    public class TrainerMonthlySession
    {
        public int DangKyId { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public string HoiVienTen { get; set; }
        public string TenGoi { get; set; }
        public string TrangThai { get; set; }
        public string GhiChu { get; set; }
    }

    #endregion
}
