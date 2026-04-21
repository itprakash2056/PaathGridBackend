using Microsoft.EntityFrameworkCore;
using PaathGridSelfBackend.DTOs;
using PaathGridSelfBackend.Entities;
using PaathGridSelfBackend.Interfaces;

namespace PaathGridSelfBackend.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AdminDbContext _db;
        public UserRepository(AdminDbContext db) => _db = db;

        public async Task<User?> GetByIdAsync(int id)
            => await _db.Users
                .Include(u => u.School)
                .Include(u => u.Permissions)
                .FirstOrDefaultAsync(u => u.Id == id);

        public async Task<User?> GetByEmailAsync(string email)
            => await _db.Users
                .Include(u => u.School)
                .Include(u => u.Permissions)
                .FirstOrDefaultAsync(u => u.Email == email.ToLower().Trim());

        public async Task<List<User>> GetBySchoolIdAsync(int schoolId)
            => await _db.Users
                .Include(u => u.Permissions)
                .Where(u => u.SchoolId == schoolId)
                .ToListAsync();

        public async Task<PagedResult<User>> GetAllAsync(int page, int pageSize, string? search = null)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _db.Users
                           .Include(u => u.School)
                           .Include(u => u.Permissions)
                           .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var q = search.ToLower().Trim();
                query = query.Where(u => u.Email.ToLower().Contains(q)
                                         || u.FullName.ToLower().Contains(q)
                                         || (u.School != null && u.School.SchoolName.ToLower().Contains(q)));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<User>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        // Overload to support filtering by schoolId (used by services)
        public async Task<PagedResult<User>> GetAllAsync(int page, int pageSize, int? schoolId = null)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _db.Users
                           .Include(u => u.School)
                           .Include(u => u.Permissions)
                           .AsQueryable();

            if (schoolId.HasValue)
            {
                query = query.Where(u => u.SchoolId == schoolId.Value);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<User>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<User> CreateAsync(User user)
        {
            user.Email = user.Email.ToLower().Trim();
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateAsync(User user)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<bool> EmailExistsAsync(string email)
            => await _db.Users.AnyAsync(u => u.Email == email.ToLower().Trim());
    }
}


