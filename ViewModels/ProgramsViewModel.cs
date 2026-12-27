using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Steward.Models;
using Steward.Services;

namespace Steward.ViewModels;

public partial class ProgramsViewModel : ViewModelBase
{
    private const string AllStatuses = "All statuses";

    private List<ChurchProgram> _allPrograms = new();

    public List<string> Statuses { get; } = new() { AllStatuses, "Ongoing", "Upcoming", "Ended" };

    [ObservableProperty] private List<ChurchProgram> _programs = new();
    [ObservableProperty] private string _countText = "";
    [ObservableProperty] private string? _search = "";
    [ObservableProperty] private string? _selectedStatus = AllStatuses;

    public ProgramsViewModel() => Load();

    public void Load()
    {
        _allPrograms = Database.GetPrograms();
        ApplyFilters();
    }

    partial void OnSearchChanged(string? value) => ApplyFilters();
    partial void OnSelectedStatusChanged(string? value) => ApplyFilters();

    private void ApplyFilters()
    {
        var text = Search?.Trim() ?? "";

        // Ongoing first, then Upcoming (soonest first), then Ended (latest first)
        Programs = _allPrograms
            .Where(p => p.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Where(p => SelectedStatus == AllStatuses || p.Status == SelectedStatus)
            .OrderBy(p => Statuses.IndexOf(p.Status))
            .ThenBy(p => p.Status == "Ended" ? -p.EndDate.Ticks : p.StartDate.Ticks)
            .ToList();

        CountText = $"Showing {Programs.Count} of {_allPrograms.Count} programs";
    }
}