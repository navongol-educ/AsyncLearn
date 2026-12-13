using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ViewModels;

public class TasksViewModel : BaseViewModel
{
    private int _taskCounter = 0;
    private int _completedTasksCount = 0;

    public ObservableCollection<TaskItemViewModel> Tasks { get; } = new();

    public int CompletedTasksCount
    {
        get => _completedTasksCount;
        set
        {
            if (_completedTasksCount != value)
            {
                _completedTasksCount = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand StartTaskCommand { get; }
    public ICommand ClearAllCommand { get; }

    public TasksViewModel()
    {
        Title = "תכנות אסינכרוני - ניהול משימות";
        StartTaskCommand = new Command(async () => await StartNewTaskAsync());
        ClearAllCommand = new Command(async () => await ClearCompletedTasksAsync());
    }

    private async Task StartNewTaskAsync()
    {
        _taskCounter++;
        var newTask = new TaskItemViewModel(_taskCounter);

        Tasks.Add(newTask);

        // קליטת הערך המוחזר מפעולה אסינכרונית (Task<bool>)
        bool isCompleted = await newTask.RunAsync();

        if (isCompleted)
        {
            CompletedTasksCount++;
        }
    }

    private async Task ClearCompletedTasksAsync()
    {
        // שימוש במתודת העזר ShowConfirmAsync מתוך BaseViewModel
        bool confirm = await ShowConfirmAsync("ניקוי רשימה", "האם לנקות את כל המשימות מהמסך?", "כן", "ביטול");
        if (confirm)
        {
            Tasks.Clear();
            _taskCounter = 0;
            CompletedTasksCount = 0;
        }
    }
}
