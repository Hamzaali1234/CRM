using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controller;

[ApiController]
[Route("api/[controller]")]
public class CoursController(ICoursService service, ILogger<CoursController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CoursDTO>>> GetAll()
    {
        logger.LogInformation("GET api/Cours");
        return Ok(await service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CoursDTO>> GetById(int id)
    {
        logger.LogInformation("GET api/Cours/{Id}", id);
        var cours = await service.GetByIdAsync(id);
        if (cours is null) return NotFound();
        return Ok(cours);
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddCoursDTO dto)
    {
        logger.LogInformation("POST api/Cours");
        await service.AddAsync(dto);
        return Ok("Added course");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCoursDTO dto)
    {
        logger.LogInformation("PUT api/Cours/{Id}", id);
        if (!await service.UpdateAsync(id, dto)) return NotFound();
        return Ok("Updated course");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        logger.LogInformation("DELETE api/Cours/{Id}", id);
        if (!await service.DeleteAsync(id)) return NotFound();
        return Ok("Deleted course");
    }
}
