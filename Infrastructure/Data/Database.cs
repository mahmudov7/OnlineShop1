using Npgsql;

namespace Infrastructure.Data;

public class ApplicationDbContext(string connectionString)
{
    public NpgsqlConnection Connection() => new(connectionString);
}
