using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using CRUDMaui.Data;
using CRUDMaui.View;

namespace CRUDMaui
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

            // 1. Declaración de la variable para el servidor
            string server;

            // 2. Asignación del servidor según la plataforma
#if ANDROID
            server = "10.0.2.2"; // IP para el Emulador de Android
#else
            server = "LAPTOP-16UA4BCJ"; // Nombre exacto de tu servidor según tu SQL Server
#endif

            // 3. Configuración de la conexión a la base de datos (Autenticación de Windows)
            builder.Services.AddDbContext<appContext>(options =>
                options.UseSqlServer($"Server={server};Database=MauiDB;Trusted_Connection=True;TrustServerCertificate=True;"));

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // 4. Registro de Páginas para evitar el error NullReferenceException
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<ProductosPage>();
            builder.Services.AddTransient<EditProductPage>();
            builder.Services.AddTransient<ClientesPage>();
            builder.Services.AddTransient<EditClientePage>();

            return builder.Build();
        }
    }
}
