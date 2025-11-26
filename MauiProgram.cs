using Microsoft.Extensions.Logging;
using despensaf.ViewModel;
using despensaf.Views;

namespace despensaf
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

            // ------------------------------
            // REGISTRO DE VIEWMODELS Y VISTAS
            // ------------------------------
            builder.Services.AddSingleton<ProductosViewModel>();

            builder.Services.AddTransient<ProductosView>();
            builder.Services.AddTransient<ProductosListaView>();

            return builder.Build();
        }
    }
}
