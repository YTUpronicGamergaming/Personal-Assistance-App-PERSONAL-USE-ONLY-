using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Models;

/// <summary>
/// A calendar event — class session, exam, meeting, deadline, etc.
/// Named AppEvent to avoid collisions with the C# system Event type.
/// </summary>
public class AppEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public EventType Type { get; set; } = EventType.Other;
    public string Location { get; set; } = string.Empty;
    public string? SubjectId { get; set; }
    public bool IsAllDay { get; set; }

    // --- Computed ---
    public bool IsToday => StartTime.Date == DateTime.Today;
    public bool IsUpcoming => StartTime > DateTime.Now;

    // Readable time range: "9:00 AM – 10:30 AM" or "All day"
    public string Duration => IsAllDay
        ? "All day"
        : $"{StartTime:h:mm tt} – {EndTime:h:mm tt}";
}

public enum EventType { Class, Exam, Meeting, Deadline, Personal, Other }
