using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controller;

[ApiController]
[Route("api/[controller]")]
public class CoursController(ICoursRepository repository, ILogger<CoursController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Cours>>> GetAll()
    {
        logger.LogInformation("GET api/Cours: getting all courses");
        try
        {
            var courses = await repository.GetCoursAsync();
            logger.LogInformation("Found {Count} courses", courses.Count);
            return Ok(courses);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while getting all courses");
            throw;
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Cours>> GetById(int id)
    {
        logger.LogInformation("GET api/Cours/{Id}", id);
        try
        {
            var cours = await repository.GetCoursAsync(id);
            if (cours is null)
            {
                logger.LogWarning("Course with id {Id} not found", id);
                return NotFound();
            }

            return Ok(cours);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while getting course with id {Id}", id);
            throw;
        }
    }

    [HttpPost]
    public async Task<IActionResult> Add(Cours cours)
    {
        logger.LogInformation("POST api/Cours: adding course {Name} with price {Price}", cours.Name, cours.Price);
        try
        {
            await repository.AddCoursAsync(cours);
            logger.LogInformation("Course {Name} added", cours.Name);
            return Ok("Aded courses");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while adding course {Name}", cours.Name);
            throw;
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Cours cours)
    {
        logger.LogInformation("PUT api/Cours/{Id}", id);
        try
        {
            if (await repository.GetCoursAsync(id) is null)
            {
                logger.LogWarning("Cannot update: course with id {Id} not found", id);
                return NotFound();
            }

            cours.Id = id;
            await repository.UpdateCoursAsync(cours);
            logger.LogInformation("Course with id {Id} updated", id);
            return Ok("update courses");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while updating course with id {Id}", id);
            throw;
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        logger.LogInformation("DELETE api/Cours/{Id}", id);
        try
        {
            if (await repository.GetCoursAsync(id) is null)
            {
                logger.LogWarning("Cannot delete: course with id {Id} not found", id);
                return NotFound();
            }

            await repository.DeleteCoursAsync(id);
            logger.LogInformation("Course with id {Id} deleted", id);
            return Ok("delete courses");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while deleting course with id {Id}", id);
            throw;
        }
    }
}