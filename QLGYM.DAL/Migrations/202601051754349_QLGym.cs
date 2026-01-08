namespace QLGYM.DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class QLGym : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CheckIn",
                c => new
                    {
                        CheckInId = c.Int(nullable: false, identity: true),
                        HoiVienId = c.Int(),
                        ThoiGianVao = c.DateTime(nullable: false),
                        ThoiGianRa = c.DateTime(),
                        GhiChu = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.CheckInId)
                .ForeignKey("dbo.HoiVien", t => t.HoiVienId)
                .Index(t => t.HoiVienId);
            
            CreateTable(
                "dbo.HoiVien",
                c => new
                    {
                        HoiVienId = c.Int(nullable: false, identity: true),
                        HoTen = c.String(nullable: false, maxLength: 50),
                        SoDienThoai = c.String(nullable: false, maxLength: 11, unicode: false),
                        Email = c.String(maxLength: 100, unicode: false),
                        NgaySinh = c.DateTime(storeType: "date"),
                        GioiTinh = c.String(maxLength: 5),
                        NgayDangKy = c.DateTime(storeType: "date"),
                        TrangThai = c.String(maxLength: 10),
                        DiaChi = c.String(maxLength: 200),
                        NgheNghiep = c.String(maxLength: 50),
                        LoaiThanhVien = c.String(maxLength: 20),
                        MaVanTay = c.String(maxLength: 50),
                        GhiChu = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.HoiVienId);
            
            CreateTable(
                "dbo.DangKy",
                c => new
                    {
                        DangKyId = c.Int(nullable: false, identity: true),
                        HoiVienId = c.Int(nullable: false),
                        GoiTapId = c.Int(nullable: false),
                        HLVId = c.Int(),
                        NgayBatDau = c.DateTime(nullable: false, storeType: "date"),
                        NgayHetHan = c.DateTime(nullable: false, storeType: "date"),
                        SoBuoiDaDung = c.Int(),
                        TrangThai = c.String(maxLength: 20),
                        LanVaoCuoiCung = c.DateTime(),
                        TongSoLanVao = c.Int(),
                        NgayBatDauTamDung = c.DateTime(storeType: "date"),
                        GhiChu = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.DangKyId)
                .ForeignKey("dbo.GoiTap", t => t.GoiTapId)
                .ForeignKey("dbo.HuanLuyenVien", t => t.HLVId)
                .ForeignKey("dbo.HoiVien", t => t.HoiVienId)
                .Index(t => t.HoiVienId)
                .Index(t => t.GoiTapId)
                .Index(t => t.HLVId);
            
            CreateTable(
                "dbo.GoiTap",
                c => new
                    {
                        GoiTapId = c.Int(nullable: false, identity: true),
                        TenGoi = c.String(nullable: false, maxLength: 50),
                        MoTa = c.String(maxLength: 200),
                        Gia = c.Decimal(nullable: false, precision: 12, scale: 0),
                        ThoiHanNgay = c.Int(nullable: false),
                        SoBuoiToiDa = c.Int(),
                        LoaiGoi = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.GoiTapId);
            
            CreateTable(
                "dbo.HuanLuyenVien",
                c => new
                    {
                        HLVId = c.Int(nullable: false, identity: true),
                        TenHLV = c.String(nullable: false, maxLength: 50),
                        ChuyenMonChinh = c.String(nullable: false, maxLength: 50),
                        SoDienThoai = c.String(nullable: false, maxLength: 11, unicode: false),
                        LuongTheoGio = c.Decimal(precision: 10, scale: 2),
                        TrangThai = c.String(maxLength: 10),
                        AnhDaiDien = c.String(maxLength: 255),
                        GioiTinh = c.String(maxLength: 10),
                    })
                .PrimaryKey(t => t.HLVId);
            
            CreateTable(
                "dbo.ThanhToan",
                c => new
                    {
                        ThanhToanId = c.Int(nullable: false, identity: true),
                        DangKyId = c.Int(nullable: false),
                        NguoiDungId = c.Int(),
                        SoTien = c.Decimal(nullable: false, precision: 12, scale: 0),
                        HinhThuc = c.String(maxLength: 100),
                        NgayThanhToan = c.DateTime(),
                        GhiChu = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.ThanhToanId)
                .ForeignKey("dbo.NguoiDung", t => t.NguoiDungId)
                .ForeignKey("dbo.DangKy", t => t.DangKyId)
                .Index(t => t.DangKyId)
                .Index(t => t.NguoiDungId);
            
            CreateTable(
                "dbo.NguoiDung",
                c => new
                    {
                        NguoiDungId = c.Int(nullable: false, identity: true),
                        TenDangNhap = c.String(nullable: false, maxLength: 50),
                        MatKhau = c.String(nullable: false, maxLength: 50),
                        HoTen = c.String(nullable: false, maxLength: 100),
                        VaiTro = c.String(nullable: false, maxLength: 20),
                        TrangThai = c.String(maxLength: 10),
                        NgayTao = c.DateTime(),
                    })
                .PrimaryKey(t => t.NguoiDungId);
            
            CreateTable(
                "dbo.ChiTietThietBi",
                c => new
                    {
                        ThietBiId = c.Int(nullable: false, identity: true),
                        MaThietBi = c.String(maxLength: 8, unicode: false),
                        LoaiThietBiId = c.Int(nullable: false),
                        TinhTrang = c.String(nullable: false, maxLength: 20),
                        NgayNhap = c.DateTime(nullable: false, storeType: "date"),
                        NgayMuaThucTe = c.DateTime(storeType: "date"),
                        GhiChu = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.ThietBiId)
                .ForeignKey("dbo.LoaiThietBi", t => t.LoaiThietBiId)
                .Index(t => t.LoaiThietBiId);
            
            CreateTable(
                "dbo.LoaiThietBi",
                c => new
                    {
                        LoaiThietBiId = c.Int(nullable: false, identity: true),
                        TenLoai = c.String(nullable: false, maxLength: 150),
                        MoTa = c.String(maxLength: 500),
                        NgayMuaLoat = c.DateTime(storeType: "date"),
                        GhiChu = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.LoaiThietBiId);
            
            CreateTable(
                "dbo.LichSuThietBi",
                c => new
                    {
                        LichSuId = c.Int(nullable: false, identity: true),
                        ThietBiId = c.Int(),
                        MaThietBi = c.String(nullable: false, maxLength: 50),
                        LoaiThietBiId = c.Int(nullable: false),
                        HanhDong = c.String(nullable: false, maxLength: 30),
                        TrangThaiCu = c.String(maxLength: 20),
                        TrangThaiMoi = c.String(maxLength: 20),
                        SoLuong = c.Int(nullable: false),
                        LyDo = c.String(maxLength: 500),
                        NguoiThucHien = c.String(nullable: false, maxLength: 100),
                        ThoiGian = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                    })
                .PrimaryKey(t => t.LichSuId);
            
            CreateTable(
                "dbo.vw_HoiVien_HienTai",
                c => new
                    {
                        HoiVienId = c.Int(nullable: false),
                        HoTen = c.String(nullable: false, maxLength: 50),
                        SoDienThoai = c.String(nullable: false, maxLength: 11, unicode: false),
                        GoiDangKy = c.String(nullable: false, maxLength: 50),
                        NgayBatDau = c.DateTime(nullable: false, storeType: "date"),
                        NgayHetHan = c.DateTime(nullable: false, storeType: "date"),
                        Email = c.String(maxLength: 100, unicode: false),
                        NgaySinh = c.DateTime(storeType: "date"),
                        GioiTinh = c.String(maxLength: 5),
                        HLVPhuTrach = c.String(maxLength: 50),
                        TrangThai = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => new { t.HoiVienId, t.HoTen, t.SoDienThoai, t.GoiDangKy, t.NgayBatDau, t.NgayHetHan });
            
            CreateTable(
                "dbo.vw_ThietBi_CanBaoTri",
                c => new
                    {
                        ThietBiId = c.Int(nullable: false),
                        TenThietBi = c.String(nullable: false, maxLength: 150),
                        TinhTrang = c.String(nullable: false, maxLength: 20),
                        NgayNhap = c.DateTime(nullable: false, storeType: "date"),
                        MaThietBi = c.String(maxLength: 8, unicode: false),
                        NgayMuaThucTe = c.DateTime(storeType: "date"),
                        GhiChu = c.String(maxLength: 500),
                        MoTaLoai = c.String(maxLength: 500),
                        NgayMuaLoat = c.DateTime(storeType: "date"),
                    })
                .PrimaryKey(t => new { t.ThietBiId, t.TenThietBi, t.TinhTrang, t.NgayNhap });
            
            CreateTable(
                "dbo.vw_ThietBi_TongHop",
                c => new
                    {
                        LoaiThietBiId = c.Int(nullable: false),
                        TenLoai = c.String(nullable: false, maxLength: 150),
                        TongSo = c.Int(nullable: false),
                        SoMoi = c.Int(nullable: false),
                        SoDangDung = c.Int(nullable: false),
                        SoHong = c.Int(nullable: false),
                        SoSuaChua = c.Int(nullable: false),
                        SoDaThanhLy = c.Int(nullable: false),
                        NgayMuaLoat = c.DateTime(storeType: "date"),
                    })
                .PrimaryKey(t => new { t.LoaiThietBiId, t.TenLoai, t.TongSo, t.SoMoi, t.SoDangDung, t.SoHong, t.SoSuaChua, t.SoDaThanhLy });
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ChiTietThietBi", "LoaiThietBiId", "dbo.LoaiThietBi");
            DropForeignKey("dbo.DangKy", "HoiVienId", "dbo.HoiVien");
            DropForeignKey("dbo.ThanhToan", "DangKyId", "dbo.DangKy");
            DropForeignKey("dbo.ThanhToan", "NguoiDungId", "dbo.NguoiDung");
            DropForeignKey("dbo.DangKy", "HLVId", "dbo.HuanLuyenVien");
            DropForeignKey("dbo.DangKy", "GoiTapId", "dbo.GoiTap");
            DropForeignKey("dbo.CheckIn", "HoiVienId", "dbo.HoiVien");
            DropIndex("dbo.ChiTietThietBi", new[] { "LoaiThietBiId" });
            DropIndex("dbo.ThanhToan", new[] { "NguoiDungId" });
            DropIndex("dbo.ThanhToan", new[] { "DangKyId" });
            DropIndex("dbo.DangKy", new[] { "HLVId" });
            DropIndex("dbo.DangKy", new[] { "GoiTapId" });
            DropIndex("dbo.DangKy", new[] { "HoiVienId" });
            DropIndex("dbo.CheckIn", new[] { "HoiVienId" });
            DropTable("dbo.vw_ThietBi_TongHop");
            DropTable("dbo.vw_ThietBi_CanBaoTri");
            DropTable("dbo.vw_HoiVien_HienTai");
            DropTable("dbo.LichSuThietBi");
            DropTable("dbo.LoaiThietBi");
            DropTable("dbo.ChiTietThietBi");
            DropTable("dbo.NguoiDung");
            DropTable("dbo.ThanhToan");
            DropTable("dbo.HuanLuyenVien");
            DropTable("dbo.GoiTap");
            DropTable("dbo.DangKy");
            DropTable("dbo.HoiVien");
            DropTable("dbo.CheckIn");
        }
    }
}
