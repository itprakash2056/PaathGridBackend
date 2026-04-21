using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PaathGridSelfBackend.DTOs.MasterSetup;
using PaathGridSelfBackend.Interfaces.MasterSetup;
using System.Linq.Expressions;

[ApiController]
[Route("api/[controller]")]
public class GenderController : ControllerBase
{
    private readonly IGenderService _service;

    public GenderController(IGenderService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_service.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var gender = _service.GetById(id);
        if (gender == null) return NotFound("Gender not found");
        return Ok(gender);
    }

    [HttpPost]
    public IActionResult Create(GenderDto dto)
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
    public IActionResult Update(int id, GenderDto dto)
    {
        try
        {
            if (!_service.Update(id, dto)) return NotFound("Gender not found");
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
        if (!deleted) return NotFound("Gender not found");
        return Ok("Deleted Successfully");
    }
}