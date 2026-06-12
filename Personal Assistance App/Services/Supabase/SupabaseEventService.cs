using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Services.Supabase;

using Personal_Assistance_App.Models;
using Personal_Assistance_App.Services.Interfaces;
using Personal_Assistance_App.Services.Logging;

/// <summary>
/// Event service backed by Supabase database.
/// Replaces MockEventService for production use.
/// </summary>
public class SupabaseEventService : IEventService
{
    private readonly SupabaseConnector _connector;
    private readonly ILogService _logger;

    public SupabaseEventService(SupabaseConnector connector, ILogService logger)
    {
        _connector = connector ?? throw new ArgumentNullException(nameof(connector));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _logger.LogInfo("SupabaseEventService initialized", "SupabaseEventService");
    }

    public async Task<List<AppEvent>> GetAllEventsAsync()
    {
        _logger.LogDebug("GetAllEventsAsync called", "SupabaseEventService");
        return await _connector.GetAsync<AppEvent>(SupabaseConnector.TABLE_EVENTS);
    }

    public async Task<List<AppEvent>> GetUpcomingEventsAsync(int count = 5)
    {
        _logger.LogDebug($"GetUpcomingEventsAsync called with count={count}", "SupabaseEventService");
        var now = DateTime.Now;
        var filter = $"StartTime=gte.{now:O}";
        var order = "order=StartTime.asc";
        var query = $"{SupabaseConnector.TABLE_EVENTS}?{filter}&{order}&limit={count}";

        return await _connector.QueryAsync<AppEvent>(query);
    }

    public async Task<List<AppEvent>> GetEventsByDateAsync(DateTime date)
    {
        _logger.LogDebug($"GetEventsByDateAsync called for date={date:yyyy-MM-dd}", "SupabaseEventService");
        var startOfDay = date.Date;
        var endOfDay = date.Date.AddDays(1).AddTicks(-1);

        var filter = $"StartTime=gte.{startOfDay:O}&StartTime=lt.{endOfDay:O}";
        var query = $"{SupabaseConnector.TABLE_EVENTS}?{filter}";

        return await _connector.QueryAsync<AppEvent>(query);
    }

    public async Task<List<AppEvent>> GetEventsByMonthAsync(int year, int month)
    {
        _logger.LogDebug($"GetEventsByMonthAsync called for {year}-{month:D2}", "SupabaseEventService");
        var startOfMonth = new DateTime(year, month, 1);
        var endOfMonth = startOfMonth.AddMonths(1).AddTicks(-1);

        var filter = $"StartTime=gte.{startOfMonth:O}&StartTime=lt.{endOfMonth:O}";
        var query = $"{SupabaseConnector.TABLE_EVENTS}?{filter}";

        return await _connector.QueryAsync<AppEvent>(query);
    }

    public async Task<AppEvent?> GetEventByIdAsync(Guid id)
    {
        _logger.LogDebug($"GetEventByIdAsync called for id={id}", "SupabaseEventService");
        return await _connector.GetByIdAsync<AppEvent>(SupabaseConnector.TABLE_EVENTS, id);
    }

    public async Task<AppEvent> CreateEventAsync(AppEvent appEvent)
    {
        _logger.LogInfo($"Creating event: {appEvent.Title}", "SupabaseEventService");
        if (appEvent.Id == Guid.Empty)
            appEvent.Id = Guid.NewGuid();

        var result = await _connector.InsertAsync(SupabaseConnector.TABLE_EVENTS, appEvent);
        return result ?? appEvent;
    }

    public async Task<AppEvent> UpdateEventAsync(AppEvent appEvent)
    {
        _logger.LogInfo($"Updating event: {appEvent.Title} (ID: {appEvent.Id})", "SupabaseEventService");
        var result = await _connector.UpdateAsync(SupabaseConnector.TABLE_EVENTS, appEvent.Id, appEvent);
        return result ?? appEvent;
    }

    public async Task DeleteEventAsync(Guid id)
    {
        _logger.LogInfo($"Deleting event with ID: {id}", "SupabaseEventService");
        await _connector.DeleteAsync(SupabaseConnector.TABLE_EVENTS, id);
    }
}
