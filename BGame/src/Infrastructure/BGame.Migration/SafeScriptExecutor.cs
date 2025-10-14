using System.Data.Common;

namespace BGame.Migration;

public class SafeScriptExecutor
{
    private readonly FluentMigrator.Migration _migration;
    private readonly string? _dbName;
    private readonly string _dbNameExtension = "_Test";

    public SafeScriptExecutor(FluentMigrator.Migration migration)
    {
        _migration = migration;

        if (!string.IsNullOrWhiteSpace(_migration.ConnectionString))
        {
            try
            {
                var builder = new DbConnectionStringBuilder
                {
                    ConnectionString = _migration.ConnectionString
                };

                if (builder.TryGetValue("Initial Catalog", out var catalog))
                    _dbName = catalog?.ToString();
                else if (builder.TryGetValue("Database", out var database))
                    _dbName = database?.ToString();
            }
            catch
            {
                _dbName = null;
            }
        }
    }

    private bool ShouldExecuteScripts() 
        => string.IsNullOrEmpty(_dbName) ||
           !_dbName.EndsWith(_dbNameExtension, StringComparison.OrdinalIgnoreCase);

    public void Sql(string sql)
    {
        if (ShouldExecuteScripts())
            _migration.Execute.Sql(sql);
    }

    public void Script(string relativePath)
    {
        if (!ShouldExecuteScripts())
            return;

        if (!File.Exists(relativePath))
            throw new FileNotFoundException($"File '{relativePath}' not found.");

        _migration.Execute.Script(relativePath);
    }
}