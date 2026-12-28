using System;
using System.Collections.Generic;
using System.Globalization;
using Steward.Models;

namespace Steward.Services;

public static partial class Database
{
    public static List<StaffMember> GetStaff()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT m.Id, m.FirstName, m.LastName, m.Birthdate, r.Name
            FROM StaffRoles s
            JOIN Members m ON m.Id = s.MemberId
            JOIN Responsibilities r ON r.Id = s.ResponsibilityId
            ORDER BY m.LastName, m.FirstName, m.Id, r.Id
            """;
        using var reader = command.ExecuteReader();

        var staff = new List<StaffMember>();
        while (reader.Read())
        {
            var id = reader.GetInt64(0);

            // A new person starts a new row; extra roles join the same row
            if (staff.Count == 0 || staff[^1].MemberId != id)
            {
                staff.Add(new StaffMember(id, reader.GetString(1), reader.GetString(2),
                    DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
                    new List<string>()));
            }
            staff[^1].Roles.Add(reader.GetString(4));
        }
        return staff;
    }

    public static List<string> GetResponsibilityNames() =>
        GetNames("SELECT Name FROM Responsibilities ORDER BY Id");
}