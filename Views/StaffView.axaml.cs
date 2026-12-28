using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Steward.Models;
using Steward.Services;
using Steward.ViewModels;

namespace Steward.Views;

public partial class StaffView : UserControl
{
    public StaffView()
    {
        InitializeComponent();
    }

    private void SelectClick(object? sender, RoutedEventArgs e) => ShowStaffWindow(null);

    private void EditClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: StaffMember staff })
            ShowStaffWindow(staff);
    }

    private async void DeleteClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: StaffMember staff }) return;
        if (TopLevel.GetTopLevel(this) is not Window owner) return;

        var cancel = new Button { Content = "Cancel", IsCancel = true };
        var remove = new Button { Content = "Remove", Background = Brushes.Firebrick,
                                  Foreground = Brushes.White };

        var dialog = new Window
        {
            Title = "Remove from Staff",
            Width = 400,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(24),
                Spacing = 20,
                Children =
                {
                    new TextBlock
                    {
                        Text = $"Remove {staff.FullName} from Staff? They will stay a member.",
                        TextWrapping = TextWrapping.Wrap
                    },
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Spacing = 12,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Children = { cancel, remove }
                    }
                }
            }
        };

        cancel.Click += (_, _) => dialog.Close(false);
        remove.Click += (_, _) => dialog.Close(true);

        if (await dialog.ShowDialog<bool>(owner))
        {
            Database.RemoveStaff(staff.MemberId);
            Refresh();
        }
    }

    private async void ShowStaffWindow(StaffMember? staff)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner) return;

        if (await new StaffWindow(staff).ShowDialog<bool>(owner))
            Refresh();
    }

    private void Refresh() => (DataContext as StaffViewModel)?.Load();
}