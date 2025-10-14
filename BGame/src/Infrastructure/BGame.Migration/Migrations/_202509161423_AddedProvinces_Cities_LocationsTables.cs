using System.Data;
using BGame.Migration;
using FluentMigrator;
using FluentMigrator.Oracle;

namespace Clinic.Migrations.Migrations;

[Migration(202509161423)]
public class _202509161423_AddedProvinces_Cities_LocationsTables : Migration
{
    public override void Up()
    {
        CreateProvincesTable();
        CreateCitiesTable();
        this.Safe().Script("Seeds/InsertProvincesAndCites.sql");
    }

    public override void Down()
    {
        Delete.Table("Cities");
        Delete.Table("Provinces");
    }

    private void CreateProvincesTable()
    {
        Create.Table("Provinces")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity().NotNullable()
            .WithColumn("Name").AsString(168).NotNullable();
    }

    private void CreateCitiesTable()
    {
        Create.Table("Cities")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity().NotNullable()
            .WithColumn("Name").AsString(168).NotNullable()
            .WithColumn("CenterCoordinate_Latitude").AsDouble().NotNullable()
            .WithColumn("CenterCoordinate_Longitude").AsDouble().NotNullable()
            .WithColumn("ProvinceId").AsInt32().NotNullable();

        Create.ForeignKey("FK_Cities_ProvinceId_Provinces_Id")
            .FromTable("Cities").ForeignColumn("ProvinceId")
            .ToTable("Provinces").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
    }
}