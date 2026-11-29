using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;
using System.Net;

namespace SulyEcom.API.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        private readonly IServiceProvider _serviceProvider;

        public ValidationFilter(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var argument in context.ActionArguments.Values)
            {
                if (argument == null) continue;

                var argumentType = argument.GetType();
                var validatorType = typeof(IValidator<>).MakeGenericType(argumentType);
                var validator = _serviceProvider.GetService(validatorType) as IValidator;

                if (validator != null)
                {
                    var validationContext = new ValidationContext<object>(argument);
                    var result = await validator.ValidateAsync(validationContext);

                    if (!result.IsValid)
                    {
                        var errors = result.Errors.Select(e => new
                        {
                            Field = e.PropertyName,
                            Error = e.ErrorMessage
                        }).ToList();

                        IBaseResult response = BaseResult<object>.Fail(errors, "Validasyon hatası", HttpStatusCode.BadRequest);
                        context.Result = new ObjectResult(response)
                        {
                            StatusCode = (int)StatusCodes.Status400BadRequest
                        };
                        return;
                    }
                }
            }

            await next();
        }
    }
}
