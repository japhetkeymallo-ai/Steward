using System;
using System.Collections.Generic;

namespace Steward.Models;

public record StaffMember(long MemberId, string FirstName, string LastName,
                          DateTime Birthdate, List<string> Roles)
{
    public string FullName => $"{FirstName} {LastName}";
    public string RoleText => string.Join(", ", Roles);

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