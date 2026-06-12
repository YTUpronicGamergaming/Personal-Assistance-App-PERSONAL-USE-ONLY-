using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Assistance_App.Services.Supabase;

using Personal_Assistance_App.Models;
using Personal_Assistance_App.Services.Interfaces;
using Personal_Assistance_App.Services.Logging;
using Personal_Assistance_App.Services.Local;

/// <summary>
/// Subject service backed by Supabase database.
/// Replaces MockSubjectService for production use.
/// </summary>
public class SupabaseSubjectService : ISubjectService
{
    private readonly SupabaseConnector _connector;
    private readonly ILogService _logger;
    private readonly ILocalStorageService _localStorage;
    private const string LocalFile = "subjects.json";

    public SupabaseSubjectService(SupabaseConnector connector, ILogService logger, ILocalStorageService localStorage)
    {
        _connector = connector ?? throw new ArgumentNullException(nameof(connector));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _localStorage = localStorage ?? throw new ArgumentNullException(nameof(localStorage));
        _logger.LogInfo("SupabaseSubjectService initialized", "SupabaseSubjectService");
    }

    public async Task<List<Subject>> GetAllSubjectsAsync()
    {
        _logger.LogDebug("GetAllSubjectsAsync called", "SupabaseSubjectService");
            try
        {
            var remote = await _connector.GetAsync<Subject>(SupabaseConnector.TABLE_SUBJECTS);
            // Save remote copy for offline
            await _localStorage.SaveAsync(LocalFile, remote);
            return remote;
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to load subjects from Supabase, falling back to local storage", ex, "SupabaseSubjectService");
            var local = await _localStorage.LoadAsync<List<Subject>>(LocalFile) ?? new List<Subject>();
            return local;
        }
    }

    public async Task<List<Subject>> GetSubjectsWithClassTodayAsync()
    {
        var today = DateTime.Today;
        var allSubjects = await GetAllSubjectsAsync();

        

        return allSubjects.Where(s => s.OccursToday(today)).ToList();
    }

    public async Task<Subject?> GetSubjectByIdAsync(Guid id)
    {
        _logger.LogDebug($"GetSubjectByIdAsync called for id={id}", "SupabaseSubjectService");
        try
        {
            var list = await _connector.GetByIdAsync<Subject>(SupabaseConnector.TABLE_SUBJECTS, id);
            return list;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to get subject by id {id} from Supabase, falling back to local: {ex.Message}", ex, "SupabaseSubjectService");
            var local = await _localStorage.LoadAsync<List<Subject>>(LocalFile) ?? new List<Subject>();
            return local.FirstOrDefault(s => s.Id == id);
        }
    }

    public async Task<Subject> CreateSubjectAsync(Subject subject)
    {
        _logger.LogInfo($"Creating subject: {subject.Name} ({subject.Code})", "SupabaseSubjectService");
        if (subject.Id == Guid.Empty)
            subject.Id = Guid.NewGuid();

        try
        {
            var result = await _connector.InsertAsync(SupabaseConnector.TABLE_SUBJECTS, subject);
            // Update local copy
            var local = await _localStorage.LoadAsync<List<Subject>>(LocalFile) ?? new List<Subject>();
            local.Add(result ?? subject);
            await _localStorage.SaveAsync(LocalFile, local);
            return result ?? subject;
        }
        catch (Exception ex)
        {
            _logger.LogError("Create failed, saving locally and will sync later", ex, "SupabaseSubjectService");
            var local = await _localStorage.LoadAsync<List<Subject>>(LocalFile) ?? new List<Subject>();
            local.Add(subject);
            await _localStorage.SaveAsync(LocalFile, local);
            return subject;
        }
    }

    public async Task<Subject> UpdateSubjectAsync(Subject subject)
    {
        _logger.LogInfo($"Updating subject: {subject.Name} (ID: {subject.Id})", "SupabaseSubjectService");
        try
        {
            var result = await _connector.UpdateAsync(SupabaseConnector.TABLE_SUBJECTS, subject.Id, subject);
            // Sync local
            var local = await _localStorage.LoadAsync<List<Subject>>(LocalFile) ?? new List<Subject>();
            var idx = local.FindIndex(s => s.Id == subject.Id);
            if (idx >= 0) local[idx] = result ?? subject; else local.Add(result ?? subject);
            await _localStorage.SaveAsync(LocalFile, local);
            return result ?? subject;
        }
        catch (Exception ex)
        {
            _logger.LogError("Update failed, saving locally and will sync later", ex, "SupabaseSubjectService");
            var local = await _localStorage.LoadAsync<List<Subject>>(LocalFile) ?? new List<Subject>();
            var idx = local.FindIndex(s => s.Id == subject.Id);
            if (idx >= 0) local[idx] = subject; else local.Add(subject);
            await _localStorage.SaveAsync(LocalFile, local);
            return subject;
        }
    }

    public async Task DeleteSubjectAsync(Guid id)
    {
        _logger.LogInfo($"Deleting subject with ID: {id}", "SupabaseSubjectService");
        try
        {
            await _connector.DeleteAsync(SupabaseConnector.TABLE_SUBJECTS, id);
            // Remove from local
            var local = await _localStorage.LoadAsync<List<Subject>>(LocalFile) ?? new List<Subject>();
            local.RemoveAll(s => s.Id == id);
            await _localStorage.SaveAsync(LocalFile, local);
        }
        catch (Exception ex)
        {
            _logger.LogError("Delete failed, removing locally and will sync later", ex, "SupabaseSubjectService");
            var local = await _localStorage.LoadAsync<List<Subject>>(LocalFile) ?? new List<Subject>();
            local.RemoveAll(s => s.Id == id);
            await _localStorage.SaveAsync(LocalFile, local);
        }
    }

    // Attempt to sync local subjects file to Supabase
    public async Task SyncLocalToRemoteAsync()
    {
        var local = await _localStorage.LoadAsync<List<Subject>>(LocalFile) ?? new List<Subject>();
        if (local.Count == 0) return;

        foreach (var s in local)
        {
            try
            {
                // Try update, fall back to insert
                var updated = await _connector.UpdateAsync(SupabaseConnector.TABLE_SUBJECTS, s.Id, s);
                if (updated == null)
                {
                    await _connector.InsertAsync(SupabaseConnector.TABLE_SUBJECTS, s);
                }
            }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Failed to sync subject {s.Id}: {ex.Message}", ex, "SupabaseSubjectService");
                        }
                    }

                    // After syncing, re-save remote copy as local
                    try
                    {
                        var remote = await _connector.GetAsync<Subject>(SupabaseConnector.TABLE_SUBJECTS);
                        await _localStorage.SaveAsync(LocalFile, remote);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("Failed to refresh remote subjects after sync", ex, "SupabaseSubjectService");
                    }
                }
            }
