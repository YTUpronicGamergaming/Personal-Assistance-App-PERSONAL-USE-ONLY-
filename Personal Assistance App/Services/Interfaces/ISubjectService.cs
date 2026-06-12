using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Services.Interfaces;

using Personal_Assistance_App.Models;


/// <summary>
/// Contract for subject/course management.
/// </summary>
public interface ISubjectService
{
    Task<List<Subject>> GetAllSubjectsAsync();
    Task<List<Subject>> GetSubjectsWithClassTodayAsync();
    Task<Subject?> GetSubjectByIdAsync(Guid id);
    Task<Subject> CreateSubjectAsync(Subject subject);
    Task<Subject> UpdateSubjectAsync(Subject subject);
    Task DeleteSubjectAsync(Guid id);

    // Attempt to sync any locally-saved subject changes to remote database
    Task SyncLocalToRemoteAsync();
}
