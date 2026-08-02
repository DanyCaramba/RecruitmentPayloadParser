using System.Net;
using System.Text.Json;
using RecruitmentPayloadParser.Api.Exceptions;

namespace RecruitmentPayloadParser.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            LogException(context, ex);
            await HandleExceptionAsync(context, ex);
        }
    }

    private void LogException(HttpContext context, Exception exception)
    {
        var statusCode = GetStatusCode(exception);

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "An unhandled exception occurred while processing request {TraceId}", context.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning("Request {TraceId} failed with status {StatusCode}: {Message}", context.TraceIdentifier, (int)statusCode, exception.Message);
        }
    }

    private static HttpStatusCode GetStatusCode(Exception exception) => exception switch
    {
        InvalidBase64Exception => HttpStatusCode.BadRequest,
        UnsupportedContentTypeException => HttpStatusCode.BadRequest,
        ParsingException => HttpStatusCode.UnprocessableEntity,
        AppException => HttpStatusCode.BadRequest,
        _ => HttpStatusCode.InternalServerError
    };

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = GetStatusCode(exception);

        var message = statusCode == HttpStatusCode.InternalServerError
            ? "An unexpected error occurred."
            : exception.Message;

        var response = new
        {
            error = message,
            status = (int)statusCode,
            timestamp = DateTime.UtcNow
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}

