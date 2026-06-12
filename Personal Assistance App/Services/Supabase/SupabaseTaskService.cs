using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Services.Supabase;

using Personal_Assistance_App.Models;
using Personal_Assistance_App.Services.Interfaces;
using Personal_Assistance_App.Services.Logging;

/// <summary>
/// Task service backed by Supabase database.
/// Replaces MockTaskService for production use.
/// </summary>
public class SupabaseTaskService : ITaskService
{
    private readonly SupabaseConnector _connector;
    private readonly ILogService _logger;

    public SupabaseTaskService(SupabaseConnector connector, ILogService logger)
    {
        _connector = connector ?? throw new ArgumentNullException(nameof(connector));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _logger.LogInfo("SupabaseTaskService initialized", "SupabaseTaskService");
    }

    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        _logger.LogDebug("GetAllTasksAsync called", "SupabaseTaskService");
        return await _connector.GetAsync<TaskItem>(SupabaseConnector.TABLE_TASKS);
    }

    public async Task<List<TaskItem>> GetUpcomingTasksAsync(int count = 5)
    {
        _logger.LogDebug($"GetUpcomingTasksAsync called with count={count}", "SupabaseTaskService");
        // Filter: not completed and due date in the future
        var filter = $"status=neq.Done&dueDate=gte.{DateTime.UtcNow:O}";
        var order = "order=DueDate.asc";
        var query = $"{SupabaseConnector.TABLE_TASKS}?{filter}&{order}&limit={count}";

        return await _connector.QueryAsync<TaskItem>(query);
    }

    public async Task<List<TaskItem>> GetTasksBySubjectAsync(string subjectId)
    {
        _logger.LogDebug($"GetTasksBySubjectAsync called for subject={subjectId}", "SupabaseTaskService");
        var filter = $"SubjectId=eq.{subjectId}";
        var query = $"{SupabaseConnector.TABLE_TASKS}?{filter}";

        return await _connector.QueryAsync<TaskItem>(query);
    }

    public async Task<List<TaskItem>> GetTasksDueOnAsync(DateTime date)
    {
        _logger.LogDebug($"GetTasksDueOnAsync called for date={date:yyyy-MM-dd}", "SupabaseTaskService");
        var startOfDay = date.Date;
        var endOfDay = date.Date.AddDays(1).AddTicks(-1);

        var filter = $"DueDate=gte.{startOfDay:O}&DueDate=lt.{endOfDay:O}";
        var query = $"{SupabaseConnector.TABLE_TASKS}?{filter}";

        return await _connector.QueryAsync<TaskItem>(query);
    }

    public async Task<TaskItem?> GetTaskByIdAsync(Guid id)
    {
        _logger.LogDebug($"GetTaskByIdAsync called for id={id}", "SupabaseTaskService");
        return await _connector.GetByIdAsync<TaskItem>(SupabaseConnector.TABLE_TASKS, id);
    }

    public async Task<TaskItem> CreateTaskAsync(TaskItem task)
    {
        _logger.LogInfo($"Creating task: {task.Title}", "SupabaseTaskService");
        if (task.Id == Guid.Empty)
            task.Id = Guid.NewGuid();

        task.CreatedAt = DateTime.Now;

        var result = await _connector.InsertAsync(SupabaseConnector.TABLE_TASKS, task);
        return result ?? task;
    }

    public async Task<TaskItem> UpdateTaskAsync(TaskItem task)
    {
        _logger.LogInfo($"Updating task: {task.Title} (ID: {task.Id})", "SupabaseTaskService");
        var result = await _connector.UpdateAsync(SupabaseConnector.TABLE_TASKS, task.Id, task);
        return result ?? task;
    }

    public async Task DeleteTaskAsync(Guid id)
    {
        _logger.LogInfo($"Deleting task with ID: {id}", "SupabaseTaskService");
        await _connector.DeleteAsync(SupabaseConnector.TABLE_TASKS, id);
    }

    public async Task ToggleTaskCompletionAsync(Guid id)
    {
        _logger.LogDebug($"ToggleTaskCompletionAsync called for id={id}", "SupabaseTaskService");
        var task = await GetTaskByIdAsync(id);
        if (task is not null)
        {
            task.Status = task.IsCompleted ? TaskStatus.Todo : TaskStatus.Done;
            await UpdateTaskAsync(task);
        }
    }
}
