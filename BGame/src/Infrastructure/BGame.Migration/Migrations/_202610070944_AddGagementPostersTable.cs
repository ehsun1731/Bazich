using System.Data;
using FluentMigrator;

namespace Clinic.Migrations.Migrations;
[Migration(202610070944)]
public class _202610070944_AddGagementPostersTable : Migration
{
    public override void Up()
    {
        CreateGamenetBigPostersTable();
    }

    public override void Down()
    {
       Delete.Table("GamenetBigPosters");
    }

    private void CreateGamenetBigPostersTable()
    {
        Create.Table("GamenetBigPosters")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("GamenetId").AsInt64().NotNullable()
            .WithColumn("BigPoster").AsString(255).NotNullable();
        
        Create.ForeignKey("FK_GamenetBigPosters_GamenetId_Gamenets_Id")
            .FromTable("GamenetBigPosters").ForeignColumn("GamenetId")
            .ToTable("Gamenets").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
            
    }
}