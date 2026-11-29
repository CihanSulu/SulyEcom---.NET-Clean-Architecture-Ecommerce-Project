using SulyEcom.Application.Interfaces.Base;
using System.Net;

namespace SulyEcom.Application.DTO.Base
{
    public class BaseResult : IBaseResult
    {
        public bool Statu { get; set; }
        public HttpStatusCode StatuCode { get; set; }
        public string? Message { get; set; }

        public static BaseResult Success(string Message = "", HttpStatusCode StatuCode = HttpStatusCode.OK)
        {
            return new BaseResult()
            {
                Statu = true,
                Message = Message,
                StatuCode = StatuCode
            };
        }
        public static BaseResult Fail(string Message = "", HttpStatusCode StatuCode = HttpStatusCode.BadGateway)
        {
            return new BaseResult()
            {
                Statu = false,
                Message = Message,
                StatuCode = StatuCode
            };
        }
    }
    
    public class BaseResult<T> : BaseResult,IBaseResult<T> where T : class
    {
        public T? Results { get; set; }
        public static BaseResult<T> Success(T Data,string Message = "", HttpStatusCode StatuCode = HttpStatusCode.OK)
        {
            return new BaseResult<T>()
            {
                Statu = true,
                Message = Message,
                StatuCode = StatuCode,
                Results = Data
            };
        }
        public static BaseResult<T> Fail(T Data, string Message = "", HttpStatusCode StatuCode = HttpStatusCode.OK)
        {
            return new BaseResult<T>()
            {
                Statu = false,
                Message = Message,
                StatuCode = StatuCode,
                Results = Data
            };
        }
    }
}
