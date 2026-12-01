using System.Diagnostics;

namespace ParcelTrack.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Create a short request ID
            string requestId = Guid.NewGuid()
                .ToString("N").Substring(0, 8);

            // Add the ID before the response starts
            context.Response.Headers["X-Request-Id"] = requestId;

            var stopwatch = Stopwatch.StartNew();

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                // Log the request after it finishes
                Console.WriteLine(
                    $"[{requestId}] " +
                    $"{context.Request.Method} " +
                    $"{context.Request.Path} -> " +
                    $"{context.Response.StatusCode} in " +
                    $"{stopwatch.ElapsedMilliseconds} ms");
            }
        }
    }
}