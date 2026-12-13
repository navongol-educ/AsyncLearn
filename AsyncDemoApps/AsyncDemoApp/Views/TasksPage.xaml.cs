using ViewModels;

namespace Views;

public partial class TasksPage : ContentPage
{
    public TasksPage() : this(new TasksViewModel())
    {
    }

    // קבלת ה-ViewModel ישירות דרך Dependency Injection וחיבור ה-Binding Context
    public TasksPage(TasksViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
