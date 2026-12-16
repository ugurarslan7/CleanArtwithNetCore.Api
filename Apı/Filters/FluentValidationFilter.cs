using Application;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Apı.Filters
{
    /// <summary>
    /// Model binding hatalarını ve action parametreleri için kayıtlı FluentValidation
    /// doğrulayıcılarını çalıştırır; hata varsa ServiceResult formatında 400 döner.
    /// (Kullanımdan kalkan FluentValidation.AspNetCore otomatik doğrulamasının yerine.)
    /// </summary>
    public class FluentValidationFilter(IServiceProvider serviceProvider) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var errors = context.ModelState.Values
                .SelectMany(p => p.Errors)
                .Select(p => p.ErrorMessage)
                .ToList();

            foreach (var argument in context.ActionArguments.Values)
            {
                if (argument is null)
                {
                    continue;
                }

                var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());

                if (serviceProvider.GetService(validatorType) is not IValidator validator)
                {
                    continue;
                }

                var validationContext = new ValidationContext<object>(argument);
                var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

                errors.AddRange(result.Errors.Select(e => e.ErrorMessage));
            }

            if (errors.Count > 0)
            {
                context.Result = new BadRequestObjectResult(ServiceResult.Fail(errors));
                return;
            }

            await next();
        }
    }
}
