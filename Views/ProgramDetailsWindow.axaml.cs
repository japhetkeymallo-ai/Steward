using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Steward.Models;
using Steward.Services;

namespace Steward.Views;

public partial class ProgramDetailsWindow : Window
{
    public ProgramDetailsWindow()
    {
        InitializeComponent();
    }

    public ProgramDetailsWindow(ChurchProgram program) : this()
    {
        var staff = Database.GetProgramStaff(program.Id);
        var members = Database.GetProgramMembers(program.Id).Select(m => m.Name).ToList();

        Title = "Program details";
        NameText.Text = program.Name;
        StatusText.Text = program.Status;
        DateText.Text = $"{program.StartDate:yyyy-MM-dd} to {program.EndDate:yyyy-MM-dd}";

        var start = program.StartTime == "" ? "Not set" : program.StartTime;
        var end = program.EndTime == "" ? "Not set" : program.EndTime;
        TimeText.Text = $"Start: {start}    End: {end}";

        VenueText.Text = OrNone(program.Venue);
        DescriptionText.Text = OrNone(program.Description);

        StaffLabel.Text = $"Assigned staff ({staff.Count})";
        StaffText.Text = OrNone(string.Join("\n", staff));

        MembersLabel.Text = $"Assigned members ({members.Count})";
        MembersText.Text = OrNone(string.Join("\n", members));
    }

    private static string OrNone(string text) => text == "" ? "None" : text;

    private void CloseClick(object? sender, RoutedEventArgs e) => Close();
}