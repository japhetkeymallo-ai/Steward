using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Steward.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public string Greeting { get; } = "Welcome to Avalonia!";

    // Empty title means we are on the home screen
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsHome))]
    [NotifyPropertyChangedFor(nameof(IsPage))]
    [NotifyPropertyChangedFor(nameof(IsMission))]
    [NotifyPropertyChangedFor(nameof(IsAuxiliaries))]
    [NotifyPropertyChangedFor(nameof(IsPrograms))]
    [NotifyPropertyChangedFor(nameof(IsStaff))]
    [NotifyPropertyChangedFor(nameof(IsOtherPage))]
    private string _pageTitle = "";

    public bool IsHome => PageTitle == "";
    public bool IsPage => !IsHome;
    public bool IsMission => PageTitle == "Mission/Vision";
    public bool IsAuxiliaries => PageTitle == "Auxiliaries";
    public bool IsPrograms => PageTitle == "Programs";
    public bool IsStaff => PageTitle == "Staff";
    public bool IsOtherPage => IsPage && !IsMission && !IsAuxiliaries && !IsPrograms && !IsStaff;

    public MissionViewModel MissionPage { get; } = new();
    public AuxiliariesViewModel AuxiliariesPage { get; } = new();
    public ProgramsViewModel ProgramsPage { get; } = new();
    public StaffViewModel StaffPage { get; } = new();

    [RelayCommand]
    private void Open(string page)
    {
        if (page == "Auxiliaries") AuxiliariesPage.Load();
        if (page == "Programs") ProgramsPage.Load();
        if (page == "Staff") StaffPage.Load();
        PageTitle = page;
    }

    [RelayCommand]
    private void Back() => PageTitle = "";
}