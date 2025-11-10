//https://www.youtube.com/watch?v=CMAZx093AUQ
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddApiVersioningExtension(this IServiceCollection services)
        {
            services.AddApiVersioning(config =>
            {
                config.DefaultApiVersion = new ApiVersion(1, 0);        // Establece la versión predeterminada de la API a 1.0
                config.AssumeDefaultVersionWhenUnspecified = true;      // Asuma por defecto la version  1 si no se especifica
                config.ReportApiVersions = true;                        // Reporta las versiones disponibles en los encabezados de respuesta

            });
        }
    }
}
