using SQLite;
using MauiTasks.Models;

namespace MauiTasks.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _connection;
    private int _currentUserId;

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection != null) return _connection;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "mauitasks.db3");
        _connection = new SQLiteAsyncConnection(dbPath,
            SQLiteOpenFlags.ReadWrite |
            SQLiteOpenFlags.Create |
            SQLiteOpenFlags.SharedCache);

        await _connection.CreateTableAsync<LocalTask>();
        return _connection;
    }

    public void SetCurrentUser(int userId)
    {
        _currentUserId = userId;
    }

    // Get all non-deleted tasks for the current user
    public async Task<List<LocalTask>> GetTasksAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocalTask>()
            .Where(t => !t.IsDeleted && t.UserId == _currentUserId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    // Get tasks pending sync for the current user
    public async Task<List<LocalTask>> GetPendingSyncTasksAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocalTask>()
            .Where(t => t.IsPendingSync && t.UserId == _currentUserId)
            .ToListAsync();
    }

    // Save a task (insert or update). Assigns UserId automatically if not set.
    public async Task<int> SaveTaskAsync(LocalTask task)
    {
        var db = await GetConnectionAsync();
        task.IsPendingSync = true;
        task.UpdatedAt = DateTime.UtcNow;

        // Assign current user if not set
        if (task.UserId == 0)
            task.UserId = _currentUserId;

        if (task.LocalId != 0)
        {
            await db.UpdateAsync(task);
            return task.LocalId;
        }
        return await db.InsertAsync(task);
    }

    // Soft delete a task
    public async Task DeleteTaskAsync(LocalTask task)
    {
        var db = await GetConnectionAsync();
        task.IsDeleted = true;
        task.IsPendingSync = true;
        task.UpdatedAt = DateTime.UtcNow;
        await db.UpdateAsync(task);
    }

    // Get task by ClientId (used during sync)
    public async Task<LocalTask?> GetByClientIdAsync(string clientId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocalTask>()
            .Where(t => t.ClientId == clientId)
            .FirstOrDefaultAsync();
    }

    // Get task by ServerId (used during sync)
    public async Task<LocalTask?> GetByServerIdAsync(int serverId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocalTask>()
            .Where(t => t.ServerId == serverId)
            .FirstOrDefaultAsync();
    }

    // Mark task as synced
    public async Task MarkSyncedAsync(LocalTask task, int serverId)
    {
        var db = await GetConnectionAsync();
        task.ServerId = serverId;
        task.IsPendingSync = false;
        await db.UpdateAsync(task);
    }

    // Hard delete synced tasks that were soft-deleted locally
    public async Task PurgeDeletedAsync()
    {
        var db = await GetConnectionAsync();
        await db.Table<LocalTask>()
            .Where(t => t.IsDeleted && !t.IsPendingSync)
            .DeleteAsync();
    }

    // Update without setting IsPendingSync (used during pull phase)
    public async Task UpdateWithoutPendingAsync(LocalTask task)
    {
        var db = await GetConnectionAsync();
        await db.UpdateAsync(task);
    }

    // Insert without setting IsPendingSync (used during pull phase)
    public async Task InsertWithoutPendingAsync(LocalTask task)
    {
        var db = await GetConnectionAsync();
        task.IsPendingSync = false;
        await db.InsertAsync(task);
    }
}