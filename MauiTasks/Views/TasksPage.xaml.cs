using MauiTasks.Models;
using MauiTasks.ViewModels;

namespace MauiTasks.Views;

public partial class TasksPage : ContentPage
{
    private readonly TasksViewModel _viewModel;

    public TasksPage(TasksViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadTasksCommand.ExecuteAsync(null);
    }

    private async void OnTaskCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkBox && checkBox.BindingContext is LocalTask task)
        {
            // Update the model immediately
            task.IsCompleted = e.Value;
            task.IsPendingSync = true;
            task.UpdatedAt = DateTime.UtcNow;

            // Await the save to ensure it's persisted before any Sync can run
            await _viewModel.SaveTaskDirectAsync(task);
        }
    }
}