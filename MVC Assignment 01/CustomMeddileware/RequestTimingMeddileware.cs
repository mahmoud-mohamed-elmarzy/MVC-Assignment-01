using System.Diagnostics;

namespace MVC_Assignment_01.CustomMeddileware
{
    public class RequestTimingMeddileware
    {
        private readonly RequestDelegate _next;
        public RequestTimingMeddileware(RequestDelegate next)
        {
            _next = next;

        }
        public async Task InvokeAsync(HttpContext context)
        {
            var watch=Stopwatch.StartNew();
            await _next.Invoke(context);
            watch.Stop();
            Console.WriteLine($"{context.Request.Path}-{watch.ElapsedMilliseconds}");
        }
    }
}
