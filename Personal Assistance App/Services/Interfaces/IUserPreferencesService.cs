using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Services.Interfaces;

using Personal_Assistance_App.Models;


/// <summary>
/// Contract for reading and saving user preferences.
/// Future: implement using Preferences.Default (MAUI) or local SQLite.
/// </summary>
public interface IUserPreferencesService
{
    Task<UserPreferences> GetPreferencesAsync();
    Task SavePreferencesAsync(UserPreferences preferences);
}