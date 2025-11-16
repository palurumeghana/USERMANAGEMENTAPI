using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System.Text;


namespace UserManagementAPI.Middlewares
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // 🔹 Log request info
            Console.WriteLine($"➡️ Incoming Request: {context.Request.Method} {context.Request.Path}");

            // Capture the original response body
            var originalBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            // Continue to next middleware or controller
            await _next(context);

            // 🔹 Read and log response
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
            context.Response.Body.Seek(0, SeekOrigin.Begin);

            Console.WriteLine($"⬅️ Outgoing Response: {context.Response.StatusCode}");
            if (!string.IsNullOrWhiteSpace(responseText))
            {
                Console.WriteLine($"📦 Response Body: {responseText}");
            }

            // Copy the response back to the client
            await responseBody.CopyToAsync(originalBodyStream);
        }
    }
}
