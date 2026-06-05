using Microsoft.Data.Sqlite;

namespace Test.Data;

public class DatabaseInitializer
{
    private readonly SqliteConnectionFactory _connectionFactory;
    private readonly IWebHostEnvironment _environment;

    public DatabaseInitializer(SqliteConnectionFactory connectionFactory, IWebHostEnvironment environment)
    {
        _connectionFactory = connectionFactory;
        _environment = environment;
    }

    public async Task InitializeAsync()
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var migrationsCommand = connection.CreateCommand();
        migrationsCommand.CommandText = """
            CREATE TABLE IF NOT EXISTS __migrations (
                name TEXT PRIMARY KEY,
                applied_on TEXT NOT NULL
            );
            """;
        await migrationsCommand.ExecuteNonQueryAsync();

        var scriptsPath = Path.Combine(_environment.ContentRootPath, "Data", "Scripts");
        if (!Directory.Exists(scriptsPath))
        {
            return;
        }

        foreach (var scriptFile in Directory.GetFiles(scriptsPath, "*.sql").Order())
        {
            var scriptName = Path.GetFileName(scriptFile);
            if (await MigrationExistsAsync(connection, scriptName))
            {
                continue;
            }

            var script = await File.ReadAllTextAsync(scriptFile);

            await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync();

            var scriptCommand = connection.CreateCommand();
            scriptCommand.Transaction = transaction;
            scriptCommand.CommandText = script;
            await scriptCommand.ExecuteNonQueryAsync();

            var insertMigrationCommand = connection.CreateCommand();
            insertMigrationCommand.Transaction = transaction;
            insertMigrationCommand.CommandText = "INSERT INTO __migrations (name, applied_on) VALUES ($name, $appliedOn);";
            insertMigrationCommand.Parameters.AddWithValue("$name", scriptName);
            insertMigrationCommand.Parameters.AddWithValue("$appliedOn", DateTime.UtcNow.ToString("O"));
            await insertMigrationCommand.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }
    }

    private static async Task<bool> MigrationExistsAsync(SqliteConnection connection, string scriptName)
    {
        var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(1) FROM __migrations WHERE name = $name;";
        command.Parameters.AddWithValue("$name", scriptName);

        var result = (long)(await command.ExecuteScalarAsync() ?? 0L);
        return result > 0;
    }
}
