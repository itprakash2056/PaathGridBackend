using PaathGridSelfBackend.Entities;

namespace PaathGridSelfBackend.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        string GenerateRefreshToken();
        int? ValidateToken(string token);  
        (string token, string refresh) GenerateTokenPair(User user);
    }
}
