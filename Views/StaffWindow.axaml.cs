using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Steward.Models;
using Steward.Services;

namespace Steward.Views;

public partial class StaffWindow : Window
{
    private readonly StaffMember? _staff;
    private readonly List<MemberChoice> _members = new();
    private readonly List<RoleChoice> _roles = new();

    public StaffWindow() : this(null) { }

    // null = selecting new staff, otherwise editing one person
    public StaffWindow(StaffMember? staff)
    {
        InitializeComponent();
        _staff = staff;

        var saved = staff is null
            ? new Dictionary<string, string>()
            : Database.GetStaffRoles(staff.MemberId);

        foreach (var name in Database.GetResponsibilityNames())
        {
            _roles.Add(new RoleChoice
            {
                Name = name,
                IsSelected = saved.ContainsKey(name),
                Date = saved.GetValueOrDefault(name, "")
            });
        }
        RoleList.ItemsSource = _roles;

        if (staff is not null)
        {
            Title = "Edit staff";
            NameText.Text = staff.FullName;
            MemberPanel.IsVisible = false;
            return;
        }

        Title = "Select members";
        NameText.IsVisible = false;

        // Only members who are not staff yet
        var staffIds = Database.GetStaff().Select(s => s.MemberId).ToHashSet();
        foreach (var member in Database.GetMembers().Where(m => !staffIds.Contains(m.Id)))
        {
            _members.Add(new MemberChoice
            {
                MemberId = member.Id,
                Name = member.FullName,
                Demographic = member.Demographic
            });
        }

        DemographicFilter.ItemsSource =
            Database.GetDemographicNames().Prepend("All demographics").ToList();
        DemographicFilter.SelectedIndex = 0;
        SearchBox.TextChanged += (_, _) => ApplyFilter();
        DemographicFilter.SelectionChanged += (_, _) => ApplyFilter();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var text = SearchBox.Text?.Trim() ?? "";
        var demographic = DemographicFilter.SelectedItem as string;

        MemberList.ItemsSource = _members
            .Where(m => m.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Where(m => DemographicFilter.SelectedIndex <= 0 || m.Demographic == demographic)
            .ToList();
    }

    private void SaveClick(object? sender, RoutedEventArgs e)
    {
        var ids = _staff is not null
            ? new List<long> { _staff.MemberId }
            : _members.Where(m => m.IsSelected).Select(m => m.MemberId!.Value).ToList();

        if (ids.Count == 0)
        {
            ErrorText.Text = "Select at least one member.";
            return;
        }

        var roles = new List<(string Role, DateTime Date)>();
        foreach (var role in _roles.Where(r => r.IsSelected))
        {
            if (!DateTime.TryParseExact(role.Date?.Trim(), "yyyy-M-d",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                || date > DateTime.Today)
            {
                ErrorText.Text = $"Enter a date for {role.Name} as Year-Month-Day, not in the future.";
                return;
            }
            roles.Add((role.Name, date));
        }

        if (roles.Count == 0)
        {
            ErrorText.Text = "Tick at least one responsibility.";
            return;
        }

        Database.SaveStaffRoles(ids, roles);
        Close(true);
    }

    private void CancelClick(object? sender, RoutedEventArgs e) => Close(false);
}