namespace BGame.Migration;

public static class MigrationExtensions
{
    public static SafeScriptExecutor Safe(this FluentMigrator.Migration migration)
    {
        return new SafeScriptExecutor(migration);
    }
}