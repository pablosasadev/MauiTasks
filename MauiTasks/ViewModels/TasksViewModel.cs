using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiTasks.Models;
using MauiTasks.Services;

namespace MauiTasks.ViewModels;

public partial class TasksViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private readonly TaskApiService _api;

    public ObservableCollection<LocalTask> Tasks { get; } = new();

    [ObservableProperty]
    private string _newTaskTitle = string.Empty;

    [ObservableProperty]
    private string _newTaskDescription = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isSyncing;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public TasksViewModel(DatabaseService db, TaskApiService api)
    {
        _db = db;
        _api = api;
    }

    [RelayCommand]
    private async Task LoadTasksAsync()
    {
        IsLoading = true;
        var tasks = await _db.GetTasksAsync();
        Tasks.Clear();
        foreach (var task in tasks)
            Tasks.Add(task);
        IsLoading = false;
    }

    [RelayCommand]
    private async Task AddTaskAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTaskTitle)) return;

        var task = new LocalTask
        {
            Title = NewTaskTitle.Trim(),
            Description = string.IsNullOrWhiteSpace(NewTaskDescription) ? null : NewTaskDescription.Trim()
        };

        await _db.SaveTaskAsync(task);
        Tasks.Insert(0, task);

        NewTaskTitle = string.Empty;
        NewTaskDescription = string.Empty;
    }

    [RelayCommand]
    private async Task ToggleTaskAsync(LocalTask task)
    {
        task.IsCompleted = !task.IsCompleted;
        await _db.SaveTaskAsync(task);
    }

    [RelayCommand]
    private async Task DeleteTaskAsync(LocalTask task)
    {
        await _db.DeleteTaskAsync(task);
        Tasks.Remove(task);
    }

    [RelayCommand]
    private async Task SyncAsync()
    {
        IsSyncing = true;
        StatusMessage = "Syncing...";

        try
        {
            // 1. Push local pending changes to server
            var pending = await _db.GetPendingSyncTasksAsync();
            foreach (var local in pending)
            {
                if (local.IsDeleted)
                {
                    if (local.ServerId.HasValue)
                        await _api.DeleteTaskAsync(local.ServerId.Value);
                    local.IsPendingSync = false;
                    await _db.SaveTaskAsync(local);
                }
                else if (local.ServerId == null)
                {
                    var created = await _api.CreateTaskAsync(local.Title, local.Description, local.IsCompleted);
                    if (created != null)
                    {
                        await _db.MarkSyncedAsync(local, created.Id);
                        local.ServerId = created.Id; // <-- CRITICAL: Update in-memory object
                        local.IsPendingSync = false;
                    }
                }
                else
                {
                    await _api.UpdateTaskAsync(local.ServerId.Value, local.Title, local.Description, local.IsCompleted);
                    local.IsPendingSync = false;
                    await _db.SaveTaskAsync(local);
                }
            }

            // 2. Pull server tasks and merge into local DB
            var serverTasks = await _api.GetTasksAsync();
            foreach (var server in serverTasks)
            {
                var existingLocal = await _db.GetByServerIdAsync(server.Id);

                if (existingLocal != null)
                {
                    if (!existingLocal.IsPendingSync)
                    {
                        existingLocal.Title = server.Title;
                        existingLocal.Description = server.Description;
                        existingLocal.IsCompleted = server.IsCompleted;
                        // Use a direct DB update that does NOT set IsPendingSync = true
                        await _db.UpdateWithoutPendingAsync(existingLocal);
                    }
                }
                else
                {
                    var local = new LocalTask
                    {
                        ServerId = server.Id,
                        Title = server.Title,
                        Description = server.Description,
                        IsCompleted = server.IsCompleted,
                        CreatedAt = server.CreatedAt,
                        IsPendingSync = false
                    };
                    await _db.InsertWithoutPendingAsync(local);
                    Tasks.Add(local);
                }
            }

            // 3. Purge locally-deleted tasks that are already synced
            await _db.PurgeDeletedAsync();

            await LoadTasksAsync();
            StatusMessage = $"Synced {pending.Count + serverTasks.Count} changes.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Sync failed: {ex.Message}";
        }
        finally
        {
            IsSyncing = false;
        }
    }

    public async Task SaveTaskDirectAsync(LocalTask task)
    {
        await _db.SaveTaskAsync(task);
    }
}