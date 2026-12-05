using SQLite;
using MauiTasks.Models;

namespace MauiTasks.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _connection;

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection != null) return _connection;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "mauitasks.db3");
        System.Diagnostics.Debug.WriteLine($"RUTA_BD: {dbPath}"); 
        _connection = new SQLiteAsyncConnection(dbPath,
            SQLiteOpenFlags.ReadWrite |
            SQLiteOpenFlags.Create |
            SQLiteOpenFlags.SharedCache);

        await _connection.CreateTableAsync<LocalTask>();
        return _connection;
    }

    // Get all non-deleted tasks
    public async Task<List<LocalTask>> GetTasksAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocalTask>()
            .Where(t => !t.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    // Get tasks pending sync (created, updated, or deleted locally)
    public async Task<List<LocalTask>> GetPendingSyncTasksAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocalTask>()
            .Where(t => t.IsPendingSync)
            .ToListAsync();
    }

    // Save a task (insert or update)
    public async Task<int> SaveTaskAsync(LocalTask task)
{
    var db = await GetConnectionAsync();
    task.IsPendingSync = true;
    task.UpdatedAt = DateTime.UtcNow;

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

    // Get task by ServerId
    public async Task<LocalTask?> GetByServerIdAsync(int serverId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocalTask>()
            .Where(t => t.ServerId == serverId)
            .FirstOrDefaultAsync();
    }

    public async Task UpdateWithoutPendingAsync(LocalTask task)
    {
        var db = await GetConnectionAsync();
        await db.UpdateAsync(task);
    }

    public async Task InsertWithoutPendingAsync(LocalTask task)
    {
        var db = await GetConnectionAsync();
        task.IsPendingSync = false;
        await db.InsertAsync(task);
    }
}