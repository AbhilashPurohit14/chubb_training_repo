using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class SalaryService // Following SRP - Only touched when salary needs to be calculated
    {
        public void CalculateSalary()
        {
            Console.WriteLine("Calculating Salary");
        }
    }
}
