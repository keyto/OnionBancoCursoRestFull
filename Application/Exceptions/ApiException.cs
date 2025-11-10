//https://www.youtube.com/watch?v=Kg97m2m4SIE
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Exceptions
{
    /// <summary>
    /// está clase de excepción personalizada para errores generales de la API
    /// </summary>
    public class ApiException : Exception
    {
        public ApiException() : base() { }
        public ApiException(string message) : base(message) { }
        public ApiException(string message, params object[] args) : base(string.Format(CultureInfo.CurrentCulture, message,args)) { }
         
    }
}
