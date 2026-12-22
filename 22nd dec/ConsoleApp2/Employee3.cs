using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Employee3
    {
        public string Name { get; set; }
        public Employee3(string name)
        {
            Name = name;
            Console.WriteLine("Employee3 constructor : " + Name);
        }
    }
}
