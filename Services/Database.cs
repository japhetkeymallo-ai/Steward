using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Steward.Services;

public static class Database
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData,
                                  Environment.SpecialFolderOption.Create),
        "Steward");

    private static SqliteConnection Open()
    {
        Directory.CreateDirectory(Folder);

        var connection = new SqliteConnection($"Data Source={Path.Combine(Folder, "steward.db")}");
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText =
            "CREATE TABLE IF NOT EXISTS Settings (Key TEXT PRIMARY KEY, Value TEXT NOT NULL)";
        command.ExecuteNonQuery();

        return connection;
    }

    // Returns the saved text, or the fallback if nothing is saved yet
    public static string Get(string key, string fallback)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Value FROM Settings WHERE Key = $key";
        command.Parameters.AddWithValue("$key", key);
        return command.ExecuteScalar() as string ?? fallback;
    }

    public static void Set(string key, string? value)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO Settings (Key, Value) VALUES ($key, $value) " +
            "ON CONFLICT(Key) DO UPDATE SET Value = $value";
        command.Parameters.AddWithValue("$key", key);
        command.Parameters.AddWithValue("$value", value ?? "");
        command.ExecuteNonQuery();
    }
}