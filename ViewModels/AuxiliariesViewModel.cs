using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Steward.Models;
using Steward.Services;

namespace Steward.ViewModels;

public partial class AuxiliariesViewModel : ViewModelBase
{
    private const string AllDemographics = "All demographics";
    private const string AllPhases = "All phases";

    private List<Member> _allMembers = new();

    public List<string> Demographics { get; }
    public List<string> Phases { get; }

    [ObservableProperty] private List<Member> _members = new();
    [ObservableProperty] private string _countText = "";
    [ObservableProperty] private string? _search = "";
    [ObservableProperty] private string? _selectedDemographic = AllDemographics;
    [ObservableProperty] private string? _selectedPhase = AllPhases;

    public AuxiliariesViewModel()
    {
        Demographics = Database.GetDemographicNames().Prepend(AllDemographics).ToList();
        Phases = Database.GetPhaseNames().Prepend(AllPhases).ToList();
        Load();
    }

    public void Load()
    {
        _allMembers = Database.GetMembers();
        ApplyFilters();
    }

    // These run automatically when the search or a dropdown changes
    partial void OnSearchChanged(string? value) => ApplyFilters();
    partial void OnSelectedDemographicChanged(string? value) => ApplyFilters();
    partial void OnSelectedPhaseChanged(string? value) => ApplyFilters();

    private void ApplyFilters()
    {
        var text = Search?.Trim() ?? "";

        Members = _allMembers
            .Where(m => m.FullName.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Where(m => SelectedDemographic == AllDemographics || m.Demographic == SelectedDemographic)
            .Where(m => SelectedPhase == AllPhases || m.Phase == SelectedPhase)
            .ToList();

        CountText = $"Showing {Members.Count} of {_allMembers.Count} members";
    }
}