using Microsoft.EntityFrameworkCore;
using PaathGridSelfBackend.DTOs;
using PaathGridSelfBackend.Entities;
using PaathGridSelfBackend.Interfaces;

namespace PaathGridSelfBackend.Services
{
    public class SchoolService : ISchoolService
    {
        private readonly ISchoolRepository _schoolRepo;
        private readonly IUserRepository _userRepo;
        private readonly IEmailService _email;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public SchoolService(
            ISchoolRepository schoolRepo,
            IUserRepository userRepo,
            IEmailService email,
            IWebHostEnvironment env,
            IConfiguration config)          // ← ADD IConfiguration
        {
            _schoolRepo = schoolRepo;
            _userRepo = userRepo;
            _email = email;
            _env = env;
            _config = config;
        }

        public async Task<ApiResponse<SchoolResponseDto>> CreateAsync(
            CreateSchoolDto dto, string createdBy)
        {
            // ── 1. Validate duplicates ─────────────────────
            if (await _schoolRepo.ExistsAsync(dto.SchoolCode))
                return ApiResponse<SchoolResponseDto>.Fail(
                    $"School code '{dto.SchoolCode}' already exists.");

            if (await _userRepo.EmailExistsAsync(dto.AdminEmail))
                return ApiResponse<SchoolResponseDto>.Fail(
                    $"Email '{dto.AdminEmail}' is already in use.");

            // ── 2. Build School entity ─────────────────────
            var school = new School
            {
                SchoolName = dto.SchoolName,
                SchoolNameNepali = dto.SchoolNameNepali,
                SchoolAddress = dto.SchoolAddress,
                SchoolAddressNepali = dto.SchoolAddressNepali,
                SchoolCode = dto.SchoolCode,
                SchoolPhone = dto.SchoolPhone,
                SchoolMobile = dto.SchoolMobile,
                ContactEmail = dto.ContactEmail,
                EstablishedDate = dto.EstablishedDate,
                LicenseStartDate = dto.LicenseStartDate,
                LicenseEndDate = dto.LicenseEndDate,
                SchoolType = dto.SchoolType,
                DatabaseId = dto.DatabaseId,
                DatabaseName = dto.DatabaseName,
                IsActive = true,
                CreatedBy = createdBy,
                SchoolModules = dto.EnabledModules.Select(m => new SchoolModule
                {
                    ModuleName = m,
                    IsEnabled = true,
                    CreatedBy = createdBy
                }).ToList()
            };

            // ── 3. Save school to PaathGridDB_v1 ──────────
            var created = await _schoolRepo.CreateAsync(school);

            // ── 4. Provision tenant DB (School_101 etc.) ──
            await ProvisionTenantDatabaseAsync(dto.SchoolCode);

            // ── 5. Create SchoolAdmin user in admin DB ─────
            var tempPassword = GenerateTempPassword();
            var adminUser = new User
            {
                Email = dto.AdminEmail,
                FullName = dto.AdminFullName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword),
                Role = UserRole.SchoolAdmin,
                SchoolId = created.Id,
                IsActive = true,
                MustChangePassword = true,
                CreatedBy = createdBy
            };
            await _userRepo.CreateAsync(adminUser);

            // ── 6. Send welcome email ──────────────────────
            await _email.SendWelcomeEmailAsync(
                dto.AdminEmail, dto.AdminFullName, tempPassword, dto.SchoolName);

            return ApiResponse<SchoolResponseDto>.Ok(
                MapToDto(created),
                "School created successfully. Admin credentials sent to email.");
        }

        // ── Provisions the tenant database for a new school ──
        private async Task ProvisionTenantDatabaseAsync(string schoolCode)
        {
            var baseConn = _config.GetConnectionString("TenantBase")
                ?? throw new Exception("TenantBase connection string missing.");

            // Builds: Server=.;Database=School_101;Trusted_Connection=True;...
            var tenantConn = $"{baseConn}Database={schoolCode};";

            var options = new DbContextOptionsBuilder<TenantDbContext>()
                .UseSqlServer(tenantConn)
                .Options;

            await using var tenantDb = new TenantDbContext(options);

            // Creates the DB and runs all TenantDbContext migrations automatically
            await tenantDb.Database.MigrateAsync();
        }

