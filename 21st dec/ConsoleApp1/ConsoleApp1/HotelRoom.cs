using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class HotelRoom
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public int PricePerNight { get; set; }
        public bool IsOccupied { get; set; }
        public void CheckIn()
        {
            if (!IsOccupied)
            {
                IsOccupied = true;
                Console.WriteLine($"Room {RoomNumber} is now occupied.");
            }
            else
            {
                Console.WriteLine($"Room {RoomNumber} is already occupied.");
            }
        }
        public void CheckOut()
        {
            if (IsOccupied)
            {
                IsOccupied = false;
                Console.WriteLine($"Room {RoomNumber} is now available.");
            }
            else
            {
                Console.WriteLine($"Room {RoomNumber} is already available.");
            }
        }
        public int CalculateBill(int nights)
        {
            if(nights <= 0)
            {
                throw new ArgumentException("Number of nights must be greater than zero.");
            }
            return PricePerNight * nights;
        }
        public void DisplayDetails()
        {
            Console.WriteLine($"Room Number: {RoomNumber}");
            Console.WriteLine($"Room Type: {RoomType}");
            Console.WriteLine($"Price Per Night: {PricePerNight}");
            Console.WriteLine($"Occupied: {(IsOccupied ? "Yes" : "No")}");
        }
    }
}
