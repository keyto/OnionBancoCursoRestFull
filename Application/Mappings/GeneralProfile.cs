//https://www.youtube.com/watch?v=QmcxvDTEhNk
using Application.DTOs;
using Application.Features.Clientes.Commands.CreateClienteCommand;
using Application.Features.Clientes.Queries.GetClienteById;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappings
{
    /// <summary>
    /// esta clase hereda de Profile de AutoMapper y se utiliza para definir las configuraciones de mapeo entre diferentes objetos en la aplicación.
    /// </summary>
    public class GeneralProfile : Profile
    {
        public GeneralProfile()
        {
            #region Dtos
            // Mapeo entre CreateClienteCommand y la entidad Cliente . origen CreateClienteCommand --> destino Cliente
            CreateMap<Cliente, ClienteDto>();
            #endregion

            #region Commands
            // Mapeo entre CreateClienteCommand y la entidad Cliente . origen CreateClienteCommand --> destino Cliente
            CreateMap<CreateClienteCommand, Cliente>();
            #endregion

        }
    }
}
