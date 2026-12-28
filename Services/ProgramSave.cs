using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Steward.Services;

public static partial class Database
{
    public static List<string> GetProgramStaff(long programId)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Name FROM ProgramStaff WHERE ProgramId = $id ORDER BY Id";
        command.Parameters.AddWithValue("$id", programId);
        using var reader = command.ExecuteReader();

        var staff = new List<string>();
        while (reader.Read())
            staff.Add(reader.GetString(0));
        return staff;
    }

    public static List<(long? MemberId, string Name)> GetProgramMembers(long programId)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT MemberId, MemberName FROM ProgramMembers WHERE ProgramId = $id ORDER BY MemberName";
        command.Parameters.AddWithValue("$id", programId);
        using var reader = command.ExecuteReader();

        var members = new List<(long?, string)>();
        while (reader.Read())
            members.Add((reader.IsDBNull(0) ? null : reader.GetInt64(0), reader.GetString(1)));
        return members;
    }

    public static List<(long? MemberId, string Name)> GetProgramStaffLinks(long programId)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT MemberId, Name FROM ProgramStaff WHERE ProgramId = $id ORDER BY Id";
        command.Parameters.AddWithValue("$id", programId);
        using var reader = command.ExecuteReader();

        var staff = new List<(long?, string)>();
        while (reader.Read())
            staff.Add((reader.IsDBNull(0) ? null : reader.GetInt64(0), reader.GetString(1)));
        return staff;
    }

    // id is null for a new program
    public static void SaveProgram(long? id, string name, string venue, string description,
        DateTime start, DateTime end, string startTime, string endTime,
        IEnumerable<(long? MemberId, string Name)> staff, IEnumerable<(long? MemberId, string Name)> members)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();

        var sql = id is null
            ? """
              INSERT INTO Programs (Name, Venue, Description, StartDate, EndDate, StartTime, EndTime)
              VALUES ($name, $venue, $description, $start, $end, $startTime, $endTime);
              SELECT last_insert_rowid();
              """
            : """
              UPDATE Programs SET Name = $name, Venue = $venue, Description = $description,
                  StartDate = $start, EndDate = $end, StartTime = $startTime, EndTime = $endTime
              WHERE Id = $id;
              DELETE FROM ProgramStaff WHERE ProgramId = $id;
              DELETE FROM ProgramMembers WHERE ProgramId = $id;
              SELECT $id;
              """;

        var programId = (long)Run(connection, transaction, sql,
            ("$id", id), ("$name", name), ("$venue", venue), ("$description", description),
            ("$start", start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            ("$end", end.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            ("$startTime", startTime), ("$endTime", endTime))!;

        foreach (var person in staff)
            Run(connection, transaction,
                "INSERT INTO ProgramStaff (ProgramId, MemberId, Name) VALUES ($program, $member, $name)",
                ("$program", programId), ("$member", person.MemberId), ("$name", person.Name));

        foreach (var member in members)
            Run(connection, transaction,
                "INSERT INTO ProgramMembers (ProgramId, MemberId, MemberName) VALUES ($program, $member, $name)",
                ("$program", programId), ("$member", member.MemberId), ("$name", member.Name));

        transaction.Commit();
    }

    private static object? Run(SqliteConnection connection, SqliteTransaction transaction,
        string sql, params (string Name, object? Value)[] values)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (var (name, value) in values)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command.ExecuteScalar();
    }
}