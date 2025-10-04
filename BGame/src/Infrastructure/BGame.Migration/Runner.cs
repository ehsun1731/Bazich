using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;

namespace Clinic.Migrations
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var options = GetSettings(args: args, baseDir: Directory.GetCurrentDirectory());

            var connectionString = options.ConnectionString;

            CreateDatabase(connectionString: connectionString);

            var runner = CreateRunner(connectionString: connectionString, options: options);

            runner.MigrateUp();
        }

        private static void CreateDatabase(string connectionString)
        {
            var databaseName = GetDatabaseName(connectionString: connectionString);
            string masterConnectionString = ChangeDatabaseName(connectionString: connectionString, databaseName: "master");
            var commandScript = $"if db_id(N'{databaseName}') is null create database [{databaseName}]";

            using var connection = new SqlConnection(connectionString: masterConnectionString);
            using var command = new SqlCommand(cmdText: commandScript, connection: connection);
            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();
        }

        private static string ChangeDatabaseName(string connectionString, string databaseName)
        {
            var csb = new SqlConnectionStringBuilder(connectionString: connectionString)
            {
                InitialCatalog = databaseName
            };
            return csb.ConnectionString;
        }

        private static string GetDatabaseName(string connectionString)
        {
            return new SqlConnectionStringBuilder(connectionString: connectionString).InitialCatalog;
        }

        private static IMigrationRunner CreateRunner(string connectionString, MigrationSettings options)
        {
            var container = new ServiceCollection()
                .AddFluentMigratorCore()
                .ConfigureRunner(configure: _ => _
                    .AddSqlServer()
                    .WithGlobalConnectionString(connectionStringOrName: connectionString)
                    .ScanIn(assemblies: typeof(Program).Assembly).For.All())
                .AddSingleton(implementationInstance: options)
                .AddLogging(configure: _ => _.AddFluentMigratorConsole())
                .BuildServiceProvider();
            return container.GetRequiredService<IMigrationRunner>();
        }

        private static MigrationSettings GetSettings(string[] args, string baseDir)
        {
            var configurations = new ConfigurationBuilder()
                .SetBasePath(basePath: baseDir)
                .AddJsonFile(path: "appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .AddCommandLine(args: args)
                .Build();

            var settings = new MigrationSettings();
            settings.ConnectionString = configurations.GetValue<string>(key: "ConnectionString");
            return settings;
        }
    }

    public class MigrationSettings
    {
        public string ConnectionString { get; set; }
    }
}
