// Console.WriteLine("What is the purpose of learing?");
// var purpose = Console.ReadLine();
// Console.WriteLine(Environment.NewLine + $"The purpose of learning is: {purpose}");
// Console.WriteLine("Hello, World!");
// var dateTime = DateTime.Now;
// Console.WriteLine($"Current date and time: {dateTime} date is {dateTime:d} and time is {dateTime:t}");
// Console.Read();


using System;
using System.Collections.Generic;
using System.Linq;

enum OrderStatus
{
    Pending,
    Completed,
    Failed
}

class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public decimal Amount { get; set; }
    public OrderStatus Status { get; set; }
    public bool IsVIP { get; set; }
}

class Program
{
    static decimal? CalculateDiscount(Order order)
    {
        if (order == null) return null;
        decimal discount = 0m;
        if (order.IsVIP)
            discount += 0.10m;
        if (order.Amount > 50000)
            discount += 0.05m;
        return discount;
    }

    static decimal? GetDiscountedTotal(Order order)
    {
        if (order == null) return null;
        var discount = CalculateDiscount(order);
        if (discount.HasValue)
            return order.Amount * (1 - discount.Value);
        return order.Amount;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("What is the purpose of learning?");
        var purpose = Console.ReadLine();
        Console.WriteLine(Environment.NewLine + $"The purpose of learning is: {purpose}");
        Console.WriteLine("Hello, World!");
        var dateTime = DateTime.Now;
        Console.WriteLine($"Current date and time: {dateTime} date is {dateTime:d} and time is {dateTime:t}");

        var orders = new List<Order>
        {
            new Order { Id = 1, CustomerName = "Madhuri", Amount = 12300, Status = OrderStatus.Completed, IsVIP = true },
            new Order { Id = 2, CustomerName = "Harika", Amount = 55040, Status = OrderStatus.Completed, IsVIP = false },
            new Order { Id = 3, CustomerName = "Abc", Amount = 33000, Status = OrderStatus.Failed, IsVIP = true },
            new Order { Id = 4, CustomerName = "Xyz", Amount = 70400, Status = OrderStatus.Completed, IsVIP = true },
            new Order { Id = 5, CustomerName = "Sample name", Amount = 40040, Status = OrderStatus.Pending, IsVIP = false }
        };

        // Filter completed orders
        var completedOrders = orders.Where(o => o.Status == OrderStatus.Completed).ToList();

        // Calculate total revenue
        var totalRevenue = completedOrders.Sum(o => o.Amount);

        // Find first failed order
        var firstFailed = orders.FirstOrDefault(o => o.Status == OrderStatus.Failed);

        Console.WriteLine($"Completed Orders: {completedOrders.Count}");
        Console.WriteLine($"Total Revenue: {totalRevenue:C}");
        if (firstFailed != null)
        {
            Console.WriteLine($"First Failed Order: {firstFailed.Id} - {firstFailed.CustomerName} - {firstFailed.Amount:C}");
        }
        else
        {
            Console.WriteLine("No failed orders found.");
        }

        // Discount engine demo
        Console.WriteLine("\n--- Discount Engine ---");
        foreach (var order in orders)
        {
            decimal? discountedTotal = GetDiscountedTotal(order);
            Console.WriteLine($"Order {order.Id} ({order.CustomerName}): Original = {order.Amount:C}, Discounted = {(discountedTotal.HasValue ? discountedTotal.Value.ToString("C") : "N/A")}");
        }
    }
}