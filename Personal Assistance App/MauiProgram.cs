using Microsoft.Extensions.Logging;
using Personal_Assistance_App;
using Personal_Assistance_App.Services;
using Personal_Assistance_App.Services.Interfaces;
using Personal_Assistance_App.Services.Logging;
using Personal_Assistance_App.Services.Supabase;

namespace Personal_Assistance_App
{

    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // ── Logging Service ─────────────────────────────────────────────────
            builder.Services.AddSingleton<ILogService, LogService>();

            // ── Supabase Configuration ──────────────────────────────────────────
            var supabaseUrl = "https://qsgxdfidhpoiifheeugz.supabase.co";
            var supabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InFzZ3hkZmlkaHBvaWlmaGVldWd6Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3ODA3NzQ3MDcsImV4cCI6MjA5NjM1MDcwN30.oL2xZdBLwzxx7rZxECBmW4zDGKMJSgRgTsNPCLLbwe0";

            // Register HttpClient as singleton
            builder.Services.AddSingleton<HttpClient>();

            // Register Supabase connector as singleton
            builder.Services.AddSingleton(sp => 
                new SupabaseConnector(
                    sp.GetRequiredService<HttpClient>(),
                    sp.GetRequiredService<ILogService>(),
                    supabaseUrl,
                    supabaseKey
                )
            );

            // ── Supabase services (Singleton = data persists across navigation) ──
            builder.Services.AddSingleton<ITaskService, SupabaseTaskService>();
            builder.Services.AddSingleton<IEventService, SupabaseEventService>();
            builder.Services.AddSingleton<ISubjectService, SupabaseSubjectService>();
            builder.Services.AddSingleton<IReminderService, SupabaseReminderService>();
            builder.Services.AddSingleton<IUserPreferencesService, SupabaseUserPreferencesService>();

            // Local storage for offline support
            builder.Services.AddSingleton<Personal_Assistance_App.Services.Local.ILocalStorageService, Personal_Assistance_App.Services.Local.LocalStorageService>();

            // Refresh service (header -> pages)
            builder.Services.AddSingleton<Personal_Assistance_App.Services.Common.IRefreshService, Personal_Assistance_App.Services.Common.RefreshService>();

            // ── Future integrations (uncomment + implement when ready)
            // builder.Services.AddSingleton<ILocalStorageService,    LocalStorageService>();
            // builder.Services.AddSingleton<INotificationService,    MauiNotificationService>();
            // builder.Services.AddSingleton<IGoogleCalendarService,  GoogleCalendarService>();

            return builder.Build();
        }
    }
}