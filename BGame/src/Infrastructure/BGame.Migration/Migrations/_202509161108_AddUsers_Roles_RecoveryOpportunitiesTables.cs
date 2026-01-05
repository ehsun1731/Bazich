using System.Data;
using BGame.Migration;
using FluentMigrator;
using FluentMigrator.Runner.Processors.Postgres;
using Microsoft.Extensions.Logging;

namespace Clinic.Migrations.Migrations;

[Migration(202509161108)]
public class _202509161108_AddedUsers_Roles_RecoveryOpportunitiesTables: Migration
{
    public override void Up()
    {
        CreateUsersTable();
        CreateRolesTable();
        this.Safe().Script("Seeds/InsertRoles.sql");
        CreateUserRolesTable();
        CreateRecoveryOpportunitiesTable();
    }

    public override void Down()
    {
        Delete.Table("RecoveryOpportunities");
        Delete.Table("UserRoles");
        Delete.Table("Roles");
        Delete.Table("Users");
    }

    private void CreateUsersTable()
    {
        Create.Table("Users")
            .WithColumn("Id").AsString(255).PrimaryKey().NotNullable()
            .WithColumn("Username").AsString(255).NotNullable()
            .WithColumn("Password").AsString(128).NotNullable()
            .WithColumn("PhoneNumber").AsString(20).NotNullable()
            .WithColumn("InviteCode").AsString(36).NotNullable()
            .WithColumn("NationalCode").AsString(20).Nullable()
            .WithColumn("Email").AsString(255).Nullable()
            .WithColumn("FirstName").AsString(100).Nullable()
            .WithColumn("LastName").AsString(100).Nullable()
            .WithColumn("Avatar").AsString(36).Nullable()
            .WithColumn("CreatedAt").AsDateTime().NotNullable()
            .WithColumn("UpdatedAt").AsDateTime().Nullable()
            .WithColumn("IsDeleted").AsBoolean().WithDefaultValue(false).NotNullable()
            .WithColumn("IsActive").AsBoolean().WithDefaultValue(true).NotNullable()
            .WithColumn("IsBlocked").AsBoolean().WithDefaultValue(false).NotNullable()
            .WithColumn("IsComplete").AsBoolean().WithDefaultValue(false).NotNullable();
    }

    private void CreateRolesTable()
    {
        Create.Table("Roles")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity().NotNullable()
            .WithColumn("Title").AsString(50).NotNullable();
    }

    private void CreateUserRolesTable()
    {
        Create.Table("UserRoles")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity().NotNullable()
            .WithColumn("UserId").AsString(255).NotNullable()
            .WithColumn("RoleId").AsInt32().NotNullable();

        Create.ForeignKey("FK_UserRoles_userId_Roles_Id")
            .FromTable("UserRoles").ForeignColumn("UserId")
            .ToTable("Users").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_UserRoles_RoleId_Roles_Id")
            .FromTable("UserRoles").ForeignColumn("RoleId")
            .ToTable("Roles").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
    }

    private void CreateRecoveryOpportunitiesTable()
    {
        Create.Table("RecoveryOpportunities")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity().NotNullable()
            .WithColumn("UserId").AsString(255).NotNullable()
            .WithColumn("Validity_Start").AsDouble().NotNullable()
            .WithColumn("Validity_End").AsDouble().NotNullable();

        Create.ForeignKey("FK_RecoveryOpportunities_UserId_Users_Id")
            .FromTable("RecoveryOpportunities").ForeignColumn("UserId")
            .ToTable("Users").PrimaryColumn("Id")
            .OnDelete(Rule.Cascade);
    }
}