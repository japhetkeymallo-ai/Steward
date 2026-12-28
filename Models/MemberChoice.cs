using CommunityToolkit.Mvvm.ComponentModel;

namespace Steward.Models;

// One checkbox in a picker
public partial class MemberChoice : ObservableObject
{
    [ObservableProperty] private bool _isSelected;

    public long? MemberId { get; init; }
    public string Name { get; init; } = "";
    public string Demographic { get; init; } = "";
    public string? Note { get; init; }

    public string Label =>
        Note is not null ? $"{Name} ({Note})" :
        MemberId is null ? $"{Name} (no longer a member)" : Name;
}