using System.Net;

namespace SulyEcom.Application.Interfaces.Base
{
    public interface IBaseResult<T> : IBaseResult where T : class
    {
        public T? Results { get; set; }
    }
    public interface IBaseResult
    {
        public bool Statu { get; set; }
        public HttpStatusCode StatuCode { get; set; }
        public string? Message { get; set; }
    }
}
