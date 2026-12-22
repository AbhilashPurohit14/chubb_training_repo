using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Patient
    {
        public int PatientId;
        public string Name = "";
        public int Age;
        public int NumberOfDays;
        public int ChargePerDay;
        public Patient(int patientId, string name, int age, int numberOfDays, int chargePerDay)
        {
            PatientId = patientId;
            Name = name;
            Age = age;
            NumberOfDays = numberOfDays;
            ChargePerDay = chargePerDay;
        }
        public Patient() { }
        public int ValidAge()
        {
            if(Age <= 0 || Age >= 120)
            {
                Console.WriteLine("Invalid Age");
                return 0;
            }
            else
            {
                return Age;
            }
        }
        public int CalculateBill()
        {
            int totalBill = NumberOfDays * ChargePerDay;
            return totalBill;
        }
        public void DisplayDetails()
        {
            Console.WriteLine($"Patient Id : {PatientId}");
            Console.WriteLine($"Patient Name : {Name}");
            Console.WriteLine($"Patient Age : {Age}");
            Console.WriteLine($"Number of Days : {NumberOfDays}");
            Console.WriteLine($"Charge per Day : {ChargePerDay}");
            Console.WriteLine($"Total Bill : {CalculateBill()}");
        }

    }
}
