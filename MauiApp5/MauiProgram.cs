using Microsoft.Maui.Hosting;
using System.IO;

namespace MauiApp5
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

            builder.Services.AddSingleton<DatabaseService>(provider =>
            {
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "contacts.db3");
                return new DatabaseService(dbPath);
            });

            return builder.Build();
        }
    }
}