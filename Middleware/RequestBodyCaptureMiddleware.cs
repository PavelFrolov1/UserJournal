namespace UserJournal.Middleware;

/// <summary>
/// Enables request body buffering so the exception middleware can read it.
/// </summary>
public class RequestBodyCaptureMiddleware
{
    private readonly RequestDelegate _next;

    public RequestBodyCaptureMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        context.Request.EnableBuffering();

        if (context.Request.ContentLength > 0)
        {
            using var reader = new StreamReader(
                context.Request.Body,
                leaveOpen: true);

            string body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (body.Length > 4096)
                body = body[..4096] + "...[truncated]";

            context.Items["RequestBody"] = body;
        }

        await _next(context);
    }
}
