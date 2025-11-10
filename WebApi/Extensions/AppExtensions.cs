//https://www.youtube.com/watch?v=Kg97m2m4SIE

namespace WebApi.Extensions
{
    public static class AppExtensions
    {
        /// <summary>
        /// esta clase extiende IApplicationBuilder para agregar el middleware de manejo de errores personalizado
        /// para poder extenderlo en el pipeline de solicitudes HTTP
        /// en el archivo Program.cs
        /// </summary>
        /// <param name="app"></param>
        public static void UseErrorHandlerMiddleware(this IApplicationBuilder app)
        {
            // agrega el middleware personalizado al pipeline de solicitudes HTTP, clase ErrorHandlerMiddleware
            app.UseMiddleware<Middlewares.ErrorHandlerMiddleware>();
        }
    }
}
