using System.Data;
using System.Threading.Tasks.Dataflow;
using FluentMigrator;
using FluentMigrator.Expressions;

namespace Clinic.Migrations.Migrations;

[Migration(202509301104)]
public class _202509301104_AddedGames_Platforms_CategoriesTables : Migration
{
    public override void Up()
    {
        CreateGamesTable();
        CreatePlatformsTable();
        CreateGamePlatformsTable();
        CreateCategoriesTable();
        CreateGameCategoriesTable();
    }

    public override void Down()
    {
        Delete.Table("GameCategories");
        Delete.Table("Categories");
        Delete.Table("GamePlatforms");
        Delete.Table("Platforms");
        Delete.Table("Games");
    }

    private void CreateGamesTable()
    {
        Create.Table("Games")
            .WithColumn("Id").AsInt32().Identity().PrimaryKey().Identity()
            .NotNullable()
            .WithColumn("Title").AsString(100).NotNullable()
            .WithColumn("Description").AsString(250).Nullable()
            .WithColumn("Media").AsString(36).NotNullable();
    }

    private void CreatePlatformsTable()
    {
        Create.Table("Platforms")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity().NotNullable()
            .WithColumn("Title").AsString(100).NotNullable()
            .WithColumn("Description").AsString(250).Nullable()
            .WithColumn("Media").AsString(36).NotNullable()
            .WithColumn("ForGamer").AsBoolean().NotNullable()
            .WithColumn("ForGamenet").AsBoolean().NotNullable();
    }

    private void CreateGamePlatformsTable()
    {
        Create.Table("GamePlatforms")
            .WithColumn("GameId").AsInt32().NotNullable()
            .WithColumn("PlatformId").AsInt32().NotNullable();

        Create.PrimaryKey("PK_GamePlatforms")
            .OnTable("GamePlatforms")
            .Columns("GameId", "PlatformId");

        Create.ForeignKey("FK_GamePlatforms_GameId_Games_Id")
            .FromTable("GamePlatforms").ForeignColumn("GameId")
            .ToTable("Games").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_GamePlatforms_PlatformId_Platforms_Id")
            .FromTable("GamePlatforms").ForeignColumn("PlatformId")
            .ToTable("Platforms").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
    }

    private void CreateCategoriesTable()
    {
        Create.Table("Categories")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity().NotNullable()
            .WithColumn("Title").AsString(100).NotNullable()
            .WithColumn("Description").AsString(250).Nullable()
            .WithColumn("Media").AsString(36).NotNullable();
    }

    private void CreateGameCategoriesTable()
    {
        Create.Table("GameCategories")
            .WithColumn("GameId").AsInt32().NotNullable()
            .WithColumn("CategoryId").AsInt32().NotNullable();

        Create.PrimaryKey("PK_GameCategories")
            .OnTable("GameCategories")
            .Columns("GameId", "CategoryId");

        Create.ForeignKey("FK_GameCategories_GameId_Games_Id")
            .FromTable("GameCategories").ForeignColumn("GameId")
            .ToTable("Games").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_GameCategories_CategoryId_Categories_Id")
            .FromTable("GameCategories").ForeignColumn("CategoryId")
            .ToTable("Categories").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
    }
}