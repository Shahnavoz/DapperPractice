public class Table : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Capacity { get; set; }

    public Table(string name, int capacity)
    {
        Name = name; Capacity = capacity;
    }
}


public class Customer1 : IEntity
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public Customer1(string fullname, string phone)
    {
        FullName = fullname; Phone = phone;
    }
}