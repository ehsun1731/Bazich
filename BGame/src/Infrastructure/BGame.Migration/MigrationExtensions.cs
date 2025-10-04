using FluentMigrator;

namespace Clinic.Migrations;

public static class MigrationExtensions
{
    public static SafeScriptExecutor Safe(this Migration migration)
    {
        return new SafeScriptExecutor(migration);
    }
}