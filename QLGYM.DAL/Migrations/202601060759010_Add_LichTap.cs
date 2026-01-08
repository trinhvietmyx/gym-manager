namespace QLGYM.DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_LichTap : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.LichTap",
                c => new
                    {
                        LichTapId = c.Int(nullable: false, identity: true),
                        DangKyId = c.Int(nullable: false),
                        ThuTrongTuan = c.Int(nullable: false),
                        GioBatDau = c.Time(nullable: false, precision: 7),
                        GioKetThuc = c.Time(nullable: false, precision: 7),
                        GhiChu = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.LichTapId)
                .ForeignKey("dbo.DangKy", t => t.DangKyId)
                .Index(t => t.DangKyId);
            
            AddColumn("dbo.HuanLuyenVien", "NguoiDungId", c => c.Int());
            CreateIndex("dbo.HuanLuyenVien", "NguoiDungId");
            AddForeignKey("dbo.HuanLuyenVien", "NguoiDungId", "dbo.NguoiDung", "NguoiDungId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.LichTap", "DangKyId", "dbo.DangKy");
            DropForeignKey("dbo.HuanLuyenVien", "NguoiDungId", "dbo.NguoiDung");
            DropIndex("dbo.LichTap", new[] { "DangKyId" });
            DropIndex("dbo.HuanLuyenVien", new[] { "NguoiDungId" });
            DropColumn("dbo.HuanLuyenVien", "NguoiDungId");
            DropTable("dbo.LichTap");
        }
    }
}
