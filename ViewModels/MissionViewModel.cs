using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Steward.Services;

namespace Steward.ViewModels;

public partial class MissionViewModel : ViewModelBase
{
    [ObservableProperty] private string _mission = Database.Get("mission", Verse);
    [ObservableProperty] private string _vision = Database.Get("vision", Verse);

    // Drafts hold the text while editing, so Cancel can discard it
    [ObservableProperty] private string _missionDraft = "";
    [ObservableProperty] private string _visionDraft = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsViewing))]
    private bool _isEditing;

    public bool IsViewing => !IsEditing;

    [RelayCommand]
    private void Edit()
    {
        MissionDraft = Mission;
        VisionDraft = Vision;
        IsEditing = true;
    }

    [RelayCommand]
    private void Save()
    {
        Mission = MissionDraft;
        Vision = VisionDraft;
        Database.Set("mission", Mission);
        Database.Set("vision", Vision);
        IsEditing = false;
    }

    [RelayCommand]
    private void Cancel() => IsEditing = false;
}