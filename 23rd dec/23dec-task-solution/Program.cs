
using _23dec_task_solution;
using System;

public delegate int DeliveryCharge(int distance);

public class InsufficientStockException : Exception
{
    public InsufficientStockException(string message) : base(message) { }
}

public class Product1
{
    public int Stock { get; set; } = 20;

    public void Order(int qty)
    {
        if (qty <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }

        if (qty > Stock)
        {
            throw new InsufficientStockException($"Only {Stock} units available.");
        }

        Stock -= qty;
        Console.WriteLine($"Order placed for {qty} units! Remaining stock: {Stock}");
    }
}


class Program {
    public static int StandardDelivery(int distance)
    {
        return distance * 10;
    }
    public static int ExpressDelivery(int distance) {
        return distance * 20;
    }
    public static int PremiumDelivery(int distance) {
        return distance * 30;
    }

    public static int CalculateDelivery(int distance, DeliveryCharge deliveryType) {
        return deliveryType(distance);
    }

    public static void Main(String args) {
        //EX1
        List<Product> products = new List<Product>
            {
                new Product { Id = 101, Name = "Laptop", Category = "Electronics", Price = 55000, Quantity = 10 },
                new Product { Id = 102, Name = "Mouse", Category = "Accessories", Price = 800, Quantity = 20 },
                new Product { Id = 103, Name = "Keyboard", Category = "Accessories", Price = 1500, Quantity = 15 },
                new Product { Id = 104, Name = "Monitor", Category = "Electronics", Price = 12000, Quantity = 5 },
                new Product { Id = 105, Name = "Webcam", Category = "Accessories", Price = 3000, Quantity = 3 },
                new Product { Id = 106, Name = "Tablet", Category = "Electronics", Price = 25000, Quantity = 8 }
            };
        var prodsAbove5000 = products.FindAll((p => p.Price > 5000));
        Console.WriteLine($"Products above 5000: " + string.Join(' ', prodsAbove5000));
        var prodNames = products.Select(p => p.Name);
        Console.WriteLine($"Product names: " + string.Join(' ', prodNames));
        var sortedProds = products.OrderByDescending(p => p.Price);
        Console.WriteLine($"Descending order: " + string.Join(' ', sortedProds));
        var top3Prods = sortedProds.Take(3);
        Console.WriteLine($"Top 3 most expensive products: " + string.Join(' ', top3Prods));
        var prodsByCat = products.GroupBy(p => p.Category);
        foreach (var group in prodsByCat)
        {
            Console.WriteLine($"{group.Key}: {string.Join(", ", group)}");
        }
        Console.WriteLine($"The average price is {products.Average(p => p.Price)}");
        var ttlVal = products.Sum(p => p.Price * p.Quantity);
        Console.WriteLine($"The total inventory value is {ttlVal}");
        var lowStock = products.FindAll(p => p.Quantity < 5);
        Console.WriteLine($"Products below 5: " + string.Join(' ', lowStock));


        //EX2
        int dist = 25;
        Console.WriteLine($"Standard Delivery: {CalculateDelivery(dist, StandardDelivery)}");
        Console.WriteLine($"Express Delivery: {CalculateDelivery(dist, ExpressDelivery)}");
        Console.WriteLine($"Premium Delivery: {CalculateDelivery(dist, PremiumDelivery)}");

        Console.WriteLine($"Standard Delivery: {CalculateDelivery(dist, d => d * 10)}");
        Console.WriteLine($"Express Delivery: {CalculateDelivery(dist, d => d * 20)}");
        Console.WriteLine($"Premium Delivery: {CalculateDelivery(dist, d => d * 30)}");

        //EX3
        TemperatureSensor ts = new TemperatureSensor();
        ts.TemperatureExceeded += ts.SendAlert;
        ts.TemperatureExceeded += ts.LogTemperature;
        ts.UpdateTemperature(30);
        ts.UpdateTemperature(38);
        ts.UpdateTemperature(42);
        ts.UpdateTemperature(45);

        ts.TemperatureExceeded -= ts.SendAlert;
        ts.UpdateTemperature(50);

        //EX4
        List<Student> students = new List<Student>
        {
            new Student { StudentId = 101, Name = "Rahul", CourseId = 1 },
            new Student { StudentId = 102, Name = "Priya", CourseId = 2 },
            new Student { StudentId = 103, Name = "Amit", CourseId = 1 },
            new Student { StudentId = 104, Name = "Sneha", CourseId = 3 },
            new Student { StudentId = 105, Name = "Kiran", CourseId = 5 }
        };

        List<Course> courses = new List<Course>
        {
            new Course { CourseId = 1, CourseName = "C#" },
            new Course { CourseId = 2, CourseName = "Angular" },
            new Course { CourseId = 3, CourseName = "SQL" },
            new Course { CourseId = 4, CourseName = "Python" }
        };

        var innerJoin = students.Join(courses,
            s => s.CourseId,
            c => c.CourseId,
            (s, c) => new { StudentName = s.Name, CourseName = c.CourseName }
        );
        foreach (var item in innerJoin)
        {
            Console.WriteLine($"{item.StudentName}: {item.CourseName}");
        }
        var leftJoin = students.GroupJoin(
            courses,
            s => s.CourseId,
            c => c.CourseId,
            (s, courseGroup) => new { Student = s, Courses = courseGroup }
        ).SelectMany(
            x => x.Courses.DefaultIfEmpty(),
            (x, c) => new
            {
                StudentName = x.Student.Name,
                CourseName = c?.CourseName ?? "Not Assigned"
            }
        );
        foreach (var item in leftJoin)
        {
            Console.WriteLine($"{item.StudentName}: {item.CourseName}");
        }
        var groupedStudents = students.GroupBy(s => s.CourseId);

        Console.WriteLine("\n4. Student Count by CourseId:");
        foreach (var group in groupedStudents)
        {
            Console.WriteLine($"CourseId: {group.Key} - {group.Count()}");
        }

        //EX5
        string text = "Welcome to C Sharp";
        string word = "madam";
        Console.WriteLine($"WordCount: {text.WordCount()}");
        Console.WriteLine($"ReverseText: {text.ReverseText()}");
        Console.WriteLine($"IsPalindrome: {text.IsPalindrome()}");
        Console.WriteLine($"RemoveSpaces: {text.RemoveSpaces()}");
        Console.WriteLine($"WordCount: {word.WordCount()}");
        Console.WriteLine($"ReverseText: {word.ReverseText()}");
        Console.WriteLine($"IsPalindrome: {word.IsPalindrome()}");
        Console.WriteLine($"RemoveSpaces: {word.RemoveSpaces()}");

        //EX6
        List<SupportTicket?> tickets = new List<SupportTicket?>
        {
            new SupportTicket { TicketId = 1, Description = "Server down", Priority = 1, Status = "Open" },
            new SupportTicket { TicketId = 2, Description = "Login bug", Priority = 2, Status = "In Progress" },
            new SupportTicket { TicketId = 3, Description = "UI alignment", Priority = 3, Status = "Open" },
            new SupportTicket { TicketId = 4, Description = "Typo on footer", Priority = 4, Status = "Closed" },
            new SupportTicket { TicketId = 5, Description = "Unknown priority", Priority = 99, Status = "Open" }
        };
        foreach (var ticket in tickets)
        {
            string pr;

            switch (ticket)
            {
                case { Priority: 1 }:
                    pr = "Critical";
                    break;
                case { Priority: 2 }:
                    pr = "High";
                    break;
                case { Priority: 3 }:
                    pr = "Medium";
                    break;
                case { Priority: 4 }:
                    pr = "Low";
                    break;
                case SupportTicket:
                    pr = "Invalid";
                    break;
                default:
                    Console.WriteLine("Ticket: Missing ticket (null)");
                    continue;
            }
            Console.Write($"Ticket: {ticket.TicketId}, {ticket.Description}, {pr}, Status: {ticket.Status}");

            if (ticket is { Priority: 1, Status: "Open" })
            {
                Console.WriteLine("URGENT");
            }
        }

        //EX7
        Product1 product = new Product1();
        string[] inputs = { "5", "-2", "50", "0", "abc" };

        foreach(string i in inputs)
        {
            Console.WriteLine($"\nInput: {i}");

            try
            {
                int qty = int.Parse(i);
                product.Order(qty);
            }
            catch(FormatException)
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch(InsufficientStockException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Order processing completed");
            }
        }

    }
}



