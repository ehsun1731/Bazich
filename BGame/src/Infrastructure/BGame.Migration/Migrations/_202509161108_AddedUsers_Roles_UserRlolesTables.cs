using System.Data;
using FluentMigrator;

namespace Clinic.Migrations.Migrations;

[Migration(202509161108)]
public class _202509161108_AddedUsersTables: Migration
{
    public override void Up()
    {
        CreateUsersTable();
        CreateRolesTable();
        Execute.Script("Seeds/InsertRoles.sql");
        CreateUserRolesTable();
    }

    public override void Down()
    {
        Delete.Table("UserRoles");
        Delete.Table("Roles");
        Delete.Table("Users");
    }

    private void CreateUsersTable()
    {
        Create.Table("Users")
            .WithColumn("Id").AsString(255).PrimaryKey().NotNullable()
            .WithColumn("Username").AsString(255).Unique("Ix_Users_Username").NotNullable()
            .WithColumn("Password").AsString(128).NotNullable()
            .WithColumn("PhoneNumber").AsString(20).NotNullable()
            .WithColumn("Email").AsString(255).NotNullable()
            .WithColumn("FirstName").AsString(100).Nullable()
            .WithColumn("LastName").AsString(100).Nullable()
            .WithColumn("CreationAt").AsDateTime().NotNullable()
            .WithColumn("UpdatedAt").AsDateTime().NotNullable()
            .WithColumn("IsDeleted").AsBoolean().WithDefaultValue(false)
            .NotNullable();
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
}