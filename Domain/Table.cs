namespace Domain;

public class Table
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Capacity { get; set; }

    public Table(string name, int capacity)
    {
        Name = name;
        Capacity = capacity;
    }

}
