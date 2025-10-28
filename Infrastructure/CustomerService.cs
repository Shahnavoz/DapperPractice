using Dapper;
using Infrastructure;

public class CustomerService : IRestourant<Customer1>
{
    public DbContext _dbContext;

    public CustomerService()
    {
        _dbContext = new DbContext();
    }

    public void Add(Customer1 customer)
    {
        using var conn = _dbContext.GetConnection();
        conn.Open();
        string query = @$"insert into customers(fullname,phone)
        values(@fullname,@phone)";
        var result = conn.Execute(query,customer);
        System.Console.WriteLine("Customer added!!!");
    }

    public void DeleteItem(int id)
    {
        using var conn = _dbContext.GetConnection();
        conn.Open();

        string query = $"delete from customers where id={id}";
        var result = conn.Execute(query);
        System.Console.WriteLine("Deleted!!!");
    }

    public List<Customer1> GetAll()
    {
        using var conn = _dbContext.GetConnection();
        conn.Open();
        string query = "select fullname,phone from customers";
        List<Customer1> customers = conn.Query<Customer1>(query).ToList();
        return customers;
    }

    public Customer1? GetByID(int id)
    {
        using var conn = _dbContext.GetConnection();
        conn.Open();
        string query = $"select * from customers where id={id}";
        Customer1 customer = conn.QueryFirst<Customer1>(query);
        return customer;
    }

    public void UpdateItemsById(Customer1 customer)
    {
        using var conn = _dbContext.GetConnection();
        conn.Open();
        string query = $"update customers set fullname=@fullname,phone=@phone";
        var result = conn.Execute(query,customer);
        System.Console.WriteLine("Updated!!!");
    }

  
}