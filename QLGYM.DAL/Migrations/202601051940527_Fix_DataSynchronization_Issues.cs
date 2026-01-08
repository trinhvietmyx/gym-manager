namespace QLGYM.DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Fix_DataSynchronization_Issues : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.CheckIn", new[] { "HoiVienId" });
            AlterColumn("dbo.CheckIn", "HoiVienId", c => c.Int(nullable: false));
            AlterColumn("dbo.ChiTietThietBi", "MaThietBi", c => c.String(maxLength: 8, unicode: false));
            CreateIndex("dbo.CheckIn", "HoiVienId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.CheckIn", new[] { "HoiVienId" });
            AlterColumn("dbo.ChiTietThietBi", "MaThietBi", c => c.String(maxLength: 8, unicode: false));
            AlterColumn("dbo.CheckIn", "HoiVienId", c => c.Int());
            CreateIndex("dbo.CheckIn", "HoiVienId");
        }
    }
}
