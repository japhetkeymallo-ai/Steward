using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Steward.Models;
using Steward.Services;

namespace Steward.ViewModels;

public partial class StaffViewModel : ViewModelBase
{
    private const string AllRoles = "All responsibilities";

    private List<StaffMember> _allStaff = new();

    public List<string> Responsibilities { get; }

    [ObservableProperty] private List<StaffMember> _staff = new();
    [ObservableProperty] private string _countText = "";
    [ObservableProperty] private string? _search = "";
    [ObservableProperty] private string? _selectedResponsibility = AllRoles;

    public StaffViewModel()
    {
        Responsibilities = Database.GetResponsibilityNames().Prepend(AllRoles).ToList();
        Load();
    }

    public void Load()
    {
        _allStaff = Database.GetStaff();
        ApplyFilters();
    }

    partial void OnSearchChanged(string? value) => ApplyFilters();
    partial void OnSelectedResponsibilityChanged(string? value) => ApplyFilters();

    private void ApplyFilters()
    {
        var text = Search?.Trim() ?? "";

        Staff = _allStaff
            .Where(s => s.FullName.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Where(s => SelectedResponsibility == AllRoles ||
                        s.Roles.Contains(SelectedResponsibility ?? ""))
            .ToList();

        CountText = $"Showing {Staff.Count} of {_allStaff.Count} staff";
    }
}