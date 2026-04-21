namespace PaathGridSelfBackend.Interfaces
{
    public interface ITenantService
    {
        string? GetSchoolCode();
        string GetTenantConnectionString();
    }
}