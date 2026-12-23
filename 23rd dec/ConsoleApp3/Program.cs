using ConsoleApp1;
using ConsoleApp3;
using System;
using System.Collections;
using System.Collections.Generic;

class OrderService
{
    public delegate void OrderHandler(string orderId);

    public event OrderHandler? OrderPlaced;

    public void PlaceOrder(string orderId)
    {
        Console.WriteLine("Order placed: " + orderId);

        OrderPlaced?.Invoke(orderId);
    }
}

class Program
{
    public delegate int Operation(int a, int b);

    public static int Add(int a, int b)
    {
        return a + b;
    }
    public static int Multiply(int a, int b)
    {
        return a * b;
    }
    public delegate double DeliveryCharge(double distance);

    public static double StandardDelivery(double distance)
    {
        return distance * 10;
    }

    public static double ExpressDelivery(double distance)
    {
        return distance * 20;
    }

    public static void ProcessDelivery(double distance, DeliveryCharge calculate)
    {
        double charge = calculate(distance);

        Console.WriteLine("Delivery charge: " + charge);
    }
    public static void SendEmail(string orderId)
    {
        Console.WriteLine("Email sent for: " + orderId);
    }

    public static void SendSMS(string orderId)
    {
        Console.WriteLine("SMS sent for: " + orderId);
    }

    public static void NotifyWarehouse(string orderId)
    {
        Console.WriteLine("Warehouse notified: " + orderId);
    }
    public static void RegisterStudent(int age)
    {
        if (age < 18)
        {
            throw new ArgumentException("Minimum age is 18");
        }

        Console.WriteLine("Registration successful");
    }

    public static void PlaceOrder(int quantity)
    {
        int availableStock = 10;
        if (quantity > availableStock)
        {
            throw new InsufficientStockException(
                "Requested quantity exceeds available stock");
        }

        Console.WriteLine("Order placed successfully");
    }

