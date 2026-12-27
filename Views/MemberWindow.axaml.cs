using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Steward.Models;
using Steward.Services;

namespace Steward.Views;

public partial class MemberWindow : Window
{
    private readonly long? _id;

    public MemberWindow() : this(null) { }

    public MemberWindow(Member? member)
    {
        InitializeComponent();

        DemographicBox.ItemsSource = Database.GetDemographicNames();
        PhaseBox.ItemsSource = Database.GetPhaseNames();

        Title = member is null ? "Add member" : "Edit member";
        PhaseBox.SelectedIndex = 0;

        if (member is null) return;

        // Editing: fill in the current details
        _id = member.Id;
        FirstNameBox.Text = member.FirstName;
        LastNameBox.Text = member.LastName;
        BirthdateBox.Text = member.Birthdate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        DemographicBox.SelectedItem = member.Demographic;
        PhaseBox.SelectedItem = member.Phase;
    }

    private void SaveClick(object? sender, RoutedEventArgs e)
    {
        var first = FirstNameBox.Text?.Trim() ?? "";
        var last = LastNameBox.Text?.Trim() ?? "";

        if (first == "" || last == "")
        {
            ErrorText.Text = "Enter the first and last name.";
            return;
        }

        if (!DateTime.TryParseExact(BirthdateBox.Text?.Trim(), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthdate)
            || birthdate > DateTime.Today)
        {
            ErrorText.Text = "Enter a valid birthdate, like 2001-01-15.";
            return;
        }

        if (DemographicBox.SelectedItem is not string demographic ||
            PhaseBox.SelectedItem is not string phase)
        {
            ErrorText.Text = "Choose the demographics and phase.";
            return;
        }

        Database.SaveMember(_id, first, last, birthdate, demographic, phase);
        Close(true);
    }

    private void CancelClick(object? sender, RoutedEventArgs e) => Close(false);
}