//https://www.youtube.com/watch?v=eM1KBlGm6uE

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Exceptions
{
    /// <summary>
    /// crear una clase de excepcion personalizada para los errores de validacion
    /// gracias a FluentValidation  
    /// 
    /// </summary>
    public class ValidationException :Exception
    {
        public List<string> Errores { get; }       

        public ValidationException(): base("Se han producido uno o más errores de validacione.")
        {
            Errores = new List<string>();
        }

        public ValidationException(IEnumerable<string> errors) : this()
        {
            foreach (var error in errors)
            {
                Errores.Add(error);
            }
        }
    }
}
