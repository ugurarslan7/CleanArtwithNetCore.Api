using Application;
using Microsoft.AspNetCore.Diagnostics;
using System.Net;

namespace Apı.ExceptionHandlers
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment environment) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(exception, "Beklenmeyen bir hata oluştu. TraceId: {TraceId}", httpContext.TraceIdentifier);

            // Ayrıntılar (SQL hataları vb.) yalnızca geliştirme ortamında istemciye gösterilir.
            var message = environment.IsDevelopment()
                ? exception.Message
                : $"Beklenmeyen bir hata oluştu. TraceId: {httpContext.TraceIdentifier}";

            var errorAsDto = ServiceResult.Fail(message, HttpStatusCode.InternalServerError);

            httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(errorAsDto, cancellationToken: cancellationToken);

            return true;
        }
    }
}
