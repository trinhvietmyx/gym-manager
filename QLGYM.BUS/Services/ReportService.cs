using QLGYM.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QLGYM.BUS
{
    public class ReportService
    {
        #region Basic Statistics

        public int GetTotalMembers()
        {
            using (var context = new GymContext())
            {
                return context.HoiViens.Count();
            }
        }

        public int GetNewMembersCount(int? month = null, int? year = null)
        {
            using (var context = new GymContext())
            {
                var query = context.HoiViens.Where(h => h.NgayDangKy != null);
                
                if (month.HasValue && year.HasValue)
                    query = query.Where(h => h.NgayDangKy.Value.Month == month && h.NgayDangKy.Value.Year == year);
                else if (year.HasValue)
                    query = query.Where(h => h.NgayDangKy.Value.Year == year);
                else
                    query = query.Where(h => h.NgayDangKy.Value.Month == DateTime.Now.Month && h.NgayDangKy.Value.Year == DateTime.Now.Year);

                return query.Count();
            }
        }

        public int GetActivePackagesCount()
        {
            using (var context = new GymContext())
            {
                return context.DangKies.Count(d =>
                    (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động") &&
                    d.NgayHetHan >= DateTime.Now);
            }
        }

        public int GetExpiredPackagesCount()
        {
            using (var context = new GymContext())
            {
                return context.DangKies.Count(d =>
                    (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động") &&
                    d.NgayHetHan < DateTime.Now);
            }
        }

        #endregion

        #region Revenue Statistics

        /// <summary>
        /// Doanh thu theo tháng trong năm
        /// </summary>
        public Dictionary<int, decimal> GetMonthlyRevenue(int year)
        {
            using (var context = new GymContext())
            {
                var data = context.ThanhToans
                    .Where(t => t.NgayThanhToan != null && t.NgayThanhToan.Value.Year == year)
                    .GroupBy(t => t.NgayThanhToan.Value.Month)
                    .Select(g => new { Month = g.Key, Total = g.Sum(x => x.SoTien) })
                    .ToList();

                var result = new Dictionary<int, decimal>();
                for (int i = 1; i <= 12; i++) result[i] = 0;

                foreach (var item in data)
                    result[item.Month] = item.Total;

                return result;
            }
        }

        /// <summary>
        /// Doanh thu theo ngày trong khoảng thời gian
        /// </summary>
        public List<DailyRevenueItem> GetDailyRevenue(DateTime fromDate, DateTime toDate)
        {
            using (var context = new GymContext())
            {
                var data = context.ThanhToans
                    .Where(t => t.NgayThanhToan != null && 
                                t.NgayThanhToan >= fromDate && 
                                t.NgayThanhToan <= toDate)
                    .GroupBy(t => new { t.NgayThanhToan.Value.Year, t.NgayThanhToan.Value.Month, t.NgayThanhToan.Value.Day })
                    .Select(g => new 
                    {
                        Date = g.FirstOrDefault().NgayThanhToan.Value,
                        Total = g.Sum(x => x.SoTien),
                        Count = g.Count()
                    })
                    .OrderBy(x => x.Date)
                    .ToList();

                return data.Select(d => new DailyRevenueItem
                {
                    Date = d.Date,
                    Revenue = d.Total,
                    TransactionCount = d.Count
                }).ToList();
            }
        }

        /// <summary>
        /// Tổng doanh thu theo năm
        /// </summary>
        public decimal GetTotalRevenue(int year)
        {
            using (var context = new GymContext())
            {
                return context.ThanhToans
                    .Where(t => t.NgayThanhToan != null && t.NgayThanhToan.Value.Year == year)
                    .Sum(t => (decimal?)t.SoTien) ?? 0;
            }
        }

        /// <summary>
        /// So sánh doanh thu năm nay vs năm trước (YoY)
        /// </summary>
        public RevenueComparisonResult GetYearOverYearComparison(int year)
        {
            decimal currentYear = GetTotalRevenue(year);
            decimal previousYear = GetTotalRevenue(year - 1);

            decimal growthPercent = previousYear > 0 
                ? ((currentYear - previousYear) / previousYear) * 100 
                : (currentYear > 0 ? 100 : 0);

            return new RevenueComparisonResult
            {
                CurrentPeriod = currentYear,
                PreviousPeriod = previousYear,
                GrowthPercent = growthPercent,
                IsGrowth = currentYear > previousYear
            };
        }

        /// <summary>
        /// So sánh doanh thu tháng này vs tháng trước (MoM)
        /// </summary>
        public RevenueComparisonResult GetMonthOverMonthComparison(int month, int year)
        {
            using (var context = new GymContext())
            {
                decimal currentMonth = context.ThanhToans
                    .Where(t => t.NgayThanhToan != null && 
                                t.NgayThanhToan.Value.Month == month && 
                                t.NgayThanhToan.Value.Year == year)
                    .Sum(t => (decimal?)t.SoTien) ?? 0;

                int prevMonth = month == 1 ? 12 : month - 1;
                int prevYear = month == 1 ? year - 1 : year;

                decimal previousMonth = context.ThanhToans
                    .Where(t => t.NgayThanhToan != null && 
                                t.NgayThanhToan.Value.Month == prevMonth && 
                                t.NgayThanhToan.Value.Year == prevYear)
                    .Sum(t => (decimal?)t.SoTien) ?? 0;

                decimal growthPercent = previousMonth > 0 
                    ? ((currentMonth - previousMonth) / previousMonth) * 100 
                    : (currentMonth > 0 ? 100 : 0);

                return new RevenueComparisonResult
                {
                    CurrentPeriod = currentMonth,
                    PreviousPeriod = previousMonth,
                    GrowthPercent = growthPercent,
                    IsGrowth = currentMonth > previousMonth
                };
            }
        }

        #endregion

        #region Registration Statistics

        /// <summary>
        /// Thống kê đăng ký mới vs gia hạn
        /// </summary>
        public RegistrationStats GetRegistrationStats(int? month = null, int? year = null)
        {
            using (var context = new GymContext())
            {
                var query = context.DangKies.AsQueryable();

                if (month.HasValue && year.HasValue)
                    query = query.Where(d => d.NgayBatDau.Month == month && d.NgayBatDau.Year == year);
                else if (year.HasValue)
                    query = query.Where(d => d.NgayBatDau.Year == year);

                // Đăng ký mới: Hội viên chỉ có 1 đăng ký
                var newRegistrations = query.GroupBy(d => d.HoiVienId)
                    .Where(g => g.Count() == 1)
                    .Count();

                // Gia hạn: Hội viên có nhiều hơn 1 đăng ký
                var renewals = query.Count() - newRegistrations;

                var totalRevenue = query.SelectMany(d => d.ThanhToans)
                    .Sum(t => (decimal?)t.SoTien) ?? 0;

                return new RegistrationStats
                {
                    NewRegistrations = newRegistrations,
                    Renewals = renewals > 0 ? renewals : 0,
                    TotalRegistrations = query.Count(),
                    TotalRevenue = totalRevenue
                };
            }
        }

        /// <summary>
        /// Thống kê đăng ký theo tháng
        /// </summary>
        public List<MonthlyRegistrationItem> GetMonthlyRegistrations(int year)
        {
            using (var context = new GymContext())
            {
                var data = context.DangKies
                    .Where(d => d.NgayBatDau.Year == year)
                    .GroupBy(d => d.NgayBatDau.Month)
                    .Select(g => new
                    {
                        Month = g.Key,
                        Count = g.Count()
                    })
                    .ToList();

                var result = new List<MonthlyRegistrationItem>();
                for (int i = 1; i <= 12; i++)
                {
                    var item = data.FirstOrDefault(d => d.Month == i);
                    result.Add(new MonthlyRegistrationItem
                    {
                        Month = i,
                        Count = item?.Count ?? 0
                    });
                }
                return result;
            }
        }

        #endregion

        #region Session Statistics

        /// <summary>
        /// Thống kê số buổi tập theo hội viên
        /// </summary>
        public List<MemberSessionStats> GetMemberSessionStats(int top = 20)
        {
            using (var context = new GymContext())
            {
                // FIX: Retrieve data into memory first to avoid InvalidOperationException 
                // when EF tries to translate complex nested projections to SQL.
                var members = context.HoiViens
                    .Include(h => h.CheckIns)
                    .Include(h => h.DangKies)
                    .Include(h => h.DangKies.Select(d => d.GoiTap))
                    .AsNoTracking()
                    .ToList();

                // Perform calculations in memory (LINQ-to-Objects)
                return members.Select(h => new MemberSessionStats
                {
                    HoiVienId = h.HoiVienId,
                    HoTen = h.HoTen,
                    SoDienThoai = h.SoDienThoai,
                    TongBuoiDaTap = h.CheckIns.Count,
                    SoBuoiDaDung = h.DangKies
                        .Where(d => d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động")
                        .Sum(d => d.SoBuoiDaDung ?? 0),
                    SoBuoiConLai = h.DangKies
                        .Where(d => d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động")
                        .Sum(d => (d.GoiTap?.SoBuoiToiDa ?? 0) - (d.SoBuoiDaDung ?? 0)),
                    SoLanGiaHan = Math.Max(0, h.DangKies.Count - 1)
                })
                .OrderByDescending(x => x.TongBuoiDaTap)
                .Take(top)
                .ToList();
            }
        }

        /// <summary>
        /// Tổng số check-in hôm nay
        /// </summary>
        public int GetTodayCheckInCount()
        {
            using (var context = new GymContext())
            {
                return context.CheckIns.Count(c => c.ThoiGianVao >= DateTime.Today);
            }
        }

        /// <summary>
        /// Check-in theo ngày trong khoảng thời gian
        /// </summary>
        public List<DailyCheckInItem> GetDailyCheckIns(DateTime fromDate, DateTime toDate)
        {
            using (var context = new GymContext())
            {
                var data = context.CheckIns
                    .Where(c => c.ThoiGianVao >= fromDate && c.ThoiGianVao <= toDate)
                    .GroupBy(c => new { c.ThoiGianVao.Year, c.ThoiGianVao.Month, c.ThoiGianVao.Day })
                    .Select(g => new
                    {
                        Date = g.FirstOrDefault().ThoiGianVao.Date,
                        Count = g.Count()
                    })
                    .OrderBy(x => x.Date)
                    .ToList();

                return data.Select(d => new DailyCheckInItem
                {
                    Date = d.Date,
                    Count = d.Count
                }).ToList();
            }
        }

        #endregion

        #region Retention Statistics

        /// <summary>
        /// Tỷ lệ khách hàng quay lại (có ít nhất 2 đăng ký)
        /// </summary>
        public RetentionStats GetRetentionStats()
        {
            using (var context = new GymContext())
            {
                int totalMembers = context.HoiViens.Count();
                int returningMembers = context.HoiViens
                    .Where(h => h.DangKies.Count() > 1)
                    .Count();

                return new RetentionStats
                {
                    TotalMembers = totalMembers,
                    ReturningMembers = returningMembers,
                    RetentionRate = totalMembers > 0 
                        ? (decimal)returningMembers / totalMembers * 100 
                        : 0
                };
            }
        }

        #endregion

        #region Top Rankings

        /// <summary>
        /// Top gói tập phổ biến
        /// </summary>
        public List<TopPackageInfo> GetTopPackages(int top = 5)
        {
            using (var context = new GymContext())
            {
                return context.GoiTaps
                    .Select(g => new TopPackageInfo
                    {
                        TenGoi = g.TenGoi,
                        SoLuongDangKy = g.DangKies.Count(),
                        DoanhThu = g.DangKies.SelectMany(d => d.ThanhToans).Sum(t => (decimal?)t.SoTien) ?? 0
                    })
                    .OrderByDescending(x => x.SoLuongDangKy)
                    .Take(top)
                    .ToList();
            }
        }

        /// <summary>
        /// Top HLV có nhiều hội viên nhất
        /// </summary>
        public List<TopTrainerInfo> GetTopTrainers(int top = 5)
        {
            using (var context = new GymContext())
            {
                return context.HuanLuyenViens
                    .Where(h => h.TrangThai == "Đang làm" || h.TrangThai == "Hoạt động")
                    .Select(h => new TopTrainerInfo
                    {
                        TenHLV = h.TenHLV,
                        ChuyenMon = h.ChuyenMonChinh,
                        SoHoiVien = h.DangKies.Count(d => d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động")
                    })
                    .OrderByDescending(x => x.SoHoiVien)
                    .Take(top)
                    .ToList();
            }
        }

        #endregion
    }

    #region Report Models

    public class DailyRevenueItem
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int TransactionCount { get; set; }
    }

    public class RevenueComparisonResult
    {
        public decimal CurrentPeriod { get; set; }
        public decimal PreviousPeriod { get; set; }
        public decimal GrowthPercent { get; set; }
        public bool IsGrowth { get; set; }
    }

    public class RegistrationStats
    {
        public int NewRegistrations { get; set; }
        public int Renewals { get; set; }
        public int TotalRegistrations { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class MonthlyRegistrationItem
    {
        public int Month { get; set; }
        public int Count { get; set; }
    }

    public class MemberSessionStats
    {
        public int HoiVienId { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public int TongBuoiDaTap { get; set; }
        public int SoBuoiDaDung { get; set; }
        public int SoBuoiConLai { get; set; }
        public int SoLanGiaHan { get; set; }
    }

    public class DailyCheckInItem
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
    }

    public class RetentionStats
    {
        public int TotalMembers { get; set; }
        public int ReturningMembers { get; set; }
        public decimal RetentionRate { get; set; }
    }

    public class TopPackageInfo
    {
        public string TenGoi { get; set; }
        public int SoLuongDangKy { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class TopTrainerInfo
    {
        public string TenHLV { get; set; }
        public string ChuyenMon { get; set; }
        public int SoHoiVien { get; set; }
    }

    #endregion
}
