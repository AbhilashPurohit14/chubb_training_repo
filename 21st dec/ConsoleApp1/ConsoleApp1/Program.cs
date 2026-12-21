using ConsoleApp1;
public class Program
{
    public static void Main(string[] args)
    {
        //Console.WriteLine("Hello, World!");
        //Employee emp = new Employee();
        //emp.ID = 123;
        //emp.Name = "Rahul Kumar";
        //emp.Department = "IT";
        //emp.Salary = 50000;
        //emp.DisplayDetails();
        //Calculator calc = new Calculator();
        //Console.WriteLine(calc.add(4, 5));
        //Console.WriteLine(calc.subtract(5, 4));
        //Console.WriteLine(calc.multiply(4, 5));
        //Console.WriteLine(calc.divide(10, 0));

        Student stud1 = new Student();
        Student stud2 = new Student();
        stud1.StudentID = 1;
        stud1.Name = "Rahul Kumar";
        stud1.Marks1 = 72;
        stud1.Marks2 = 85;
        stud1.Marks3 = 100;
        stud2.StudentID = 2;
        stud2.Name = "Riya Sharma";
        stud2.Marks1 = 90;
        stud2.Marks2 = 95;
        stud2.Marks3 = 83;
        stud1.DisplayDetails();
        stud2.DisplayDetails();

        Rectangle rec1 = new Rectangle();
        rec1.Length = 5;
        rec1.Width = 3;
        Rectangle rec2 = new Rectangle();
        rec2.Length = 7;
        rec2.Width = 4;
        Console.WriteLine($"Area of Rectangle 1: {rec1.CalculateArea()}");
        Console.WriteLine($"Perimeter of Rectangle 1: {rec1.CalculatePerimeter()}");
        Console.WriteLine($"Area of Rectangle 2: {rec2.CalculateArea()}");
        Console.WriteLine($"Perimeter of Rectangle 2: {rec2.CalculatePerimeter()}");

        Vehicle v1 = new Vehicle();
        v1.RegistrationNumber = 101;
        v1.Brand = "Kia";
        v1.Model = "Seltos";
        v1.Speed = 60;
        v1.DisplayDetails();
        v1.Brake(40);
        v1.Accelerate(30);
        v1.DisplayDetails();
        Vehicle v2 = new Vehicle();
        v2.RegistrationNumber = 102;
        v2.Brand = "Hyundai";
        v2.Model = "i20";
        v2.Speed = 40;
        v2.DisplayDetails();
        v2.Brake(60);
        v2.DisplayDetails();

        Book b1 = new Book();
        b1.BookID = 1;
        b1.Title = "C# Programming";
        b1.Author = "Rahul Kumar";
        b1.IsAvailable = true;
        b1.DisplayDetails();
        b1.BorrowBook();
        b1.DisplayDetails();
        Book b2 = new Book();
        b2.BookID = 2;
        b2.Title = "Java Programming";
        b2.Author = "Riya Sharma";
        b2.IsAvailable = false;
        b2.DisplayDetails();
        b2.ReturnBook();
        b2.DisplayDetails();
        Book b3 = new Book();
        b3.BookID = 3;
        b3.Title = "Python Programming";
        b3.Author = "Ram Singh";
        b3.IsAvailable = true;
        b3.DisplayDetails();
        b3.ReturnBook();
        b3.BorrowBook();
        b3.DisplayDetails();

        HotelRoom room1 = new HotelRoom();
        room1.RoomNumber = 201;
        room1.RoomType = "Single";
        room1.PricePerNight = 1000;
        room1.IsOccupied = false;
        room1.DisplayDetails();
        room1.CheckIn();
        room1.CalculateBill(3);
        room1.DisplayDetails();
        HotelRoom room2 = new HotelRoom();
        room2.RoomNumber = 202;
        room2.RoomType = "Double";
        room2.PricePerNight = 1500;
        room2.IsOccupied = true;
        room2.DisplayDetails();
        room2.CheckOut();
        room2.CalculateBill(2);
        room2.DisplayDetails();
    }
}