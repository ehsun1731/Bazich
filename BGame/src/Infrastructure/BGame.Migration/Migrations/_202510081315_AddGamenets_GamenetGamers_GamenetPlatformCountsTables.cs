using System.Data;
using BGame.Migration;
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
        CreatFacilitiesTable();
        CreateGamenetFacilitiesTable();
        CreateGamenetPlatformsPricesTable();
        this.Safe().Script("Seeds/InsertFacilities.sql");
        
    }

    public override void Down()
    {
        Delete.Table("GamenetPlatformsPrices");
        Delete.Table("GamenetFacilities");
        Delete.Table("Facilities");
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
            .WithColumn("BigPoster").AsString(255).Nullable()
            .WithColumn("IsValid").AsBoolean().WithDefaultValue(false).Nullable()
            .WithColumn("IsDeleted").AsBoolean().WithDefaultValue(false).Nullable()
            .WithColumn("Direction_IsActive").AsBoolean().WithDefaultValue(false).NotNullable()
            .WithColumn("Direction_Address").AsString(255).Nullable()
            .WithColumn("Direction_CityId").AsInt32().Nullable()
            .WithColumn("Coordinate_Latitude").AsDouble().WithDefaultValue(0.0).NotNullable()
            .WithColumn("Coordinate_Longitude").AsDouble().WithDefaultValue(0.0).NotNullable();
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

    private void CreatFacilitiesTable()
    {
        Create.Table("Facilities")
            .WithColumn("Id").AsInt32().Identity().PrimaryKey().NotNullable()
            .WithColumn("Title").AsString(200).NotNullable();
    }

    private void CreateGamenetFacilitiesTable()
    {
        Create.Table("GamenetFacilities")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("FacilityId").AsInt32().NotNullable()
            .WithColumn("GamenetId").AsInt64().NotNullable();
        
        Create.ForeignKey("FK_GamenetFacilities_GamenetId_Gamenets_Id")
            .FromTable("GamenetFacilities").ForeignColumn("GamenetId")
            .ToTable("Gamenets").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
    }

    private void CreateGamenetPlatformsPricesTable()
    {
        Create.Table("GamenetPlatformsPrices")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("Title").AsString(200).NotNullable()
            .WithColumn("Count").AsInt32().NotNullable()
            .WithColumn("PricePerHour").AsDecimal(18, 2).NotNullable()
            .WithColumn("IsVip").AsBoolean().WithDefaultValue(false).NotNullable()
            .WithColumn("GamenetPlatformCountId").AsInt64().NotNullable();
            
        Create.ForeignKey("FK_GamenetPlatformsPrices_GamenetPlatformCountId_GamenetPlatformCounts_Id")
            .FromTable("GamenetPlatformsPrices").ForeignColumn("GamenetPlatformCountId")
            .ToTable("GamenetPlatformCounts").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
            
    }
}