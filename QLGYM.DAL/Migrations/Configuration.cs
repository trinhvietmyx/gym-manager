using System;
using System.Data.Entity.Migrations;
using System.Linq;
using QLGYM.DAL;

namespace QLGYM.DAL.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<GymContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(GymContext context)
        {
            // Increase timeout for heavy data operations (3 minutes)
            context.Database.CommandTimeout = 180;

            System.Diagnostics.Debug.WriteLine("========== CHECKING SEED DATA ==========");

            try
            {
                var random = new Random();

                // 1. SEED USERS (Admin, Staff, Trainers)
                if (!context.NguoiDungs.Any())
                {                var hlvData = new[]
                {
                    new { Name = "Nguyễn Văn Hùng", Spec = "Thể hình", User = "hlv1", Gender = "Nam" },
                    new { Name = "Trần Thị Lan", Spec = "Yoga", User = "hlv2", Gender = "Nữ" },
                    new { Name = "Lê Minh Tuấn", Spec = "Cardio", User = "hlv3", Gender = "Nam" },
                    new { Name = "Phạm Quốc Bảo", Spec = "Boxing", User = "hlv4", Gender = "Nam" },
                    new { Name = "Hoàng Thúy Vy", Spec = "Zumba", User = "hlv5", Gender = "Nữ" },
                    new { Name = "Đặng Văn Lâm", Spec = "Gym", User = "hlv6", Gender = "Nam" },
                    new { Name = "Lý Đức", Spec = "Bodybuilding", User = "hlv10", Gender = "Nam" }
                };

                var admin1 = new NguoiDung { TenDangNhap = "admin1", MatKhau = "123", VaiTro = "Admin", TrangThai = "Hoạt động", HoTen = "Phạm Phúc Thiện", NgayTao = DateTime.Now };
                var admin2 = new NguoiDung { TenDangNhap = "admin2", MatKhau = "123", VaiTro = "Admin", TrangThai = "Hoạt động", HoTen = "Trịnh Viết Mỹ", NgayTao = DateTime.Now };
                var staff = new NguoiDung { TenDangNhap = "staff", MatKhau = "123", VaiTro = "Staff", TrangThai = "Hoạt động", HoTen = "Nguyễn Trường Thi", NgayTao = DateTime.Now };
                context.NguoiDungs.Add(admin1);
                context.NguoiDungs.Add(admin2);
                context.NguoiDungs.Add(staff);

                foreach (var h in hlvData)
                {
                    var u = new NguoiDung { TenDangNhap = h.User, MatKhau = "123", VaiTro = "HuanLuyenVien", TrangThai = "Hoạt động", HoTen = h.Name, NgayTao = DateTime.Now };
                    context.NguoiDungs.Add(u);
                                context.SaveChanges();
                }
            }

                // 2. SEED TRAINERS
                if (!context.HuanLuyenViens.Any())
                {
                    var hlvData = new[]
                    {
                        new { Name = "Nguyễn Văn Hùng", Spec = "Thể hình", User = "hlv1", Gender = "Nam" },
                        new { Name = "Trần Thị Lan", Spec = "Yoga", User = "hlv2", Gender = "Nữ" },
                        new { Name = "Lê Minh Tuấn", Spec = "Cardio", User = "hlv3", Gender = "Nam" },
                        new { Name = "Phạm Quốc Bảo", Spec = "Boxing", User = "hlv4", Gender = "Nam" },
                        new { Name = "Hoàng Thúy Vy", Spec = "Zumba", User = "hlv5", Gender = "Nữ" },
                        new { Name = "Đặng Văn Lâm", Spec = "Gym", User = "hlv6", Gender = "Nam" },
                        new { Name = "Lý Đức", Spec = "Bodybuilding", User = "hlv10", Gender = "Nam" }
                    };

                    foreach (var h in hlvData)
                    {
                        var u = context.NguoiDungs.FirstOrDefault(x => x.TenDangNhap == h.User);
                        if (u != null)
                        {
                            context.HuanLuyenViens.Add(new HuanLuyenVien
                            {
                                TenHLV = h.Name, ChuyenMonChinh = h.Spec, GioiTinh = h.Gender,
                                SoDienThoai = $"098{random.Next(1000000, 9999999)}",
                                LuongTheoGio = 150000 + random.Next(0, 5) * 20000,
                                TrangThai = "Hoạt động", NguoiDungId = u.NguoiDungId
                            });
                        }
                    }
                    context.SaveChanges();
                }

                // 3. SEED PACKAGES (Goi Tap)
                if (!context.GoiTaps.Any())
                {
                    var gois = new[]
                    {
                        new GoiTap { TenGoi = "Gói Thử 1 Tháng", Gia = 350000, ThoiHanNgay = 30, LoaiGoi = "Tiêu chuẩn" },
                        new GoiTap { TenGoi = "Gói 3 Tháng", Gia = 900000, ThoiHanNgay = 90, LoaiGoi = "Tiết kiệm" },
                        new GoiTap { TenGoi = "Gói VIP 1 Năm", Gia = 3500000, ThoiHanNgay = 365, LoaiGoi = "VIP" },
                        new GoiTap { TenGoi = "Gói Yoga VIP", Gia = 5000000, ThoiHanNgay = 365, LoaiGoi = "VIP" },
                        new GoiTap { TenGoi = "Gói PT 1-1 (20 Buổi)", Gia = 4000000, ThoiHanNgay = 60, LoaiGoi = "PT", SoBuoiToiDa = 20 }
                    };
                    foreach (var g in gois) context.GoiTaps.Add(g);
                    context.SaveChanges();
                }

                // 4. SEED MEMBERS (100 Hoi Vien)
                if (!context.HoiViens.Any())
                {
                    var ho = new[] { "Nguyễn", "Trần", "Lê", "Phạm", "Huỳnh", "Hoàng", "Phan", "Vũ", "Võ", "Đặng" };
                    var lot = new[] { "Văn", "Thị", "Thành", "Đức", "Minh", "Mỹ", "Diệu", "Quốc", "Hữu", "Hoài" };
                    var ten = new[] { "An", "Bình", "Cường", "Dũng", "Giang", "Hải", "Hùng", "Hưng", "Khanh", "Linh", "Long", "Minh", "Nam", "Nghĩa", "Phúc", "Quân", "Quang", "Sơn", "Thắng", "Thịnh", "Tiến", "Trung", "Tuấn", "Tùng", "Lan", "Vy", "Thảo", "Trinh", "Ngọc", "Dung" };
                    
                    for (int i = 0; i < 100; i++)
                    {
                        context.HoiViens.Add(new HoiVien
                        {
                            HoTen = $"{ho[random.Next(ho.Length)]} {lot[random.Next(lot.Length)]} {ten[random.Next(ten.Length)]}",
                            SoDienThoai = $"09{random.Next(10000000, 99999999)}",
                            GioiTinh = random.Next(2) == 0 ? "Nam" : "Nữ",
                            NgaySinh = DateTime.Now.AddYears(-random.Next(18, 50)),
                            NgayDangKy = DateTime.Now.AddDays(-random.Next(10, 365)),
                            TrangThai = "Hoạt động",
                            DiaChi = "TP. Hồ Chí Minh",
                            NgheNghiep = "Tự do",
                            LoaiThanhVien = random.Next(10) < 2 ? "VIP" : "Standard"
                        });
                    }
                    context.SaveChanges();
                }

                // 5. SEED REGISTRATIONS (DangKy) & PAYMENTS (80 Records)
                if (!context.DangKies.Any())
                {
                    var allMembers = context.HoiViens.ToList();
                    var allGoiTaps = context.GoiTaps.ToList();
                    var allTrainers = context.HuanLuyenViens.ToList();
                    var staffUser = context.NguoiDungs.FirstOrDefault(x => x.TenDangNhap == "staff");
                    int staffId = staffUser?.NguoiDungId ?? 1;

                    for (int i = 0; i < 80; i++)
                    {
                        var m = allMembers[i % allMembers.Count];
                        var g = allGoiTaps[random.Next(allGoiTaps.Count)];
                        var hlv = (g.LoaiGoi == "PT" || g.LoaiGoi == "VIP") ? allTrainers[random.Next(allTrainers.Count)] : null;

                        var startDate = m.NgayDangKy.Value.AddDays(random.Next(0, 5));
                        var expiryDate = startDate.AddDays(g.ThoiHanNgay);

                        var dk = new DangKy
                        {
                            HoiVienId = m.HoiVienId, GoiTapId = g.GoiTapId, HLVId = hlv?.HLVId,
                            NgayBatDau = startDate, NgayHetHan = expiryDate,
                            TrangThai = expiryDate > DateTime.Now ? "Đang hiệu lực" : "Hết hạn",
                            SoBuoiDaDung = random.Next(0, 10)
                        };
                        context.DangKies.Add(dk);
                        context.SaveChanges();

                        context.ThanhToans.Add(new ThanhToan
                        {
                            DangKyId = dk.DangKyId, SoTien = g.Gia, NgayThanhToan = startDate,
                            HinhThuc = "Chuyển khoản", NguoiDungId = staffId
                        });

                        // Add Schedule for PT/VIP
                        if (hlv != null)
                        {
                            context.LichTaps.Add(new LichTap
                            {
                                DangKyId = dk.DangKyId, ThuTrongTuan = random.Next(2, 7),
                                GioBatDau = new TimeSpan(8 + random.Next(0, 4), 0, 0),
                                GioKetThuc = new TimeSpan(12 + random.Next(0, 4), 0, 0),
                                HuanLuyenVienId = hlv.HLVId, GhiChu = "Lịch tập định kỳ"
                            });
                        }
                    }
                    context.SaveChanges();
                }

                // 6. SEED CHECKINS (200 History Records)
                if (!context.CheckIns.Any())
                {
                    var allMembers = context.HoiViens.ToList();
                    for (int i = 0; i < 200; i++)
                    {
                        var m = allMembers[random.Next(allMembers.Count)];
                        var inTime = DateTime.Now.AddDays(-random.Next(0, 60)).AddHours(-random.Next(1, 10));
                        context.CheckIns.Add(new CheckIn
                        {
                            HoiVienId = m.HoiVienId,
                            ThoiGianVao = inTime,
                            ThoiGianRa = inTime.AddMinutes(random.Next(60, 120)),
                            GhiChu = "Check-in hệ thống"
                        });
                    }
                    context.SaveChanges();
                }

                // 7. SEED EQUIPMENT (Loai + Chi Tiet)
                if (!context.LoaiThietBis.Any())
                {
                    var equipSpecs = new[] 
                    { 
                        new { Name = "Máy Chạy Bộ", Prefix = "MAY" }, 
                        new { Name = "Tạ Đơn", Prefix = "TA" }, 
                        new { Name = "Xe Đạp Tập", Prefix = "XE" }, 
                        new { Name = "Máy Ép Ngực", Prefix = "MAY" } 
                    };

                    foreach (var spec in equipSpecs)
                    {
                        var l = new LoaiThietBi { TenLoai = spec.Name, NgayMuaLoat = DateTime.Now.AddMonths(-6) };
                        context.LoaiThietBis.Add(l);
                        context.SaveChanges();

                        for (int j = 0; j < 5; j++)
                        {
                            context.ChiTietThietBis.Add(new ChiTietThietBi
                            {
                                LoaiThietBiId = l.LoaiThietBiId, 
                                MaThietBi = $"{spec.Prefix}{l.LoaiThietBiId}{j}",
                                TinhTrang = "Sử dụng", 
                                NgayNhap = DateTime.Now.AddMonths(-6)
                            });
                        }
                    }
                    context.SaveChanges();
                }

                System.Diagnostics.Debug.WriteLine("========== Seed Data Finished Successfully ==========");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SEED ERROR: {ex.Message}");
                throw;
            }
        }
    }
}
