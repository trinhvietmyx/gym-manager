using QLGYM.DAL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLGYM.BUS
{
    public class PackageService
    {
        #region Expiring Alerts

        /// <summary>
        /// Lấy danh sách gói sắp hết hạn trong N ngày
        /// </summary>
        public List<ExpiringPackageInfo> GetExpiringPackages(int days = 7)
        {
            using (var context = new GymContext())
            {
                var expiryDate = DateTime.Now.AddDays(days);
                
                return context.DangKies
                    .Where(d => (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động")
                                && d.NgayHetHan >= DateTime.Now
                                && d.NgayHetHan <= expiryDate)
                    .Select(d => new ExpiringPackageInfo
                    {
                        DangKyId = d.DangKyId,
                        HoiVienId = d.HoiVienId,
                        HoTen = d.HoiVien.HoTen,
                        SoDienThoai = d.HoiVien.SoDienThoai,
                        TenGoi = d.GoiTap.TenGoi,
                        NgayHetHan = d.NgayHetHan,
                        SoNgayConLai = System.Data.Entity.DbFunctions.DiffDays(DateTime.Now, d.NgayHetHan) ?? 0
                    })
                    .OrderBy(x => x.NgayHetHan)
                    .ToList();
            }
        }

        /// <summary>
        /// Lấy danh sách gói sắp hết buổi (còn ≤ N buổi)
        /// </summary>
        public List<LowSessionPackageInfo> GetLowSessionPackages(int sessionsLeft = 3)
        {
            using (var context = new GymContext())
            {
                return context.DangKies
                    .Where(d => (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động")
                                && d.NgayHetHan >= DateTime.Now
                                && d.GoiTap.SoBuoiToiDa != null
                                && (d.GoiTap.SoBuoiToiDa - (d.SoBuoiDaDung ?? 0)) <= sessionsLeft
                                && (d.GoiTap.SoBuoiToiDa - (d.SoBuoiDaDung ?? 0)) > 0)
                    .Select(d => new LowSessionPackageInfo
                    {
                        DangKyId = d.DangKyId,
                        HoiVienId = d.HoiVienId,
                        HoTen = d.HoiVien.HoTen,
                        SoDienThoai = d.HoiVien.SoDienThoai,
                        TenGoi = d.GoiTap.TenGoi,
                        SoBuoiConLai = (d.GoiTap.SoBuoiToiDa ?? 0) - (d.SoBuoiDaDung ?? 0),
                        SoBuoiToiDa = d.GoiTap.SoBuoiToiDa ?? 0
                    })
                    .OrderBy(x => x.SoBuoiConLai)
                    .ToList();
            }
        }

        #endregion

        #region Multi-Package Support

        /// <summary>
        /// Lấy tất cả gói đang active của một hội viên
        /// </summary>
        public List<MemberPackageInfo> GetMemberActivePackages(int hoiVienId)
        {
            using (var context = new GymContext())
            {
                return context.DangKies
                    .Where(d => d.HoiVienId == hoiVienId
                                && (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động")
                                && d.NgayHetHan >= DateTime.Now)
                    .Select(d => new MemberPackageInfo
                    {
                        DangKyId = d.DangKyId,
                        TenGoi = d.GoiTap.TenGoi,
                        LoaiGoi = d.GoiTap.LoaiGoi,
                        NgayBatDau = d.NgayBatDau,
                        NgayHetHan = d.NgayHetHan,
                        SoBuoiToiDa = d.GoiTap.SoBuoiToiDa,
                        SoBuoiDaDung = d.SoBuoiDaDung ?? 0,
                        SoBuoiConLai = d.GoiTap.SoBuoiToiDa.HasValue 
                            ? d.GoiTap.SoBuoiToiDa.Value - (d.SoBuoiDaDung ?? 0) 
                            : (int?)null,
                        TenHLV = d.HuanLuyenVien != null ? d.HuanLuyenVien.TenHLV : null
                    })
                    .OrderByDescending(x => x.SoBuoiConLai ?? 999)
                    .ToList();
            }
        }

        /// <summary>
        /// Sử dụng 1 buổi tập cho một gói cụ thể
        /// </summary>
        public ResultModel UseSession(int dangKyId, string ghiChu = null)
        {
            using (var context = new GymContext())
            {
                var dangKy = context.DangKies
                    .Include("HoiVien")
                    .Include("GoiTap")
                    .FirstOrDefault(d => d.DangKyId == dangKyId);

                if (dangKy == null)
                    return new ResultModel(false, "Không tìm thấy đăng ký!");

                if (dangKy.TrangThai != "Đang hiệu lực" && dangKy.TrangThai != "Hoạt động")
                    return new ResultModel(false, "Gói tập không còn hiệu lực!");

                if (dangKy.NgayHetHan < DateTime.Now)
                    return new ResultModel(false, "Gói tập đã hết hạn!");

                // Check if has limited sessions
                if (dangKy.GoiTap.SoBuoiToiDa.HasValue)
                {
                    int remaining = dangKy.GoiTap.SoBuoiToiDa.Value - (dangKy.SoBuoiDaDung ?? 0);
                    if (remaining <= 0)
                        return new ResultModel(false, "Gói tập đã hết buổi!");
                }

                // Update session count
                dangKy.SoBuoiDaDung = (dangKy.SoBuoiDaDung ?? 0) + 1;
                dangKy.LanVaoCuoiCung = DateTime.Now;
                dangKy.TongSoLanVao = (dangKy.TongSoLanVao ?? 0) + 1;

                // Create check-in record
                var checkIn = new CheckIn
                {
                    HoiVienId = dangKy.HoiVienId,
                    ThoiGianVao = DateTime.Now,
                    GhiChu = ghiChu ?? $"Sử dụng gói: {dangKy.GoiTap.TenGoi}"
                };
                context.CheckIns.Add(checkIn);

                context.SaveChanges();

                int sessionsLeft = dangKy.GoiTap.SoBuoiToiDa.HasValue
                    ? dangKy.GoiTap.SoBuoiToiDa.Value - dangKy.SoBuoiDaDung.Value
                    : -1;

                string message = sessionsLeft >= 0
                    ? $"Check-in thành công!\nGói: {dangKy.GoiTap.TenGoi}\nCòn lại: {sessionsLeft} buổi"
                    : $"Check-in thành công!\nGói: {dangKy.GoiTap.TenGoi}";

                return new ResultModel(true, message);
            }
        }

        #endregion

        #region Dashboard Alerts

        /// <summary>
        /// Lấy thống kê cảnh báo cho dashboard
        /// </summary>
        public DashboardAlerts GetDashboardAlerts()
        {
            using (var context = new GymContext())
            {
                var expiryDate7 = DateTime.Now.AddDays(7);
                var expiryDate3 = DateTime.Now.AddDays(3);

                return new DashboardAlerts
                {
                    ExpiringIn7Days = context.DangKies.Count(d =>
                        (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động")
                        && d.NgayHetHan >= DateTime.Now && d.NgayHetHan <= expiryDate7),

                    ExpiringIn3Days = context.DangKies.Count(d =>
                        (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động")
                        && d.NgayHetHan >= DateTime.Now && d.NgayHetHan <= expiryDate3),

                    LowSessions = context.DangKies.Count(d =>
                        (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động")
                        && d.NgayHetHan >= DateTime.Now
                        && d.GoiTap.SoBuoiToiDa != null
                        && (d.GoiTap.SoBuoiToiDa - (d.SoBuoiDaDung ?? 0)) <= 3
                        && (d.GoiTap.SoBuoiToiDa - (d.SoBuoiDaDung ?? 0)) > 0),

                    ExpiredPackages = context.DangKies.Count(d =>
                        (d.TrangThai == "Đang hiệu lực" || d.TrangThai == "Hoạt động")
                        && d.NgayHetHan < DateTime.Now),

                    CurrentlyInGym = context.CheckIns.Count(c =>
                        c.ThoiGianVao >= DateTime.Today && c.ThoiGianRa == null)
                };
            }
        }

        #endregion
    }

    #region Package Models

    public class ExpiringPackageInfo
    {
        public int DangKyId { get; set; }
        public int HoiVienId { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string TenGoi { get; set; }
        public DateTime NgayHetHan { get; set; }
        public int SoNgayConLai { get; set; }
    }

    public class LowSessionPackageInfo
    {
        public int DangKyId { get; set; }
        public int HoiVienId { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string TenGoi { get; set; }
        public int SoBuoiConLai { get; set; }
        public int SoBuoiToiDa { get; set; }
    }

    public class MemberPackageInfo
    {
        public int DangKyId { get; set; }
        public string TenGoi { get; set; }
        public string LoaiGoi { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayHetHan { get; set; }
        public int? SoBuoiToiDa { get; set; }
        public int SoBuoiDaDung { get; set; }
        public int? SoBuoiConLai { get; set; }
        public string TenHLV { get; set; }

        public string DisplayText => SoBuoiConLai.HasValue
            ? $"{TenGoi} (Còn {SoBuoiConLai} buổi)"
            : $"{TenGoi} (Không giới hạn)";
    }

    public class DashboardAlerts
    {
        public int ExpiringIn7Days { get; set; }
        public int ExpiringIn3Days { get; set; }
        public int LowSessions { get; set; }
        public int ExpiredPackages { get; set; }
        public int CurrentlyInGym { get; set; }
    }

    #endregion
}
