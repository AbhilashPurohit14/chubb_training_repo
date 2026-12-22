using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Bus : Vehicle
    {
        public int SeatingCapacity;
        public Bus(int VehicleNumber, string Brand, string Model, int seatingCapacity) : base(VehicleNumber, Brand, Model)
        {
            SeatingCapacity = seatingCapacity;
        }
        public override void Start()
        {
            Console.WriteLine("Bus engine started");
        }
    }
}
