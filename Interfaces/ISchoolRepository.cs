using PaathGridSelfBackend.DTOs;
using PaathGridSelfBackend.Entities;

namespace PaathGridSelfBackend.Interfaces
{
    public interface ISchoolRepository
    {
        Task<School?> GetByIdAsync(int id);
        Task<School?> GetByCodeAsync(string code);
        Task<School?> GetByDatabaseIdAsync(int dbId);
        //Task<List<School>> GetAllAsync(int page, int pageSize, string? search, out int total);
        Task<PagedResult<School>> GetAllAsync(int page, int pageSize, string? search = null);
        Task<School> CreateAsync(School school);
        Task<School> UpdateAsync(School school);
        Task<bool> ExistsAsync(string schoolCode);
    }
}
