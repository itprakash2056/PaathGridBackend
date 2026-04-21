using Microsoft.EntityFrameworkCore;
using PaathGridSelfBackend.DTOs;
using PaathGridSelfBackend.Entities;
using PaathGridSelfBackend.Interfaces;

namespace PaathGridSelfBackend.Repositories
{
    public class SchoolRepository : ISchoolRepository
    {
        private readonly AdminDbContext _db;
        public SchoolRepository(AdminDbContext db) => _db = db;

        public async Task<School?> GetByIdAsync(int id)
            => await _db.Schools
                .Include(s => s.SchoolModules)
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<School?> GetByCodeAsync(string code)
            => await _db.Schools.FirstOrDefaultAsync(s => s.SchoolCode == code);

        public async Task<School?> GetByDatabaseIdAsync(int dbId)
            => await _db.Schools.FirstOrDefaultAsync(s => s.DatabaseId == dbId);

        public async Task<PagedResult<School>> GetAllAsync(int page, int pageSize, string? search = null)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _db.Schools
                           .Include(s => s.SchoolModules)
                           .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(s =>
                    s.SchoolName.Contains(search) ||
                    s.SchoolCode.Contains(search) ||
                    (s.ContactEmail != null && s.ContactEmail.Contains(search)));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<School>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<School> CreateAsync(School school)
        {
            _db.Schools.Add(school);
            await _db.SaveChangesAsync();
            return school;
        }

        public async Task<School> UpdateAsync(School school)
        {
            _db.Schools.Update(school);
            await _db.SaveChangesAsync();
            return school;
        }

        public async Task<bool> ExistsAsync(string schoolCode)
            => await _db.Schools.AnyAsync(s => s.SchoolCode == schoolCode);
    }

}