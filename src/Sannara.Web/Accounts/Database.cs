using Microsoft.Data.Sqlite;

namespace Sannara.Web.Accounts;

/// <summary>
/// Base de données SQLite : un seul fichier, sannara.db.
/// Les valeurs passent toujours par des paramètres, jamais dans le texte SQL.
/// </summary>
public sealed class Database
{
    private const string Schema = """
        PRAGMA journal_mode = WAL;

        CREATE TABLE IF NOT EXISTS accounts (
            id                TEXT PRIMARY KEY,
            email             TEXT NOT NULL,
            normalized_email  TEXT NOT NULL UNIQUE,
            email_confirmed   INTEGER NOT NULL,
            name              TEXT NOT NULL,
            password_hash     TEXT,
            security_stamp    TEXT NOT NULL,
            two_factor        INTEGER NOT NULL,
            authenticator_key TEXT,
            recovery_codes    TEXT NOT NULL,
            failed_count      INTEGER NOT NULL,
            lockout_end       INTEGER,
            plan              TEXT NOT NULL,
            plan_until        INTEGER,
            created_at        INTEGER NOT NULL,
            version           INTEGER NOT NULL
        );

        CREATE TABLE IF NOT EXISTS usage (
            account_id TEXT NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
            month      TEXT NOT NULL,
            count      INTEGER NOT NULL,
            PRIMARY KEY (account_id, month)
        );

        CREATE TABLE IF NOT EXISTS reports (
            account_id  TEXT NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
            id          TEXT NOT NULL,
            received_at INTEGER NOT NULL,
            content     TEXT NOT NULL,
            PRIMARY KEY (account_id, id)
        );
        CREATE INDEX IF NOT EXISTS reports_by_date ON reports(received_at);
        """;

    private readonly string _connection;

    public Database(string folder)
    {
        Directory.CreateDirectory(folder);
        _connection = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(folder, "sannara.db"),
            ForeignKeys = true, // supprimer un compte supprime aussi ses rapports et son compteur
            Pooling = false
        }.ToString();

        Execute(Schema);
    }

    public int Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        using var command = Prepare(connection, sql, parameters);
        return command.ExecuteNonQuery();
    }

    public List<T> Query<T>(string sql, Func<SqliteDataReader, T> read, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        using var command = Prepare(connection, sql, parameters);
        using var reader = command.ExecuteReader();

        var rows = new List<T>();
        while (reader.Read())
            rows.Add(read(reader));
        return rows;
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connection);
        connection.Open();
        return connection;
    }

    private static SqliteCommand Prepare(SqliteConnection connection, string sql, (string Name, object? Value)[] parameters)
    {
        var command = connection.CreateCommand();
#pragma warning disable CA2100 // Vérifié : « sql » vient toujours du code. Les valeurs des visiteurs passent par les paramètres ci-dessous.
        command.CommandText = sql;
#pragma warning restore CA2100
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command;
    }
}
