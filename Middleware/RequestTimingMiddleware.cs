using System.Diagnostics;

namespace G_ASP_NET_80_MVC.Middleware
{
    public class RequestTimingMiddleware
    {
        private RequestDelegate _next;

        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            Console.WriteLine("Request incoming");
            await _next(context);
            stopwatch.Stop();
            Console.WriteLine($"Response outgoing - Time taken: {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
