using System;
using System.Collections.Generic;
using System.Globalization;
using Steward.Models;

namespace Steward.Services;

public static partial class Database
{
    public static List<ChurchProgram> GetPrograms()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, IFNULL(Venue, ''), IFNULL(Description, ''),
                   StartDate, EndDate, IFNULL(StartTime, ''), IFNULL(EndTime, '')
            FROM Programs
            """;
        using var reader = command.ExecuteReader();

        var programs = new List<ChurchProgram>();
        while (reader.Read())
        {
            programs.Add(new ChurchProgram(
                reader.GetInt64(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture),
                DateTime.Parse(reader.GetString(5), CultureInfo.InvariantCulture),
                reader.GetString(6), reader.GetString(7)));
        }
        return programs;
    }

    public static void DeleteProgram(long id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();

        // The date check protects ended events, which are records
        command.CommandText = """
            DELETE FROM ProgramStaff WHERE ProgramId IN
                (SELECT Id FROM Programs WHERE Id = $id AND EndDate >= date('now', 'localtime'));
            DELETE FROM ProgramMembers WHERE ProgramId IN
                (SELECT Id FROM Programs WHERE Id = $id AND EndDate >= date('now', 'localtime'));
            DELETE FROM Programs WHERE Id = $id AND EndDate >= date('now', 'localtime');
            """;
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}