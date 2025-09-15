using Assignment_11._1.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Assignment_11._1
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
#if DEBUG
            builder.Logging.AddDebug();
#endif

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "books.db");

            // Register EF Core with a DBContextFactory
            builder.Services.AddDbContextFactory<AppDbContext>(opt => 
                opt.UseSqlite($"Data Source={dbPath}"));

            // Register the repository
            builder.Services.AddSingleton<IBookRepository, BookRepository>();
            builder.Services.AddSingleton<Assignment_11._1.Views.BooksPage>();

            var app = builder.Build();

            // creates database on bootup
            using (var scope = app.Services.CreateScope())
            {
                var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
                DbInitializer.EnsureCreatedAndSeedAsync(factory).GetAwaiter().GetResult();
            }

            return app;
        }
    }
}
