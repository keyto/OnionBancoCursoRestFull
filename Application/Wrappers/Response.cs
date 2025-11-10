//https://www.youtube.com/watch?v=De0lv9T9e2U

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Wrappers
{
    public class Response<T>
    {        
      
        public bool Success { get; set; }
              
        public string Message { get; set; }
        public List<string> Errors { get; set; }
        public T? Data { get; set; }
        public Response(){
          
        }
        public Response(string message) {
            Success = false;
            Message = message;
            Errors = new List<string>();
        }

        public Response(T data, string message ="")
        {
            Data = data;
            Success = true;
            Message = message;
            Errors = new List<string>();
        }
    }
}
