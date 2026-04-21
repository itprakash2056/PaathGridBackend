using PaathGridSelfBackend.DTOs;
using PaathGridSelfBackend.Entities;

namespace PaathGridSelfBackend.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<List<User>> GetBySchoolIdAsync(int schoolId);
        // Overload: allow paging by schoolId (used by services)
        Task<PagedResult<User>> GetAllAsync(int page, int pageSize, int? schoolId = null);
        Task<PagedResult<User>> GetAllAsync(int page, int pageSize, string? search = null);
        Task<User> CreateAsync(User user);
        Task<User> UpdateAsync(User user);
        Task<bool> EmailExistsAsync(string email);
    }
}
