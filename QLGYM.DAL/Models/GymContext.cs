using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace QLGYM.DAL
{
    public partial class GymContext : DbContext
    {
        public GymContext()
            : base("name=GymContext")
        {
            // Tự động chạy Migration và Seed data khi khởi động (Fix lỗi thiếu dữ liệu)
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<GymContext, QLGYM.DAL.Migrations.Configuration>());
        }

        public virtual DbSet<ChiTietThietBi> ChiTietThietBis { get; set; }
        public virtual DbSet<DangKy> DangKies { get; set; }
        public virtual DbSet<GoiTap> GoiTaps { get; set; }
        public virtual DbSet<HoiVien> HoiViens { get; set; }
        public virtual DbSet<HuanLuyenVien> HuanLuyenViens { get; set; }
        public virtual DbSet<LichSuThietBi> LichSuThietBis { get; set; }
        public virtual DbSet<LoaiThietBi> LoaiThietBis { get; set; }
        public virtual DbSet<NguoiDung> NguoiDungs { get; set; }
        public virtual DbSet<ThanhToan> ThanhToans { get; set; }
        public virtual DbSet<CheckIn> CheckIns { get; set; }
        public virtual DbSet<LichTap> LichTaps { get; set; }
        public virtual DbSet<vw_HoiVien_HienTai> vw_HoiVien_HienTai { get; set; }
        public virtual DbSet<vw_ThietBi_CanBaoTri> vw_ThietBi_CanBaoTri { get; set; }
        public virtual DbSet<vw_ThietBi_TongHop> vw_ThietBi_TongHop { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChiTietThietBi>()
                .Property(e => e.MaThietBi)
                .IsUnicode(false);

            modelBuilder.Entity<DangKy>()
                .HasMany(e => e.ThanhToans)
                .WithRequired(e => e.DangKy)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<GoiTap>()
                .Property(e => e.Gia)
                .HasPrecision(12, 0);

            modelBuilder.Entity<GoiTap>()
                .HasMany(e => e.DangKies)
                .WithRequired(e => e.GoiTap)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<HoiVien>()
                .Property(e => e.SoDienThoai)
                .IsUnicode(false);

            modelBuilder.Entity<HoiVien>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<HoiVien>()
                .HasMany(e => e.DangKies)
                .WithRequired(e => e.HoiVien)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<HuanLuyenVien>()
                .Property(e => e.SoDienThoai)
                .IsUnicode(false);

            modelBuilder.Entity<HuanLuyenVien>()
                .Property(e => e.LuongTheoGio)
                .HasPrecision(10, 2);

            modelBuilder.Entity<LoaiThietBi>()
                .HasMany(e => e.ChiTietThietBis)
                .WithRequired(e => e.LoaiThietBi)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ThanhToan>()
                .Property(e => e.SoTien)
                .HasPrecision(12, 0);

            modelBuilder.Entity<vw_HoiVien_HienTai>()
                .Property(e => e.SoDienThoai)
                .IsUnicode(false);

            modelBuilder.Entity<vw_HoiVien_HienTai>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<vw_ThietBi_CanBaoTri>()
                .Property(e => e.MaThietBi)
                .IsUnicode(false);

            // CheckIn -> HoiVien relationship
            modelBuilder.Entity<CheckIn>()
                .HasRequired(e => e.HoiVien)
                .WithMany(e => e.CheckIns)
                .HasForeignKey(e => e.HoiVienId)
                .WillCascadeOnDelete(false);

            // ThanhToan -> NguoiDung relationship
            modelBuilder.Entity<ThanhToan>()
                .HasOptional(e => e.NguoiDung)
                .WithMany(e => e.ThanhToans)
                .HasForeignKey(e => e.NguoiDungId)
                .WillCascadeOnDelete(false);

            // HuanLuyenVien -> DangKy relationship
            modelBuilder.Entity<HuanLuyenVien>()
                .HasMany(e => e.DangKies)
                .WithOptional(e => e.HuanLuyenVien)
                .HasForeignKey(e => e.HLVId)
                .WillCascadeOnDelete(false);

            // LichTap -> DangKy relationship
            modelBuilder.Entity<LichTap>()
                .HasRequired(e => e.DangKy)
                .WithMany(e => e.LichTaps)
                .HasForeignKey(e => e.DangKyId)
                .WillCascadeOnDelete(false);

            // LichTap -> HuanLuyenVien relationship
            modelBuilder.Entity<LichTap>()
                .HasRequired(e => e.HuanLuyenVien)
                .WithMany()
                .HasForeignKey(e => e.HuanLuyenVienId)
                .WillCascadeOnDelete(false);

            // HuanLuyenVien -> NguoiDung relationship
            modelBuilder.Entity<HuanLuyenVien>()
                .HasOptional(e => e.NguoiDung)
                .WithMany()
                .HasForeignKey(e => e.NguoiDungId)
                .WillCascadeOnDelete(false);
        }
    }
}
