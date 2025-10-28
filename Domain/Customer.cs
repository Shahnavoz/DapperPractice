public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }

    public Customer(string fullName, string phone)
    {
        FullName = fullName;
        Phone = phone;
    }
}