using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientSideManagment
{
    public class Result<T>
    {
        public enum enErrorCode { None, NotFound, ValidationFailed, Conflict, TokenExpired, Forbidden , Unauthorized, ServerError }

        public bool Success { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }
        public enErrorCode? ErrorCode { get; set; }

        //Result()
        //{ }



    }

}
