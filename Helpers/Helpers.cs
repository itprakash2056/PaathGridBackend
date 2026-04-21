using System.Security.Claims;

namespace PaathGridSelfBackend.Helpers
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal)
            => int.Parse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        public static string GetEmail(this ClaimsPrincipal principal)
            => principal.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;

        public static string GetRole(this ClaimsPrincipal principal)
            => principal.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

        public static int? GetSchoolId(this ClaimsPrincipal principal)
        {
            var val = principal.FindFirst("schoolId")?.Value;
            return int.TryParse(val, out var id) && id > 0 ? id : null;
        }

        public static bool IsSuperAdmin(this ClaimsPrincipal principal)
            => principal.IsInRole("SuperAdmin");

        public static bool IsSchoolAdmin(this ClaimsPrincipal principal)
            => principal.IsInRole("SchoolAdmin");

        public static bool MustChangePassword(this ClaimsPrincipal principal)
            => bool.TryParse(principal.FindFirst("mustChange")?.Value, out var v) && v;
    }

}
