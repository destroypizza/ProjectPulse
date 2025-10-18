using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ProjectPulse.Core.Models;
using ProjectPulse.UI.ViewModels;

namespace ProjectPulse.UI.Views;

public partial class TaskBoardView : UserControl
{
    private Task? _draggedTask;
    private TaskStatus? _targetStatus;

    public TaskBoardView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnTaskPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is Task task)
        {
            if (DataContext is TaskBoardViewModel viewModel)
            {
                viewModel.SelectedTask = task;
                _draggedTask = task;
            }
        }
    }

    private async void OnColumnPointerEnter(object? sender, PointerEventArgs e)
    {
        if (sender is Border border && _draggedTask != null)
        {
            // Определяем статус по имени колонки
            var columnName = GetColumnName(border);
            _targetStatus = columnName switch
            {
                "Backlog" => TaskStatus.Backlog,
                "InProgress" => TaskStatus.InProgress,
                "Testing" => TaskStatus.Testing,
                "Done" => TaskStatus.Done,
                _ => null
            };

            if (_targetStatus.HasValue && _targetStatus.Value != _draggedTask.Status)
            {
                border.Background = Avalonia.Media.Brushes.DarkBlue;
            }
        }
    }

    private void OnColumnPointerLeave(object? sender, PointerEventArgs e)
    {
        if (sender is Border border)
        {
            border.Background = Avalonia.Media.Brushes.Transparent;
        }
    }

    private async void OnColumnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (sender is Border border && _draggedTask != null && _targetStatus.HasValue)
        {
            if (DataContext is TaskBoardViewModel viewModel)
            {
                await viewModel.MoveTaskAsync(_draggedTask, _targetStatus.Value);
            }
        }

        _draggedTask = null;
        _targetStatus = null;
        border.Background = Avalonia.Media.Brushes.Transparent;
    }

    private string GetColumnName(Border border)
    {
        // Простой способ определения колонки по родительскому элементу
        var parent = border.Parent;
        while (parent != null)
        {
            if (parent is StackPanel stackPanel && stackPanel.Children.Count > 0)
            {
                if (stackPanel.Children[0] is TextBlock textBlock)
                {
                    return textBlock.Text ?? "";
                }
            }
            parent = parent.Parent;
        }
        return "";
    }
}
