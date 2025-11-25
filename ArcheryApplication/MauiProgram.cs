using ArcheryApplication.Models;
using ArcheryApplication.Services;
using ArcheryApplication.ViewModels;
using ArcheryApplication.Views;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;

namespace ArcheryApplication
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            SQLitePCL.Batteries_V2.Init();

            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });



#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Services
            builder.Services.AddSingleton<DatabaseServices>();

            // ViewModels
            builder.Services.AddTransient<BowsViewModel>();
            builder.Services.AddTransient<EditBowViewModel>();
            builder.Services.AddTransient<BowDetailsViewModel>();
            builder.Services.AddTransient<TrainingsViewModel>();
            builder.Services.AddTransient<CreateTrainingViewModel>();
            builder.Services.AddTransient<TrainingDetailsViewModel>();
            builder.Services.AddTransient<RoundViewModel>();


            // Page
            builder.Services.AddTransient<BowsPage>();
            builder.Services.AddTransient<EditBowPage>();
            builder.Services.AddTransient<BowDetailsPage>();
            builder.Services.AddTransient<TrainingsPage>();
            builder.Services.AddTransient<CreateTrainingPage>();
            builder.Services.AddTransient<TrainingDetailsPage>();
            builder.Services.AddTransient<RoundPage>();

            var app = builder.Build();

            
            var db = app.Services.GetService<DatabaseServices>();
            db.Init();

            return app;
        }
    }
}

