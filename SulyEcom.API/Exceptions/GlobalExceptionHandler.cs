using Microsoft.AspNetCore.Diagnostics;
using SulyEcom.Application.DTO.Base;
using System.Net;

namespace SulyEcom.API.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var response = BaseResult.Fail(exception.InnerException is not null ? exception.InnerException.ToString() : exception.Message, HttpStatusCode.BadGateway);

            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = (int)HttpStatusCode.BadGateway;

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken: cancellationToken);

            return true;
        }
    }
}
