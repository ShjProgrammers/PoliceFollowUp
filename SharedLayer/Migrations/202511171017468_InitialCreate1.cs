namespace SharedLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Users", "IsActive", c => c.Boolean());
            AlterColumn("dbo.Users", "CreatedBy", c => c.String(nullable: false, maxLength: 500));
            AlterColumn("dbo.Users", "EditBy", c => c.String(nullable: false, maxLength: 500));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Users", "EditBy", c => c.String());
            AlterColumn("dbo.Users", "CreatedBy", c => c.String());
            AlterColumn("dbo.Users", "IsActive", c => c.Boolean(nullable: false));
        }
    }
}
