using System;

namespace Steward.Models;

public record Member(long Id, string FirstName, string LastName, DateTime Birthdate,
                     long DemographicId, string Demographic, long PhaseId, string Phase)
{
    public string FullName => $"{FirstName} {LastName}";

    // Age is calculated, so it never goes out of date
    public int Age
    {
        get
        {
            var today = DateTime.Today;
            var age = today.Year - Birthdate.Year;
            return Birthdate.Date > today.AddYears(-age) ? age - 1 : age;
        }
    }
}