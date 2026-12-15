using Application.DTOs;
using Application.Interfaces;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CoursService(ICoursRepository repository, ILogger<CoursService> logger) : ICoursService
{
    public async Task<List<CoursDTO>> GetAllAsync()
    {
        logger.LogInformation("Getting all courses");
        try
        {
            var courses = await repository.GetCoursAsync();
            logger.LogInformation("Found {Count} courses", courses.Count);
            return courses.Select(ToDto).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while getting all courses");
            throw;
        }
    }

    public async Task<CoursDTO?> GetByIdAsync(int id)
    {
        logger.LogInformation("Getting course with id {CoursId}", id);
        try
        {
            var cours = await repository.GetCoursAsync(id);
            if (cours is null)
            {
                logger.LogWarning("Course with id {CoursId} not found", id);
                return null;
            }

            return ToDto(cours);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while getting course with id {CoursId}", id);
            throw;
        }
    }

    public async Task AddAsync(AddCoursDTO dto)
    {
        logger.LogInformation("Adding course {CoursName} with price {Price}", dto.Name, dto.Price);
        try
        {
            var cours = new Cours { Name = dto.Name, Price = dto.Price };
            await repository.AddCoursAsync(cours);
            logger.LogInformation("Course {CoursName} added", dto.Name);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while adding course {CoursName}", dto.Name);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(int id, UpdateCoursDTO dto)
    {
        logger.LogInformation("Updating course with id {CoursId}", id);
        try
        {
            if (await repository.GetCoursAsync(id) is null)
            {
                logger.LogWarning("Cannot update: course with id {CoursId} not found", id);
                return false;
            }

            var cours = new Cours { Id = id, Name = dto.Name, Price = dto.Price };
            await repository.UpdateCoursAsync(cours);
            logger.LogInformation("Course with id {CoursId} updated", id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while updating course with id {CoursId}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        logger.LogInformation("Deleting course with id {CoursId}", id);
        try
        {
            if (await repository.GetCoursAsync(id) is null)
            {
                logger.LogWarning("Cannot delete: course with id {CoursId} not found", id);
                return false;
            }

            await repository.DeleteCoursAsync(id);
            logger.LogInformation("Course with id {CoursId} deleted", id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while deleting course with id {CoursId}", id);
            throw;
        }
    }

    private static CoursDTO ToDto(Cours cours) => new()
    {
        Id = cours.Id,
        Name = cours.Name,
        Price = cours.Price
    };
}
