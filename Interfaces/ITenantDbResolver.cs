namespace PaathGridSelfBackend.Interfaces
{
    public interface ITenantDbResolver
    {
        string GetConnectionString(int databaseId);
    }
}
