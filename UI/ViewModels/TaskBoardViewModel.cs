using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ProjectPulse.Core.Models;
using ProjectPulse.Core.Services;

namespace ProjectPulse.UI.ViewModels;

public class TaskBoardViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _databaseService;
    private Task? _selectedTask;

    public TaskBoardViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
        
        BacklogTasks = new ObservableCollection<Task>();
        InProgressTasks = new ObservableCollection<Task>();
        TestingTasks = new ObservableCollection<Task>();
        DoneTasks = new ObservableCollection<Task>();

        AddTaskCommand = new RelayCommand(AddTask);
        EditTaskCommand = new RelayCommand(EditTask, () => SelectedTask != null);
        DeleteTaskCommand = new RelayCommand(DeleteTask, () => SelectedTask != null);
        GenerateReportCommand = new RelayCommand(GenerateReport);
    }

    public ObservableCollection<Task> BacklogTasks { get; }
    public ObservableCollection<Task> InProgressTasks { get; }
    public ObservableCollection<Task> TestingTasks { get; }
    public ObservableCollection<Task> DoneTasks { get; }

    public Task? SelectedTask
    {
        get => _selectedTask;
        set
        {
            _selectedTask = value;
            OnPropertyChanged();
            ((RelayCommand)EditTaskCommand).RaiseCanExecuteChanged();
            ((RelayCommand)DeleteTaskCommand).RaiseCanExecuteChanged();
        }
    }

    public ICommand AddTaskCommand { get; }
    public ICommand EditTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }
    public ICommand GenerateReportCommand { get; }

    public async Task LoadTasksAsync()
    {
        var tasks = await _databaseService.GetAllTasksAsync();
        
        BacklogTasks.Clear();
        InProgressTasks.Clear();
        TestingTasks.Clear();
        DoneTasks.Clear();

        foreach (var task in tasks)
        {
            switch (task.Status)
            {
                case TaskStatus.Backlog:
                    BacklogTasks.Add(task);
                    break;
                case TaskStatus.InProgress:
                    InProgressTasks.Add(task);
                    break;
                case TaskStatus.Testing:
                    TestingTasks.Add(task);
                    break;
                case TaskStatus.Done:
                    DoneTasks.Add(task);
                    break;
            }
        }
    }

    public async Task MoveTaskAsync(Task task, TaskStatus newStatus)
    {
        await _databaseService.UpdateTaskStatusAsync(task.Id, newStatus);
        await LoadTasksAsync();
    }

    private async void AddTask()
    {
        var newTask = new Task
        {
            Title = "New Task",
            Description = "Task description",
            Status = TaskStatus.Backlog,
            Priority = 1
        };

        await _databaseService.CreateTaskAsync(newTask);
        await LoadTasksAsync();
    }

    private async void EditTask()
    {
        if (SelectedTask != null)
        {
            // В реальном приложении здесь бы открывалось диалоговое окно редактирования
            SelectedTask.Title = $"Updated: {SelectedTask.Title}";
            await _databaseService.UpdateTaskAsync(SelectedTask);
            await LoadTasksAsync();
        }
    }

    private async void DeleteTask()
    {
        if (SelectedTask != null)
        {
            await _databaseService.DeleteTaskAsync(SelectedTask.Id);
            await LoadTasksAsync();
        }
    }

    private async void GenerateReport()
    {
        var tasks = await _databaseService.GetAllTasksAsync();
        var csvReport = await _reportService.GenerateCsvReportAsync(tasks);
        
        var fileName = $"ProjectPulse_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
        var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
        
        await File.WriteAllTextAsync(filePath, csvReport);
        
        // В реальном приложении здесь бы показывалось уведомление об успешном создании отчёта
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

    public void Execute(object? parameter) => _execute();

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
