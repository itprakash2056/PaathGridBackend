using Microsoft.AspNetCore.Mvc;
using PaathGridSelfBackend.DTOs.MasterSetup;
using PaathGridSelfBackend.Interfaces.MasterSetup;

namespace PaathGridSelfBackend.Controllers.MasterSetup
{
    [Route("api/[controller]")]
    [ApiController]
    public class BloodGroupController : ControllerBase
    {
        private readonly IBloodGroupService _service;

        public BloodGroupController(IBloodGroupService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var bloodGroup = _service.GetById(id);
            if (bloodGroup == null) return NotFound("BloodGroup not found");
            return Ok(bloodGroup);
        }

        [HttpPost]
        public IActionResult Create(BloodGroupDto dto)
        {
            try
            {
                _service.Create(dto);
                return Ok("Created Successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPut("{id}")]
        public IActionResult Update(int id, BloodGroupDto dto)
        {
            try
            {
                if (!_service.Update(id, dto)) return NotFound("Blood Group not found");
                return Ok("Updated Successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);
            if (!deleted) return NotFound("BloodGroup not found");
            return Ok("Deleted Successfully");
        }
    }
}
