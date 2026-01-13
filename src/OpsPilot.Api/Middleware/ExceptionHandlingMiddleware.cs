using System.Net;
using System.Text.Json;

namespace OpsPilot.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
  private readonly RequestDelegate _next;
  private readonly ILogger<ExceptionHandlingMiddleware> _logger;

  public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
  {
    _next = next;
    _logger = logger;
  }

  public async Task Invoke(HttpContext context)
  {
    try
    {
      await _next(context);
    }
    catch (Exception ex)
    {
      var correlationId = context.Response.Headers["X-Correlation-Id"].FirstOrDefault();

      _logger.LogError(ex,
        "Unhandled exception. CorrelationId={CorrelationId} Path={Path}",
        correlationId,
        context.Request.Path);

      await WriteError(context, ex);
    }
  }

  private static Task WriteError(HttpContext context, Exception ex)
  {
    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
    context.Response.ContentType = "application/json";

    var payload = new
    {
      error = "internal_error",
      message = "An unexpected error occurred.",
      traceId = context.TraceIdentifier
    };

    return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
  }
}
