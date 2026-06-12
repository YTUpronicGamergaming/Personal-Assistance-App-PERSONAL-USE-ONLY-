using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Services.Supabase;

using Personal_Assistance_App.Models;
using Personal_Assistance_App.Services.Interfaces;
using Personal_Assistance_App.Services.Logging;

/// <summary>
/// Reminder service backed by Supabase database.
/// Replaces MockReminderService for production use.
/// </summary>
public class SupabaseReminderService : IReminderService
{
    private readonly SupabaseConnector _connector;
    private readonly ILogService _logger;

    public SupabaseReminderService(SupabaseConnector connector, ILogService logger)
    {
        _connector = connector ?? throw new ArgumentNullException(nameof(connector));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _logger.LogInfo("SupabaseReminderService initialized", "SupabaseReminderService");
    }

    public async Task<List<Reminder>> GetPendingRemindersAsync()
    {
        _logger.LogDebug("GetPendingRemindersAsync called", "SupabaseReminderService");
        var now = DateTime.Now;
        // Filter: not dismissed and reminder time is in the future
        var filter = $"IsDismissed=eq.false&ReminderTime=gte.{now:O}";
        var order = "order=ReminderTime.asc";
        var query = $"{SupabaseConnector.TABLE_REMINDERS}?{filter}&{order}";

        return await _connector.QueryAsync<Reminder>(query);
    }

    public async Task<Reminder> ScheduleReminderAsync(Reminder reminder)
    {
        _logger.LogInfo($"Scheduling reminder: {reminder.Title}", "SupabaseReminderService");
        if (reminder.Id == Guid.Empty)
            reminder.Id = Guid.NewGuid();

        var result = await _connector.InsertAsync(SupabaseConnector.TABLE_REMINDERS, reminder);
        return result ?? reminder;
    }

    public async Task DismissReminderAsync(Guid id)
    {
        _logger.LogDebug($"Dismissing reminder with ID: {id}", "SupabaseReminderService");
        var reminder = await _connector.GetByIdAsync<Reminder>(SupabaseConnector.TABLE_REMINDERS, id);
        if (reminder is not null)
        {
            reminder.IsDismissed = true;
            await _connector.UpdateAsync(SupabaseConnector.TABLE_REMINDERS, id, reminder);
        }
    }

    public async Task DeleteReminderAsync(Guid id)
    {
        _logger.LogInfo($"Deleting reminder with ID: {id}", "SupabaseReminderService");
        await _connector.DeleteAsync(SupabaseConnector.TABLE_REMINDERS, id);
    }
}
