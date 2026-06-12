using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Services.Interfaces;

using Personal_Assistance_App.Models;

/// <summary>
/// Contract for calendar event management.
/// Future extension point: plug in GoogleCalendarEventService here.
/// </summary>
public interface IEventService
{
    Task<List<AppEvent>> GetAllEventsAsync();
    Task<List<AppEvent>> GetUpcomingEventsAsync(int count = 5);
    Task<List<AppEvent>> GetEventsByDateAsync(DateTime date);
    Task<List<AppEvent>> GetEventsByMonthAsync(int year, int month);
    Task<AppEvent?> GetEventByIdAsync(Guid id);
    Task<AppEvent> CreateEventAsync(AppEvent appEvent);
    Task<AppEvent> UpdateEventAsync(AppEvent appEvent);
    Task DeleteEventAsync(Guid id);
}