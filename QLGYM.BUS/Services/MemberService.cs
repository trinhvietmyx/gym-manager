using QLGYM.DAL;
using QLGYM.DAL.Constants;
using System;
using System.Collections.Generic;
using System.Data.Entity; // Keep this for EF features
using System.Linq;

namespace QLGYM.BUS
{
    public class MemberService
    {
        // FIXED: Removed private _context field to prevent resource leak

        public List<HoiVien> GetAll()
        {
            using (var context = new GymContext())
            {
                return context.HoiViens.Where(h => h.TrangThai != TrangThaiHoiVien.DaXoa).ToList();
            }
        }

        public HoiVien GetById(int id)
        {
            using (var context = new GymContext())
            {
                return context.HoiViens.FirstOrDefault(h => h.HoiVienId == id);
            }
        }

        public void Add(HoiVien memeber)
        {
            using (var context = new GymContext())
            {
                context.HoiViens.Add(memeber);
                context.SaveChanges();
            }
        }

        public void Update(HoiVien member)
        {
            using (var context = new GymContext())
            {
                var existing = context.HoiViens.Find(member.HoiVienId);
                if (existing != null)
                {
                    existing.HoTen = member.HoTen;
                    existing.SoDienThoai = member.SoDienThoai;
                    existing.Email = member.Email;
                    existing.NgaySinh = member.NgaySinh;
                    existing.GioiTinh = member.GioiTinh;
                    existing.TrangThai = member.TrangThai;
                    
                    // Update new fields added to HoiVien model
                    existing.DiaChi = member.DiaChi;
                    existing.NgheNghiep = member.NgheNghiep;
                    existing.LoaiThanhVien = member.LoaiThanhVien;
                    existing.MaVanTay = member.MaVanTay;
                    existing.GhiChu = member.GhiChu;
                    
                    context.SaveChanges();
                }
            }
        }

        public void Delete(int id)
        {
            using (var context = new GymContext())
            {
                var member = context.HoiViens.Find(id);
                if (member != null)
                {
                    member.TrangThai = TrangThaiHoiVien.DaXoa; // Soft delete
                    context.SaveChanges();
                }
            }
        }

        public List<HoiVien> Search(string keyword)
        {
            using (var context = new GymContext())
            {
                return context.HoiViens
                    .Where(h => h.TrangThai != TrangThaiHoiVien.DaXoa && (h.HoTen.Contains(keyword) || h.SoDienThoai.Contains(keyword)))
                    .ToList();
            }
        }

        // Return values: 0 = Success, 1 = Not Found, 2 = Expired/No Package, 3 = Generic Error
        public int CheckIn(string memberCodeOrPhone)
        {
            using (var context = new GymContext())
            {
                var member = context.HoiViens
                    .FirstOrDefault(h => (h.HoiVienId.ToString() == memberCodeOrPhone || h.SoDienThoai == memberCodeOrPhone) 
                                         && h.TrangThai == TrangThaiHoiVien.HoatDong);
                
                if (member == null) return 1;

                // Check for valid active package
                var activeNav = member.DangKies
                    .Where(d => (d.TrangThai == TrangThaiDangKy.HoatDong || d.TrangThai == TrangThaiDangKy.DangHieuLuc) 
                             && d.NgayHetHan >= DateTime.Today)
                    .OrderByDescending(d => d.NgayHetHan)
                    .FirstOrDefault();

                if (activeNav == null) return 2; // Expired or No Package

                // Update stats
                activeNav.LanVaoCuoiCung = DateTime.Now;
                activeNav.TongSoLanVao = (activeNav.TongSoLanVao ?? 0) + 1;
                
                // Deduct session if applicable
                if (activeNav.SoBuoiDaDung.HasValue && activeNav.GoiTap.SoBuoiToiDa.HasValue)
                {
                     if (activeNav.SoBuoiDaDung >= activeNav.GoiTap.SoBuoiToiDa) return 2; // Sessions exhausted
                     activeNav.SoBuoiDaDung++;
                }

                context.SaveChanges();
                return 0;
            }
        }

        #region Birthday Notifications

