using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Application.Common
{
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public int StatusCode { get; set; }  

        public static ServiceResult<T> Ok(T data, string message = "Success", int statusCode = 200) =>
            new ServiceResult<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = statusCode
            };

        public static ServiceResult<T> Fail(string message, int statusCode = 400) =>
            new ServiceResult<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode
            };
    }

}
