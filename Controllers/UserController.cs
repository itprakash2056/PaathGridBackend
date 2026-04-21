using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaathGridSelfBackend.DTOs;
using PaathGridSelfBackend.Entities;
using PaathGridSelfBackend.Interfaces;

namespace PaathGridSelfBackend.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _user;
        public UsersController(IUserService user) => _user = user;


        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1,
                                                [FromQuery] int pageSize = 10,
                                                [FromQuery] int? schoolId = null)
        {

            if (IsSchoolAdmin())
                schoolId = GetCurrentSchoolId();

            var result = await _user.GetAllAsync(page, pageSize, schoolId);
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _user.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {

            if (IsSchoolAdmin())
            {
                if (dto.Role != UserRole.SchoolUser)
                    return Forbid();
                dto.SchoolId = GetCurrentSchoolId();
            }

            var result = await _user.CreateAsync(dto, GetCurrentEmail());
            return result.Success
                ? CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result)
                : BadRequest(result);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
        {
            var result = await _user.UpdateAsync(id, dto, GetCurrentEmail());
            return result.Success ? Ok(result) : BadRequest(result);
        }


        [HttpPatch("{id}/toggle-active")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _user.ToggleActiveAsync(id, GetCurrentEmail());
            return result.Success ? Ok(result) : NotFound(result);
        }

        private bool IsSchoolAdmin() => User.IsInRole("SchoolAdmin");

        private string GetCurrentEmail()
            => User.FindFirst(ClaimTypes.Email)?.Value ?? "unknown";

        private int? GetCurrentSchoolId()
        {
            var val = User.FindFirst("schoolId")?.Value;
            return int.TryParse(val, out var id) ? id : null;
        }
    }
}
