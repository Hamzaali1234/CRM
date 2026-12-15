using Application.DTOs;

namespace Application.Interfaces;

public interface ICoursService
{
    Task<List<CoursDTO>> GetAllAsync();
    Task<CoursDTO?> GetByIdAsync(int id);
    Task AddAsync(AddCoursDTO dto);
    Task<bool> UpdateAsync(int id, UpdateCoursDTO dto);
    Task<bool> DeleteAsync(int id);
}
