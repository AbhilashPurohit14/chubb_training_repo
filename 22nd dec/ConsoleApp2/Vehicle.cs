using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Vehicle
    {
        public int VehicleNumber;
        public string Brand;
        public string Model;
        public Vehicle(int vehicleNumber, string brand, string model)
        {
            VehicleNumber = vehicleNumber;
            Brand = brand;
            Model = model;
        }
        public virtual void Start() {
            Console.WriteLine("Vehicle started");
        }
    }
}
