//https://www.youtube.com/watch?v=De0lv9T9e2U
//https://www.youtube.com/watch?v=QmcxvDTEhNk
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

namespace Application.Features.Clientes.Commands.CreateClienteCommand
{
    // Comando para crear un nuevo cliente
    // Define las propiedades necesarias para crear un cliente
    public class CreateClienteCommand : IRequest<Response<int>>
    {
        public String? Nombre { get; set; }
        public String? Apellidos { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public String? Telefono { get; set; }
        public String? Email { get; set; }
        public String? Direccion { get; set; }
    }

    // Manejador del comando para crear un nuevo cliente
    /// Aquí es donde se implementa la lógica para manejar la creación del cliente    
    public class CreateClienteCommandHandler : IRequestHandler<CreateClienteCommand, Response<int>>
    {
        private readonly IRepositoryAsync<Cliente> _repositoryAsync;
        private readonly IMapper _mapper;

        public CreateClienteCommandHandler(IRepositoryAsync<Cliente> repositoryAsync, IMapper mapper)
        {
            _repositoryAsync = repositoryAsync;
            _mapper = mapper;
        }

        public async Task<Response<int>> Handle(CreateClienteCommand request, CancellationToken cancellationToken)
        {
           var nuevoRegistro = _mapper.Map<Cliente>(request);
           var data = await _repositoryAsync.AddAsync(nuevoRegistro);

           return new Response<int>(data.Id);
        }
    }

}
