using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Steward.Models;
using Steward.Services;

namespace Steward.Views;

public partial class ProgramWindow : Window
{
    private readonly long? _id;
    private readonly List<MemberChoice> _choices = new();
    private readonly List<MemberChoice> _staffChoices = new();
    private DateTime? _confirmedPastEnd;

    public ProgramWindow() : this(null) { }

    public ProgramWindow(ChurchProgram? program, bool isCopy = false)
    {
        InitializeComponent();

        _id = isCopy ? null : program?.Id;
        Title = isCopy ? "Copy program" : program is null ? "Add program" : "Edit program";

        if (program is not null)
        {
            NameBox.Text = program.Name;
            VenueBox.Text = program.Venue;
            DescriptionBox.Text = program.Description;
            StartTimeBox.Text = program.StartTime;
            EndTimeBox.Text = program.EndTime;

            // A copy gets new dates
            if (!isCopy)
            {
                StartDateBox.Text = program.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                EndDateBox.Text = program.EndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                if (program.Status == "Ended")
                {
                    StartDateBox.IsEnabled = false;
                    EndDateBox.IsEnabled = false;
                }
            }
        }

        LoadChoices(program, isCopy);
        LoadStaff(program, isCopy);

        DemographicFilter.ItemsSource =
            Database.GetDemographicNames().Prepend("All demographics").ToList();
        DemographicFilter.SelectedIndex = 0;

        SearchBox.TextChanged += (_, _) => ApplyFilter();
        DemographicFilter.SelectionChanged += (_, _) => ApplyFilter();
        ApplyFilter();
        UpdateSelectedText();
    }

    private void LoadChoices(ChurchProgram? program, bool isCopy)
    {
        var assigned = program is null
            ? new List<(long? MemberId, string Name)>()
            : Database.GetProgramMembers(program.Id);

        foreach (var member in Database.GetMembers())
        {
            var saved = assigned.FirstOrDefault(a => a.MemberId == member.Id);
            var selected = saved.MemberId is not null;

            _choices.Add(new MemberChoice
            {
                MemberId = member.Id,
                // Keep the name already on the record
                Name = selected && !isCopy ? saved.Name : member.FullName,
                Demographic = member.Demographic,
                IsSelected = selected
            });
        }

        // People who left stay on the record, but are not copied
        if (!isCopy)
        {
            foreach (var former in assigned.Where(a => a.MemberId is null))
                _choices.Add(new MemberChoice { Name = former.Name, IsSelected = true });
        }

        foreach (var choice in _choices)
            choice.PropertyChanged += (_, _) => UpdateSelectedText();
    }

    private void LoadStaff(ChurchProgram? program, bool isCopy)
    {
        var assigned = program is null
            ? new List<(long? MemberId, string Name)>()
            : Database.GetProgramStaffLinks(program.Id);
        var current = Database.GetStaff();

        foreach (var person in current)
        {
            var saved = assigned.FirstOrDefault(a => a.MemberId == person.MemberId);
            var selected = saved.MemberId is not null;

            _staffChoices.Add(new MemberChoice
            {
                MemberId = person.MemberId,
                Name = selected && !isCopy ? saved.Name : person.FullName,
                IsSelected = selected
            });
        }

        // Keep earlier names on the record
        if (!isCopy)
        {
            foreach (var old in assigned.Where(a => current.All(c => c.MemberId != a.MemberId)))
            {
                _staffChoices.Add(new MemberChoice
                {
                    MemberId = old.MemberId,
                    Name = old.Name,
                    Note = old.MemberId is null ? "not on Staff list" : "no longer staff",
                    IsSelected = true
                });
            }
        }

        StaffList.ItemsSource = _staffChoices;
    }

    private void ApplyFilter()
    {
        var text = SearchBox.Text?.Trim() ?? "";
        var demographic = DemographicFilter.SelectedItem as string;

        MemberList.ItemsSource = _choices
            .Where(c => c.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Where(c => DemographicFilter.SelectedIndex <= 0 || c.Demographic == demographic)
            .ToList();
    }

    private void UpdateSelectedText() =>
        SelectedText.Text = $"{_choices.Count(c => c.IsSelected)} selected";

    private void SelectAllClick(object? sender, RoutedEventArgs e)
    {
        foreach (var choice in MemberList.ItemsSource?.OfType<MemberChoice>() ?? [])
            choice.IsSelected = true;
    }

    private void SaveClick(object? sender, RoutedEventArgs e)
    {
        var name = NameBox.Text?.Trim() ?? "";
        if (name == "")
        {
            ErrorText.Text = "Enter the name of the event.";
            return;
        }

        if (!TryDate(StartDateBox.Text, out var start) || !TryDate(EndDateBox.Text, out var end))
        {
            ErrorText.Text = "Enter the dates as Year-Month-Day, like 2027-01-15.";
            return;
        }

        if (end < start)
        {
            ErrorText.Text = "The end date can't be earlier than the start date.";
            return;
        }

        if (!TryTime(StartTimeBox.Text, out var startTime) || !TryTime(EndTimeBox.Text, out var endTime))
        {
            ErrorText.Text = "Enter the time as Hour:Minute, like 14:30.";
            return;
        }

        if (start == end && startTime != "" && endTime != "" &&
            string.CompareOrdinal(endTime, startTime) < 0)
        {
            ErrorText.Text = "The end time can't be earlier than the start time.";
            return;
        }

        // Guard against a typing mistake that would lock the event
        if (EndDateBox.IsEnabled && end < DateTime.Today && _confirmedPastEnd != end)
        {
            _confirmedPastEnd = end;
            ErrorText.Text = "These dates are in the past. The event will be Ended, so its dates " +
                             "can't be changed and it can't be deleted. Press Save again to confirm.";
            return;
        }

        var staff = _staffChoices.Where(c => c.IsSelected).Select(c => (c.MemberId, c.Name));
        var members = _choices.Where(c => c.IsSelected).Select(c => (c.MemberId, c.Name));

        Database.SaveProgram(_id, name, VenueBox.Text?.Trim() ?? "", DescriptionBox.Text?.Trim() ?? "",
                             start, end, startTime, endTime, staff, members);
        Close(true);
    }

    private static bool TryDate(string? text, out DateTime date) =>
        DateTime.TryParseExact(text?.Trim(), "yyyy-M-d",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    // Blank is allowed because time is optional
    private static bool TryTime(string? text, out string time)
    {
        time = "";
        if (string.IsNullOrWhiteSpace(text)) return true;

        if (!DateTime.TryParseExact(text.Trim(), "H:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            return false;

        time = parsed.ToString("HH:mm", CultureInfo.InvariantCulture);
        return true;
    }

    private void CancelClick(object? sender, RoutedEventArgs e) => Close(false);
}