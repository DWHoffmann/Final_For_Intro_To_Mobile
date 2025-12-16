using Microsoft.Extensions.Logging;
using game_for_final.m2.Services;
using game_for_final.m2.Shared.Models;
using game_for_final.m2.Shared.Services;
using game_for_final.m2.Shared.ViewModels;
using System;
using System.IO;

namespace game_for_final.m2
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
                });

            // OPTIONAL platform service (keep or remove as needed)
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            // Enable Blazor inside MAUI
            builder.Services.AddMauiBlazorWebView();

            // -------------------------
            // Dependency Injection Setup
            // -------------------------

            // Shared game state (player name, score, etc.)
            builder.Services.AddSingleton<GameState>();

            // JSON score storage service (store in platform-safe LocalApplicationData)
            string appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
            builder.Services.AddSingleton<ScoreService>(sp => new ScoreService(appDataFolder));

            // ViewModels (created new per page)
            builder.Services.AddTransient<StartViewModel>();
            builder.Services.AddTransient<GameViewModel>();
            builder.Services.AddTransient<GameOverViewModel>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
