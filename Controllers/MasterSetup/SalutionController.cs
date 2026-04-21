using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PaathGridSelfBackend.DTOs.MasterSetup;
using PaathGridSelfBackend.Interfaces.MasterSetup;
using System.Linq.Expressions;

namespace PaathGridSelfBackend.Controllers.MasterSetup
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalutionController : ControllerBase
    {
        private readonly ISalutionService _service;

        public SalutionController(ISalutionService service)
        {
            _service = service;
        }



        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var salution = _service.GetById(id);
            if (salution == null) return NotFound("Salution not found");
            return Ok(salution);
        }

        [HttpPost]
        public IActionResult Create(SalutionDto dto)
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
        public IActionResult Update(int id, SalutionDto dto)
        {
            try
            {
                if (!_service.Update(id, dto)) return NotFound("Salution not found");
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
            if (!deleted) return NotFound("Salution not found");
            return Ok("Deleted Successfully");
        }
    }
}