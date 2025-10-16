using FluentMigrator;

namespace Clinic.Migrations.Migrations;

[Migration(202510151341)]
public class _202510151341_AddExtendedServiceTokensTable : Migration
{
    public override void Up()
    {
        CreateExtendedServiceTokenTable();
    }

    public override void Down()
    {
        Delete.Table("ExtendedServiceTokens");
    }

    private void CreateExtendedServiceTokenTable()
    {
        Create.Table("ExtendedServiceTokens")
            .WithColumn("Id").AsInt32().Identity().PrimaryKey().NotNullable()
            .WithColumn("ServiceName").AsString(100).NotNullable()
            .WithColumn("AccessToken").AsString(int.MaxValue).NotNullable()
            .WithColumn("RefreshToken").AsString(int.MaxValue).Nullable()
            .WithColumn("TokenType").AsString(50).Nullable()
            .WithColumn("Scope").AsString(255).Nullable()
            .WithColumn("CreatedAt").AsDateTime().NotNullable()
            .WithColumn("UpdatedAt").AsDateTime().Nullable()
            .WithColumn("ExpiresAt").AsDateTime().Nullable();
    }
}