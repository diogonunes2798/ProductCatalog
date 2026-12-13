using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ProductCatalog.Api.Common;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // O cliente desistiu do pedido: não é um erro da API.
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation("Request was canceled by the client.");
            httpContext.Response.StatusCode = 499; // não-standard, usado pelo nginx
            return true;
        }

        // Mesmo id que o cliente vê no campo "traceId" do ProblemDetails.
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        var (status, title) = exception switch
        {
            BadHttpRequestException bad => (bad.StatusCode, "Bad request"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };

        if (status >= 500)
            logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", traceId);
        else
            logger.LogWarning(exception, "Request failed with {Status}. TraceId: {TraceId}", status, traceId);

        httpContext.Response.StatusCode = status;

        // Sem exception.Message no corpo: nunca expor detalhes internos ao cliente.
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails { Status = status, Title = title }
        });
    }
}