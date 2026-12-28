using CommunityToolkit.Mvvm.ComponentModel;

namespace Steward.Models;

// One responsibility checkbox with its date
public partial class RoleChoice : ObservableObject
{
    [ObservableProperty] private bool _isSelected;
    [ObservableProperty] private string? _date = "";

    public string Name { get; init; } = "";
}