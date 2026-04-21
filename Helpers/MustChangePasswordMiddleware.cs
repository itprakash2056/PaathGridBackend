namespace PaathGridSelfBackend.Helpers
{
    public class MustChangePasswordMiddleware
    {
        private readonly RequestDelegate _next;

        private static readonly string[] _exemptPaths =
        {
            "/api/auth/login",
            "/api/auth/change-password",
            "/api/auth/forgot-password",
            "/api/auth/reset-password",
            "/api/auth/me",
            "/swagger",
            "/favicon"
        };

        public MustChangePasswordMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";
            var isExempt = _exemptPaths.Any(p => path.StartsWith(p));

            if (!isExempt && context.User.Identity?.IsAuthenticated == true)
            {
                var mustChange = context.User.FindFirst("mustChange")?.Value;

                if (string.Equals(mustChange, "True", StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.StatusCode = 403;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(
                        "{\"success\":false,\"message\":\"You must change your password before continuing.\",\"mustChangePassword\":true}");
                    return;
                }
            }

            await _next(context);
        }
    }
}