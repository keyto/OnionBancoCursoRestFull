//https://www.youtube.com/watch?v=W6QHKKTDqJw
using Ardalis.Specification;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Specifications
{
    public  class PagedClientesSpecification : Specification<Cliente>
    {
        public PagedClientesSpecification(int pageSize, int pageNumber, String Nombre, String Apellido)
        {
            Query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            if (String.IsNullOrEmpty(Nombre))            
                Query.Search(x => x.Nombre, "%" + Nombre + "%");

            if (String.IsNullOrEmpty(Apellido))
                Query.Search(x => x.Apellidos, "%" + Apellido + "%");

        }
    }
}


