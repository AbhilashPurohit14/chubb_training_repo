using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Vehicle
    {
        public int RegistrationNumber { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Speed { get; set; }

        public int Accelerate(int val)
        {
            Speed += val;
            return Speed;
        }
        public int Brake(int val)
        {
            return Math.Max(0, Speed - val);
        }
        public void DisplayDetails()
        {
            Console.WriteLine($"Registration Number: {RegistrationNumber}");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Speed: {Speed}");
        }
    }
}
