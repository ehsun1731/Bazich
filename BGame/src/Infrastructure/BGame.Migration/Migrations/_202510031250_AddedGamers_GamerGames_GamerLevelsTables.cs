using System.Data;
using FluentMigrator;

namespace Clinic.Migrations.Migrations;

[Migration(202510031250)]
public class _202510031250_AddedGamers_GamerGames_GamerLevelsTables : Migration
{
    public override void Up()
    {
        CreateGamerLevelTable();
        CreateGamersTable();
        CreateGamerGamesTable();
        CreateGamerPlatformsTable();
    }

    public override void Down()
    {
        Delete.Table("GamerPlatforms");
        Delete.Table("GamerLevels");
        Delete.Table("GamerGames");
        Delete.Table("Gamers");
    }

    private void CreateGamerLevelTable()
    {
        Create.Table("GamerLevels")
            .WithColumn("Id").AsInt32().Identity().PrimaryKey().NotNullable()
            .WithColumn("Level").AsInt32().NotNullable()
            .WithColumn("Media").AsString(255).NotNullable();
    }
    private void CreateGamersTable()
    {
        Create.Table("Gamers")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("UserId").AsString(255).NotNullable()
            .WithColumn("NickName").AsString(150).NotNullable()
            .WithColumn("Rank").AsInt32().WithDefaultValue(0).NotNullable()
            .WithColumn("Experience_Level").AsInt32().WithDefaultValue(0).NotNullable()
            .WithColumn("Experience_Xp").AsDouble().WithDefaultValue(0).NotNullable()
            .WithColumn("Experience_LevelId").AsInt32().NotNullable()
            .WithColumn("CityId").AsInt32().NotNullable()
            .WithColumn("InviteCode").AsString(20).NotNullable()
            .WithColumn("Avatar").AsString(255).Nullable()
            .WithColumn("IsActive").AsBoolean().WithDefaultValue(true).NotNullable()
            .WithColumn("IsDeleted").AsBoolean().WithDefaultValue(false).NotNullable()
            .WithColumn("Gender").AsByte().NotNullable()
            .WithColumn("BirthDate").AsDate().NotNullable();
    }

    private void CreateGamerGamesTable()
    {
        Create.Table("GamerGames")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("GamerId").AsInt64().NotNullable()
            .WithColumn("GameId").AsInt32().NotNullable();

        Create.ForeignKey("FK_GamerGames_GamerId_Gamers_Id")
            .FromTable("GamerGames").ForeignColumn("GamerId")
            .ToTable("Gamers").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
    }

    private void CreateGamerPlatformsTable()
    {
        Create.Table("GamerPlatforms")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("GamerId").AsInt64().NotNullable()
            .WithColumn("PlatformId").AsInt32().NotNullable();

        Create.ForeignKey("FK_GamerPlatforms_GamerId_Gamers_Id")
            .FromTable("GamerPlatforms").ForeignColumn("GamerId")
            .ToTable("Gamers").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
    }
}