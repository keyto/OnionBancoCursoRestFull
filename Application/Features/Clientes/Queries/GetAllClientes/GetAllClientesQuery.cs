// https://www.youtube.com/watch?v=W6QHKKTDqJw
// redis : https://www.youtube.com/watch?v=t9XyhYbU1N8

using Application.DTOs;
using Application.Features.Clientes.Queries.GetClienteById;
using Application.Interfaces;
using Application.Parameters;
using Application.Specifications;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace Application.Features.Clientes.Queries.GetAllClientes
{
    /// <summary>
    /// Clase para representar la consulta de obtención de todos los clientes.
    /// devuelve una lista de objetos ClienteDto.
    /// el IRequest es parte de la biblioteca MediatR y se utiliza para definir una solicitud que será manejada por un manejador correspondiente.
    /// </summary>
    public class GetAllClientesQuery : IRequest<PageResponse<List<ClienteDto>>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
    }

    public class GetAllClientesQueryHandler : IRequestHandler<GetAllClientesQuery, PageResponse<List<ClienteDto>>>
    {
        // El manejador de la consulta se implementará aquí
        private readonly IRepositoryAsync<Cliente> _repositoryAsync;
        private readonly IMapper _mapper;
        private readonly IDistributedCache _distributedCache;       // inyección de caché distribuida Redis
        
        public GetAllClientesQueryHandler(IRepositoryAsync<Cliente> repositoryAsync, IMapper mapper, IDistributedCache distributedCache)
        {
            _repositoryAsync = repositoryAsync;
            _mapper = mapper;
            _distributedCache = distributedCache;
        }

        public async Task<PageResponse<List<ClienteDto>>> Handle(GetAllClientesQuery request, CancellationToken cancellationToken)
        {

            // https://www.youtube.com/watch?v=t9XyhYbU1N8
            var cacheKey = $"ListadoClientes_{request.PageSize}_{request.PageNumber}_{request.Nombre}_{request.Apellido}";                                      // clave de caché para el listado de clientes
            string serializedListadoClientes;                                       // variable para almacenar la lista serializada
            var listadoClientes = new List<Cliente>();                              // variable para almacenar la lista de clientes
            var redisListadoClientes = await _distributedCache.GetAsync(cacheKey);  // intenta obtener la lista de clientes desde Redis

            if (redisListadoClientes != null)
            {
                // si existe en caché, deserializa y devuelve la lista de clientes desde Redis
                serializedListadoClientes = Encoding.UTF8.GetString(redisListadoClientes);
                listadoClientes = JsonConvert.DeserializeObject<List<Cliente>>(serializedListadoClientes);
            }
            else
            {
                // si no existe en caché, consulta la base de datos y almacena el resultado en Redis
                // devuelve la lista de clientes paginada
                // especificada en la clase PagedClientesSpecification
                listadoClientes = await _repositoryAsync.ListAsync(new PagedClientesSpecification(request.PageSize, request.PageNumber, request.Nombre, request.Apellido));
                serializedListadoClientes = JsonConvert.SerializeObject(listadoClientes);
                redisListadoClientes = Encoding.UTF8.GetBytes(serializedListadoClientes);

                // configura las opciones de caché (tiempo de expiración)
                var options = new DistributedCacheEntryOptions()
                    .SetAbsoluteExpiration(DateTime.Now.AddMinutes(10))   // expira en 10 minutos
                    .SetSlidingExpiration(TimeSpan.FromMinutes(2));       // si se accede en 2 minutos, extiende el tiempo de expiración otros 2 minutos

                // guarda en caché la lista de clientes
                await _distributedCache.SetAsync(cacheKey, redisListadoClientes, options);
            }


            // mapeo de entidades a DTOs
            var clientesDto = _mapper.Map<List<ClienteDto>>(listadoClientes);

            // devolvemos un PageResponse con la lista de DTOs
            return new PageResponse<List<ClienteDto>>(clientesDto, request.PageNumber, request.PageSize);
        }
    }

}


 