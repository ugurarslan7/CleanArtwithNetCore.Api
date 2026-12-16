using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Apı.ExceptionHandlers
{
    public class CriticalExceptionHandler(ILogger<CriticalExceptionHandler> logger) : IExceptionHandler
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is CriticalException)
            {
                logger.LogCritical(exception, "Kritik hata. TraceId: {TraceId}", httpContext.TraceIdentifier);
            }

            // Yanıtı GlobalExceptionHandler üretir.
            return ValueTask.FromResult(false);
        }
    }
}