        /// <summary>
        /// Lấy danh sách hội viên có sinh nhật hôm nay
        /// </summary>
        public List<BirthdayMemberInfo> GetBirthdayMembersToday()
        {
            using (var context = new GymContext())
            {
                var today = DateTime.Today;
                return context.HoiViens
                    .Where(h => h.TrangThai != TrangThaiHoiVien.DaXoa && h.NgaySinh != null
                                && h.NgaySinh.Value.Day == today.Day
                                && h.NgaySinh.Value.Month == today.Month)
                    .Select(h => new BirthdayMemberInfo
                    {
                        HoiVienId = h.HoiVienId,
                        HoTen = h.HoTen,
                        SoDienThoai = h.SoDienThoai,
                        NgaySinh = h.NgaySinh.Value,
                        LoaiThanhVien = h.LoaiThanhVien
                    })
                    .ToList();
            }
        }

        /// <summary>
        /// Lấy danh sách hội viên có sinh nhật trong N ngày tới
        /// </summary>
        public List<BirthdayMemberInfo> GetUpcomingBirthdays(int days = 7)
        {
            using (var context = new GymContext())
            {
                var today = DateTime.Today;
                var members = context.HoiViens
                    .Where(h => h.TrangThai != TrangThaiHoiVien.DaXoa && h.NgaySinh != null)
                    .ToList();

            return members
                .Where(h => {
                    var nextBirthday = new DateTime(today.Year, h.NgaySinh.Value.Month, h.NgaySinh.Value.Day);
                    if (nextBirthday < today) nextBirthday = nextBirthday.AddYears(1);
                    return (nextBirthday - today).TotalDays <= days && (nextBirthday - today).TotalDays > 0;
                })
                .Select(h => new BirthdayMemberInfo
                {
                    HoiVienId = h.HoiVienId,
                    HoTen = h.HoTen,
                    SoDienThoai = h.SoDienThoai,
                    NgaySinh = h.NgaySinh.Value,
                    LoaiThanhVien = h.LoaiThanhVien
                })
                    .OrderBy(b => new DateTime(today.Year, b.NgaySinh.Month, b.NgaySinh.Day) < today 
                        ? new DateTime(today.Year + 1, b.NgaySinh.Month, b.NgaySinh.Day) 
                        : new DateTime(today.Year, b.NgaySinh.Month, b.NgaySinh.Day))
                    .ToList();
            }
        }

        #endregion

        #region Member Statistics

        /// <summary>
        /// Lấy thống kê số lượng hội viên theo loại
        /// </summary>
        public MemberStatsSummary GetMemberStats()
        {
            using (var context = new GymContext())
            {
                return new MemberStatsSummary
                {
                    TotalMembers = context.HoiViens.Count(h => h.TrangThai != TrangThaiHoiVien.DaXoa),
                    VIPMembers = context.HoiViens.Count(h => h.TrangThai != TrangThaiHoiVien.DaXoa && h.LoaiThanhVien == LoaiThanhVien.VIP),
                    StandardMembers = context.HoiViens.Count(h => h.TrangThai != TrangThaiHoiVien.DaXoa && h.LoaiThanhVien == LoaiThanhVien.Standard),
                    TrialMembers = context.HoiViens.Count(h => h.TrangThai != TrangThaiHoiVien.DaXoa && h.LoaiThanhVien == LoaiThanhVien.Trial),
                    BirthdaysToday = GetBirthdayMembersToday().Count
                };
            }
        }

        #endregion
    }

    #region Member Models

    public class BirthdayMemberInfo
    {
        public int HoiVienId { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public DateTime NgaySinh { get; set; }
        public string LoaiThanhVien { get; set; }

        public int Age => DateTime.Today.Year - NgaySinh.Year - (DateTime.Today.DayOfYear < NgaySinh.DayOfYear ? 1 : 0);
    }

    public class MemberStatsSummary
    {
        public int TotalMembers { get; set; }
        public int VIPMembers { get; set; }
        public int StandardMembers { get; set; }
        public int TrialMembers { get; set; }
        public int BirthdaysToday { get; set; }
    }

    #endregion
}
