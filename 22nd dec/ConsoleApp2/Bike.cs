using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Bike : Vehicle
    {
        public int EngineCapacity;
        public Bike(int VehicleNumber, string Brand, string Model, int engineCapacity) : base(VehicleNumber, Brand, Model)
        {
            EngineCapacity = engineCapacity;
        }
        public override void Start()
        {
            Console.WriteLine("Bike engine started");
        }
    }
}
