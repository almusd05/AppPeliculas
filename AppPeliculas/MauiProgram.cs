using AppPeliculas.Services;
using AppPeliculas.ViewModels;
using Microsoft.Extensions.Logging;

namespace AppPeliculas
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
            builder.Services.AddSingleton<PeliculasService>();
            builder.Services.AddTransient<PeliculasViewModel>();
            builder.Services.AddTransient<MainPage>();
#endif

            return builder.Build();
        }
    }
}
