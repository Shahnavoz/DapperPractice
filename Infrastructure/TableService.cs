using Dapper;
using Domain;
using Infrastructure;

public class TableService : IRestourant<Table>
{

    private readonly DbContext _dbContext;

    public TableService()
    {
        _dbContext = new DbContext();

    }
    public void Add(Table table)
    {
        using var conn = _dbContext.GetConnection();
        conn.Open();

        string query = @"
        INSERT INTO tables (name, capacity)
        VALUES (@Name, @Capacity)";

        int result = conn.Execute(query, table);

        if (result == 0)
        {
            Console.WriteLine("Some error occurred!");
            return;
        }

        Console.WriteLine("Table added successfully");
    }

    public void DeleteItem(int id)
    {
        using var conn = _dbContext.GetConnection();
        conn.Open();
        string query = @$"delete from tables where id={id}";
        int result = conn.Execute(query);
        if (result == 0)
        {
            System.Console.WriteLine("Some error!");
        }
        System.Console.WriteLine("Deleted!!!");
    }

    public List<Table> GetAll()
    {
        using var conn = _dbContext.GetConnection();
        conn.Open();
        string query = "select name,capacity from tables";
        var tables = conn.Query<Table>(query).ToList();
        return tables;
    }

    public Table? GetByID(int id)
    {

        using var conn = _dbContext.GetConnection();
        conn.Open();
        string query = $"select * from tables where id={id}";
        Table result = conn.QueryFirst<Table>(query);
        return result;
    }

    public void UpdateItemsById(Table table)
    {
        using var conn = _dbContext.GetConnection();
        conn.Open();
        string query = @$"update tables set name=@name,
        capacity=@capacity where id=@id";
        var result = conn.Execute(query,table);
        System.Console.WriteLine("Updated!!!");
    }
}