        public async Task<ApiResponse<SchoolResponseDto>> UpdateAsync(
            int id, UpdateSchoolDto dto, string updatedBy)
        {
            var school = await _schoolRepo.GetByIdAsync(id);
            if (school == null)
                return ApiResponse<SchoolResponseDto>.Fail("School not found.");

            school.SchoolName = dto.SchoolName;
            school.SchoolNameNepali = dto.SchoolNameNepali;
            school.SchoolAddress = dto.SchoolAddress;
            school.SchoolAddressNepali = dto.SchoolAddressNepali;
            school.SchoolPhone = dto.SchoolPhone;
            school.SchoolMobile = dto.SchoolMobile;
            school.ContactEmail = dto.ContactEmail;
            school.LicenseEndDate = dto.LicenseEndDate;
            school.SchoolType = dto.SchoolType;
            school.IsActive = dto.IsActive;
            school.UpdatedBy = updatedBy;
            school.UpdatedAt = DateTime.UtcNow;

            var updated = await _schoolRepo.UpdateAsync(school);
            return ApiResponse<SchoolResponseDto>.Ok(MapToDto(updated));
        }

        public async Task<ApiResponse<SchoolResponseDto>> GetByIdAsync(int id)
        {
            var school = await _schoolRepo.GetByIdAsync(id);
            if (school == null)
                return ApiResponse<SchoolResponseDto>.Fail("School not found.");

            return ApiResponse<SchoolResponseDto>.Ok(MapToDto(school));
        }

        public async Task<ApiResponse<PagedResult<SchoolResponseDto>>> GetAllAsync(
            int page, int pageSize, string? search)
        {
            var result = await _schoolRepo.GetAllAsync(page, pageSize, search);
            return ApiResponse<PagedResult<SchoolResponseDto>>.Ok(
                new PagedResult<SchoolResponseDto>
                {
                    Items = result.Items.Select(MapToDto).ToList(),
                    TotalCount = result.TotalCount,
                    Page = result.Page,
                    PageSize = result.PageSize
                });
        }

        public async Task<ApiResponse<string>> ToggleActiveAsync(int id, string updatedBy)
        {
            var school = await _schoolRepo.GetByIdAsync(id);
            if (school == null)
                return ApiResponse<string>.Fail("School not found.");

            school.IsActive = !school.IsActive;
            school.UpdatedBy = updatedBy;
            school.UpdatedAt = DateTime.UtcNow;

            await _schoolRepo.UpdateAsync(school);

            return ApiResponse<string>.Ok(
                school.IsActive ? "School activated." : "School deactivated.");
        }

        public async Task<ApiResponse<string>> UploadLogoAsync(
            int id, IFormFile file, string updatedBy)
        {
            var school = await _schoolRepo.GetByIdAsync(id);
            if (school == null)
                return ApiResponse<string>.Fail("School not found.");

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLower();

            if (!allowed.Contains(ext))
                return ApiResponse<string>.Fail("Only JPG/PNG/WEBP allowed.");

            var folder = Path.Combine(_env.WebRootPath, "uploads", "logos");
            Directory.CreateDirectory(folder);

            var fileName = $"school_{id}_{DateTime.UtcNow.Ticks}{ext}";
            var path = Path.Combine(folder, fileName);

            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            school.SchoolLogoPath = $"/uploads/logos/{fileName}";
            school.UpdatedBy = updatedBy;
            school.UpdatedAt = DateTime.UtcNow;

            await _schoolRepo.UpdateAsync(school);

            return ApiResponse<string>.Ok(school.SchoolLogoPath, "Logo uploaded.");
        }

        // ── Helpers ───────────────────────────────────────────
        private static string GenerateTempPassword()
        {
            const string chars =
                "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789@#!";
            var rng = new Random();
            return new string(
                Enumerable.Repeat(chars, 10)
                          .Select(s => s[rng.Next(s.Length)])
                          .ToArray());
        }

        private static SchoolResponseDto MapToDto(School s) => new()
        {
            Id = s.Id,
            SchoolName = s.SchoolName,
            SchoolNameNepali = s.SchoolNameNepali,
            SchoolAddress = s.SchoolAddress,
            SchoolCode = s.SchoolCode,
            SchoolPhone = s.SchoolPhone,
            SchoolMobile = s.SchoolMobile,
            ContactEmail = s.ContactEmail,
            SchoolLogoPath = s.SchoolLogoPath,
            SchoolType = s.SchoolType,
            DatabaseId = s.DatabaseId,
            DatabaseName = s.DatabaseName,
            LicenseStartDate = s.LicenseStartDate,
            LicenseEndDate = s.LicenseEndDate,
            IsActive = s.IsActive,
            CreatedAt = s.CreatedAt,
            EnabledModules = s.SchoolModules?
                                 .Where(m => m.IsEnabled)
                                 .Select(m => m.ModuleName)
                                 .ToList() ?? new()
        };
    }
}