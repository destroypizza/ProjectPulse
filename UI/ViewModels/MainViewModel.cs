using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ProjectPulse.Core.Models;
using ProjectPulse.Core.Services;

namespace ProjectPulse.UI.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _databaseService;
    private readonly ReportService _reportService;

    public MainViewModel()
    {
        _databaseService = new DatabaseService();
        _reportService = new ReportService();
        
        TaskBoardViewModel = new TaskBoardViewModel(_databaseService);
        
        LoadDataAsync();
    }

    public TaskBoardViewModel TaskBoardViewModel { get; }

    private async void LoadDataAsync()
    {
        await TaskBoardViewModel.LoadTasksAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
