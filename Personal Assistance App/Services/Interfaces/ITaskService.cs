using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Services.Interfaces;

using Personal_Assistance_App.Models;


/// <summary>
/// Contract for task/assignment management.
/// Swap MockTaskService with SupabaseTaskService or SqliteTaskService here.
/// </summary>
public interface ITaskService
{
    Task<List<TaskItem>> GetAllTasksAsync();
    Task<List<TaskItem>> GetUpcomingTasksAsync(int count = 5);
    Task<List<TaskItem>> GetTasksBySubjectAsync(string subjectId);
    Task<List<TaskItem>> GetTasksDueOnAsync(DateTime date);
    Task<TaskItem?> GetTaskByIdAsync(Guid id);
    Task<TaskItem> CreateTaskAsync(TaskItem task);
    Task<TaskItem> UpdateTaskAsync(TaskItem task);
    Task DeleteTaskAsync(Guid id);
    Task ToggleTaskCompletionAsync(Guid id);
}