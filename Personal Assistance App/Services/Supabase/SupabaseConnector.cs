using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Personal_Assistance_App.Services.Logging;

namespace Personal_Assistance_App.Services.Supabase
{
    /// <summary>
    /// Centralized Supabase connector for CRUD operations across all services.
    /// Handles HTTP communication with Supabase REST API and JSON serialization.
    /// </summary>
    public class SupabaseConnector
    {
        private readonly HttpClient _http;
        private readonly ILogService _logger;
        private readonly string _supabaseUrl;
        private readonly string _supabaseKey;

        // Table name constants
        public const string TABLE_EVENTS = "events";
        public const string TABLE_TASKS = "tasks";
        public const string TABLE_SUBJECTS = "subjects";
        public const string TABLE_REMINDERS = "reminders";
        public const string TABLE_USER_PREFERENCES = "user_preferences";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        public SupabaseConnector(HttpClient http, ILogService logger, string supabaseUrl, string supabaseKey)
        {
            _http = http ?? throw new ArgumentNullException(nameof(http));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _supabaseUrl = supabaseUrl?.TrimEnd('/') ?? throw new ArgumentNullException(nameof(supabaseUrl));
            _supabaseKey = supabaseKey ?? throw new ArgumentNullException(nameof(supabaseKey));

            _logger.LogInfo($"SupabaseConnector initialized with URL: {_supabaseUrl}", "SupabaseConnector"); 

            // Configure default headers for Supabase REST API
            if (!_http.DefaultRequestHeaders.Contains("Authorization"))
            {
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {_supabaseKey}");
            }
            if (!_http.DefaultRequestHeaders.Contains("apikey"))
            {
                _http.DefaultRequestHeaders.Add("apikey", _supabaseKey);
            }
        }

        /// <summary>
        /// Fetch all records from a table with optional filtering and ordering.
        /// </summary>
        public async Task<List<T>> GetAsync<T>(string tableName, string? filter = null, string? order = null) where T : class
        {
            try
            {
                var url = BuildUrl(tableName, filter, order);
                _logger.LogDebug($"GET request: {url}", "SupabaseConnector");

                var response = await _http.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<List<T>>(json, JsonOptions);

                _logger.LogDebug($"GET {tableName}: Retrieved {result?.Count ?? 0} records", "SupabaseConnector");
                return result ?? new List<T>();
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetAsync<{typeof(T).Name}> from {tableName} failed", ex, "SupabaseConnector");
                return new List<T>();
            }
        }

        /// <summary>
        /// Fetch a single record by ID.
        /// </summary>
        public async Task<T?> GetByIdAsync<T>(string tableName, Guid id) where T : class
        {
            try
            {
                var filter = $"id=eq.{id}";
                var url = BuildUrl(tableName, filter);
                _logger.LogDebug($"GET {tableName} by ID: {id}", "SupabaseConnector");

                var response = await _http.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"GET {tableName} by ID {id} returned {response.StatusCode}", "SupabaseConnector");
                    return default;
                }

                var json = await response.Content.ReadAsStringAsync();
                var results = JsonSerializer.Deserialize<List<T>>(json, JsonOptions);
                return results?.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetByIdAsync<{typeof(T).Name}> from {tableName} failed", ex, "SupabaseConnector");
                return default;
            }
        }

        /// <summary>
        /// Insert a new record.
        /// </summary>
        public async Task<T?> InsertAsync<T>(string tableName, T data) where T : class
        {
            try
            {
                var url = $"{_supabaseUrl}/rest/v1/{tableName}";
                var json = JsonSerializer.Serialize(data, JsonOptions);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                _logger.LogDebug($"POST {tableName}: Inserting new record", "SupabaseConnector");

                var response = await _http.PostAsync(url, content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<List<T>>(responseJson, JsonOptions);

                _logger.LogInfo($"POST {tableName}: Record inserted successfully", "SupabaseConnector");
                return result?.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError($"InsertAsync<{typeof(T).Name}> into {tableName} failed", ex, "SupabaseConnector");
                return default;
            }
        }

        /// <summary>
        /// Update an existing record.
        /// </summary>
        public async Task<T?> UpdateAsync<T>(string tableName, Guid id, T data) where T : class
        {
            try
            {
                var url = $"{_supabaseUrl}/rest/v1/{tableName}?id=eq.{id}";
                var json = JsonSerializer.Serialize(data, JsonOptions);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                _logger.LogDebug($"PATCH {tableName} ID {id}: Updating record", "SupabaseConnector");

                var response = await _http.PatchAsync(url, content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<List<T>>(responseJson, JsonOptions);

                _logger.LogInfo($"PATCH {tableName}: Record updated successfully", "SupabaseConnector");
                return result?.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError($"UpdateAsync<{typeof(T).Name}> in {tableName} failed", ex, "SupabaseConnector");
                return default;
            }
        }

        /// <summary>
        /// Delete a record by ID.
        /// </summary>
        public async Task<bool> DeleteAsync(string tableName, Guid id)
        {
            try
            {
                var url = $"{_supabaseUrl}/rest/v1/{tableName}?id=eq.{id}";
                _logger.LogDebug($"DELETE {tableName} ID {id}", "SupabaseConnector");

                var response = await _http.DeleteAsync(url);
                var success = response.IsSuccessStatusCode;

                if (success)
                    _logger.LogInfo($"DELETE {tableName}: Record deleted successfully", "SupabaseConnector");
                else
                    _logger.LogWarning($"DELETE {tableName} returned {response.StatusCode}", "SupabaseConnector");

                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DeleteAsync from {tableName} failed", ex, "SupabaseConnector");
                return false;
            }
        }

        /// <summary>
        /// Build a Supabase REST API URL with optional filtering and ordering.
        /// </summary>
        private string BuildUrl(string tableName, string? filter = null, string? order = null)
        {
            var url = $"{_supabaseUrl}/rest/v1/{tableName}";
            var queryParams = new List<string>();

            if (!string.IsNullOrEmpty(filter))
                queryParams.Add(filter);

            if (!string.IsNullOrEmpty(order))
                queryParams.Add(order);

            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            return url;
        }

        /// <summary>
        /// Execute a custom query with full control over the URL.
        /// </summary>
        public async Task<List<T>> QueryAsync<T>(string customQuery)
        {
            try
            {
                var url = $"{_supabaseUrl}/rest/v1/{customQuery}";
                var response = await _http.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<List<T>>(json, JsonOptions);
                return result ?? new List<T>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SupabaseConnector] QueryAsync<{typeof(T).Name}> error: {ex.Message}");
                return new List<T>();
            }
        }
    }
}
