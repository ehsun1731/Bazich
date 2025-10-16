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
    }

    public override void Down()
    {
        Delete.Table("GamerLevels");
        Delete.Table("GamerGames");
        Delete.Table("Gamers");
    }

    private void CreateGamerLevelTable()
    {
        Create.Table("GamerLevels")
            .WithColumn("Id").AsInt32().Identity().PrimaryKey().NotNullable()
            .WithColumn("Level").AsString(10).NotNullable()
            .WithColumn("Media").AsString(255).NotNullable();
    }
    private void CreateGamersTable()
    {
        Create.Table("Gamers")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("UserId").AsString(255).NotNullable()
            .WithColumn("NickName").AsString(150).NotNullable()
            .WithColumn("Rank").AsInt32().WithDefaultValue(0).NotNullable()
            .WithColumn("Experience_Level").AsString().WithDefaultValue("0").NotNullable()
            .WithColumn("Experience_Xp").AsInt32().WithDefaultValue(0).NotNullable()
            .WithColumn("Experience_LevelId").AsInt32().NotNullable()
            .WithColumn("PlatformId").AsInt32().NotNullable()
            .WithColumn("CityId").AsInt32().NotNullable()
            .WithColumn("InviteCode").AsString(20).NotNullable()
            .WithColumn("Avatar").AsString(255).Nullable()
            .WithColumn("IsActive").AsBoolean().WithDefaultValue(false).NotNullable()
            .WithColumn("IsDeleted").AsBoolean().WithDefaultValue(false).NotNullable()
            .WithColumn("Gender").AsInt16().NotNullable()
            .WithColumn("BirthDate").AsDateTime().NotNullable();
    }

    private void CreateGamerGamesTable()
    {
        Create.Table("GamerGames")
            .WithColumn("GamerId").AsInt64().NotNullable()
            .WithColumn("GameId").AsInt32().NotNullable();

        Create.PrimaryKey("PK_GamerGames")
            .OnTable("GamerGames")
            .Columns("GamerId", "GameId");

        Create.ForeignKey("FK_GamerGames_GamerId_Gamers_Id")
            .FromTable("GamerGames").ForeignColumn("GamerId")
            .ToTable("Gamers").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK-GamerGames_GameId_Games_Id")
            .FromTable("GamerGames").ForeignColumn("GameId")
            .ToTable("Games").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
    }

    
}