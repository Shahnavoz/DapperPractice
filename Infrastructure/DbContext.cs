using Npgsql;

namespace Infrastructure;

public class DbContext
{
    string connString = "Host=localhost;Port=5432;Database=restourant_db;Username=postgres;Password=shamina1234";

    public NpgsqlConnection GetConnection() => new NpgsqlConnection(connString);

}
