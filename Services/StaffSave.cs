using System;
using System.Collections.Generic;
using System.Globalization;

namespace Steward.Services;

public static partial class Database
{
    public static Dictionary<string, string> GetStaffRoles(long memberId)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT r.Name, s.DateAppointed FROM StaffRoles s
            JOIN Responsibilities r ON r.Id = s.ResponsibilityId
            WHERE s.MemberId = $id
            """;
        command.Parameters.AddWithValue("$id", memberId);
        using var reader = command.ExecuteReader();

        var roles = new Dictionary<string, string>();
        while (reader.Read())
            roles[reader.GetString(0)] = reader.GetString(1);
        return roles;
    }

    public static void SaveStaffRoles(IEnumerable<long> memberIds,
                                      List<(string Role, DateTime Date)> roles)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();

        foreach (var memberId in memberIds)
        {
            Run(connection, transaction,
                "DELETE FROM StaffRoles WHERE MemberId = $member", ("$member", memberId));

            foreach (var (role, date) in roles)
                Run(connection, transaction, """
                    INSERT INTO StaffRoles (MemberId, ResponsibilityId, DateAppointed)
                    SELECT $member, Id, $date FROM Responsibilities WHERE Name = $role
                    """,
                    ("$member", memberId), ("$role", role),
                    ("$date", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }
        transaction.Commit();
    }

    // Removes from Staff only; the person stays a member
    public static void RemoveStaff(long memberId)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM StaffRoles WHERE MemberId = $id";
        command.Parameters.AddWithValue("$id", memberId);
        command.ExecuteNonQuery();
    }
}