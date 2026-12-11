using SQLite;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiTasks.Models;

public class LocalTask : INotifyPropertyChanged
{
   
    [PrimaryKey, AutoIncrement]
    public int LocalId { get; set; }

    public int UserId { get; set; }

    public int? ServerId { get; set; }

    public string ClientId { get; set; } = Guid.NewGuid().ToString();

    private string _title = string.Empty;
    public string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(); }
    }

    private string? _description;
    public string? Description
    {
        get => _description;
        set { _description = value; OnPropertyChanged(); }
    }

    private bool _isCompleted;
    public bool IsCompleted
    {
        get => _isCompleted;
        set { _isCompleted = value; OnPropertyChanged(); }
    }

    public bool IsDeleted { get; set; }

    private bool _isPendingSync = true;
    public bool IsPendingSync
    {
        get => _isPendingSync;
        set { _isPendingSync = value; OnPropertyChanged(); }
    }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    private DateTime? _updatedAt;
    public DateTime? UpdatedAt
    {
        get => _updatedAt;
        set { _updatedAt = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}