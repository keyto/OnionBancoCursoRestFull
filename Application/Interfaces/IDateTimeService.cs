//https://www.youtube.com/watch?v=SQ3mJhUDgFY
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    // se usara para poder actualizar las propiedades de Created, Modified, etc. de las entidades que hereden de AuditableBaseEntity
    public  interface IDateTimeService
    {
        public DateTime NowUtc { get; }    

    }
}
