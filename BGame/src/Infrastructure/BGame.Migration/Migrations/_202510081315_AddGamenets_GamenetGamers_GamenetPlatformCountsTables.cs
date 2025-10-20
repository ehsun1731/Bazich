using System.Data;
using FluentMigrator;

namespace Clinic.Migrations.Migrations;

[Migration(202510081315)]
public class _202510081315_AddedGamenets_GamenetGamersTables : Migration
{
    public override void Up()
    {
        CreateGamenetsTable();
        CreateGamenetGamesTable();
        CreateGamenetPlatformCountsTable();
    }

    public override void Down()
    {
        Delete.Table("GamenetPlatformCounts");
        Delete.Table("GamenetGames");
        Delete.Table("Gamenets");
    }

    private void CreateGamenetsTable()
    {
        Create.Table("Gamenets")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("UserId").AsString(255).NotNullable()   
            .WithColumn("Name").AsString(150).NotNullable()   
            .WithColumn("Licence").AsString(100).NotNullable()
            .WithColumn("Xp").AsInt32().WithDefaultValue(0).NotNullable()
            .WithColumn("Rank").AsInt32().WithDefaultValue(0).NotNullable()
            .WithColumn("Description").AsString(2000).Nullable()
            .WithColumn("LandLinePhone").AsString(50).Nullable()
            .WithColumn("Avatar").AsString(255).Nullable()
            .WithColumn("BigPoster").AsString(255).Nullable()
            .WithColumn("IsValid").AsBoolean().WithDefaultValue(false).Nullable()
            .WithColumn("IsDeleted").AsBoolean().WithDefaultValue(false).Nullable()
            .WithColumn("Direction_Address").AsString(255).NotNullable()
            .WithColumn("Direction_CityId").AsInt32().NotNullable()
            .WithColumn("Coordinate_Latitude").AsDouble().NotNullable()
            .WithColumn("Coordinate_Longitude").AsDouble().NotNullable()
            .WithColumn("Platform_PS4Count").AsInt32().WithDefaultValue(0).NotNullable()
            .WithColumn("Platform_PS5Count").AsInt32().WithDefaultValue(0).NotNullable()
            .WithColumn("Platform_XboxCount").AsInt32().WithDefaultValue(0).NotNullable()
            .WithColumn("Platform_ComputerCount").AsInt32().WithDefaultValue(0).NotNullable();
    }

    private void CreateGamenetGamesTable()
    {
        Create.Table("GamenetGames")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("GameId").AsInt32().NotNullable()
            .WithColumn("GamenetId").AsInt64().NotNullable();

        Create.ForeignKey("FK_GamenetGames_GamenetId_Gamenets_Id")
            .FromTable("GamenetGames").ForeignColumn("GamenetId")
            .ToTable("Gamenets").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
    }


    private void CreateGamenetPlatformCountsTable()
    {
        Create.Table("GamenetPlatformCounts")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("SlotCount").AsInt32().NotNullable()
            .WithColumn("PlatformId").AsInt32().NotNullable()
            .WithColumn("GamenetId").AsInt64().NotNullable();

        Create.ForeignKey("FK_GamenetPlatformCounts_GamenetId_Gamenets_Id")
            .FromTable("GamenetPlatformCounts").ForeignColumn("GamenetId")
            .ToTable("Gamenets").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);

    }
}