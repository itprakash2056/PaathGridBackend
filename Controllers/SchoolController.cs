using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaathGridSelfBackend.DTOs;
using PaathGridSelfBackend.Interfaces;

namespace PaathGridSelfBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "SuperAdmin")]
    public class SchoolsController : ControllerBase
    {
        private readonly ISchoolService _school;
        private readonly IConfiguration _config;

        public SchoolsController(ISchoolService school, IConfiguration config)
        {
            _school = school;
            _config = config;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1,
                                                [FromQuery] int pageSize = 10,
                                                [FromQuery] string? search = null)
        {
            var result = await _school.GetAllAsync(page, pageSize, search);
            return Ok(result);
        }

        [HttpGet("{id:int}")]                        // ← :int constraint
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _school.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSchoolDto dto)
        {
            var result = await _school.CreateAsync(dto, GetCurrentEmail());
            return result.Success
                ? CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result)
                : BadRequest(result);
        }

        [HttpPut("{id:int}")]                        // ← :int constraint
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSchoolDto dto)
        {
            var result = await _school.UpdateAsync(id, dto, GetCurrentEmail());
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPatch("{id:int}/toggle-active")]        // ← :int constraint
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _school.ToggleActiveAsync(id, GetCurrentEmail());
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost("{id:int}/logo")]                  // ← :int constraint
        public async Task<IActionResult> UploadLogo(int id, IFormFile file)
        {
            var result = await _school.UploadLogoAsync(id, file, GetCurrentEmail());
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // ── TEMPORARY — run once per existing school, then delete ──
        [HttpPost("migrate/{schoolCode}")]           // ← FIXED: moved schoolCode after "migrate"
        public async Task<IActionResult> MigrateTenant(string schoolCode)
        {
            var baseConn = _config.GetConnectionString("TenantBase");
            if (string.IsNullOrWhiteSpace(baseConn))
                return BadRequest("TenantBase connection string missing in appsettings.json");

            var connStr = $"{baseConn}Database={schoolCode};";

            var options = new DbContextOptionsBuilder<TenantDbContext>()
                .UseSqlServer(connStr)
                .Options;

            await using var tenantDb = new TenantDbContext(options);
            await tenantDb.Database.MigrateAsync();

            return Ok(new { success = true, message = $"{schoolCode} migrated successfully." });
        }

        private string GetCurrentEmail()
            => User.FindFirst(ClaimTypes.Email)?.Value ?? "unknown";
    }
}