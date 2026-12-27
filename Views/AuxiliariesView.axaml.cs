using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Steward.Models;
using Steward.Services;
using Steward.ViewModels;

namespace Steward.Views;

public partial class AuxiliariesView : UserControl
{
    public AuxiliariesView()
    {
        InitializeComponent();
    }

    private void AddClick(object? sender, RoutedEventArgs e) => ShowMemberWindow(null);

    private void EditClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: Member member })
            ShowMemberWindow(member);
    }

    private async void DeleteClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: Member member }) return;
        if (TopLevel.GetTopLevel(this) is not Window owner) return;

        var cancel = new Button { Content = "Cancel", IsCancel = true };
        var delete = new Button { Content = "Delete", Background = Brushes.Firebrick,
                                  Foreground = Brushes.White };

        var dialog = new Window
        {
            Title = "Delete member",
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
                        Text = $"Delete {member.FullName}? This cannot be undone.",
                        TextWrapping = TextWrapping.Wrap
                    },
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Spacing = 12,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Children = { cancel, delete }
                    }
                }
            }
        };

        cancel.Click += (_, _) => dialog.Close(false);
        delete.Click += (_, _) => dialog.Close(true);

        if (await dialog.ShowDialog<bool>(owner))
        {
            Database.DeleteMember(member.Id);
            Refresh();
        }
    }

    private async void ShowMemberWindow(Member? member)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner) return;

        if (await new MemberWindow(member).ShowDialog<bool>(owner))
            Refresh();
    }

    private void Refresh() => (DataContext as AuxiliariesViewModel)?.Load();
}