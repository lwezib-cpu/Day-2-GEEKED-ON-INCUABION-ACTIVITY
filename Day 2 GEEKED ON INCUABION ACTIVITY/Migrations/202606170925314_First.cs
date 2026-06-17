namespace Day_2_GEEKED_ON_INCUABION_ACTIVITY.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class First : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Packages",
                c => new
                    {
                        Package_ID = c.String(nullable: false, maxLength: 128),
                        Package_Name = c.String(),
                    })
                .PrimaryKey(t => t.Package_ID);
            
            CreateTable(
                "dbo.Subscribers",
                c => new
                    {
                        Subscriber_ID = c.String(nullable: false, maxLength: 128),
                        Subscriber_Name = c.String(nullable: false),
                        Subscriber_Email = c.String(nullable: false),
                        MonthsSubscribed = c.Int(nullable: false),
                        SubscripntionFee = c.Double(nullable: false),
                        Package_ID = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.Subscriber_ID)
                .ForeignKey("dbo.Packages", t => t.Package_ID)
                .Index(t => t.Package_ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Subscribers", "Package_ID", "dbo.Packages");
            DropIndex("dbo.Subscribers", new[] { "Package_ID" });
            DropTable("dbo.Subscribers");
            DropTable("dbo.Packages");
        }
    }
}
