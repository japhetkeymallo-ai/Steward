using System;
using System.Collections.Generic;
using System.Globalization;
using Steward.Models;

namespace Steward.Services;

public static partial class Database
{
    public static List<Member> GetMembers()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT m.Id, m.FirstName, m.LastName, m.Birthdate,
                   d.Id, d.Name, p.Id, p.Name
            FROM Members m
            JOIN Demographics d ON d.Id = m.DemographicId
            JOIN Phases p ON p.Id = m.PhaseId
            ORDER BY m.LastName, m.FirstName
            """;
        using var reader = command.ExecuteReader();

        var members = new List<Member>();
        while (reader.Read())
        {
            members.Add(new Member(
                reader.GetInt64(0), reader.GetString(1), reader.GetString(2),
                DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
                reader.GetInt64(4), reader.GetString(5),
                reader.GetInt64(6), reader.GetString(7)));
        }
        return members;
    }

    public static List<string> GetDemographicNames() =>
        GetNames("SELECT Name FROM Demographics ORDER BY Id");

    public static List<string> GetPhaseNames() =>
        GetNames("SELECT Name FROM Phases ORDER BY Id");

    private static List<string> GetNames(string sql)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();

        var names = new List<string>();
        while (reader.Read())
            names.Add(reader.GetString(0));
        return names;
    }
}