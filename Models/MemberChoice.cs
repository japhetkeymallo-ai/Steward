using CommunityToolkit.Mvvm.ComponentModel;

namespace Steward.Models;

// One checkbox in the member picker
public partial class MemberChoice : ObservableObject
{
    [ObservableProperty] private bool _isSelected;

    public long? MemberId { get; init; }        // null = no longer a member
    public string Name { get; init; } = "";
    public string Demographic { get; init; } = "";

    public string Label => MemberId is null ? $"{Name} (no longer a member)" : Name;
}