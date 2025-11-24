namespace SharedLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.login_logs",
                c => new
                    {
                        LogId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(),
                        SystemId = c.Int(),
                        LoginTime = c.DateTime(),
                        IpAddress = c.String(maxLength: 45),
                        Success = c.Boolean(),
                    })
                .PrimaryKey(t => t.LogId)
                .ForeignKey("dbo.systems", t => t.SystemId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.SystemId);
            
            CreateTable(
                "dbo.systems",
                c => new
                    {
                        SystemId = c.Int(nullable: false, identity: true),
                        SystemName = c.String(nullable: false, maxLength: 100),
                        Description = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.SystemId);
            
            CreateTable(
                "dbo.UsersPermission",
                c => new
                    {
                        UsrSysRoleId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        RoleId = c.Int(nullable: false),
                        SystemId = c.Int(nullable: false),
                        AssignedAt = c.DateTime(),
                        AssignedBy = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.UsrSysRoleId)
                .ForeignKey("dbo.roles", t => t.RoleId)
                .ForeignKey("dbo.systems", t => t.SystemId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.RoleId)
                .Index(t => t.SystemId);
            
            CreateTable(
                "dbo.roles",
                c => new
                    {
                        RoleId = c.Int(nullable: false, identity: true),
                        RoleName = c.String(nullable: false, maxLength: 50),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.RoleId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        UserName = c.String(nullable: false, maxLength: 50),
                        EmployeeName = c.String(nullable: false, maxLength: 500),
                        Email = c.String(nullable: false, maxLength: 150),
                        Department = c.String(nullable: false, maxLength: 500),
                        Section = c.String(nullable: false, maxLength: 500),
                        Branch = c.String(nullable: false, maxLength: 500),
                        PasswordHash = c.String(nullable: false, maxLength: 255),
                        IsActive = c.Boolean(),
                        CreatedOn = c.DateTime(),
                        CreatedBy = c.String(nullable: false, maxLength: 500),
                        EditOn = c.DateTime(),
                        EditBy = c.String(nullable: false, maxLength: 500),
                        Mobile = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.login_logs", "UserId", "dbo.Users");
            DropForeignKey("dbo.login_logs", "SystemId", "dbo.systems");
            DropForeignKey("dbo.UsersPermission", "UserId", "dbo.Users");
            DropForeignKey("dbo.UsersPermission", "SystemId", "dbo.systems");
            DropForeignKey("dbo.UsersPermission", "RoleId", "dbo.roles");
            DropIndex("dbo.UsersPermission", new[] { "SystemId" });
            DropIndex("dbo.UsersPermission", new[] { "RoleId" });
            DropIndex("dbo.UsersPermission", new[] { "UserId" });
            DropIndex("dbo.login_logs", new[] { "SystemId" });
            DropIndex("dbo.login_logs", new[] { "UserId" });
            DropTable("dbo.Users");
            DropTable("dbo.roles");
            DropTable("dbo.UsersPermission");
            DropTable("dbo.systems");
            DropTable("dbo.login_logs");
        }
    }
}
