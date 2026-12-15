using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repository;

public class CoursRepository(ApplicationDbContext applicationDbContext) : ICoursRepository
{
    public async Task AddCoursAsync(Cours cours)
    {
        using var connection = applicationDbContext.Connection();
        var sql = "insert into courses(name, price) values (@Name, @Price)";
        await connection.ExecuteAsync(sql, cours);
    }

    public async Task DeleteCoursAsync(int id)
    {
        using var connection = applicationDbContext.Connection();
        var sql = "delete from courses where id = @id";
        await connection.ExecuteAsync(sql, new { id });
    }

    public async Task<Cours?> GetCoursAsync(int id)
    {
        using var connection = applicationDbContext.Connection();
        var sql = "select id, name, price from courses where id = @id";
        return await connection.QuerySingleOrDefaultAsync<Cours>(sql, new { id });
    }

    public async Task<List<Cours>> GetCoursAsync()
    {
        using var connection = applicationDbContext.Connection();
        var sql = "select id, name, price from courses order by id";
        var courses = await connection.QueryAsync<Cours>(sql);
        return courses.ToList();
    }

    public async Task UpdateCoursAsync(Cours cours)
    {
        using var connection = applicationDbContext.Connection();
        var sql = "update courses set name = @Name, price = @Price where id = @Id";
        await connection.ExecuteAsync(sql, cours);
    }
}