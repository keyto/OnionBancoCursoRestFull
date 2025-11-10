//https://www.youtube.com/watch?v=QL19ac0bo_Y 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Wrappers
{
    public class PageResponse<T> : Response<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        //public int TotalPages { get; set; }
        //public int TotalRecords { get; set; }
        //public PageResponse(T data, int pageNumber, int pageSize, int totalRecords)
        //    : base(data)
        //{
        //    PageNumber = pageNumber;
        //    PageSize = pageSize;
        //    TotalRecords = totalRecords;
        //    TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
        //}

        public PageResponse(T data, int pageNumber, int pageSize)
         : base(data)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;         
            
        }

    }
}
