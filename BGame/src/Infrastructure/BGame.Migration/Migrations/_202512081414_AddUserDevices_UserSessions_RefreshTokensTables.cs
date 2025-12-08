using FluentMigrator;

namespace Clinic.Migrations.Migrations;

[Migration(202512081414)]
public class _202512081414_AddUserDevices_UserSessions_RefreshTokensTables : Migration
{
    public override void Up()
    {
        CreateUserDevicesTable();
        CreateRefreshTokensTable();
        CreateUserSessionsTable();
        
    }

    public override void Down()
    {
        Delete.Table("UserSessions");
        Delete.Table("RefreshTokens");
        Delete.Table("UserDevices");
    }

    private void CreateUserDevicesTable()
    {
        Create.Table("UserDevices")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity()
            .WithColumn("UserId").AsString(255).NotNullable()
            .WithColumn("DeviceId").AsString(100).NotNullable()
            .WithColumn("DeviceName").AsString(100).NotNullable()
            .WithColumn("OsVersion").AsString(50).NotNullable()
            .WithColumn("AppVersion").AsString(20).NotNullable()
            .WithColumn("FirstLoginAt").AsDateTime().NotNullable()
            .WithColumn("LastLoginAt").AsDateTime().NotNullable()
            .WithColumn("IsBlocked").AsBoolean().WithDefaultValue(false).NotNullable();

        Create.UniqueConstraint("UQ_UserDevices_UserId_DeviceId")
            .OnTable("UserDevices")
            .Columns("UserId", "DeviceId");
    }

    private void CreateRefreshTokensTable()
    {
        Create.Table("RefreshTokens")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity()
            .WithColumn("UserId").AsString(255).NotNullable()
            .WithColumn("DeviceId").AsInt64().NotNullable()
            .WithColumn("TokenHashed").AsString(200).NotNullable()
            .WithColumn("ExpiresAt").AsDateTime().NotNullable()
            .WithColumn("CreatedAt").AsDateTime().NotNullable()
            .WithColumn("CreatedByIp").AsString(50).NotNullable()
            .WithColumn("RevokedAt").AsDateTime().Nullable()
            .WithColumn("RevokedByIp").AsString(50).Nullable()
            .WithColumn("RevokedReason").AsString(200).Nullable();

        Create.ForeignKey("FK_RefreshTokens_DeviceId_UserDevices_Id")
            .FromTable("RefreshTokens").ForeignColumn("DeviceId")
            .ToTable("UserDevices").PrimaryColumn("Id")
            .OnDeleteOrUpdate(System.Data.Rule.Cascade);

        Create.UniqueConstraint("UQ_RefreshTokens_TokenHashed")
            .OnTable("RefreshTokens")
            .Column("TokenHashed");
    }

    private void CreateUserSessionsTable()
    {
        Create.Table("UserSessions")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity()
            .WithColumn("UserId").AsString(255).NotNullable()
            .WithColumn("DeviceId").AsInt64().NotNullable()
            .WithColumn("AccessTokenJti").AsString(100).NotNullable()
            .WithColumn("CreatedAt").AsDateTime().NotNullable()
            .WithColumn("ExpiresAt").AsDateTime().NotNullable()
            .WithColumn("IsRevoked").AsBoolean().NotNullable()
            .WithColumn("RevokedAt").AsDateTime().Nullable()
            .WithColumn("RevokedReason").AsString(200).Nullable();

        Create.ForeignKey("FK_UserSessions_DeviceId_UserDevices_Id")
            .FromTable("UserSessions").ForeignColumn("DeviceId")
            .ToTable("UserDevices").PrimaryColumn("Id")
            .OnDeleteOrUpdate(System.Data.Rule.Cascade);

        Create.UniqueConstraint("UQ_UserSessions_AccessTokenJti")
            .OnTable("UserSessions")
            .Column("AccessTokenJti");
    }
}
