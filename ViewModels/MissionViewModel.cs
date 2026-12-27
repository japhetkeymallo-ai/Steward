using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Steward.Services;

namespace Steward.ViewModels;

public partial class MissionViewModel : ViewModelBase
{
    [ObservableProperty] private string _mission = "";
    [ObservableProperty] private string _vision = "";
    [ObservableProperty] private string _missionDraft = "";
    [ObservableProperty] private string _visionDraft = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsViewing))]
    private bool _isEditing;

    public bool IsViewing => !IsEditing;

    // Load the saved text when the app starts
    public MissionViewModel()
    {
        (Mission, Vision) = Database.LoadMissionVision();
    }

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
        Database.SaveMissionVision(MissionDraft, VisionDraft);
        Mission = MissionDraft;
        Vision = VisionDraft;
        IsEditing = false;
    }

    [RelayCommand]
    private void Cancel() => IsEditing = false;
}