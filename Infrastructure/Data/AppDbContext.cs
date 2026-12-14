using System.Data;
using Npgsql;

namespace Infrastructure.Data;

public class ApplicationDbContext
{
    private readonly string _connectionString = "Host=localhost;Port=5432;Database=Practice;Username=postgres;Password=2009";

    public IDbConnection Connection()=> new NpgsqlConnection(_connectionString);
}
