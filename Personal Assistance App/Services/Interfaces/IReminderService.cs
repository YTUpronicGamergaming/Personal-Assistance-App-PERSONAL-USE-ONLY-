using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Services.Interfaces;

using Personal_Assistance_App.Models;


/// <summary>
/// Contract for reminder scheduling.
/// Future: implement using Plugin.LocalNotification or MAUI local push notifications.
/// </summary>
public interface IReminderService
{
    Task<List<Reminder>> GetPendingRemindersAsync();
    Task<Reminder> ScheduleReminderAsync(Reminder reminder);
    Task DismissReminderAsync(Guid id);
    Task DeleteReminderAsync(Guid id);
}
