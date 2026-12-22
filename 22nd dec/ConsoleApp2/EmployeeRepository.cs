using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class EmployeeRepository //Following SRP - only touched when any employee data updates, deletes etc are needed.
    {
        public void Save()
        {
            Console.WriteLine("Saving employee to database");
        }
    }
}
