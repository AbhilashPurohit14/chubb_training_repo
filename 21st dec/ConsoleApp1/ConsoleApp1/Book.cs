using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; }
        public bool BorrowBook()
        {
            if(IsAvailable)
            {
                IsAvailable = false;
                return false;
            }
            else
            {
                IsAvailable = true;
                return true;
            }
        }
        public bool ReturnBook()
        {
            if (!IsAvailable)
            {
                IsAvailable = true;
                return true;
            }
            else
            {
                return false;
            }
        }
        public void DisplayDetails()
        {
            Console.WriteLine($"Book ID: {BookID}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Availability: {(IsAvailable ? "Available" : "Not Available")}");
        }
    }
}
