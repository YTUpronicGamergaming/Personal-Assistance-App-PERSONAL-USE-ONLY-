using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Models;

/// <summary>
/// Represents a student assignment or to-do item.
/// </summary>
public class TaskItem   
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskStatus Status { get; set; } = TaskStatus.Todo;

    // Optional: link this task to a subject by ID (string to keep it flexible)
    public string? SubjectId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // --- Computed properties used in the UI ---
    public bool IsCompleted => Status == TaskStatus.Done;
    public bool IsOverdue => DueDate.Date < DateTime.Today && !IsCompleted;
    public bool IsDueToday => DueDate.Date == DateTime.Today && !IsCompleted;
    public bool IsDueSoon => DueDate <= DateTime.Now.AddDays(3) && !IsCompleted && !IsOverdue;
}

public enum TaskPriority { Low, Medium, High }
public enum TaskStatus { Todo, InProgress, Done }
