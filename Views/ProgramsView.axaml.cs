using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Steward.Models;
using Steward.Services;
using Steward.ViewModels;

namespace Steward.Views;

public partial class ProgramsView : UserControl
{
    public ProgramsView()
    {
        InitializeComponent();
    }

    private void AddClick(object? sender, RoutedEventArgs e) => ShowProgramWindow(null, false);

    private void EditClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: ChurchProgram program })
            ShowProgramWindow(program, false);
    }

    private void CopyClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: ChurchProgram program })
            ShowProgramWindow(program, true);
    }

    private async void ViewClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: ChurchProgram program }) return;
        if (TopLevel.GetTopLevel(this) is not Window owner) return;

        await new ProgramDetailsWindow(program).ShowDialog(owner);
    }

    private async void DeleteClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: ChurchProgram program }) return;
        if (TopLevel.GetTopLevel(this) is not Window owner) return;

        var cancel = new Button { Content = "Cancel", IsCancel = true };
        var delete = new Button { Content = "Delete", Background = Brushes.Firebrick,
                                  Foreground = Brushes.White };

        var dialog = new Window
        {
            Title = "Delete program",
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
                        Text = $"Delete {program.Name}? This cannot be undone.",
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
            Database.DeleteProgram(program.Id);
            Refresh();
        }
    }

    private async void ShowProgramWindow(ChurchProgram? program, bool isCopy)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner) return;

        if (await new ProgramWindow(program, isCopy).ShowDialog<bool>(owner))
            Refresh();
    }

    private void Refresh() => (DataContext as ProgramsViewModel)?.Load();
}