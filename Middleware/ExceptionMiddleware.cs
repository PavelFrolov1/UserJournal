using System.Text;
using System.Text.Json;
using UserJournal.DTO;
using UserJournal.Exceptions;
using UserJournal.Services;

namespace UserJournal.Middleware;

/// <summary>
/// Catches all unhandled exceptions, persists them to the journal and
/// returns a structured JSON error response.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ExceptionMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ExceptionMiddleware(
        RequestDelegate next,
        IServiceScopeFactory scopeFactory,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _scopeFactory = scopeFactory;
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        string queryParams = CollectParameters(context);
        long eventId;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var journal = scope.ServiceProvider.GetRequiredService<JournalService>();
            eventId = await journal.LogAsync(ex, queryParams);
        }
        catch (Exception journalEx)
        {
            _logger.LogError(journalEx, "Failed to write to the exception journal.");
            eventId = DateTime.UtcNow.Ticks;
        }

        var eventIdStr = eventId.ToString();
        ErrorResponse response;

        if (ex is SecureException secure)
        {
            response = new ErrorResponse(
                Type: secure.TypeName,
                Id: eventIdStr,
                Data: new ErrorData(secure.Message));
        }
        else
        {
            _logger.LogError(ex, "Unhandled exception (EventId={EventId})", eventIdStr);

            response = new ErrorResponse(
                Type: "Exception",
                Id: eventIdStr,
                Data: new ErrorData($"Internal server error ID = {eventIdStr}"));
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response, JsonOpts),
            Encoding.UTF8);
    }

    private static string CollectParameters(HttpContext context)
    {
        var sb = new StringBuilder();
        sb.Append("PATH=").AppendLine(context.Request.Path);

        foreach (var (k, v) in context.Request.Query)
        {
            sb.Append($"QUERY[{k}]=").AppendLine(v.ToString());
        }

        if (context.Items.TryGetValue("RequestBody", out var body) && body is string bodyStr)
        {
            sb.Append("BODY=").AppendLine(bodyStr);
        }

        return sb.ToString();
    }
}
