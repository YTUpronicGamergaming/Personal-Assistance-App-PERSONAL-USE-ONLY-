using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;

namespace Personal_Assistance_App.Models;

/// <summary>
/// An academic course/subject with a recurring weekly schedule.
/// Backwards compatible with Schedule-based mocks.
/// </summary>
public class Subject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("professor")]
    public string Professor { get; set; } = string.Empty;

    // Backwards-compatible teacher name (database column: teacher_name)
    [JsonPropertyName("teacher_name")]
    public string? TeacherName { get; set; }

    [JsonPropertyName("room")]
    public string Room { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    // Hex color used to color-code the subject throughout the UI
    [JsonPropertyName("color")]
    public string Color { get; set; } = "#3B4FC8";

    // New recurrence fields (match DB snake_case)
    [JsonPropertyName("time_of_day")]
    public TimeSpan? TimeOfDay { get; set; }

    [JsonPropertyName("recurrence_type")]
    public string RecurrenceType { get; set; } = "none"; // none, daily, weekly

    [JsonPropertyName("recurrence_days")]
    public int[]? RecurrenceDays { get; set; } // weekday numbers 0=Sun..6=Sat

    [JsonPropertyName("start_date")]
    public DateTime? StartDate { get; set; }

    [JsonPropertyName("end_date")]
    public DateTime? EndDate { get; set; }

    // Compatibility with older code: allow Schedule JSON and HasClassToday
    [JsonPropertyName("schedule")]
    public List<ClassSchedule> Schedule { get; set; } = new();

    public bool HasClassToday =>
        Schedule != null && Schedule.Count > 0
            ? Schedule.Any(s => s.Day == DateTime.Today.DayOfWeek)
            : OccursOn(DateTime.Now);

    // Derived helper
    public bool OccursOn(DateTime localDateTime, int minuteTolerance = 1)
    {
        if (RecurrenceType == "daily")
        {
            if (TimeOfDay == null) return false;
            var diff = Math.Abs((localDateTime.TimeOfDay - TimeOfDay.Value).TotalMinutes);
            return diff <= minuteTolerance && IsWithinDateRange(localDateTime.Date);
        }

        if (RecurrenceType == "weekly")
        {
            if (TimeOfDay == null || RecurrenceDays == null) return false;
            var weekday = (int)localDateTime.DayOfWeek;
            var diff = Math.Abs((localDateTime.TimeOfDay - TimeOfDay.Value).TotalMinutes);
            return RecurrenceDays.Contains(weekday) && diff <= minuteTolerance && IsWithinDateRange(localDateTime.Date);
        }

        // fallback: single event stored by start_date
        if (StartDate.HasValue)
        {
            if (localDateTime.Date != StartDate.Value.Date) return false;
            if (TimeOfDay == null) return true;
            var diff = Math.Abs((localDateTime.TimeOfDay - TimeOfDay.Value).TotalMinutes);
            return diff <= minuteTolerance;
        }

        return false;
    }


    public bool OccursToday(DateTime date)
    {
        if (RecurrenceType == "weekly")
        {
            if (RecurrenceDays == null)
                return false;

            return RecurrenceDays.Contains((int)date.DayOfWeek)
                   && IsWithinDateRange(date.Date);
        }

        if (RecurrenceType == "daily")
        {
            return IsWithinDateRange(date.Date);
        }

        return StartDate?.Date == date.Date;
    }



    private bool IsWithinDateRange(DateTime date)
    {
        if (StartDate.HasValue && date < StartDate.Value.Date) return false;
        if (EndDate.HasValue && date > EndDate.Value.Date) return false;
        return true;
    }
}

/// <summary>
/// ClassSchedule is kept for backward compatibility but not required with recurrence fields.
/// </summary>
public class ClassSchedule
{
    public DayOfWeek Day { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    // Example: "9:00 AM – 10:30 AM"
    public string TimeLabel =>
        $"{DateTime.Today.Add(StartTime):h:mm tt} – {DateTime.Today.Add(EndTime):h:mm tt}";
}
