//https://www.youtube.com/watch?v=eM1KBlGm6uE

using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Behaviours
{
    /// <summary>
    /// Crear una clase que canaliza las validaciones de las Request 
    /// gracias a MediatR y FluentValidation.
    /// Es necesario registrar esta clase en el contenedor de inyección de dependencias
    /// y para que se ejecuten las validaciones definidas en los validadores correspondientes (fluentValidaotrs).
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TResponse"></typeparam>
    public class ValidationBehaviours<TRequest, TResponse>
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {

        // para guardar las instancias de los validadores
        private readonly IEnumerable<IValidator<TRequest>> _validators;
        public ValidationBehaviours(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
                                        TRequest request, 
                                        RequestHandlerDelegate<TResponse> next, 
                                        CancellationToken cancellationToken)
        {
            if(_validators.Any())
            {
                // crear el contexto de validacion 
                var context = new FluentValidation.ValidationContext<TRequest>(request);
                // ejecutar todos los validadores de manera asincrona 
                var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
                // obtener los errores de validacion 
                var failures = validationResults
                                    .Where(r => r.Errors.Any())
                                    .SelectMany(r => r.Errors)
                                    .ToList();
                if (failures.Count != 0)
                {
                    throw new Exceptions.ValidationException(failures.Select(f => f.ErrorMessage));
                }
            }

            return await next();
        }
    }
}
