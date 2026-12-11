
using System;
using System.Collections.Generic;
using System.Linq;

class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string Category { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}

class Program
{
    static void Main()
    {
        List<Order> orders = new List<Order>
        {
            new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        };

        Console.WriteLine("Delivered Orders:");

        var delivered = orders.Where(o => o.IsDelivered);
        Console.WriteLine(string.Join("\n", delivered.Select(o => o.CustomerName)));

        Console.WriteLine("\nOrders Above Rs.500:");

        var highOrders = orders.Where(o => o.TotalAmount > 500);
        Console.WriteLine(string.Join("\n", highOrders.Select(o => o.CustomerName)));

        Console.WriteLine("\nTotal Sales:");

        decimal totalSales = orders.Sum(o => o.TotalAmount);
        Console.WriteLine(totalSales);

        Console.WriteLine("\nAverage Order Amount:");

        decimal average = orders.Average(o => o.TotalAmount);
        Console.WriteLine(average);

        Console.WriteLine("\nHighest Order:");

        var highest = orders.OrderByDescending(o => o.TotalAmount).First();
        Console.WriteLine($"{highest.CustomerName} - Rs.{highest.TotalAmount}");

        Console.WriteLine("\nCategory Wise Sales:");

        var categorySales = orders.GroupBy(o => o.Category)
                                  .Select(g => $"{g.Key} - Rs.{g.Sum(o => o.TotalAmount)}");

        Console.WriteLine(string.Join("\n", categorySales));

        Console.WriteLine("\nPending Orders:");

        var pending = orders.Where(o => !o.IsDelivered);
        Console.WriteLine(string.Join("\n", pending.Select(o => o.CustomerName)));
    }
}
