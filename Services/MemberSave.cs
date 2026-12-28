using System;
using System.Globalization;

namespace Steward.Services;

public static partial class Database
{
    // id is null for a new member
    public static void SaveMember(long? id, string firstName, string lastName,
                                  DateTime birthdate, string demographic, string phase)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;

        command.CommandText = id is null
            ? """
              INSERT INTO Members (FirstName, LastName, Birthdate, DemographicId, PhaseId)
              VALUES ($first, $last, $birthdate,
                      (SELECT Id FROM Demographics WHERE Name = $demographic),
                      (SELECT Id FROM Phases WHERE Name = $phase));

              INSERT INTO PhaseHistory (MemberId, PhaseId)
              SELECT Id, PhaseId FROM Members WHERE Id = last_insert_rowid();
              """
            : """
              INSERT INTO PhaseHistory (MemberId, PhaseId)
              SELECT m.Id, p.Id FROM Members m, Phases p
              WHERE m.Id = $id AND p.Name = $phase AND m.PhaseId <> p.Id;

              UPDATE Members SET
                  FirstName = $first, LastName = $last, Birthdate = $birthdate,
                  DemographicId = (SELECT Id FROM Demographics WHERE Name = $demographic),
                  PhaseId = (SELECT Id FROM Phases WHERE Name = $phase)
              WHERE Id = $id;
              """;

        command.Parameters.AddWithValue("$id", (object?)id ?? DBNull.Value);
        command.Parameters.AddWithValue("$first", firstName);
        command.Parameters.AddWithValue("$last", lastName);
        command.Parameters.AddWithValue("$birthdate",
            birthdate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$demographic", demographic);
        command.Parameters.AddWithValue("$phase", phase);

        command.ExecuteNonQuery();
        transaction.Commit();
    }

    public static void DeleteMember(long id)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            DELETE FROM ProgramMembers
            WHERE MemberId = $id AND ProgramId IN
                (SELECT Id FROM Programs WHERE StartDate > date('now', 'localtime'));
            DELETE FROM ProgramStaff
            WHERE MemberId = $id AND ProgramId IN
                (SELECT Id FROM Programs WHERE StartDate > date('now', 'localtime'));

            UPDATE ProgramMembers SET MemberId = NULL WHERE MemberId = $id;
            UPDATE ProgramStaff SET MemberId = NULL WHERE MemberId = $id;
            DELETE FROM StaffRoles WHERE MemberId = $id;
            DELETE FROM PhaseHistory WHERE MemberId = $id;
            DELETE FROM Members WHERE Id = $id;
            """;
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
        transaction.Commit();
    }
}