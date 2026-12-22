using ConsoleApp2;
using System.Collections;
using System.Diagnostics.Metrics;

class Program
{
    static void Main(string[] args)
    {
        //Employee emp1 = new Employee();
        //emp1.Id = 1;
        //emp1.Name = "Rahul Kumar";
        //emp1.Salary = 50000;
        //emp1.DisplayDetails();

        //Employee2 emp2 = new Employee2();
        //emp2.Salary = 50000;
        //Console.WriteLine(emp2.Salary);
        //emp2.Salary = -20000;
        //Console.WriteLine(emp2.Salary);

        //Library lib = new Library();
        //Console.WriteLine(lib.AvailableBooks);
        //lib.AddBooks(10);
        //Console.WriteLine(lib.AvailableBooks);
        //lib.BorrowBooks(20);
        //Console.WriteLine(lib.AvailableBooks);
        //lib.BorrowBooks(100);
        //Console.WriteLine(lib.AvailableBooks);

        //Developer dev = new Developer();

        //dev.Id = 101;
        //dev.Name = "Rahul";
        //dev.Salary = 60000;
        //dev.ProgrammingLanguage = "C#";

        //dev.DisplayDetails();
        //dev.WriteCode();

        //Console.WriteLine();

        //Manager mgr = new Manager();

        //mgr.Id = 102;
        //mgr.Name = "Priya";
        //mgr.Salary = 90000;
        //mgr.TeamSize = 10;

        //mgr.DisplayDetails();
        //mgr.ManageTeam();

        //Developer3 dev3 = new Developer3("Rahul");
        //Console.WriteLine(dev3.Name);

        //Calculator calc = new Calculator();
        //Console.WriteLine(calc.Add(10, 20));
        //Console.WriteLine(calc.Add(10, 20, 30));
        //Console.WriteLine(calc.Add(10.5, 20.5));
        //Console.WriteLine(calc.Subtract(20, 10));
        //Console.WriteLine(calc.Subtract(20.9, 7.5));
        //Console.WriteLine(calc.Multiply(10, 20));
        //Console.WriteLine(calc.Multiply(10, 20, 10));
        //Console.WriteLine(calc.Multiply(10.5, 5.3));
        //Console.WriteLine(calc.Divide(10, 2));
        //Console.WriteLine(calc.Divide(20.5, 1.5));

        //Employee emp1 = new Developer();
        //emp1.Work();
        //Employee emp2 = new Manager();
        //emp2.Work();
        //Employee emp3 = new Employee();
        //emp3.Work();

        //Report report1 = new PdfReport();
        //report1.Title = "Employee Report";
        //report1.DisplayTitle();
        //report1.Generate();
        //Report report2 = new ExcelReport();
        //report2.Title = "Attendance Report";
        //report2.DisplayTitle();
        //report2.Generate();
        //Report report3 = new CsvReport();
        //report3.Title = "Inventory Report";
        //report3.DisplayTitle();
        //report3.Generate();

        //INotification notification;
        //notification = new EmailNotification();
        //notification.Send("Welcome to the application");
        //notification = new SmsNotification();
        //notification.Send("Welcome to the application");
        //notification = new WhatsAppNotification();
        //notification.Send("Welcome to the application");

        //Patient p1 = new Patient(101, "Rahul", 25, 2, 100);
        //Patient p2 = new Patient(102, "Priya", 30, 3, 150);
        //Patient p3 = new Patient(103, "Raj", 35, 1, 200);
        //p1.DisplayDetails();
        //p2.DisplayDetails();
        //p3.DisplayDetails();
        //Console.WriteLine(p1.CalculateBill());
        //Console.WriteLine(p2.CalculateBill());

        //Inventory inv = new Inventory();
        //inv.ItemId = 1;
        //inv.ItemName = "Laptop";
        //inv.DisplayStock();
        //inv.AddStock(40);
        //inv.DisplayStock();
        //inv.RemoveStock(20);
        //inv.DisplayStock();
        //inv.RemoveStock(100);
        //inv.DisplayStock();

        //Vehicle[] arr = {
        //    new Car(1, "Toyota", "Camry", 4),
        //    new Bike(2, "Yamaha", "R1", 1000),
        //    new Bus(3, "Volvo", "B10M", 50)
        //};
        //foreach (Vehicle vehicle in arr)
        //{
        //    vehicle.Start();
        //}

        //Shape[] s = {
        //    new Circle(5),
        //    new Rectangle(4, 6),
        //    new Square(3)
        //};
        //foreach(Shape shape in s)
        //{
        //    Console.WriteLine($"Area: {shape.CalculateArea()}, Perimeter: {shape.CalculatePerimeter()}");
        //}
        //Shape s = new Shape(); // Compilation error because Shape is an abstract class and cannot be instantiated directly.

        //IFileStorage fileStorage;
        //fileStorage = new LocalFileStorage();
        //fileStorage.Save("C# program");
        //FileManager fm = new FileManager();
        //fm.Upload(fileStorage, "hello");
        //string[] str = { "hi", "yes", "no" };
        //fm.Upload(fileStorage, str);

        //Employee emp1 = new Employee(101, "Rahul");
        //Employee emp2 = new Employee(101, "Rahul");
        //Console.WriteLine(emp1 == emp2);

        //Car car = new Car();
        //car.StopCar();
        //car.StartCar();

        //ReportService service = new ReportService();
        //service.GenerateReport(new PdfReport());
        //service.GenerateReport(new ExcelReport());
        ////new addition
        //service.GenerateReport(new CSVReport());

        ////ARRAY LIST

        //ArrayList items = new ArrayList();
        //items.Add(100);
        //items.Add(200);
        //items.Add("Rahul");

        ////Unboxing
        //int first = (int)items[0];
        //int second = (int)items[1];
        //// Reference type casting
        //string name = (string)items[2];
        //Console.WriteLine(first + second);
        //Console.WriteLine(name);

        ////LIST

        //List<int> numbers = new List<int>()
        //{
        //    10, 20, 30, 40, 50
        //};

        //// Add
        //numbers.Add(60);

        //// Add multiple values
        //numbers.AddRange(new int[] { 70, 80 });

        //// Insert at index 2
        //numbers.Insert(2, 25);

        //// Access an element
        //Console.WriteLine(numbers[0]);

        //// Update an element
        //numbers[0] = 100;

        //// Remove by value
        //numbers.Remove(30);

        //// Remove by index
        //numbers.RemoveAt(1);

        //// Check if a value exists
        //Console.WriteLine(numbers.Contains(40));

        //// Find index
        //Console.WriteLine(numbers.IndexOf(40));

        //// Count
        //Console.WriteLine(numbers.Count);

        //// Capacity
        //Console.WriteLine(numbers.Capacity);

        //// Sort
        //numbers.Sort();

        //// Reverse
        //numbers.Reverse();

        //// Display all values
        //foreach (int number in numbers)
        //{
        //    Console.WriteLine(number);
        //}

        //for (int i = 2; i < numbers.Count; i++)
        //{

        //}

        //// Clear the list
        //numbers.Clear();

        //DICTIONARY

        Dictionary<int, string> employees = new Dictionary<int, string>();

        // 1. Add elements
        employees.Add(101, "Rahul");
        employees.Add(102, "Priya");
        employees.Add(103, "Arjun");
        employees.Add(104, "Sneha");

        // 2. Access by key
        Console.WriteLine(employees[102]);

        // 3. Update a value
        employees[102] = "Anjali";

        // 4. Remove an element
        employees.Remove(103);

        // 5. Check if a key exists
        Console.WriteLine(employees.ContainsKey(101));

        // 6. Check if a value exists
        Console.WriteLine(employees.ContainsValue("Rahul"));

        // 7. Add without throwing a duplicate key exception
        bool added = employees.TryAdd(101, "Kiran");
        Console.WriteLine("Added: " + added);

        // 8. Safely retrieve a value
        if (employees.TryGetValue(999, out string? name))
        {
            Console.WriteLine(name);
        }
        else
        {
            Console.WriteLine("Employee not found");
        }

        // 9. Display all keys
        foreach (int key in employees.Keys)
        {
            Console.WriteLine(key);
        }

        // 10. Display all values
        foreach (string value in employees.Values)
        {
            Console.WriteLine(value);
        }

        // 11. Display all key-value pairs
        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 12. Count elements
        Console.WriteLine(employees.Count);

        // 13. Clear all elements
        employees.Clear();

        Console.WriteLine(employees.Count);

    }

}