using System;

namespace Steward.Models;

public record ChurchProgram(long Id, string Name, string Venue, string Description,
                            DateTime StartDate, DateTime EndDate,
                            string StartTime, string EndTime)
{
    // Worked out from the dates, never stored
    public string Status =>
        DateTime.Today < StartDate ? "Upcoming" :
        DateTime.Today > EndDate ? "Ended" : "Ongoing";

    // Ended events are records, so they can't be deleted
    public bool CanDelete => Status != "Ended";
}