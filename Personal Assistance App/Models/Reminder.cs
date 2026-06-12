using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Models;


/// <summary>
/// A scheduled reminder for a task, event, or class.
/// Future: wire this to MAUI's local push-notification API.
/// </summary>
public class Reminder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime ReminderTime { get; set; }
    public ReminderType Type { get; set; }
    public Guid? ReferenceId { get; set; } // Links to the task/event/subject
    public bool IsDismissed { get; set; }
    public bool IsTriggered { get; set; }
}

public enum ReminderType { Task, Event, Class, Custom }
