//class Employee
//{
//    //public int Id { get; set; }

//    //public string Name { get; set; } = "";

//    //public decimal Salary { get; set; }

//    //public void DisplayDetails()
//    //{
//    //    Console.WriteLine($"ID: {Id}");
//    //    Console.WriteLine($"Name: {Name}");
//    //    Console.WriteLine($"Salary: {Salary}");
//    //}
//    public virtual void Work()
//    {
//        Console.WriteLine("Developer is writing code");
//    }
//    class Tester : Employee
//    {
//        public override void Work()
//        {
//            Console.WriteLine("Tester is testing the application");
//        }
//    }
//    class Developer : Employee
//    {
//        public override void Work()
//        {
//            Console.WriteLine("Developer is writing code");
//        }
//    }
//    class Manager : Employee
//    {
//        public override void Work()
//        {
//            Console.WriteLine("Manager is managing the team");
//        }
//    }

//}

//class Employee
//{
//    public int Id { get; set; }

//    public string Name { get; set; } = "";
//}
//record Employee(int Id, string Name);


//class Employee // Breaking SRP
//{
//    public void CalculateSalary()
//    {
//        Console.WriteLine("Calculating Salary");
//    }
//    public void SaveToDatabase()
//    {
//        Console.WriteLine("Saving employee to database");
//    }
//    public void SendEmail()
//    {
//        Console.WriteLine("Sending email");
//    }
//} 


