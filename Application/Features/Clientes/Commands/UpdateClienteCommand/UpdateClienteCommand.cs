//https://www.youtube.com/watch?v=TTSrUziOdyk
using Application.Exceptions;
using Application.Interfaces;
using Application.Wrappers;
using AutoMapper.Execution;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Clientes.Commands.UpdateClienteCommand
{    
     public class UpdateClienteCommand : IRequest<Response<int>>
    {
        public int Id{ get; set; }
        public String? Nombre { get; set; }
        public String? Apellidos { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public String? Telefono { get; set; }
        public String? Email { get; set; }
        public String? Direccion { get; set; }
    }

    public class UpdateClienteCommandHandler : IRequestHandler<UpdateClienteCommand, Response<int>>
    {
        private readonly IRepositoryAsync<Cliente> _repositoryAsync;

        public UpdateClienteCommandHandler(IRepositoryAsync<Cliente> repositoryAsync)
        {
            _repositoryAsync = repositoryAsync;
        }

        public async Task<Response<int>> Handle(UpdateClienteCommand request, CancellationToken cancellationToken)
        {
            
            var cliente = await _repositoryAsync.GetByIdAsync(request.Id);

            if (cliente == null)
            {
                throw new KeyNotFoundException($"Cliente con Id {request.Id} no encontrado.");
            }

            // No se usa el automapper en el update porque el Entity Framework no detecta los cambios
            // y fallaría el update. Por eso se asignan los valores manualmente.
            await _repositoryAsync.UpdateAsync(new Cliente
            {
                Id = request.Id,
                Nombre = request.Nombre,
                Apellidos = request.Apellidos,
                FechaNacimiento = request.FechaNacimiento,
                Telefono = request.Telefono,
                Email = request.Email,
                Direccion = request.Direccion
            });

            return new Response<int>(cliente.Id, "Cliente actualizado exitosamente.");
        }
    }
}
