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
    [NotifyPropertyChangedFor(nameof(IsOtherPage))]
    private string _pageTitle = "";

    public bool IsHome => PageTitle == "";
    public bool IsPage => !IsHome;
    public bool IsMission => PageTitle == "Mission/Vision";
    public bool IsAuxiliaries => PageTitle == "Auxiliaries";
    public bool IsOtherPage => IsPage && !IsMission && !IsAuxiliaries;

    public MissionViewModel MissionPage { get; } = new();
    public AuxiliariesViewModel AuxiliariesPage { get; } = new();

    [RelayCommand]
    private void Open(string page) => PageTitle = page;

    [RelayCommand]
    private void Back() => PageTitle = "";
}