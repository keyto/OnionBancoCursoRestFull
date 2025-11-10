//https://www.youtube.com/watch?v=QmcxvDTEhNk
using Application.Features.Clientes.Commands.CreateClienteCommand;
using Application.Features.Clientes.Commands.DeleteClienteCommand;
using Application.Features.Clientes.Commands.UpdateClienteCommand;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using Application.Features.Clientes.Queries.GetClienteById;
using Application.Features.Clientes.Queries.GetAllClientes;

namespace WebApi.Controllers.v1
{
    [ApiVersion("1.0")]
    public class ClientesController : BaseApiController
    {

        // GET api/<controller>/5
        [HttpGet("{Id}")]
        public async Task<IActionResult> Get(int Id)
        {
            // envia la consulta al Mediator para que sea manejada por el manejador correspondiente
            var result = await Mediator.Send(new GetClienteByIdQuery { Id = Id });

            // devuelve una respuesta HTTP 200 OK con el resultado de la consulta
            return Ok(result);
        }


        // GET api/<controller>/5
        [HttpGet()]
        public async Task<IActionResult> GetAllClientesQuery([FromQuery] GetAllClientesParameters filter)
        {
            // envia la consulta al Mediator para que sea manejada por el manejador correspondiente
            var result = await Mediator.Send(new GetAllClientesQuery {
                PageNumber = filter.PageNumber, 
                PageSize = filter.PageSize ,
                Nombre = filter.Nombre,
                Apellido = filter.Apellido
            });

            // devuelve una respuesta HTTP 200 OK con el resultado de la consulta
            return Ok(result);
        }



        // POST api/<controller>
        [HttpPost]
        public async Task<IActionResult> Post(CreateClienteCommand command)
        {
            // envia el comando al Mediator para que sea manejado por el manejador correspondiente
            var result = await Mediator.Send(command);

            // devuelve una respuesta HTTP 200 OK con el resultado del comando
            return Ok(result);
        }

        // PUT api/<controller>/5
        [HttpPut("{Id}")]
        public async Task<IActionResult> Put(int Id, UpdateClienteCommand command)
        {
            if (Id != command.Id)            
                return BadRequest("El Id del cliente no coincide con el Id de la ruta.");
            
            // envia el comando al Mediator para que sea manejado por el manejador correspondiente
            var result = await Mediator.Send(command);

            // devuelve una respuesta HTTP 200 OK con el resultado del comando
            return Ok(result);
        }


        // DELETE api/<controller>/5
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(int Id)
        {
      
            // envia el comando al Mediator para que sea manejado por el manejador correspondiente
            var result = await Mediator.Send(new DeleteClientCommand { Id = Id});

            // devuelve una respuesta HTTP 200 OK con el resultado del comando
            return Ok(result);
        }
    }
}
