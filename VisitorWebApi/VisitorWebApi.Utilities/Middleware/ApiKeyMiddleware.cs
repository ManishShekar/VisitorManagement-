using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace VisitorWebApi.Utilities.Middleware
{
    /// <summary>
    /// Middleware that intercept requests to validate the X-API-TOKEN header against the configured api settings.
    /// </summary>
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string? _expectedApiToken;
        private const string ApiKeyHeaderName = "X-API-TOKEN";

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _expectedApiToken = configuration["ApiSettings:Token"];
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var requestPath = context.Request.Path.Value;

            if (requestPath != null && requestPath.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedTokenValues))
            {
                context.Response.StatusCode = 401;
                context.Response.ContentType = "text/plain";
                await context.Response.WriteAsync("API Token is missing.");
                return;
            }

            var extractedToken = extractedTokenValues.ToString();

            if (string.IsNullOrEmpty(_expectedApiToken) || !_expectedApiToken.Equals(extractedToken, StringComparison.Ordinal))
            {
                context.Response.StatusCode = 401;
                context.Response.ContentType = "text/plain";
                await context.Response.WriteAsync("Unauthorized access. Invalid API Token.");
                return;
            }

            await _next(context);
        }
    }
}
