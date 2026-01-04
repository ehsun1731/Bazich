using System.Data;
using FluentMigrator;

namespace Clinic.Migrations.Migrations;
[Migration(202512312102)]
public class _202512312102_AddGamenetWorkSchedules_GamenetDaySchedulesTables : Migration
{
    public override void Up()
    {
        CreatGamenetWorkSchedulesTable();
        CreatGamenetDaySchedulesTable();
        
    }

    public override void Down()
    {
        Delete.Table("GamenetDaySchedules");
        Delete.Table("GamenetWorkSchedules");
    }

    private void CreatGamenetWorkSchedulesTable()
    {
        Create.Table("GamenetWorkSchedules")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("GamenetId").AsInt64().NotNullable();
        
        Create.ForeignKey("FK_GamenetWorkSchedules_GamenetId_Gamenets_Id")
            .FromTable("GamenetWorkSchedules").ForeignColumn("GamenetId")
            .ToTable("Gamenets").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);


    }

    private void CreatGamenetDaySchedulesTable()
    {
        Create.Table("GamenetDaySchedules")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("GamenetWorkScheduleId").AsInt64().NotNullable()
            .WithColumn("WeekDays").AsByte().NotNullable()
            .WithColumn("Day_Start").AsTime().NotNullable()
            .WithColumn("Day_End").AsTime().NotNullable();
        
        Create.ForeignKey("FK_GamenetDaySchedules_GamenetWorkScheduleId_GamenetWorkSchedules_Id")
            .FromTable("GamenetDaySchedules").ForeignColumn("GamenetWorkScheduleId")
            .ToTable("GamenetWorkSchedules").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);

        Execute.Sql(@"
        ALTER TABLE GamenetDaySchedules
        ADD CONSTRAINT CK_GamenetDaySchedules_WeekDays
        CHECK (WeekDays BETWEEN 1 AND 7)");

    }
}