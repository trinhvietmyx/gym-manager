namespace QLGYM.DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddImageDataColumns : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.HoiVien", "ImageData", c => c.Binary());
            AddColumn("dbo.HuanLuyenVien", "ImageData", c => c.Binary());
            AddColumn("dbo.NguoiDung", "ImageData", c => c.Binary());
        }
        
        public override void Down()
        {
            DropColumn("dbo.NguoiDung", "ImageData");
            DropColumn("dbo.HuanLuyenVien", "ImageData");
            DropColumn("dbo.HoiVien", "ImageData");
        }
    }
}
