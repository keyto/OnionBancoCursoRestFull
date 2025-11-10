//https://www.youtube.com/watch?v=fZCOdcELgAQ
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Clientes.Commands.CreateClienteCommand
{
    public class CreateClienteCommandValidator : AbstractValidator<CreateClienteCommand>
    {
        /// <summary>
        ///Esto se usa para validar los datos de entrada del comando CreateClienteCommand
        // asegurando que cumplan con ciertas reglas antes de que se procese la creación del cliente
        // los mensajes de error están en español y se reciben en el front-end
        /// </summary>
        public CreateClienteCommandValidator()
        {
            RuleFor(c => c.Nombre)
                .NotEmpty().WithMessage("El {PropertyName} es obligatorio.")
                .MaximumLength(50).WithMessage("El nombre no puede exceder los 50 caracteres.");
            RuleFor(c => c.Apellidos)
                .NotEmpty().WithMessage("Los {PropertyName} son obligatorios.")
                .MaximumLength(100).WithMessage("Los apellidos no pueden exceder los 100 caracteres.");
            RuleFor(c => c.FechaNacimiento)
                .LessThan(DateTime.Now).WithMessage("La fecha de nacimiento debe ser una fecha pasada.");
            RuleFor(c => c.Telefono)
                 .NotEmpty().WithMessage("El {PropertyName} es obligatorio.")
                .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("El número de teléfono no es válido.");                
            RuleFor(c => c.Email)
                .EmailAddress().WithMessage("El {PropertyName} no es válido.")
                .When(c => !string.IsNullOrEmpty(c.Email));
            RuleFor(c => c.Direccion)
                .MaximumLength(200).WithMessage("La {PropertyName} no puede exceder los 200 caracteres.")
                .When(c => !string.IsNullOrEmpty(c.Direccion));
        }
    }
}
