using Domain.Models;

namespace Domain.Interfaces;

public interface ICoursRepository
{
    Task AddCoursAsync(Cours cours);
    Task UpdateCoursAsync(Cours cours);
    Task DeleteCoursAsync(int id);
    Task<Cours?> GetCoursAsync(int id);
    Task<List<Cours>> GetCoursAsync();
}
