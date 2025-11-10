//https://www.youtube.com/watch?v=oiVpLgQIHY8
using Application.DTOs;
using Application.Interfaces;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Clientes.Queries.GetClienteById
{
    public class GetClienteByIdQuery : IRequest<Response<ClienteDto>>
    {
        public int Id{ get; set; }        
    }

    public class GetClienteByIdQueryHandler : IRequestHandler<GetClienteByIdQuery, Response<ClienteDto>>
    {
        private readonly IRepositoryAsync<Cliente> _repositoryAsync;
        private readonly IMapper _mapper;

        public GetClienteByIdQueryHandler(IRepositoryAsync<Cliente> repositoryAsync, IMapper mapper)
        {
            _repositoryAsync = repositoryAsync;
            _mapper = mapper;
        }

        public async Task<Response<ClienteDto>> Handle(GetClienteByIdQuery request, CancellationToken cancellationToken)
        {
            // recupero el cliente de BD
            var cliente = await _repositoryAsync.GetByIdAsync(request.Id);

            if (cliente == null)
                throw new KeyNotFoundException($"Cliente con id {request.Id} no encontrado");

            // lo convierto a DTO
            var dto = _mapper.Map<ClienteDto>(cliente);
            // Lo devuelvo en el Response
            return new Response<ClienteDto>(dto);
        }
    }


}
