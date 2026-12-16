
using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controller;

[ApiController]
[Route("api/[controller]")]
public class CoursController(ICoursRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Cours>>> GetAll()
    {
        var courses = await repository.GetCoursAsync();
        return Ok(courses);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Cours>> GetById(int id)
    {
        var cours = await repository.GetCoursAsync(id);

        if (cours is null)
        {
            return NotFound();
        }

        return Ok(cours);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Cours cours)
    {
        await repository.AddCoursAsync(cours);
        return Ok("Added course");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Cours cours)
    {
        if (await repository.GetCoursAsync(id) is null)
        {
            return NotFound();
        }

        cours.Id = id;

        await repository.UpdateCoursAsync(cours);

        return Ok("Course updated");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await repository.GetCoursAsync(id) is null)
        {
            return NotFound();
        }

        await repository.DeleteCoursAsync(id);

        return Ok("Course deleted");
    }
}
