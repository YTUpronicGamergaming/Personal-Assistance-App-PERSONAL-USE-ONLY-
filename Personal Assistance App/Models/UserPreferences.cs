using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Models;

/// <summary>
/// User profile and app settings.
/// Future: persist to local SQLite or Supabase user record.
/// </summary>
public class UserPreferences
{
    public Guid Id { get; set; } = Guid.NewGuid(); // IMPORTANT
    public string DisplayName { get; set; } = "Student";
    public string? AvatarInitials { get; set; }
    public bool EnableNotifications { get; set; } = true;
    public bool UseDarkMode { get; set; }       // Future: drive a .dark class on <body>
    public string AcademicYear { get; set; } = "2025–2026";
    public string Semester { get; set; } = "Semester 1";
    public string FirstDayOfWeek { get; set; } = "Monday";
}
