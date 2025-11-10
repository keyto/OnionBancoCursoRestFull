//https://www.youtube.com/watch?v=Kg97m2m4SIE
using Application.Wrappers;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Text.Json;
using System.Threading.RateLimiting;

namespace WebApi.Middlewares
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        // intercepta las excepciones no controladas
        // del pipeline de solicitudes HTTP
        // es decir, si alguna parte del pipeline lanza una excepción no controlada entra aquí
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {

                var response = context.Response;    
                response.ContentType = "application/json";
                var responseModel = new Response<string>() { Success = false, Message = error?.Message };
                
                switch (error)
                {   // custon application errors
                    case Application.Exceptions.ApiException e:
                        response.StatusCode = (int)StatusCodes.Status400BadRequest;
                        break;
                    // custon application errors
                    case Application.Exceptions.ValidationException e:
                        response.StatusCode = (int)StatusCodes.Status400BadRequest;
                        responseModel.Errors = e.Errores;
                        break;
                    // not found error
                    case KeyNotFoundException e:
                        response.StatusCode = (int)StatusCodes.Status404NotFound;
                        break;
                    default:
                        response.StatusCode = (int)StatusCodes.Status500InternalServerError;
                        break;
                }

                var result = JsonSerializer.Serialize(responseModel);
                await response.WriteAsync(result);
            }
        }
    }
}