    public static void Main(string[] args)
    {
        //// HASH TABLE

        //Hashtable employees = new Hashtable();

        //// 1. Add elements
        //employees.Add(101, "Rahul");
        //employees.Add(102, "Priya");
        //employees.Add(103, "Arjun");

        //// 2. Add different data types
        //employees.Add("Department", "IT");
        //employees.Add("Active", true);

        //// 3. Access a value with casting
        //string name = (string)employees[101]!;
        //Console.WriteLine(name);

        //// 4. Update a value
        //employees[102] = "Anjali";

        //// 5. Remove an element
        //employees.Remove(103);

        //// 6. Check if a key exists
        //Console.WriteLine(employees.ContainsKey(101));

        //// 7. Check if a value exists
        //Console.WriteLine(employees.ContainsValue("Rahul"));

        //// 8. Safely add an element
        //if (!employees.ContainsKey(104))
        //{
        //    employees.Add(104, "Sneha");
        //}

        //// 9. Display all keys
        //foreach (var key in employees.Keys)
        //{
        //    Console.WriteLine(key);
        //}

        //// 10. Display all values
        //foreach (var value in employees.Values)
        //{
        //    Console.WriteLine(value);
        //}

        //// 11. Display key-value pairs
        //foreach (DictionaryEntry emp in employees)
        //{
        //    Console.WriteLine($"{emp.Key} - {emp.Value}");
        //}

        //// 12. Count elements
        //Console.WriteLine(employees.Count);

        //// 13. Clear all elements
        //employees.Clear();

        ////HASH SET

        //HashSet<int> numbers = new HashSet<int>()
        //{
        //    10, 20, 30, 40
        //};

        //// Add
        //numbers.Add(50);

        //// Add duplicate - returns False
        //Console.WriteLine(numbers.Add(20));

        //// Remove
        //numbers.Remove(30);

        //// Search
        //Console.WriteLine(numbers.Contains(40));

        //// Count
        //Console.WriteLine(numbers.Count);

        //// Display
        //foreach (int n in numbers)
        //{
        //    Console.WriteLine(n);
        //}

        //// Union
        //HashSet<int> other = new HashSet<int>()
        //{
        //    40, 50, 60, 70
        //};

        //numbers.UnionWith(other);

        //Console.WriteLine(string.Join(", ", numbers));

        //numbers.IntersectWith(other);

        //Console.WriteLine(string.Join(", ", numbers));

        //numbers.ExceptWith(other);

        //Console.WriteLine(string.Join(", ", numbers));

        ////STACK

        //Stack<int> numbers2 = new Stack<int>();

        //numbers2.Push(10);
        //numbers2.Push(20);
        //numbers2.Push(30);
        //numbers2.Push(40);

        //Console.WriteLine("Stack: " + string.Join(", ", numbers2));

        //Console.WriteLine("Peek: " + numbers2.Peek()); // 40 -- read the element

        //Console.WriteLine("After Peek: " + string.Join(", ", numbers2));

        //Console.WriteLine("Popped: " + numbers2.Pop()); // 40 -- read the element and remove

        //Console.WriteLine("After Pop: " + string.Join(", ", numbers2));

        //Console.WriteLine("Contains 20: " + numbers2.Contains(20));

        //Console.WriteLine("Count: " + numbers2.Count);

        //numbers2.Push(50);

        //Console.WriteLine("After Push: " + string.Join(", ", numbers2));

        //numbers2.Clear();

        //Console.WriteLine("After Clear - Count: " + numbers2.Count);

        ////QUEUES

        //Queue<int> numbers3 = new Queue<int>();

        //// Add elements
        //numbers3.Enqueue(10);
        //numbers3.Enqueue(20);
        //numbers3.Enqueue(30);
        //numbers3.Enqueue(40);

        //Console.WriteLine("Queue: " + string.Join(", ", numbers3));

        //// Read first element
        //Console.WriteLine("Peek: " + numbers3.Peek());

        //// Remove first element
        //Console.WriteLine("Removed: " + numbers3.Dequeue());

        //Console.WriteLine("Queue: " + string.Join(", ", numbers3));

        //// Search
        //Console.WriteLine("Contains 20: " + numbers3.Contains(20));

        //// Count
        //Console.WriteLine("Count: " + numbers3.Count);

        //// Add another element
        //numbers3.Enqueue(50);

        //Console.WriteLine("Queue: " + string.Join(", ", numbers3));

        //// Clear
        //numbers3.Clear();

        //Console.WriteLine("Count: " + numbers3.Count);

        ////SORTED DICTIONARY

        //SortedDictionary<int, string> employees2 =
        //    new SortedDictionary<int, string>();

        //// 1. Add elements in random order
        //employees2.Add(104, "Sneha");
        //employees2.Add(102, "Priya");
        //employees2.Add(105, "Kiran");
        //employees2.Add(101, "Rahul");
        //employees2.Add(103, "Arjun");

        //// 2. Display all elements
        //foreach (var emp in employees2)
        //{
        //    Console.WriteLine($"{emp.Key} - {emp.Value}");
        //}

        //// 3. Access by key
        //Console.WriteLine("Employee: " + employees2[102]);

        //// 4. Update a value
        //employees2[102] = "Anjali";

        //// 5. Remove an element
        //employees2.Remove(103);

        //// 6. Search by key
        //Console.WriteLine("Key exists: " + employees2.ContainsKey(101));

        //// 7. Search by value
        //Console.WriteLine("Value exists: " + employees2.ContainsValue("Rahul"));

        //// 8. Safely retrieve an element
        //if (employees2.TryGetValue(104, out string? name2))
        //{
        //    Console.WriteLine("Found: " + name2);
        //}

        //// 9. Count elements
        //Console.WriteLine("Count: " + employees2.Count);

        //// 10. Display updated collection
        //Console.WriteLine("Updated collection:");

        //foreach (var emp in employees2)
        //{
        //    Console.WriteLine($"{emp.Key} - {emp.Value}");
        //}

        //// 11. Clear collection
        //employees2.Clear();


        //COLLECTIONS WITH CLASSES EXERCISE:

        //EX1
        //ListEx ex = new ListEx();
        //List<Product> ls = new List<Product> {
        //    new Product(101, "Laptop", 55000, 10),
        //    new Product(102, "Mouse", 800, 25),
        //    new Product(103, "Keyboard", 1500, 15),
        //    new Product(104, "Monitor", 12000, 3),
        //    new Product(105, "Webcam", 3000, 2)
        //};
        //Product prod = new Product(106, "Phone", 20000, 12);
        //ex.AddProduct(prod, ls);
        //ex.SearchProduct(104, ls);
        //ex.UpdateQuantity(102, 30, ls);
        //ex.RemoveProduct(103, ls);
        //ex.QuantityBelow5(ls);
        //ex.TtlInventoryVal(ls);
        //ex.MostExpensive(ls);

        ////EX2 IT Rahul, Priya, Arjun HR Sneha, Kiran Operations Amit, Neha
        //Dictionary<string, List<Employee>> dict = new Dictionary<string, List<Employee>>
        //{
        //    {
        //        "IT", new List<Employee>
        //        {
        //            new Employee( 1, "Rahul", "Software Engineer" ),
        //            new Employee( 2, "Priya", "Data Analyst" ),
        //            new Employee( 3, "Arjun", "Software Architect" )
        //        }
        //    },
        //    {
        //        "HR", new List<Employee>
        //        {
        //            new Employee( 4, "Sneha", "Manager" ),
        //            new Employee( 5, "Kiran", "Recruiter" ),
        //        }
        //    },
        //    {
        //        "Operations", new List<Employee>
        //        {
        //            new Employee( 6,"Amit", "Coordinator" ),
        //            new Employee( 7, "Neha", "Operations Lead" ),
        //        }
        //    }
        //};
        //ex.AddDept("Finance", dict);
        //ex.AddEmpToDept(new List<Employee> { new Employee(8, "Rohan", "Accountant") }, "Finance", dict);
        //ex.SearchEmp(3, dict);
        //ex.TransferEmployee(2, "IT", "HR", dict);
        //ex.CountEachDept(dict);
        //ex.HighestCount(dict);
        //ex.TtlEmps(dict);

        ////EX3
        //Queue<Ticket> pending = new Queue<Ticket>();
        //Stack<Ticket> resolved = new Stack<Ticket>();
        //pending.Enqueue(new Ticket(101, "Password reset", "Pending"));
        //pending.Enqueue(new Ticket(102, "Network issue", "Pending"));
        //pending.Enqueue(new Ticket(103, "Software installation", "Pending"));
        //pending.Enqueue(new Ticket(104, "Printer issue", "Pending"));
        //pending.Enqueue(new Ticket(105, "Email configuration", "Pending"));

        //pending.Enqueue(new Ticket(106, "VPN connection failed", "Pending"));
        //Console.WriteLine("Added ticket 106 to the queue.");
        //ex.ProcessTicket(pending, resolved);
        //ex.ProcessTicket(pending, resolved);
        //Console.WriteLine("Pending Tickets: ");
        //foreach (Ticket t in pending)
        //{
        //    Console.WriteLine(t);
        //}
        //Console.WriteLine("Most recently solved:");
        //if(resolved.Count > 0)
        //{
        //    Console.WriteLine(resolved.Peek());
        //}
        //Console.WriteLine("Reopening most recent ticket: ");
        //if(resolved.Count > 0)
        //{
        //    Ticket reopened = resolved.Pop();
        //    reopened.Status = "Pending";
        //    pending.Enqueue(reopened);
        //    Console.WriteLine($"Reopened: {reopened}");
        //}
        //Console.WriteLine("Ticket Counts: ");
        //Console.WriteLine($"Pending: {pending.Count}");
        //Console.WriteLine($"Resolved: {resolved.Count}");

        ////EX4
        //Dictionary<string, HashSet<string>> courses = new Dictionary<string, HashSet<string>>()
        //{
        //    { "C#", new HashSet<string> { "Rahul", "Priya", "Amit" } },
        //    { "Angular", new HashSet<string> { "Priya", "Sneha", "Rahul" } },
        //    { "SQL", new HashSet<string> { "Amit", "Kiran", "Sneha" } }
        //};
        //ex.RegisterParticipant(courses, "C#", "Abhi");
        //ex.RegisterParticipant(courses, "C#", "Rahul");
        //if(courses.ContainsKey("SQL") && courses["SQL"].Remove("Kiran"))
        //{
        //    Console.WriteLine("Removed Kiran from SQL.");
        //}
        //HashSet<string> allUnique = new HashSet<string>();
        //foreach (var set in courses.Values)
        //{
        //    allUnique.UnionWith(set);
        //}
        //Console.WriteLine("\n--- All Unique Participants ---");
        //foreach (string participant in allUnique)
        //{
        //    Console.WriteLine(participant);
        //}
        //HashSet<string> csharpAndAngular = new HashSet<string>(courses["C#"]);
        //csharpAndAngular.IntersectWith(courses["Angular"]);
        //Console.WriteLine("\n--- Attending Both C# and Angular ---");
        //foreach (string participant in csharpAndAngular)
        //{
        //    Console.WriteLine(participant);
        //}
        //HashSet<string> allThree = new HashSet<string>(courses["C#"]);
        //allThree.IntersectWith(courses["Angular"]);
        //allThree.IntersectWith(courses["SQL"]);
        //Console.WriteLine("\n--- Attending All Three Courses ---");
        //if (allThree.Count == 0)
        //{
        //    Console.WriteLine("None");
        //}
        //else
        //{
        //    foreach (string participant in allThree)
        //    {
        //        Console.WriteLine(participant);
        //    }
        //}
        //Console.WriteLine("\n--- Course-wise Participant Count ---");
        //foreach (var course in courses)
        //{
        //    Console.WriteLine($"{course.Key}: {course.Value.Count}");
        //}
        //Console.WriteLine($"\nTotal Unique Participants: {allUnique.Count}");

        ////Delegate - method pointer.
        //Operation op = Add;
        //Console.WriteLine(op(10, 20));
        //op = Multiply;
        //Console.WriteLine(op(10, 20));

        //ProcessDelivery(15, StandardDelivery);
        //ProcessDelivery(15, ExpressDelivery);

        ////Event - Wrapper around Delegate - subscribe to event - unsubscribe from event
        //OrderService service = new OrderService();

        //// Subscribe to the event
        //service.OrderPlaced += SendEmail;
        //service.OrderPlaced += SendSMS;
        //service.OrderPlaced += NotifyWarehouse;

        //service.PlaceOrder("ORD101");

        //// Unsubscribe from the event
        //service.OrderPlaced -= SendSMS;

        //Console.WriteLine();

        //service.PlaceOrder("ORD102");

        //Lambda expressions
        //Operation add = (a, b) => a + b; // Lambda Expression

        //Operation subtract = (a, b) => a - b;

        //Operation multiply = (a, b) => a * b;

        //Console.WriteLine("Addition: " + add(20, 10));

        //Console.WriteLine("Subtraction: " + subtract(20, 10));

        //Console.WriteLine("Multiplication: " + multiply(20, 10));

        //Operation calculate = (a, b) =>
        //{
        //    int res = a + b;
        //    Console.WriteLine("Calculating..");
        //    return res;
        //};
        //Console.WriteLine(calculate(10, 20));

        //List<int> numbers = new List<int>()
        //{
        //    10, 15, 20, 25, 30, 35, 40
        //};

        //// Find the first number greater than 25
        //int result = numbers.Find(n => n > 25);

        //Console.WriteLine("First match: " + result);

        //// Find all even numbers
        //List<int> even = numbers.FindAll(n => n % 2 == 0);

        //Console.WriteLine("Even numbers: " + string.Join(", ", even));

        //// Check whether any number is greater than 35
        //bool exists = numbers.Exists(n => n > 35);

        //Console.WriteLine("Exists: " + exists);

        //// Remove all numbers below 25
        //numbers.RemoveAll(n => n < 25);

        //Console.WriteLine("Remaining: " + string.Join(", ", numbers));

        ////LINQ

        //List<int> numbers = new List<int>()
        //{
        //    40, 10, 30, 20, 50, 20, 60
        //};

        //// 1. Where - Filter elements -- Language Integrated Query -- LINQ
        //var filtered = numbers.Where(n => n > 30);
        //Console.WriteLine("Filtered: " + string.Join(", ", filtered));

        //// 2. Select - Transform elementsA
        //var squares = numbers.Select(n => n * n);
        //Console.WriteLine("Squares: " + string.Join(", ", squares));

        //// 3. OrderBy - Ascending order
        //var ascending = numbers.OrderBy(n => n);
        //Console.WriteLine("Ascending: " + string.Join(", ", ascending));

        //// 4. OrderByDescending - Descending order
        //var descending = numbers.OrderByDescending(n => n);
        //Console.WriteLine("Descending: " + string.Join(", ", descending));

        //// 5. Distinct - Remove duplicates from result
        //var unique = numbers.Distinct();
        //Console.WriteLine("Unique: " + string.Join(", ", unique));

        //// 6. Aggregate operations
        //Console.WriteLine("Count: " + numbers.Count());
        //Console.WriteLine("Sum: " + numbers.Sum());
        //Console.WriteLine("Average: " + numbers.Average());
        //Console.WriteLine("Maximum: " + numbers.Max());
        //Console.WriteLine("Minimum: " + numbers.Min());

        //// 7. First matching element
        //Console.WriteLine("First match: " + numbers.First(n => n > 25));

        //// 8. Last element
        //Console.WriteLine("Last: " + numbers.Last());

        //// 9. Any - Check if at least one element matches
        //Console.WriteLine("Any above 50: " + numbers.Any(n => n > 50));

        //// 10. All - Check if every element matches
        //Console.WriteLine("All above 0: " + numbers.All(n => n > 0));

        //// 11. Take - Retrieve first 3 elements
        //var firstThree = numbers.Take(3);
        //Console.WriteLine("Take: " + string.Join(", ", firstThree));

        //// 12. Skip - Skip first 3 elements
        //var remaining = numbers.Skip(3);
        //Console.WriteLine("Skip: " + string.Join(", ", remaining));

        //// 13. Combine multiple operations
        //var result = numbers
        //    .Where(n => n > 20)
        //    .OrderByDescending(n => n)
        //    .Take(3);

        //Console.WriteLine("Combined: " + string.Join(", ", result));

        //LINQ ON CLASSES
        //List<Employee> employees = new List<Employee>()
        //{
        //    new Employee { Id = 101, Name = "Rahul", Department = "IT", Salary = 60000 },
        //    new Employee { Id = 102, Name = "Priya", Department = "HR", Salary = 45000 },
        //    new Employee { Id = 103, Name = "Amit", Department = "IT", Salary = 80000 },
        //    new Employee { Id = 104, Name = "Sneha", Department = "HR", Salary = 50000 },
        //    new Employee { Id = 105, Name = "Kiran", Department = "Finance", Salary = 70000 }
        //};

        //// 1. Filtering
        //Console.WriteLine("IT Employees:");

        //var itEmployees = employees.Where(e => e.Department == "IT");

        //foreach (var emp in itEmployees)
        //{
        //    Console.WriteLine(emp.Name);
        //}

        //// 2. Projection - Retrieve only names
        //var names = employees.Select(e => e.Name);

        //Console.WriteLine("Names: " + string.Join(", ", names));

        //// 3. Sorting
        //Console.WriteLine("Sorted by Salary:");

        //var sorted = employees.OrderByDescending(e => e.Salary);

        //foreach (var emp in sorted)
        //{
        //    Console.WriteLine($"{emp.Name} - {emp.Salary}");
        //}

        //// 4. Aggregation
        //Console.WriteLine("Total Salary: " + employees.Sum(e => e.Salary));

        //Console.WriteLine("Average Salary: " + employees.Average(e => e.Salary));

        //Console.WriteLine("Maximum Salary: " + employees.Max(e => e.Salary));

        //// 5. Find a particular employee
        //var employee = employees.FirstOrDefault(e => e.Id == 103);

        //Console.WriteLine("Employee Found: " + employee?.Name);

        //// 6. Group by Department
        //var groups = employees.GroupBy(e => e.Department);

        //foreach (var group in groups)
        //{
        //    Console.WriteLine("Department: " + group.Key);

        //    foreach (var emp in group)
        //    {
        //        Console.WriteLine(emp.Name);
        //    }
        //}

        //// 7. Department-wise salary aggregation
        //foreach (var group in groups)
        //{
        //    Console.WriteLine($"{group.Key} - {group.Sum(e => e.Salary)}");
        //}

        //// 8. Top 2 highest-paid employees
        //var top = employees
        //    .OrderByDescending(e => e.Salary)
        //    .Take(2);

        //foreach (var emp in top)
        //{
        //    Console.WriteLine($"{emp.Name} - {emp.Salary}");
        //}

        //List<Employee> employees = new List<Employee>()
        //{
        //    new Employee { Id = 101, Name = "Rahul", DepartmentId = 1 },
        //    new Employee { Id = 102, Name = "Priya", DepartmentId = 2 },
        //    new Employee { Id = 103, Name = "Amit", DepartmentId = 1 },
        //    new Employee { Id = 104, Name = "Sneha", DepartmentId = 3 },
        //    new Employee { Id = 105, Name = "Kiran", DepartmentId = 5 }
        //};

        //List<Department> departments = new List<Department>()
        //{
        //    new Department { DepartmentId = 1, DepartmentName = "IT" },
        //    new Department { DepartmentId = 2, DepartmentName = "HR" },
        //    new Department { DepartmentId = 3, DepartmentName = "Finance" },
        //    new Department { DepartmentId = 4, DepartmentName = "Marketing" }
        //};

        //var result = employees.Join(
        //    departments,
        //    e => e.DepartmentId,
        //    d => d.DepartmentId,
        //    (e, d) => new
        //    {
        //        e.Name,
        //        d.DepartmentName
        //    }
        //);

        //foreach (var item in result)
        //{
        //    Console.WriteLine($"{item.Name} - {item.DepartmentName}");
        //}

        ////Alternate way
        //var res = from e in employees
        //          join d in departments
        //          on e.DepartmentId equals d.DepartmentId
        //          select new
        //          {
        //              e.Name,
        //              d.DepartmentName
        //          };
        //foreach (var item in res)
        //{
        //    Console.WriteLine($"{item.Name} - {item.DepartmentName}");
        //}

        //string msg = "Welcome to C# programming";
        //Console.WriteLine(msg.ToUpper());
        //Console.WriteLine(msg.WordCount());

        //int num = 10;
        //Console.WriteLine(num.IsEven());
        //Console.WriteLine(num.Square());
        //Console.WriteLine(num.IsPositive());


        //PATTERN MATCHING
        object[] vals = { 100, "Rahul", 25.5, true, 200, false, 50.2 };
        foreach(object o in vals)
        {
            switch (o)
            {
                case int num:
                    Console.WriteLine($"number: {num}");
                    break;
                case string name:
                    Console.WriteLine($"name: {name}");
                    break;
                case double amt:
                    Console.WriteLine($"Amount: {amt}");
                    break;
                case bool status:
                    Console.WriteLine($"Status: {status}");
                    break;
                default:
                    Console.WriteLine("Unknown type");
                    break;

            }

            //EXCEPTION HANDLING
            try
            {
                int a = 100;
                int b = 0;

                int result = a / b;
                // 1000 records -- they are in memory
                // some LINQ Statements
                // Exception

                Console.WriteLine(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                // Freeing up your memory
                Console.WriteLine("Execution completed");
            }

            Console.WriteLine("Application continues...");

            try
            {
                Console.Write("Enter a number: ");

                int number = int.Parse(Console.ReadLine()!);

                int result = 100 / number;

                Console.WriteLine("Result: " + result);
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid integer");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Operation completed");
            }

            try
            {
                RegisterStudent(15);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("Application continues");
        }
        try
        {
            PlaceOrder(15);
        }
        catch (InsufficientStockException ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
}