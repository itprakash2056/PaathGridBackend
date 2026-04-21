using PaathGridSelfBackend.DTOs;
using PaathGridSelfBackend.Entities;
using PaathGridSelfBackend.Interfaces;

namespace PaathGridSelfBackend.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IEmailService _email;
        private readonly ISchoolRepository _schoolRepo;

        public UserService(IUserRepository userRepo, IEmailService email, ISchoolRepository schoolRepo)
        {
            _userRepo = userRepo;
            _email = email;
            _schoolRepo = schoolRepo;
        }

        public async Task<ApiResponse<UserResponseDto>> CreateAsync(CreateUserDto dto, string createdBy)
        {
            if (await _userRepo.EmailExistsAsync(dto.Email))
                return ApiResponse<UserResponseDto>.Fail("Email already in use.");

            var tempPassword = GenerateTempPassword();
            var user = new User
            {
                Email = dto.Email,
                FullName = dto.FullName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword),
                Role = dto.Role,
                SchoolId = dto.SchoolId,
                IsActive = true,
                MustChangePassword = true,
                CreatedBy = createdBy,
                Permissions = dto.Permissions.Select(p => new UserPermission
                {
                    ModuleName = p.ModuleName,
                    MenuName = p.MenuName,
                    CanView = p.CanView,
                    CanCreate = p.CanCreate,
                    CanEdit = p.CanEdit,
                    CanDelete = p.CanDelete,
                    CreatedBy = createdBy
                }).ToList()
            };

            var created = await _userRepo.CreateAsync(user);
            var school = dto.SchoolId.HasValue ? await _schoolRepo.GetByIdAsync(dto.SchoolId.Value) : null;
            await _email.SendWelcomeEmailAsync(dto.Email, dto.FullName, tempPassword, school?.SchoolName ?? "PaathGrid");

            return ApiResponse<UserResponseDto>.Ok(MapToDto(created, school?.SchoolName), "User created. Credentials sent to email.");
        }

        public async Task<ApiResponse<UserResponseDto>> UpdateAsync(int id, UpdateUserDto dto, string updatedBy)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return ApiResponse<UserResponseDto>.Fail("User not found.");

            user.FullName = dto.FullName;
            user.IsActive = dto.IsActive;
            user.UpdatedBy = updatedBy;
            user.UpdatedAt = DateTime.UtcNow;

            // Replace permissions
            user.Permissions = dto.Permissions.Select(p => new UserPermission
            {
                UserId = id,
                ModuleName = p.ModuleName,
                MenuName = p.MenuName,
                CanView = p.CanView,
                CanCreate = p.CanCreate,
                CanEdit = p.CanEdit,
                CanDelete = p.CanDelete,
                CreatedBy = updatedBy
            }).ToList();

            var updated = await _userRepo.UpdateAsync(user);
            return ApiResponse<UserResponseDto>.Ok(MapToDto(updated, updated.School?.SchoolName));
        }

        public async Task<ApiResponse<UserResponseDto>> GetByIdAsync(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return ApiResponse<UserResponseDto>.Fail("User not found.");
            return ApiResponse<UserResponseDto>.Ok(MapToDto(user, user.School?.SchoolName));
        }

        public async Task<ApiResponse<PagedResult<UserResponseDto>>> GetAllAsync(int page, int pageSize, int? schoolId)
        {
            var result = await _userRepo.GetAllAsync(page, pageSize, schoolId);
            return ApiResponse<PagedResult<UserResponseDto>>.Ok(new PagedResult<UserResponseDto>
            {
                Items = result.Items.Select(u => MapToDto(u, u.School?.SchoolName)).ToList(),
                TotalCount = result.TotalCount,
                Page = result.Page,
                PageSize = result.PageSize
            });
        }

        public async Task<ApiResponse<string>> ToggleActiveAsync(int id, string updatedBy)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return ApiResponse<string>.Fail("User not found.");
            if (user.Role == UserRole.SuperAdmin) return ApiResponse<string>.Fail("Cannot deactivate Super Admin.");
            user.IsActive = !user.IsActive;
            user.UpdatedBy = updatedBy;
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepo.UpdateAsync(user);
            return ApiResponse<string>.Ok(user.IsActive ? "User activated." : "User deactivated.");
        }

        private static string GenerateTempPassword()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789@#!";
            var rng = new Random();
            return new string(Enumerable.Repeat(chars, 10).Select(s => s[rng.Next(s.Length)]).ToArray());
        }

        private static UserResponseDto MapToDto(User u, string? schoolName) => new()
        {
            Id = u.Id,
            Email = u.Email,
            FullName = u.FullName,
            Role = u.Role.ToString(),
            SchoolId = u.SchoolId,
            SchoolName = schoolName,
            IsActive = u.IsActive,
            MustChangePassword = u.MustChangePassword,
            LastLoginAt = u.LastLoginAt,
            CreatedAt = u.CreatedAt,
            Permissions = u.Permissions?.Select(p => new UserPermissionDto
            {
                ModuleName = p.ModuleName,
                MenuName = p.MenuName,
                CanView = p.CanView,
                CanCreate = p.CanCreate,
                CanEdit = p.CanEdit,
                CanDelete = p.CanDelete
            }).ToList() ?? new()
        };
    }
}
