using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Steward.Services;

public static partial class Database
{
    private static readonly string DbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Steward", "steward.db");

    private static SqliteConnection Open()
    {
        // First run: copy the clean database that came with the app
        if (!File.Exists(DbPath))
        {
            var starter = Path.Combine(AppContext.BaseDirectory, "steward.db");
            if (File.Exists(starter))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
                File.Copy(starter, DbPath);
            }
        }

        var connection = new SqliteConnection($"Data Source={DbPath};Mode=ReadWrite");
        connection.Open();
        return connection;
    }

    public static (string Mission, string Vision) LoadMissionVision()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Mission, Vision FROM MissionVision WHERE Id = 1";
        using var reader = command.ExecuteReader();

        return reader.Read() ? (reader.GetString(0), reader.GetString(1)) : ("", "");
    }

    public static void SaveMissionVision(string? mission, string? vision)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "UPDATE MissionVision SET Mission = $mission, Vision = $vision WHERE Id = 1";
        command.Parameters.AddWithValue("$mission", mission ?? "");
        command.Parameters.AddWithValue("$vision", vision ?? "");
        command.ExecuteNonQuery();
    }
}