using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Services.Supabase;

using Personal_Assistance_App.Models;
using Personal_Assistance_App.Services.Interfaces;
using Personal_Assistance_App.Services.Logging;

/// <summary>
/// User preferences service backed by Supabase database.
/// Replaces MockUserPreferencesService for production use.
/// </summary>
public class SupabaseUserPreferencesService : IUserPreferencesService
{
    private readonly SupabaseConnector _connector;
    private readonly ILogService _logger;
    private UserPreferences? _cachedPreferences;

    public SupabaseUserPreferencesService(SupabaseConnector connector, ILogService logger)
    {
        _connector = connector ?? throw new ArgumentNullException(nameof(connector));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _logger.LogInfo("SupabaseUserPreferencesService initialized", "SupabaseUserPreferencesService");
    }

    public async Task<UserPreferences> GetPreferencesAsync()
    {
        _logger.LogDebug("GetPreferencesAsync called", "SupabaseUserPreferencesService");

        // Return cached preferences if available
        if (_cachedPreferences != null)
        {
            _logger.LogDebug("Returning cached user preferences", "SupabaseUserPreferencesService");
            return _cachedPreferences;
        }

        // Fetch from Supabase (assuming there's one or more user preference records)
        var prefs = await _connector.GetAsync<UserPreferences>(SupabaseConnector.TABLE_USER_PREFERENCES);

        if (prefs.Count > 0)
        {
            _logger.LogDebug($"Loaded user preferences from Supabase", "SupabaseUserPreferencesService");
            _cachedPreferences = prefs[0];
            return _cachedPreferences;
        }

        // Return default if none exist
        _logger.LogWarning("No user preferences found in Supabase, using defaults", "SupabaseUserPreferencesService");
        _cachedPreferences = new UserPreferences();
        return _cachedPreferences;
    }

    public async Task SavePreferencesAsync(UserPreferences preferences)
    {
        _logger.LogInfo("SavePreferencesAsync called", "SupabaseUserPreferencesService");

        if (preferences == null)
            throw new ArgumentNullException(nameof(preferences));

        _cachedPreferences = preferences;

        // Try to fetch existing preferences to determine if insert or update
        var existing = await _connector.GetAsync<UserPreferences>(SupabaseConnector.TABLE_USER_PREFERENCES);

        if (existing.Count > 0)
        {
            var current = existing[0];

            preferences.Id = current.Id; // preserve real ID

            await _connector.UpdateAsync(
                SupabaseConnector.TABLE_USER_PREFERENCES,
                current.Id,
                preferences);
        }
        else
        {
            await _connector.InsertAsync(
                SupabaseConnector.TABLE_USER_PREFERENCES,
                preferences);
        }
    }
}
