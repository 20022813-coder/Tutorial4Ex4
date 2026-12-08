using System;

class Program
{
    static void Main(string[] args)
    {
        Customer Cust1 = new Customer(1, "Alex", "alex@gmail.com");
        Customer Cust2 = new Customer(2, "John", "john@gmail.com");

        Console.WriteLine("Customer Details:");

        Console.WriteLine("Customer 1:");
        Console.WriteLine("ID: " + Cust1.id);
        Console.WriteLine("Name: " + Cust1.name);
        Console.WriteLine("Email: " + Cust1.email);

        Console.WriteLine();

        Console.WriteLine("Customer 2:");
        Console.WriteLine("ID: " + Cust2.id);
        Console.WriteLine("Name: " + Cust2.name);
        Console.WriteLine("Email: " + Cust2.email);

        Console.WriteLine("Customer information displayed successfully.");
    }
}