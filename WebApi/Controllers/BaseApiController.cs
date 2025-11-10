//https://www.youtube.com/watch?v=QmcxvDTEhNk
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    /// <summary>
    /// Este controlador base proporciona una implementación común para otros controladores de la API.
    /// sirve para poder utilizar el patrón Mediator con su inyección de dependencias
    /// en los controladores que hereden de esta clase base.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        
        private IMediator _mediator;

        // esto se hace para implementar el patrón Mediator en los controladores de la API
        // funciona como un punto central para enviar solicitudes
        // y recibir respuestas sin acoplar directamente los controladores a los manejadores específicos.
        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetService<IMediator>();

 
    }
}
