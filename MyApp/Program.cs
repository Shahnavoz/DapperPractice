using Domain;
using Infrastructure;

TableService tableService = new TableService();
CustomerService customerService = new CustomerService();

while (true)
{
    System.Console.WriteLine("Choose the crud: \n 1.Add Table or Customer? \n 2.Show all tables or customers? \n 3.Update tables or customers? \n4.Delete tables or customers?");
    string input = Console.ReadLine();
    System.Console.WriteLine("Choose option: t or c? ");
    string input1 = Console.ReadLine();

    switch (input)
    {

        case "1":
            if (input1 == "t")
            {
                System.Console.WriteLine("Enter name:");
                string name = Console.ReadLine();
                System.Console.WriteLine("Enter capacity:");
                int capacity = int.Parse(Console.ReadLine());
                Table table = new Table(name, capacity);
                tableService.Add(table);
            }
            else if (input1 == "c")
            {
                System.Console.WriteLine("Enter the fullName:");
                string name = Console.ReadLine();
                System.Console.WriteLine("Enter phone:");
                string phone = Console.ReadLine();
                Customer1 customer = new Customer1(name, phone);

                customerService.Add(customer);

            }
            break;
        case "2":
            if (input1 == "t")
            {
                var tables = tableService.GetAll();
                foreach (Table table in tables)
                {
                    System.Console.WriteLine($"Table Name: {table.Name},Capacity: {table.Capacity}");
                }
                System.Console.WriteLine("No tables");
            }
            else if (input1 == "c")
            {
                var customers = customerService.GetAll();
                foreach (var customer in customers)
                {
                    System.Console.WriteLine($"Customer Name: {customer.FullName}, Phone: {customer.Phone}");
                }
                System.Console.WriteLine("No customers.");


            }
            break;
        case "3":
            if (input1 == "t")
            {
                Table table = new Table("Vip", 5);
                tableService.UpdateItemsById(table);
            }
            else if (input1 == "c")
            {
                Customer1 customer = new Customer1("Anisa Muminova", "987456123");
                customerService.UpdateItemsById(customer);

            }
            break;
        case "4":
            if (input1 == "t")
            {
                System.Console.WriteLine("Enter your id:");
                int id = int.Parse(Console.ReadLine());
                tableService.DeleteItem(id);
            }
            else if (input1 == "c")
            {
                System.Console.WriteLine("Enter your id:");
                int id = int.Parse(Console.ReadLine());
                customerService.DeleteItem(id);

            }
            break;
        default:
            System.Console.WriteLine("No such Option");
            return;
    }
}


