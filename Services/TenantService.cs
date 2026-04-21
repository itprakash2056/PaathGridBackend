using PaathGridSelfBackend.Interfaces;

namespace PaathGridSelfBackend.Services
{
    public class TenantService : ITenantService
    {
        private readonly IHttpContextAccessor _http;
        private readonly IConfiguration _config;

        public TenantService(IHttpContextAccessor http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public string? GetSchoolCode()
        {
            return _http.HttpContext?.User
                .FindFirst("SchoolCode")?.Value;
        }

        public string GetTenantConnectionString()
        {
            var schoolCode = GetSchoolCode();

            if (string.IsNullOrWhiteSpace(schoolCode))
                throw new UnauthorizedAccessException(
                    "No school context in token.");

            var baseConn = _config.GetConnectionString("TenantBase")
                ?? throw new Exception("TenantBase missing in appsettings.json");

            return $"{baseConn}Database={schoolCode};";
        }
    }
}